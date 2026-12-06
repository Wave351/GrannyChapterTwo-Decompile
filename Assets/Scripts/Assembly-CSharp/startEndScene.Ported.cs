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

// Ported from Annotated-Pseudocode/startEndScene.c (Granny: Chapter Two, IL2CPP x64).
public partial class startEndScene
{
	// Chapter Two: the black screen always cross-fades over 3 s (fadeBlackSpeed is still set to 0.6), the fog starts
	// after 7 s, and the main menu loads only when "ADSon" is 1.

	public virtual void Start()
	{
		if (PlayerPrefs.GetInt("teddyInPlace") == 1)
		{
			StartCoroutine(startTheEnd2());
		}
		else
		{
			StartCoroutine(startTheEnd1());
		}
	}

	public virtual void Update()
	{
		if (fog)
		{
			RenderSettings.fogEndDistance -= Time.deltaTime * 9f;
			if (RenderSettings.fogEndDistance <= 0f)
			{
				fog = false;
				RenderSettings.fogEndDistance = 0f;
			}
		}
		if (slendrinaFade)
		{
			float a = slendrinaTexture.GetComponent<Renderer>().material.color.a - Time.deltaTime * 0.3f * fadeSpeed;
			Color color = slendrinaTexture.GetComponent<Renderer>().material.color;
			color.a = a;
			slendrinaTexture.GetComponent<Renderer>().material.color = color;
		}
	}

	public virtual IEnumerator startTheEnd1()
	{
		if (PlayerPrefs.GetInt("DiffData") == 4)
		{
			granny1.SetActive(false);
			granny3Home.SetActive(true);
			theEndText2.SetActive(true);
		}
		else
		{
			granny1.SetActive(true);
			theEndText1.SetActive(true);
		}
		cam1.SetActive(true);
		granny2.SetActive(false);
		cam2.SetActive(false);
		blackScreen.CrossFadeAlpha(0f, 3f, false);
		yield return new WaitForSeconds(7f);
		if (PlayerPrefs.GetInt("DiffData") != 4)
		{
			fog = true;
		}
		yield return new WaitForSeconds(2f);
		if (PlayerPrefs.GetInt("DiffData") != 4)
		{
			granny1Anim.GetComponent<Animation>().Play("GrannyMoveCamera");
			grannyAnim.GetComponent<Animation>().Play("idle");
		}
		yield return new WaitForSeconds(1f);
		if (PlayerPrefs.GetInt("DiffData") != 4)
		{
			soundEffects.SetActive(true);
		}
		if (PlayerPrefs.GetInt("DiffData") == 4)
		{
			yield return new WaitForSeconds(6f);
		}
		fadeBlackSpeed = 0.6f;
		blackScreen.CrossFadeAlpha(1f, 3f, false);
		yield return new WaitForSeconds(7f);
		if (PlayerPrefs.GetInt("ADSon") != 0 && PlayerPrefs.GetInt("ADSon") == 1)
		{
			readyToMainMenu();
		}
	}

	public virtual IEnumerator startTheEnd2()
	{
		if (PlayerPrefs.GetInt("DiffData") == 4)
		{
			granny2.SetActive(true);
			GrannyGoneTeddy.SetActive(true);
			granny2Gone.SetActive(false);
			teddy.SetActive(false);
			granny3Home.SetActive(true);
			theEndText2.SetActive(true);
		}
		else
		{
			granny2.SetActive(true);
			theEndText1.SetActive(true);
			GrannyGoneTeddy.SetActive(false);
			teddy.SetActive(true);
		}
		cam2.SetActive(true);
		granny1.SetActive(false);
		cam1.SetActive(false);
		blackScreen.CrossFadeAlpha(0f, 3f, false);
		yield return new WaitForSeconds(7f);
		slendrinaFade = true;
		if (PlayerPrefs.GetInt("DiffData") != 4)
		{
			fog = true;
		}
		yield return new WaitForSeconds(3f);
		PlayerPrefs.SetInt("teddyInPlace", 0);
		fadeBlackSpeed = 0.6f;
		if (PlayerPrefs.GetInt("DiffData") == 4)
		{
			yield return new WaitForSeconds(6f);
		}
		blackScreen.CrossFadeAlpha(1f, 3f, false);
		yield return new WaitForSeconds(7f);
		if (PlayerPrefs.GetInt("ADSon") != 0 && PlayerPrefs.GetInt("ADSon") == 1)
		{
			readyToMainMenu();
		}
	}

	public virtual void readyToMainMenu()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene("Menu");
	}
}
