using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

// Restoration helper (not part of the original game code). BakeryRuntimeAssembly.dll is an Il2CppDumper stub, so the
// two things Bakery's runtime did at load time never happen: ftLightmaps applying each scene's ftLightmapsStorage
// (lightmap textures, per-renderer lightmap index and scale/offset) and BakeryVolume publishing the active global
// volume to the shaders. This reads the same serialized data through reflection and does both.
public static class BakeryRuntimeRestore
{
	private static Type storageType;
	private static Type volumeType;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Init()
	{
		storageType = FindType("ftLightmapsStorage");
		volumeType = FindType("BakeryVolume");
		SceneManager.sceneLoaded += OnSceneLoaded;
		GameObject go = new GameObject("BakeryRuntimeRestore");
		go.hideFlags = HideFlags.HideAndDontSave;
		UnityEngine.Object.DontDestroyOnLoad(go);
		go.AddComponent<BakeryVolumePublisher>();
	}

	private static Type FindType(string name)
	{
		foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
		{
			Type t = asm.GetType(name);
			if (t != null)
			{
				return t;
			}
		}
		return null;
	}

	private static object Field(object obj, string name)
	{
		FieldInfo f = obj.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		return f != null ? f.GetValue(obj) : null;
	}

	private static IList List(object obj, string name)
	{
		return Field(obj, name) as IList;
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		BakeryVolumePublisher.Refresh();
		if (storageType == null)
		{
			return;
		}
		List<LightmapData> lightmaps = new List<LightmapData>();
		if (mode == LoadSceneMode.Additive && LightmapSettings.lightmaps != null)
		{
			lightmaps.AddRange(LightmapSettings.lightmaps);
		}
		bool anyDirectional = false;
		bool applied = false;
		foreach (GameObject root in scene.GetRootGameObjects())
		{
			foreach (Component storage in root.GetComponentsInChildren(storageType, true))
			{
				int offset = lightmaps.Count;
				IList maps = List(storage, "maps");
				IList dirMaps = List(storage, "dirMaps");
				IList masks = List(storage, "masks");
				if (maps == null || maps.Count == 0)
				{
					continue;
				}
				for (int i = 0; i < maps.Count; i++)
				{
					LightmapData data = new LightmapData();
					data.lightmapColor = maps[i] as Texture2D;
					if (dirMaps != null && i < dirMaps.Count)
					{
						data.lightmapDir = dirMaps[i] as Texture2D;
						anyDirectional |= data.lightmapDir != null;
					}
					if (masks != null && i < masks.Count)
					{
						data.shadowMask = masks[i] as Texture2D;
					}
					lightmaps.Add(data);
				}
				ApplyRenderers(List(storage, "bakedRenderers"), List(storage, "bakedIDs"), List(storage, "bakedScaleOffset"), List(storage, "bakedVertexColorMesh"), offset);
				ApplyTerrains(List(storage, "bakedRenderersTerrain"), List(storage, "bakedIDsTerrain"), List(storage, "bakedScaleOffsetTerrain"), offset);
				applied = true;
			}
		}
		if (applied)
		{
			LightmapSettings.lightmapsMode = anyDirectional ? LightmapsMode.CombinedDirectional : LightmapsMode.NonDirectional;
			LightmapSettings.lightmaps = lightmaps.ToArray();
		}
	}

	private static void ApplyRenderers(IList renderers, IList ids, IList scaleOffsets, IList vertexMeshes, int offset)
	{
		if (renderers == null || ids == null)
		{
			return;
		}
		for (int i = 0; i < renderers.Count && i < ids.Count; i++)
		{
			Renderer r = renderers[i] as Renderer;
			if (r == null)
			{
				continue;
			}
			int id = (int)ids[i];
			if (id < 0)
			{
				continue;
			}
			r.lightmapIndex = id + offset;
			if (r.isPartOfStaticBatch)
			{
				// Combined static-batch mesh from the original build: its UV2 is already in lightmap-atlas space (Unity
				// ignored the scale/offset there), so applying Bakery's per-object offset again would squash it.
				r.lightmapScaleOffset = new Vector4(1f, 1f, 0f, 0f);
			}
			else if (scaleOffsets != null && i < scaleOffsets.Count)
			{
				r.lightmapScaleOffset = (Vector4)scaleOffsets[i];
			}
			Mesh vertexMesh = (vertexMeshes != null && i < vertexMeshes.Count) ? vertexMeshes[i] as Mesh : null;
			MeshRenderer mr = r as MeshRenderer;
			if (vertexMesh != null && mr != null)
			{
				mr.additionalVertexStreams = vertexMesh;
			}
		}
	}

	private static void ApplyTerrains(IList terrains, IList ids, IList scaleOffsets, int offset)
	{
		if (terrains == null || ids == null)
		{
			return;
		}
		for (int i = 0; i < terrains.Count && i < ids.Count; i++)
		{
			Terrain t = terrains[i] as Terrain;
			int id = (int)ids[i];
			if (t == null || id < 0)
			{
				continue;
			}
			t.lightmapIndex = id + offset;
			if (scaleOffsets != null && i < scaleOffsets.Count)
			{
				t.lightmapScaleOffset = (Vector4)scaleOffsets[i];
			}
		}
	}

	// Publishes the active global BakeryVolume (the Normal/Darker volume objects are toggled by LightmapSwitcher).
	private class BakeryVolumePublisher : MonoBehaviour
	{
		private static readonly int Vol0 = Shader.PropertyToID("_BakeryGVol0");
		private static readonly int Vol1 = Shader.PropertyToID("_BakeryGVol1");
		private static readonly int Vol2 = Shader.PropertyToID("_BakeryGVol2");
		private static readonly int VolMin = Shader.PropertyToID("_BakeryGVolMin");
		private static readonly int VolInvSize = Shader.PropertyToID("_BakeryGVolInvSize");
		private static readonly int VolOn = Shader.PropertyToID("_BakeryGVolOn");
		private static readonly List<Component> volumes = new List<Component>();
		private Component current;
		private bool published;

		public static void Refresh()
		{
			volumes.Clear();
			if (volumeType == null)
			{
				return;
			}
			foreach (UnityEngine.Object o in Resources.FindObjectsOfTypeAll(volumeType))
			{
				Component c = o as Component;
				if (c != null && c.gameObject.scene.IsValid())
				{
					volumes.Add(c);
				}
			}
		}

		private void LateUpdate()
		{
			Component active = null;
			foreach (Component v in volumes)
			{
				if (v != null && v.gameObject.activeInHierarchy && ((Behaviour)v).enabled)
				{
					active = v;
					break;
				}
			}
			if (active == current && published)
			{
				return;
			}
			current = active;
			published = true;
			if (active == null)
			{
				Shader.SetGlobalFloat(VolOn, 0f);
				return;
			}
			Bounds b = (Bounds)Field(active, "bounds");
			Vector3 size = b.size;
			Shader.SetGlobalTexture(Vol0, Field(active, "bakedTexture0") as Texture);
			Shader.SetGlobalTexture(Vol1, Field(active, "bakedTexture1") as Texture);
			Shader.SetGlobalTexture(Vol2, Field(active, "bakedTexture2") as Texture);
			Shader.SetGlobalVector(VolMin, b.min);
			Shader.SetGlobalVector(VolInvSize, new Vector4(1f / Mathf.Max(size.x, 1e-4f), 1f / Mathf.Max(size.y, 1e-4f), 1f / Mathf.Max(size.z, 1e-4f), 0f));
			Shader.SetGlobalFloat(VolOn, 1f);
		}
	}
}
