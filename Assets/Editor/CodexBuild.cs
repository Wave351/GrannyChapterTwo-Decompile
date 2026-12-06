using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class CodexBuild
{
	public static void BuildWindows()
	{
		PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
		// No LightingData asset survived the rip: LightmapSwitcher/PrefabLightmapData assign the Bakery lightmaps at runtime,
		// which Unity ignores on statically batched renderers. Turn static batching off so they apply.
		DisableStaticBatching(BuildTarget.StandaloneWindows64);
		// The shipped lightmaps are BC6H (HDR): decode them with high-quality (HDR) lightmap encoding.
		SetHdrLightmapEncoding();
		SetGameIcon();
		// <project>/../../Build, i.e. GrannyChapterTwo-decompile/Build in the original work folder.
		string outDir = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "..", "..", "..", "Build"));
		string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
		BuildPlayerOptions options = new BuildPlayerOptions
		{
			scenes = scenes,
			locationPathName = System.IO.Path.Combine(outDir, "Granny Chapter Two Decompiled.exe"),
			target = BuildTarget.StandaloneWindows64,
			options = BuildOptions.None
		};
		BuildReport report = BuildPipeline.BuildPlayer(options);
		// Stops SteamManager's RestartAppIfNecessary from relaunching the Steam copy.
		System.IO.File.WriteAllText(System.IO.Path.Combine(outDir, "steam_appid.txt"), "1205040");
		Debug.Log("CODEX BUILD RESULT: " + report.summary.result + " errors=" + report.summary.totalErrors + " size=" + report.summary.totalSize);
		EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
	}

	// The original exe/window icon (extracted from the shipped Granny Chapter Two.exe).
	private static void SetGameIcon()
	{
		const string path = "Assets/Icon/GameIcon.png";
		AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
		Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
		if (icon == null) { Debug.LogError("CODEX: game icon missing at " + path); return; }
		PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
		AssetDatabase.SaveAssets();
		Debug.Log("CODEX: game icon set");
	}

	private static void DisableStaticBatching(BuildTarget target)
	{
		System.Type t = typeof(PlayerSettings);
		System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
		System.Reflection.MethodInfo pub = t.GetMethod("SetStaticBatchingForPlatform", flags, null, new[] { typeof(BuildTarget), typeof(bool) }, null);
		if (pub != null)
		{
			pub.Invoke(null, new object[] { target, false });
			Debug.Log("CODEX: static batching off (SetStaticBatchingForPlatform)");
			return;
		}
		System.Reflection.MethodInfo get = t.GetMethod("GetBatchingForPlatform", flags);
		System.Reflection.MethodInfo set = t.GetMethod("SetBatchingForPlatform", flags);
		if (get != null && set != null)
		{
			object[] args = { target, 0, 0 };
			get.Invoke(null, args);
			set.Invoke(null, new object[] { target, 0, args[2] });
			Debug.Log("CODEX: static batching off (SetBatchingForPlatform)");
			return;
		}
		Debug.LogError("CODEX: could not turn off static batching");
	}

	private static void SetHdrLightmapEncoding()
	{
		System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
		foreach (System.Reflection.MethodInfo m in typeof(PlayerSettings).GetMethods(flags))
		{
			if (m.Name != "SetLightmapEncodingQualityForPlatformGroup" && m.Name != "SetLightmapEncodingQualityForPlatform")
			{
				continue;
			}
			System.Reflection.ParameterInfo[] ps = m.GetParameters();
			if (ps.Length != 2)
			{
				continue;
			}
			object platform = ps[0].ParameterType == typeof(BuildTargetGroup) ? (object)BuildTargetGroup.Standalone
				: ps[0].ParameterType == typeof(BuildTarget) ? (object)BuildTarget.StandaloneWindows64
				: (object)NamedBuildTarget.Standalone;
			object high = System.Enum.Parse(ps[1].ParameterType, "High");
			m.Invoke(null, new object[] { platform, high });
			Debug.Log("CODEX: lightmap encoding High via " + m.Name + "(" + ps[0].ParameterType.Name + ")");
			return;
		}
		Debug.LogError("CODEX: could not set lightmap encoding");
	}
}
