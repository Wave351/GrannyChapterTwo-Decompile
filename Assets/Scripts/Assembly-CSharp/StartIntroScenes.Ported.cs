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

// Ported from Annotated-Pseudocode/StartIntroScenes.c (Granny: Chapter Two, IL2CPP x64).
public partial class StartIntroScenes
{
	// Chapter Two: the intro (three scenes with black-screen fades), then "Scene". Escape skips straight to "Scene".

	public virtual IEnumerator Start()
	{
		Cursor.visible = false;
		((backgroundSound)Scene1.GetComponent(typeof(backgroundSound))).fadeUp = true;
		StartCamera.SetActive(false);
		Scene1.SetActive(true);
		yield return new WaitForSeconds(4f);
		music.SetActive(true);
		SkipText.SetActive(true);
		blackScreenTexture.CrossFadeAlpha(0f, 6f, false);
		yield return new WaitForSeconds(2.5f);
		Scene1Soundeffects.SetActive(true);
		yield return new WaitForSeconds(17f);
		blackScreenTexture.CrossFadeAlpha(1f, 1f, false);
		((backgroundSound)Scene1.GetComponent(typeof(backgroundSound))).fadeDown = true;
		yield return new WaitForSeconds(4f);
		Scene1.SetActive(false);
		Scene2.SetActive(true);
		Scene2Soundeffects.SetActive(true);
		blackScreenTexture.CrossFadeAlpha(0f, 6f, false);
		yield return new WaitForSeconds(16f);
		blackScreenTexture.CrossFadeAlpha(1f, 1f, false);
		yield return new WaitForSeconds(2f);
		Scene3Soundeffects.SetActive(true);
		yield return new WaitForSeconds(2f);
		Scene2.SetActive(false);
		Scene3_1.SetActive(true);
		Scene3_2.SetActive(true);
		Scene3_3.SetActive(true);
		blackScreenTexture.CrossFadeAlpha(0f, 6f, false);
		yield return new WaitForSeconds(19f);
		blackScreenTexture.CrossFadeAlpha(1f, 3f, false);
		yield return new WaitForSeconds(5f);
		loadingText.SetActive(true);
		SkipText.SetActive(false);
		SceneManager.LoadScene("Scene");
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			SceneManager.LoadScene("Scene");
			blackScreenTextureSkip.SetActive(true);
			loadingText.SetActive(true);
			SkipText.SetActive(false);
			music.SetActive(false);
		}
	}
}
