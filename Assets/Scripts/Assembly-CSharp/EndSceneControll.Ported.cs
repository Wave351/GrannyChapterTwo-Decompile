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

// Ported from Annotated-Pseudocode/EndSceneControll.c (Granny: Chapter Two, IL2CPP x64).
public partial class EndSceneControll
{
	// Chapter Two: the ending depends on who was enabled: both (grannygrampsboth 0), Granny only (1), Grandpa only (2), or
	// nobody home in Practice (DiffData 4). Each shows its props, fades in, plays the camera clip, shows "The End" and
	// returns to the menu 17 s later.

	public virtual void Start()
	{
		if (PlayerPrefs.GetInt("DiffData") != 4 && PlayerPrefs.GetInt("grannygrampsboth") == 0)
		{
			StartCoroutine(BothHome());
		}
		if (PlayerPrefs.GetInt("DiffData") == 4)
		{
			StartCoroutine(NoHome());
		}
		if (PlayerPrefs.GetInt("DiffData") != 4 && PlayerPrefs.GetInt("grannygrampsboth") == 1)
		{
			StartCoroutine(GrannyHome());
		}
		if (PlayerPrefs.GetInt("DiffData") != 4 && PlayerPrefs.GetInt("grannygrampsboth") == 2)
		{
			StartCoroutine(GranpaHome());
		}
	}

	public virtual IEnumerator BothHome()
	{
		MonoBehaviour.print("Both Home");
		GMGPhome.SetActive(true);
		OldCar.SetActive(true);
		yield return new WaitForSeconds(1f);
		blackScreenTexture.CrossFadeAlpha(0f, 3f, false);
		Camera.GetComponent<Animation>().CrossFade("BothHome");
		yield return new WaitForSeconds(11f);
		TheEndText.SetActive(true);
		BlackScreenTheEnd.SetActive(true);
		yield return new WaitForSeconds(5f);
		readyToMainMenu();
	}

	public virtual IEnumerator NoHome()
	{
		MonoBehaviour.print("No Home");
		GMGPNothome.SetActive(true);
		OldCar.SetActive(true);
		yield return new WaitForSeconds(1f);
		blackScreenTexture.CrossFadeAlpha(0f, 3f, false);
		Camera.GetComponent<Animation>().CrossFade("NoHome");
		yield return new WaitForSeconds(11f);
		TheEndText.SetActive(true);
		BlackScreenTheEnd.SetActive(true);
		yield return new WaitForSeconds(5f);
		readyToMainMenu();
	}

	public virtual IEnumerator GrannyHome()
	{
		MonoBehaviour.print("Granny Home");
		Granny.SetActive(true);
		yield return new WaitForSeconds(1f);
		blackScreenTexture.CrossFadeAlpha(0f, 3f, false);
		Camera.GetComponent<Animation>().CrossFade("GrannyOrGranpaHome");
		yield return new WaitForSeconds(11f);
		TheEndText.SetActive(true);
		BlackScreenTheEnd.SetActive(true);
		yield return new WaitForSeconds(5f);
		readyToMainMenu();
	}

	public virtual IEnumerator GranpaHome()
	{
		MonoBehaviour.print("Granpa Home");
		Granpa.SetActive(true);
		yield return new WaitForSeconds(1f);
		blackScreenTexture.CrossFadeAlpha(0f, 3f, false);
		Camera.GetComponent<Animation>().CrossFade("GrannyOrGranpaHome");
		yield return new WaitForSeconds(11f);
		TheEndText.SetActive(true);
		BlackScreenTheEnd.SetActive(true);
		yield return new WaitForSeconds(5f);
		readyToMainMenu();
	}

	private void InterstitialAdClosedEvent()
	{
		readyToMainMenu();
	}

	public virtual void readyToMainMenu()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene("Menu");
	}
}
