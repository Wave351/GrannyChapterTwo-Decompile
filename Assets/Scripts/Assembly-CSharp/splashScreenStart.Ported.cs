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

// Ported from Annotated-Pseudocode/splashScreenStart.c (Granny: Chapter Two, IL2CPP x64).
public partial class splashScreenStart
{
	// Chapter Two: waits 0.5 s, shows the text object, waits 15 s, then loads Menu (no sounds or sprite swap).

	private void Start()
	{
		Cursor.visible = false;
		Screen.lockCursor = true;
		StartCoroutine(readyToStart());
	}

	public virtual IEnumerator readyToStart()
	{
		yield return new WaitForSeconds(0.5f);
		text.SetActive(true);
		yield return new WaitForSeconds(15f);
		SceneManager.LoadScene("Menu");
	}
}
