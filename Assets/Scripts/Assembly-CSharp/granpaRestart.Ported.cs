using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/granpaRestart.c (Granny: Chapter Two, IL2CPP x64).
public partial class granpaRestart
{
	// Chapter Two: grannyRestart for Grandpa. playerDead mirrors EnemyAIGrandpa.playerGetCaught; noArrow also clears
	// granpaElectric, granpaSleeping and grannyGetPlayer and shows GranpaEyes again.

	public virtual void setTime()
	{
		if (PlayerPrefs.GetInt("DiffData") == 0)
		{
			timerCount = 30f;
		}
		if (PlayerPrefs.GetInt("DiffData") == 1)
		{
			timerCount = 90f;
		}
		if (PlayerPrefs.GetInt("DiffData") == 2 || PlayerPrefs.GetInt("DiffData") == 3)
		{
			timerCount = 0f;
		}
	}

	public virtual void setTime2()
	{
		if (PlayerPrefs.GetInt("DiffData") == 0)
		{
			timerCount = 60f;
			return;
		}
		if (PlayerPrefs.GetInt("DiffData") == 1)
		{
			timerCount = 120f;
		}
		if (PlayerPrefs.GetInt("DiffData") == 2)
		{
			timerCount = 30f;
		}
		if (PlayerPrefs.GetInt("DiffData") == 3)
		{
			timerCount = 15f;
		}
	}

	public virtual void Update()
	{
		playerDead = ((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).playerGetCaught;
		if (startTimer)
		{
			timerCount -= Time.deltaTime;
			if (timerCount < 0f || playerFallDead || playerDead)
			{
				startTimer = false;
				respawnGranpa();
			}
		}
		if (startTimer2)
		{
			timerCount -= Time.deltaTime;
			if (timerCount < 0f || playerFallDead || playerDead)
			{
				startTimer2 = false;
				respawnGranpa();
			}
		}
	}

	// Both timers inline this block in the original.
	private void respawnGranpa()
	{
		Granpa.SetActive(false);
		RandomNR = UnityEngine.Random.Range(1, 5);
		if (RandomNR == 1f)
		{
			Granpa.transform.position = playerOnSecondFloor ? GrannyStartPos3.position : GrannyStartPos1.position;
		}
		else if (RandomNR == 2f)
		{
			Granpa.transform.position = playerOnSecondFloor ? GrannyStartPos4.position : GrannyStartPos2.position;
		}
		else if (RandomNR == 3f)
		{
			Granpa.transform.position = playerOnFirstFloor ? GrannyStartPos1.position : GrannyStartPos3.position;
		}
		else if (RandomNR == 4f)
		{
			Granpa.transform.position = playerOnFirstFloor ? GrannyStartPos2.position : GrannyStartPos4.position;
		}
		Granpa.SetActive(true);
		GrannyBody.SetActive(true);
		playerFallDead = false;
		playerDead = false;
		noArrow();
	}

	public virtual void noArrow()
	{
		EnemyAIGrandpa ai = (EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa));
		ai.hitByArrow = false;
		ai.granpaElectric = false;
		ai.hitByGun = false;
		ai.hitByIronLady = false;
		ai.ragdollSpawn = false;
		ai.huntPlayer = false;
		ai.grannyIsFollow = false;
		ai.seePlayer = false;
		ai.waypointStop = true;
		ai.granpaSleeping = false;
		ai.grannyGetPlayer = false;
		ai.grannyHearObject = false;
		ai.babyIsShot = false;
		ai.timerBed = 0f;
		GranpaEyes.SetActive(true);
	}
}
