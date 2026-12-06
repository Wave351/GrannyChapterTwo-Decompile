using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/LightmapSwitcher.c (Granny: Chapter Two, IL2CPP x64).
public partial class LightmapSwitcher
{
	// Chapter Two: switches the baked (Bakery) lightmaps between the normal and darker sets. The darker set is used when
	// the "fogOnOff" pref is 1; the toggle writes that pref. SetLightmapMode inlines the helper methods in the original.

	public LightmapMode CurrentMode => currentMode;

	private void Awake()
	{
		if (!(darkerToggle == null))
		{
			darkerToggle.onValueChanged.RemoveListener(SetDarkerFromToggle);
			darkerToggle.onValueChanged.AddListener(SetDarkerFromToggle);
		}
	}

	private void Start()
	{
		int value = PlayerPrefs.GetInt(darkerPlayerPrefsKey, 0);
		lastDarkerPlayerPrefsValue = value;
		if (darkerToggle != null)
		{
			darkerToggle.SetIsOnWithoutNotify(value == 1);
		}
		currentMode = (LightmapMode)(-1);
		SetLightmapMode((LightmapMode)(PlayerPrefs.GetInt(darkerPlayerPrefsKey, 0) == 1 ? 1 : 0));
		applyInitialLightmaps = true;
	}

	private void LateUpdate()
	{
		if (applyInitialLightmaps)
		{
			applyInitialLightmaps = false;
			currentMode = (LightmapMode)(-1);
			SetLightmapMode((LightmapMode)(PlayerPrefs.GetInt(darkerPlayerPrefsKey, 0) == 1 ? 1 : 0));
		}
	}

	private void Update()
	{
		int value = PlayerPrefs.GetInt(darkerPlayerPrefsKey, 0);
		if (value != lastDarkerPlayerPrefsValue)
		{
			lastDarkerPlayerPrefsValue = value;
			SetLightmapMode((LightmapMode)(PlayerPrefs.GetInt(darkerPlayerPrefsKey, 0) == 1 ? 1 : 0));
		}
	}

	public void RefreshFromPlayerPrefs()
	{
		SetLightmapMode((LightmapMode)(PlayerPrefs.GetInt(darkerPlayerPrefsKey, 0) == 1 ? 1 : 0));
	}

	public void SetLightmapMode(LightmapMode mode)
	{
		if (currentMode == mode)
		{
			return;
		}
		LightmapSet lightmapSet = (mode == LightmapMode.Darker) ? darkerLightmaps : normalLightmaps;
		if (lightmapSet.lightmapColors == null || lightmapSet.lightmapColors.Length == 0)
		{
			return;
		}
		SetBakeryVolumeMode(mode);
		LightmapSettings.lightmaps = CreateLightmapData(lightmapSet);
		ApplyRendererStates(lightmapSet.rendererStates);
		ApplyTerrainStates(lightmapSet.terrainStates);
		currentMode = mode;
	}

	private void SetBakeryVolumeMode(LightmapMode mode)
	{
		if (normalBakeryVolume != null)
		{
			normalBakeryVolume.SetActive(false);
		}
		if (darkerBakeryVolume != null)
		{
			darkerBakeryVolume.SetActive(false);
		}
		if (mode == LightmapMode.Darker)
		{
			if (darkerBakeryVolume != null)
			{
				darkerBakeryVolume.SetActive(true);
			}
		}
		else if (normalBakeryVolume != null)
		{
			normalBakeryVolume.SetActive(true);
		}
	}

	private LightmapData[] CreateLightmapData(LightmapSet lightmapSet)
	{
		int count = lightmapSet.lightmapColors.Length;
		LightmapData[] array = new LightmapData[count];
		for (int i = 0; i < count; i++)
		{
			Texture2D direction = null;
			if (lightmapSet.lightmapDirections != null && i < lightmapSet.lightmapDirections.Length)
			{
				direction = lightmapSet.lightmapDirections[i];
			}
			Texture2D shadowMask = null;
			if (lightmapSet.shadowMasks != null && i < lightmapSet.shadowMasks.Length)
			{
				shadowMask = lightmapSet.shadowMasks[i];
			}
			array[i] = new LightmapData
			{
				lightmapColor = lightmapSet.lightmapColors[i],
				lightmapDir = direction,
				shadowMask = shadowMask
			};
		}
		return array;
	}

	private void ApplyRendererStates(RendererLightmapState[] rendererStates)
	{
		if (rendererStates == null)
		{
			return;
		}
		for (int i = 0; i < rendererStates.Length; i++)
		{
			RendererLightmapState state = rendererStates[i];
			if (!(state.renderer == null))
			{
				state.renderer.lightmapIndex = state.lightmapIndex;
				// The original build ignored this on statically batched renderers (their combined-mesh UV2 is already in
				// atlas space); static batching is off in the rebuild, so keep identity for those to match.
				state.renderer.lightmapScaleOffset = state.renderer.isPartOfStaticBatch ? new Vector4(1f, 1f, 0f, 0f) : state.lightmapScaleOffset;
			}
		}
	}

	private void ApplyTerrainStates(TerrainLightmapState[] terrainStates)
	{
		if (terrainStates == null)
		{
			return;
		}
		for (int i = 0; i < terrainStates.Length; i++)
		{
			TerrainLightmapState state = terrainStates[i];
			if (!(state.terrain == null))
			{
				state.terrain.lightmapIndex = state.lightmapIndex;
				state.terrain.lightmapScaleOffset = state.lightmapScaleOffset;
			}
		}
	}

	public void SetNormalMode()
	{
		SetLightmapMode(LightmapMode.Normal);
	}

	public void SetDarkerMode()
	{
		SetLightmapMode(LightmapMode.Darker);
	}

	public void SetDarkerFromToggle(bool isOn)
	{
		PlayerPrefs.SetInt(darkerPlayerPrefsKey, isOn ? 1 : 0);
		PlayerPrefs.Save();
		lastDarkerPlayerPrefsValue = isOn ? 1 : 0;
		currentMode = (LightmapMode)(-1);
		SetLightmapMode((LightmapMode)(isOn ? 1 : 0));
	}
}
