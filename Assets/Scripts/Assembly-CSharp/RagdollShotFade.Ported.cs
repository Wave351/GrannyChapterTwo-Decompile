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

// Ported from Annotated-Pseudocode/RagdollShotFade.c (Granny: Chapter Two, IL2CPP x64).
public partial class RagdollShotFade
{
	// Chapter Two: finds SlendrinaBaby instead of Granny, VertexLit shader, Christmas hat when ChristmasScript.itsChristmas,
	// fades when grannyRestart.playerDead and clears EnemyAIBaby.grannyIsHear while fading; then setTime2() + startTimer2.

	public RagdollShotFade()
	{
		ragdollFade = true;
		timerCount = 5f;
		checkFadeEarly = true;
	}

	public virtual IEnumerator Start()
	{
		gameController = GameObject.Find("GameController");
		baby = GameObject.Find("SlendrinaBaby");
		shader2 = Shader.Find("Legacy Shaders/Transparent/VertexLit");
		if (((ChristmasScript)gameController.GetComponent(typeof(ChristmasScript))).itsChristmas)
		{
			ChristmasHat.SetActive(true);
		}
		if (PlayerPrefs.GetInt("DiffData") == 3)
		{
			yield return new WaitForSeconds(15f);
		}
		else
		{
			yield return new WaitForSeconds(fadeStartTime);
		}
		ragdollFade = true;
	}

	public virtual void Update()
	{
		if (((grannyRestart)gameController.GetComponent(typeof(grannyRestart))).playerDead)
		{
			ragdollFade = true;
		}
		if (ragdollFade)
		{
			timerCount -= Time.deltaTime;
			Bat.SetActive(false);
			Eyes.SetActive(false);
			Tand.SetActive(false);
			leg1Texture.SetActive(false);
			leg2Texture.SetActive(false);
			rend.GetComponent<Renderer>().material.shader = shader2;
			((EnemyAIBaby)baby.GetComponent(typeof(EnemyAIBaby))).grannyIsHear = false;
			float a = ragdollTexture.GetComponent<Renderer>().material.color.a - Time.deltaTime * 0.2f;
			Color color = ragdollTexture.GetComponent<Renderer>().material.color;
			color.a = a;
			ragdollTexture.GetComponent<Renderer>().material.color = color;
			float a2 = Hair.GetComponent<Renderer>().material.color.a - Time.deltaTime * 0.2f;
			Color color2 = Hair.GetComponent<Renderer>().material.color;
			color2.a = a2;
			Hair.GetComponent<Renderer>().material.color = color2;
		}
		if (timerCount < 0f)
		{
			ragdollFade = false;
			((grannyRestart)gameController.GetComponent(typeof(grannyRestart))).setTime2();
			((grannyRestart)gameController.GetComponent(typeof(grannyRestart))).startTimer2 = true;
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
