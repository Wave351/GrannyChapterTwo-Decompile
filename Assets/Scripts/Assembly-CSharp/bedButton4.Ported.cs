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

// Ported from Annotated-Pseudocode/bedButton4.c (Granny: Chapter Two, IL2CPP x64).
public partial class bedButton4
{
	// Chapter Two: bedButton3 for the fourth bed (hidingUnderBed4), leaving it facing y 90.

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
				((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).hidingUnderBed4 = true;
				((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerNearGranny = false;
				((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).playerHidingUnderBed = true;
				((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).hidingUnderBed4 = true;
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
				player.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
				playerCam.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
				((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).resetMouse();
				PlayerHiding = false;
				((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerHidingUnderBed = false;
				((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).hidingUnderBed4 = false;
				((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).playerHidingUnderBed = false;
				((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).hidingUnderBed4 = false;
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
