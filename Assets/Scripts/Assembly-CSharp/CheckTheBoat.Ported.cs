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
using UnityStandardAssets.Characters.FirstPerson;

public partial class CheckTheBoat
{
	// Ported from Annotated-Pseudocode/CheckTheBoat.c (Granny: Chapter Two, IL2CPP x64). An older copy of CheckExitDoor's
	// exit-door logic. The original repeats the escape sequence in a separate branch per difficulty and "twoLocksOnOff";
	// every branch is the same except Normal without two locks, which logs "Player won!!!" and never loads EndScene.
	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (PlayerPrefs.GetInt("DiffData") == 1)
		{
			if (!easyDiff && PlayerPrefs.GetInt("twoLocksOnOff") == 1)
			{
				extraLockExtreme.SetActive(true);
				easyDiff = true;
			}
		}
		else if (PlayerPrefs.GetInt("DiffData") == 0)
		{
			if (!normalDiff)
			{
				normalDiff = true;
				if (PlayerPrefs.GetInt("twoLocksOnOff") == 1)
				{
					extraLockExtreme.SetActive(true);
				}
			}
		}
		else if (PlayerPrefs.GetInt("DiffData") == 2)
		{
			if (!hardDiff)
			{
				hardDiff = true;
				if (PlayerPrefs.GetInt("twoLocksOnOff") == 1)
				{
					extraLockExtreme.SetActive(true);
				}
			}
		}
		else if (PlayerPrefs.GetInt("DiffData") == 3)
		{
			if (!extremeDiff)
			{
				extremeDiff = true;
				extraLockExtreme.SetActive(true);
			}
		}
		else if (PlayerPrefs.GetInt("DiffData") == 4 && !practiceDiff)
		{
			practiceDiff = true;
			if (PlayerPrefs.GetInt("twoLocksOnOff") == 1)
			{
				extraLockExtreme.SetActive(true);
			}
			((Collider)Granny.gameObject.GetComponent(typeof(Collider))).enabled = false;
			((Renderer)GrannySkin.gameObject.GetComponent(typeof(Renderer))).enabled = false;
			GrannyBone.SetActive(false);
			((Collider)Granpa.gameObject.GetComponent(typeof(Collider))).enabled = false;
			((Renderer)GranpaSkin.gameObject.GetComponent(typeof(Renderer))).enabled = false;
			GranpaBone.SetActive(false);
		}
	}

	public virtual IEnumerator openExitdoor()
	{
		int diff = PlayerPrefs.GetInt("DiffData");
		if (diff < 0 || diff > 4)
		{
			yield break;
		}
		if (plankorBort && hangLockBort && electricityBort && burBort && handtagOK)
		{
			playerStop = GameObject.Find("Main Camera");
			playerStopscript = playerStop.GetComponent("CameraFollowExample") as MonoBehaviour;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).enabled = false;
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).enabled = false;
			((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).stopwalk();
			((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).m_WalkSpeed = 0f;
			playerStopscript.enabled = false;
			swipe.SetActive(false);
			joystick.SetActive(false);
			crouchButton.SetActive(false);
			trapButton.SetActive(false);
			removeBar.fillAmount = 0f;
			trapBar.SetActive(false);
			((openDoors)dooropener.GetComponent(typeof(openDoors))).playerTaken = true;
			((PickUp)seeHolder.GetComponent(typeof(PickUp))).playerTaken = true;
			((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).openExitDoor();
			bool normalOneLock = diff == 0 && PlayerPrefs.GetInt("twoLocksOnOff") != 1;
			if (normalOneLock)
			{
				UnityEngine.Debug.Log("Player won!!!");
			}
			blackScreenTexture.CrossFadeAlpha(1f, 0.1f, false);
			yield return new WaitForSeconds(5f);
			if (!normalOneLock)
			{
				SceneManager.LoadScene("EndScene");
			}
		}
		else
		{
			CantopenDoorYetText.SetActive(true);
			((PickUp)seeHolder.GetComponent(typeof(PickUp))).textTimerOnOff = true;
			((PickUp)seeHolder.GetComponent(typeof(PickUp))).textTimer = 0f;
		}
	}
}
