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

// Ported from Annotated-Pseudocode/GranpaRagdollFade.c (Granny: Chapter Two, IL2CPP x64).
public partial class GranpaRagdollFade
{
	// Chapter Two: Grandpa's ragdoll after a taser hit. Hides the key if granpaRestart.SecurityKeyGone, VertexLit shader,
	// Christmas hat when ChristmasScript.itsChristmas, fades when granpaRestart.playerDead, then setTime() + startTimer.

	public GranpaRagdollFade()
	{
		ragdollFade = true;
		timerCount = 5f;
		checkFadeEarly = true;
	}

	public virtual IEnumerator Start()
	{
		gameController = GameObject.Find("GameController");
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

	private void OnEnable()
	{
		gameController = GameObject.Find("GameController");
		if (((granpaRestart)gameController.GetComponent(typeof(granpaRestart))).SecurityKeyGone)
		{
			SecurityKey.SetActive(false);
		}
	}

	public virtual void Update()
	{
		if (((granpaRestart)gameController.GetComponent(typeof(granpaRestart))).playerDead)
		{
			ragdollFade = true;
		}
		if (ragdollFade)
		{
			timerCount -= Time.deltaTime;
			Bat.SetActive(false);
			rend.GetComponent<Renderer>().material.shader = shader2;
			float a = ragdollTexture.GetComponent<Renderer>().material.color.a - Time.deltaTime * 0.2f;
			Color color = ragdollTexture.GetComponent<Renderer>().material.color;
			color.a = a;
			ragdollTexture.GetComponent<Renderer>().material.color = color;
		}
		if (timerCount < 0f)
		{
			ragdollFade = false;
			((granpaRestart)gameController.GetComponent(typeof(granpaRestart))).setTime();
			((granpaRestart)gameController.GetComponent(typeof(granpaRestart))).startTimer = true;
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
