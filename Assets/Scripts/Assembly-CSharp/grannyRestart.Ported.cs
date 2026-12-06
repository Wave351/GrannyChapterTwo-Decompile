using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/grannyRestart.c (Granny: Chapter Two, IL2CPP x64).
public partial class grannyRestart
{
	// Chapter Two: playerDead mirrors EnemyAIGranny.playerGetCaught and also restarts Granny; the start position depends on
	// the floor the player is on; noArrow resets Chapter Two's flags and hides GrannyEyeLock.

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
		playerDead = ((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).playerGetCaught;
		if (startTimer)
		{
			timerCount -= Time.deltaTime;
			if (timerCount < 0f || playerFallDead || playerDead)
			{
				startTimer = false;
				respawnGranny();
			}
		}
		if (startTimer2)
		{
			timerCount -= Time.deltaTime;
			if (timerCount < 0f || playerFallDead || playerDead)
			{
				startTimer2 = false;
				respawnGranny();
			}
		}
	}

	// Both timers inline this block in the original.
	private void respawnGranny()
	{
		Granny.SetActive(false);
		RandomNR = UnityEngine.Random.Range(1, 5);
		if (RandomNR == 1f)
		{
			Granny.transform.position = playerOnSecondFloor ? GrannyStartPos3.position : GrannyStartPos1.position;
		}
		else if (RandomNR == 2f)
		{
			Granny.transform.position = playerOnSecondFloor ? GrannyStartPos4.position : GrannyStartPos2.position;
		}
		else if (RandomNR == 3f)
		{
			Granny.transform.position = playerOnFirstFloor ? GrannyStartPos1.position : GrannyStartPos3.position;
		}
		else if (RandomNR == 4f)
		{
			Granny.transform.position = playerOnFirstFloor ? GrannyStartPos2.position : GrannyStartPos4.position;
		}
		Granny.SetActive(true);
		GrannyBody.SetActive(true);
		playerFallDead = false;
		playerDead = false;
		noArrow();
	}

	public virtual void noArrow()
	{
		EnemyAIGranny ai = (EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny));
		ai.hitByArrow = false;
		ai.hitByGun = false;
		ai.hitByIronLady = false;
		ai.ragdollSpawn = false;
		ai.huntPlayer = false;
		ai.grannyIsFollow = false;
		ai.seePlayer = false;
		ai.waypointStop = true;
		ai.granpaGetPlayer = false;
		ai.grannyHearObject = false;
		ai.grannyIsWithBaby = false;
		ai.babyIsShot = false;
		ai.timerBed = 0f;
		GrannyEyeLock.SetActive(false);
	}
}
