using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;

// Ported from Annotated-Pseudocode/bedButton3.c (Granny: Chapter Two, IL2CPP x64).
public partial class bedButton3
{
	// Chapter Two: hides both Granny and Grandpa's targets (hidingUnderBed3), turns the flashlight off under the bed and
	// back on only with fogOnOff 1, and hides the shoot/throw holders too. resetMouse and disableMouse share one body.

	public virtual void Start()
	{
		PlayerHiding = false;
	}

	public virtual void Update()
	{
		if (Input.GetKeyDown(KeyCode.R) && !((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).menuEnabled)
		{
			if (!PlayerHiding)
			{
				player.SetActive(false);
				playerFlashlight.SetActive(false);
				PlayerHiding = true;
				underBed.SetActive(true);
				underBedCam.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
				PlayerHiding = true;
				((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerHidingUnderBed = true;
				((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).hidingUnderBed3 = true;
				((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerNearGranny = false;
				((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).playerHidingUnderBed = true;
				((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).hidingUnderBed3 = true;
				((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).playerNearGranny = false;
				crouchButton.SetActive(false);
				dropButtonHolder.SetActive(false);
				shootButtonHolder.SetActive(false);
				shootGunButtonHolder.SetActive(false);
				throwButtonHolder.SetActive(false);
				pickupButton.SetActive(false);
				openDoorButton.SetActive(false);
				((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).underBed();
			}
			else
			{
				underBed.SetActive(false);
				player.transform.position = playerPosition.transform.position;
				player.SetActive(true);
				if (PlayerPrefs.GetInt("fogOnOff") == 1)
				{
					playerFlashlight.SetActive(true);
				}
				player.transform.localEulerAngles = new Vector3(0f, -90f, 0f);
				playerCam.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
				((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).resetMouse();
				PlayerHiding = false;
				((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerHidingUnderBed = false;
				((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).hidingUnderBed3 = false;
				((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).playerHidingUnderBed = false;
				((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).hidingUnderBed3 = false;
				crouchButton.SetActive(true);
				((playerCrawl)crouchButton.GetComponent(typeof(playerCrawl))).standUp();
				dropButtonHolder.SetActive(true);
				shootButtonHolder.SetActive(true);
				shootGunButtonHolder.SetActive(true);
				throwButtonHolder.SetActive(true);
				((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).fromBed();
			}
		}
		if (!PlayerHiding)
		{
			button = GetComponent<Image>();
			button.sprite = hideTexture;
		}
		else
		{
			button = GetComponent<Image>();
			button.sprite = UnhideTexture;
		}
	}
}
