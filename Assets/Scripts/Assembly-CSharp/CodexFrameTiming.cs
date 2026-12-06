using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Restoration test helper (not original game code). Only active with "-codexfps <Scene> <seconds>":
// loads the scene, records frame times, logs statistics and quits.
public class CodexFrameTiming : MonoBehaviour
{
	private string sceneName;
	private float seconds;

	private class AllocMeter
	{
		private long last = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
		public long LastValue { get { long now = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong(); long d = now - last; last = now; return d > 0 ? d : 0; } }
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Init()
	{
		string[] args = Environment.GetCommandLineArgs();
		int i = Array.IndexOf(args, "-codexfps");
		if (i < 0 || i + 2 >= args.Length) return;
		GameObject go = new GameObject("CodexFrameTiming");
		DontDestroyOnLoad(go);
		CodexFrameTiming t = go.AddComponent<CodexFrameTiming>();
		t.sceneName = args[i + 1];
		t.seconds = float.Parse(args[i + 2], System.Globalization.CultureInfo.InvariantCulture);
	}

	private IEnumerator Start()
	{
		SceneManager.LoadScene(sceneName);
		yield return new WaitForSecondsRealtime(4f);
		List<float> dts = new List<float>();
		int gc0 = System.GC.CollectionCount(0);
		var allocRec = new AllocMeter();
		long allocSum = 0;
		float end = Time.realtimeSinceStartup + seconds;
		while (Time.realtimeSinceStartup < end)
		{
			yield return null;
			dts.Add(Time.unscaledDeltaTime * 1000f);
			allocSum += allocRec.LastValue;
		}
		dts.Sort();
		float sum = 0f; foreach (float d in dts) sum += d;
		float med = dts[dts.Count / 2];
		int spikes = 0; foreach (float d in dts) if (d > med * 1.8f) spikes++;
		Debug.Log("CODEXFPS frames=" + dts.Count + " avgms=" + (sum / dts.Count).ToString("F2") + " fps=" + (dts.Count / seconds).ToString("F1")
			+ " med=" + med.ToString("F2") + " p95=" + dts[(int)(dts.Count * 0.95f)].ToString("F2") + " p99=" + dts[(int)(dts.Count * 0.99f)].ToString("F2")
			+ " max=" + dts[dts.Count - 1].ToString("F2") + " spikes=" + spikes + " over8ms=" + dts.FindAll(d => d > 8f).Count + " allocPerFrame=" + (allocSum / Math.Max(1, dts.Count)) + " gcs=" + (System.GC.CollectionCount(0) - gc0)
			+ " vsync=" + QualitySettings.vSyncCount + " target=" + Application.targetFrameRate + " fixedDt=" + Time.fixedDeltaTime
			+ " refresh=" + Screen.currentResolution.refreshRateRatio.value.ToString("F1") + " api=" + SystemInfo.graphicsDeviceType
			+ " quality=" + QualitySettings.names[QualitySettings.GetQualityLevel()] + " res=" + Screen.width + "x" + Screen.height);
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-codexallocscan") >= 0)
		{
			var groups = new Dictionary<Type, List<MonoBehaviour>>();
			foreach (MonoBehaviour mb in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
			{
				if (mb == null || !mb.enabled || mb == this) continue;
				if (!groups.TryGetValue(mb.GetType(), out var l)) groups[mb.GetType()] = l = new List<MonoBehaviour>();
				l.Add(mb);
			}
			var results = new List<KeyValuePair<string, long>>();
			foreach (var kv in groups)
			{
				long a = 0; for (int f = 0; f < 30; f++) { yield return null; a += allocRec.LastValue; }
				foreach (var mb in kv.Value) if (mb != null) mb.enabled = false;
				for (int f = 0; f < 5; f++) yield return null;
				long b = 0; for (int f = 0; f < 30; f++) { yield return null; b += allocRec.LastValue; }
				foreach (var mb in kv.Value) if (mb != null) mb.enabled = true;
				results.Add(new KeyValuePair<string, long>(kv.Key.FullName + " x" + kv.Value.Count, (a - b) / 30));
			}
			results.Sort((x, y) => y.Value.CompareTo(x.Value));
			var sb = new System.Text.StringBuilder("CODEXALLOC per-frame bytes saved by disabling:\n");
			for (int r = 0; r < Math.Min(15, results.Count); r++) sb.AppendLine("CODEXALLOC  " + results[r].Value + "  " + results[r].Key);
			Debug.Log(sb.ToString());
		}
		Application.Quit();
	}
}
