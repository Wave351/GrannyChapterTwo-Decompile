using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

// Restoration test helper (not original game code). Only active with "-codexshot <Scene> <file.png> [<x> <y> <z> <yaw> <pitch>]":
// loads the scene, logs the lightmap state, optionally moves the main camera, saves a screenshot and quits.
public class CodexDiagnostics : MonoBehaviour
{
	private string sceneName;
	private string shotPath;
	private float[] pose;
	private Camera posedCam;
	private bool novol;

	private void LateUpdate()
	{
		if (novol) Shader.SetGlobalFloat("_BakeryGVolOn", 0f);
		if (posedCam != null)
		{
			int laIdx = Array.IndexOf(Environment.GetCommandLineArgs(), "-codexlookat");
			GameObject target = laIdx >= 0 ? GameObject.Find(Environment.GetCommandLineArgs()[laIdx + 1]) : null;
			if (target != null)
			{
				Vector3 c = target.transform.position + Vector3.up * 2.5f;
				posedCam.transform.position = c + target.transform.forward * 4f + Vector3.up * 0.5f;
				posedCam.transform.LookAt(c);
			}
			else posedCam.transform.SetPositionAndRotation(new Vector3(pose[0], pose[1], pose[2]), Quaternion.Euler(pose[4], pose[3], 0f));
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Init()
	{
		string[] args = Environment.GetCommandLineArgs();
		int i = Array.IndexOf(args, "-codexshot");
		if (i < 0 || i + 2 >= args.Length)
		{
			return;
		}
		GameObject go = new GameObject("CodexDiagnostics");
		DontDestroyOnLoad(go);
		CodexDiagnostics d = go.AddComponent<CodexDiagnostics>();
		d.sceneName = args[i + 1];
		d.shotPath = args[i + 2];
		if (i + 7 < args.Length)
		{
			d.pose = new float[5];
			for (int k = 0; k < 5; k++)
			{
				d.pose[k] = float.Parse(args[i + 3 + k], System.Globalization.CultureInfo.InvariantCulture);
			}
		}
	}

	private IEnumerator Start()
	{
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codexwhite") >= 0) Shader.SetGlobalFloat("_CodexWhiteAlbedo", 1f);
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codexnovol") >= 0) novol = true;
		SceneManager.LoadScene(sceneName);
		int wIdx = Array.IndexOf(Environment.GetCommandLineArgs(), "-codexwait");
		yield return new WaitForSeconds(wIdx >= 0 ? float.Parse(Environment.GetCommandLineArgs()[wIdx + 1], System.Globalization.CultureInfo.InvariantCulture) : 4f);
		Camera cam = Camera.main;
		StringBuilder cams = new StringBuilder();
		foreach (Camera c in FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
		{
			cams.AppendLine("CODEXDIAG  camera " + c.name + " active=" + c.isActiveAndEnabled + " pos=" + c.transform.position + " rot=" + c.transform.eulerAngles + " depth=" + c.depth);
			if (cam == null && c.isActiveAndEnabled) cam = c;
		}
		Debug.Log(cams.ToString());
		if (pose != null)
		{
			Camera template = null;
			foreach (Camera c in FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
			{
				if (c.name == "PlayerHead" || c.name == "Main Camera") { template = c; if (c.name == "PlayerHead") break; }
			}
			GameObject clone = template != null ? Instantiate(template.gameObject) : new GameObject("CodexCam", typeof(Camera));
			clone.transform.SetParent(null);
			clone.SetActive(true);
			foreach (MonoBehaviour mb in clone.GetComponentsInChildren<MonoBehaviour>(true))
			{
				mb.enabled = mb.GetType().Name.Contains("PostProcessing");
			}
			foreach (Animator an in clone.GetComponentsInChildren<Animator>(true)) an.enabled = false;
			foreach (Animation an in clone.GetComponentsInChildren<Animation>(true)) an.enabled = false;
			foreach (Rigidbody rb in clone.GetComponentsInChildren<Rigidbody>(true)) rb.isKinematic = true;
			foreach (Collider co in clone.GetComponentsInChildren<Collider>(true)) co.enabled = false;
			cam = clone.GetComponent<Camera>();
			posedCam = cam;
			cam.enabled = true;
			cam.depth = 100;
			foreach (Canvas cv in FindObjectsByType<Canvas>(FindObjectsSortMode.None)) cv.enabled = false;
			Debug.Log("CODEXDIAG using camera clone of " + (template ? template.name : "none"));
		}
		if (pose != null && cam != null)
		{
			cam.transform.position = new Vector3(pose[0], pose[1], pose[2]);
			cam.transform.rotation = Quaternion.Euler(pose[4], pose[3], 0f);
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codexnolm") >= 0)
		{
			foreach (Renderer r in FindObjectsByType<Renderer>(FindObjectsSortMode.None)) r.lightmapIndex = -1;
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codextestlight") >= 0 && cam != null)
		{
			Light tl = new GameObject("CodexTestLight").AddComponent<Light>();
			tl.type = LightType.Point; tl.range = 10f; tl.intensity = 3f; tl.color = Color.red; tl.renderMode = LightRenderMode.ForcePixel;
			tl.transform.position = cam.transform.position + cam.transform.forward * 2f;
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codexnolights") >= 0)
		{
			foreach (Light l in FindObjectsByType<Light>(FindObjectsSortMode.None)) l.enabled = false;
			RenderSettings.ambientLight = Color.black; RenderSettings.ambientIntensity = 0f;
		}
		Debug.Log("CODEXDIAG refl mode=" + RenderSettings.defaultReflectionMode + " int=" + RenderSettings.reflectionIntensity + " custom=" + RenderSettings.customReflectionTexture + " ambMode=" + RenderSettings.ambientMode + " probe0=" + RenderSettings.ambientProbe[0, 0] + "," + RenderSettings.ambientProbe[1, 0] + "," + RenderSettings.ambientProbe[2, 0]);
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codexnorefl") >= 0)
		{
			RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Custom;
			RenderSettings.reflectionIntensity = 0f;
			foreach (ReflectionProbe rp in FindObjectsByType<ReflectionProbe>(FindObjectsSortMode.None)) rp.enabled = false;
			Debug.Log("CODEXDIAG reflections disabled");
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codextrap") >= 0 && cam != null)
		{
			GameObject gp = GameObject.Find("GrannyParent"); EnemyAIGranny g = gp ? gp.GetComponent<EnemyAIGranny>() : null;
			if (g != null && g.bearTrap != null)
			{
				Vector3 f = cam.transform.forward; f.y = 0f; f.Normalize();
				Vector3 p0 = cam.transform.position + f * 1.8f;
				RaycastHit hit;
				if (Physics.Raycast(p0, Vector3.down, out hit, 20f, -1, QueryTriggerInteraction.Ignore)) p0 = hit.point + Vector3.up * 1.64f;
				Quaternion q0 = Quaternion.LookRotation(-f);
				if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codextrapsp") >= 0 && g.bearTrapSP != null) { p0 = g.bearTrapSP.position; q0 = g.bearTrapSP.rotation; }
				foreach (Collider oc in Physics.OverlapBox(p0 + q0 * new Vector3(0f, 0.03f, 0f), new Vector3(0.71f, 0.5f, 0.7f), q0, -1, QueryTriggerInteraction.Ignore))
					Debug.Log("CODEXDIAG  overlap " + oc.name + " layer=" + LayerMask.LayerToName(oc.gameObject.layer) + " type=" + oc.GetType().Name + " parent=" + (oc.transform.parent ? oc.transform.parent.name : "-") + " rb=" + (oc.attachedRigidbody ? (oc.attachedRigidbody.isKinematic ? "kin" : "dyn") : "none"));
				GameObject trap = Instantiate(g.bearTrap, p0, q0);
				Debug.Log("CODEXDIAG trap spawned " + trap.name + " at " + p0 + " floor=" + (hit.collider ? hit.collider.name : "none") + " rot=" + trap.transform.eulerAngles);
				for (int k = 0; k < 30; k++)
				{
					yield return new WaitForSeconds(0.1f);
					Rigidbody rb = trap.GetComponent<Rigidbody>();
					Debug.Log("CODEXDIAG  trap t=" + (k * 0.1f).ToString("F1") + " pos=" + trap.transform.position + " up=" + trap.transform.up + " angVel=" + (rb ? rb.angularVelocity.ToString() : "-") + " com=" + (rb ? rb.centerOfMass.ToString() : "-") + " tensor=" + (rb ? rb.inertiaTensor.ToString() : "-"));
				}
				Debug.Log("CODEXDIAG trap after fall pos=" + trap.transform.position + " rot=" + trap.transform.eulerAngles + " up=" + trap.transform.up);
				foreach (Transform c in trap.transform) Debug.Log("CODEXDIAG  trap child " + c.name + " localRot=" + c.localEulerAngles + " up=" + c.up);
			}
		}
		int lmIdx = Array.IndexOf(Environment.GetCommandLineArgs(), "-codexlmdebug");
		if (lmIdx >= 0 && cam != null)
		{
			Shader.SetGlobalFloat("_CodexLMMode", float.Parse(Environment.GetCommandLineArgs()[lmIdx + 1]));
			cam.SetReplacementShader(Resources.Load<Shader>("CodexLMDebug"), "");
			foreach (MonoBehaviour mb in cam.GetComponents<MonoBehaviour>()) if (mb != null && mb.GetType().Name.Contains("PostProcessing")) mb.enabled = false;
		}
		yield return new WaitForSeconds(1f);
		StringBuilder sb = new StringBuilder();
		LightmapData[] maps = LightmapSettings.lightmaps;
		sb.AppendLine("CODEXDIAG scene=" + SceneManager.GetActiveScene().name + " lightmaps=" + (maps == null ? -1 : maps.Length) + " mode=" + LightmapSettings.lightmapsMode);
		if (maps != null)
		{
			for (int m = 0; m < maps.Length; m++)
			{
				sb.AppendLine("CODEXDIAG  map" + m + " color=" + (maps[m].lightmapColor ? maps[m].lightmapColor.name + " " + maps[m].lightmapColor.format : "null") + " dir=" + (maps[m].lightmapDir ? maps[m].lightmapDir.name : "null"));
			}
		}
		int findIdx = Array.IndexOf(Environment.GetCommandLineArgs(), "-codexfind");
		if (findIdx >= 0)
		{
			string pat = Environment.GetCommandLineArgs()[findIdx + 1].ToLowerInvariant();
			foreach (Renderer r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
			{
				if (r.name.ToLowerInvariant().Contains(pat)) sb.AppendLine("CODEXDIAG  find " + r.name + " center=" + r.bounds.center.ToString("F2") + " size=" + r.bounds.size.ToString("F2"));
			}
		}
		int lit = 0, total = 0, batched = 0;
		foreach (Renderer r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
		{
			total++;
			if (r.lightmapIndex >= 0 && r.lightmapIndex < 65534)
			{
				lit++;
				if (r.isPartOfStaticBatch) batched++;
				if (lit <= 5)
				{
					sb.AppendLine("CODEXDIAG  r " + r.name + " idx=" + r.lightmapIndex + " st=" + r.lightmapScaleOffset + " batched=" + r.isPartOfStaticBatch + " shader=" + (r.sharedMaterial ? r.sharedMaterial.shader.name : "-") + " kw=" + (r.sharedMaterial ? string.Join(",", r.sharedMaterial.shaderKeywords) : ""));
				}
			}
		}
		sb.AppendLine("CODEXDIAG renderers=" + total + " lightmapped=" + lit + " batched=" + batched + " cam=" + (cam ? cam.transform.position + " " + cam.transform.eulerAngles : "none"));
		sb.AppendLine("CODEXDIAG quality=" + QualitySettings.GetQualityLevel() + " " + QualitySettings.names[QualitySettings.GetQualityLevel()] + " pixelLights=" + QualitySettings.pixelLightCount + " shadows=" + QualitySettings.shadows + " path=" + (cam ? cam.actualRenderingPath.ToString() : "-") + " ambient=" + RenderSettings.ambientMode + " " + RenderSettings.ambientLight);
		foreach (Light l in FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
		{
			if (cam != null && Vector3.Distance(l.transform.position, cam.transform.position) < 15f)
			{
				sb.AppendLine("CODEXDIAG  light " + l.name + " go=" + l.gameObject.activeInHierarchy + " en=" + l.enabled + " type=" + l.type + " int=" + l.intensity + " range=" + l.range + " pos=" + l.transform.position + " baked=" + l.bakingOutput.isBaked + "/" + l.bakingOutput.lightmapBakeType + " mode=" + l.renderMode + " parent=" + (l.transform.parent ? l.transform.parent.name : "-"));
			}
		}
		foreach (MonoBehaviour mb in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
		{
			if (mb.GetType().Name == "BakeryVolume")
			{
				var fi = mb.GetType().GetField("bakedTexture0");
				object t0 = fi != null ? fi.GetValue(mb) : "nofield";
				sb.AppendLine("CODEXDIAG  volume " + mb.name + " go=" + mb.gameObject.activeInHierarchy + " en=" + mb.enabled + " fieldType=" + (fi != null ? fi.FieldType.FullName : "-") + " tex0=" + (t0 == null ? "NULL" : (t0 is UnityEngine.Object uo ? (uo ? uo.name + " " + uo.GetType().Name : "destroyed/missing") : t0.ToString())));
			}
		}
		foreach (SkinnedMeshRenderer smr in FindObjectsByType<SkinnedMeshRenderer>(FindObjectsSortMode.None))
		{
			sb.AppendLine("CODEXDIAG  skin " + smr.name + " center=" + smr.bounds.center.ToString("F2") + " size=" + smr.bounds.size.ToString("F2") + " mat=" + (smr.sharedMaterial ? smr.sharedMaterial.name : "-") + " probes=" + smr.lightProbeUsage + " anchor=" + (smr.probeAnchor ? smr.probeAnchor.name : "-"));
		}
		sb.AppendLine("CODEXDIAG  gvol0=" + (Shader.GetGlobalTexture("_BakeryGVol0") ? Shader.GetGlobalTexture("_BakeryGVol0").name : "null") + " on=" + Shader.GetGlobalFloat("_BakeryGVolOn") + " min=" + Shader.GetGlobalVector("_BakeryGVolMin") + " inv=" + Shader.GetGlobalVector("_BakeryGVolInvSize"));
		Debug.Log(sb.ToString());
		if (cam != null)
		{
			var ppb = cam.GetComponent<UnityEngine.PostProcessing.PostProcessingBehaviour>();
			Debug.Log("CODEXDIAG pp=" + (ppb ? (ppb.enabled + " profile=" + (ppb.profile ? ppb.profile.name + " eye=" + ppb.profile.eyeAdaptation.enabled : "null")) : "none") + " compute=" + SystemInfo.supportsComputeShaders + " eyeCS=" + (Resources.Load<ComputeShader>("Shaders/EyeHistogram") != null) + " gfx=" + SystemInfo.graphicsDeviceType);
			if (ppb && ppb.profile && Array.IndexOf(Environment.GetCommandLineArgs(), "-codexnoeye") >= 0) ppb.profile.eyeAdaptation.enabled = false;
			Debug.Log("CODEXDIAG cam hdr=" + cam.allowHDR + " msaa=" + cam.allowMSAA + " target=" + cam.targetTexture + " bloomInt=" + (ppb && ppb.profile ? ppb.profile.bloom.settings.bloom.intensity.ToString() : "-") + " contrast=" + (ppb && ppb.profile ? ppb.profile.colorGrading.settings.basic.contrast.ToString() : "-"));
			if (ppb && ppb.profile && Array.IndexOf(Environment.GetCommandLineArgs(), "-codexnobloom") >= 0) ppb.profile.bloom.enabled = false;
			if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codexnohdr") >= 0) cam.allowHDR = false;
			if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codexhdr") >= 0) cam.allowHDR = true;
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codexnopp") >= 0 && cam != null)
		{
			foreach (MonoBehaviour mb in cam.GetComponents<MonoBehaviour>()) if (mb != null && mb.GetType().Name.Contains("PostProcess")) mb.enabled = false;
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codexfog") >= 0) RenderSettings.fog = true;
		Debug.Log("CODEXDIAG fog=" + RenderSettings.fog + " color=" + RenderSettings.fogColor + " mode=" + RenderSettings.fogMode + " density=" + RenderSettings.fogDensity);
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codexdarker") >= 0)
		{
			foreach (LightmapSwitcher sw in FindObjectsByType<LightmapSwitcher>(FindObjectsSortMode.None)) sw.SetLightmapMode(LightmapMode.Darker);
			RenderSettings.fog = true;
			yield return new WaitForSeconds(2f);
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codexflash") >= 0 && cam != null)
		{
			foreach (Light l in FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
			{
				if (l.transform.parent != null && l.transform.parent.name == "FlashlightPlayer" && l.type == LightType.Spot)
				{
					Light f = Instantiate(l.gameObject).GetComponent<Light>();
					f.gameObject.SetActive(true); f.enabled = true;
					f.transform.SetParent(cam.transform, false);
					f.transform.localPosition = new Vector3(0.3f, -0.3f, 0f); f.transform.localRotation = Quaternion.identity;
					Debug.Log("CODEXDIAG flashlight int=" + f.intensity + " angle=" + f.spotAngle + " range=" + f.range + " cookie=" + f.cookie);
					break;
				}
			}
		}
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codexnondir") >= 0)
		{
			LightmapData[] lds = LightmapSettings.lightmaps;
			foreach (LightmapData ld in lds) ld.lightmapDir = null;
			LightmapSettings.lightmapsMode = LightmapsMode.NonDirectional;
			LightmapSettings.lightmaps = lds;
		}
		yield return null;
		if (cam != null)
		{
			RenderTexture rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
			cam.targetTexture = rt;
			yield return new WaitForEndOfFrame();
			cam.Render();
			RenderTexture.active = rt;
			Texture2D tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
			tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
			tex.Apply();
			RenderTexture.active = null;
			cam.targetTexture = null;
			System.IO.File.WriteAllBytes(shotPath, tex.EncodeToPNG());
		}
		yield return new WaitForSeconds(1.5f);
		Application.Quit();
	}
}
