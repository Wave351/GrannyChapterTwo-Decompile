using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// Restoration test helper (not original game code). Only active with "-codexwatch <Scene> <objectName> <seconds>":
// loads the scene and logs every object with that name (active state, position, NavMeshAgent, Animator, renderers) every 2 s.
public class CodexWatch : MonoBehaviour
{
	private string sceneName;
	private string objName;
	private float seconds;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Init()
	{
		string[] args = Environment.GetCommandLineArgs();
		int i = Array.IndexOf(args, "-codexwatch");
		if (i < 0 || i + 3 >= args.Length) return;
		GameObject go = new GameObject("CodexWatch");
		DontDestroyOnLoad(go);
		CodexWatch w = go.AddComponent<CodexWatch>();
		w.sceneName = args[i + 1];
		w.objName = args[i + 2];
		w.seconds = float.Parse(args[i + 3], System.Globalization.CultureInfo.InvariantCulture);
	}

	private void Awake()
	{
		Application.logMessageReceived += (msg, st, type) =>
		{
			if (type == LogType.Exception || type == LogType.Error) Debug.Log("CODEXWATCH ERR " + type + ": " + msg + " | " + (st.Length > 300 ? st.Substring(0, 300) : st).Replace("\n", " / "));
		};
	}

	private IEnumerator Start()
	{
		SceneManager.LoadScene(sceneName);
		float t0 = Time.realtimeSinceStartup;
		while (Time.realtimeSinceStartup - t0 < seconds)
		{
			yield return new WaitForSecondsRealtime(2f);
			StringBuilder sb = new StringBuilder();
			sb.AppendLine("CODEXWATCH t=" + (Time.realtimeSinceStartup - t0).ToString("F0") + " timeScale=" + Time.timeScale);
			foreach (Transform tr in FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
			{
				if (tr.name != objName) continue;
				sb.Append("CODEXWATCH  " + Path(tr) + " active=" + tr.gameObject.activeInHierarchy + " pos=" + tr.position);
				NavMeshAgent ag = tr.GetComponent<NavMeshAgent>();
				if (ag != null) sb.Append(" agent en=" + ag.enabled + " onMesh=" + (ag.enabled && ag.isOnNavMesh) + " stopped=" + (ag.enabled && ag.isOnNavMesh && ag.isStopped) + " dest=" + (ag.enabled && ag.isOnNavMesh ? ag.destination.ToString() : "-") + " vel=" + ag.velocity.magnitude.ToString("F2") + " speed=" + ag.speed);
				Animator an = tr.GetComponentInChildren<Animator>(true);
				if (an != null) sb.Append(" anim en=" + an.enabled + " ctrl=" + (an.runtimeAnimatorController ? an.runtimeAnimatorController.name : "null") + (an.isActiveAndEnabled && an.runtimeAnimatorController ? " state=" + an.GetCurrentAnimatorStateInfo(0).shortNameHash : ""));
				Animation la = tr.GetComponentInChildren<Animation>(true);
				if (la != null) { sb.Append(" legacyAnim playing="); foreach (AnimationState s in la) if (la.IsPlaying(s.name)) sb.Append(s.name + ","); }
				foreach (Renderer r in tr.GetComponentsInChildren<Renderer>(true)) if (r is SkinnedMeshRenderer) { SkinnedMeshRenderer sm = (SkinnedMeshRenderer)r; sb.Append(" smr " + r.name + " en=" + r.enabled + " act=" + r.gameObject.activeInHierarchy + " bounds=" + r.bounds.center + " root=" + (sm.rootBone ? sm.rootBone.name + sm.rootBone.position : "null") + " bones=" + sm.bones.Length + " b0=" + (sm.bones.Length > 0 && sm.bones[0] ? sm.bones[0].name + sm.bones[0].position + " par=" + (sm.bones[0].parent ? sm.bones[0].parent.name : "-") : "-")); }
				foreach (MonoBehaviour mb in tr.GetComponents<MonoBehaviour>()) if (mb != null) sb.Append(" [" + mb.GetType().Name + (mb.enabled ? "" : ":off") + "]");
				sb.AppendLine();
			}
			Debug.Log(sb.ToString());
		}
		Application.Quit();
	}

	private static string Path(Transform t)
	{
		string p = t.name;
		while (t.parent != null) { t = t.parent; p = t.name + "/" + p; }
		return p;
	}
}
