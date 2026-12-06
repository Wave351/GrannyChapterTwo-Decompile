using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Ported from Annotated-Pseudocode/TestFPS.c (Granny: Chapter Two, IL2CPP x64).
public partial class TestFPS
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public TestFPS()
	{
		frequency = 1f;
	}

	private void Start()
	{
		StartCoroutine(FPS());
	}

	private IEnumerator FPS()
	{
		while (true)
		{
			int lastFrameCount = Time.frameCount;
			float lastTime = Time.realtimeSinceStartup;
			yield return new WaitForSeconds(frequency);
			float timeSpan = Time.realtimeSinceStartup - lastTime;
			int frameCount = Time.frameCount - lastFrameCount;
			fps = string.Format("FPS: {0}", (float)frameCount / timeSpan);
		}
	}

	private void OnGUI()
	{
		GUI.Label(new Rect(Screen.width - 100, 10f, 150f, 20f), fps);
	}
}
