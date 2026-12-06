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

// Ported from Annotated-Pseudocode/HelicopterEyes.c (Granny: Chapter Two, IL2CPP x64).
public partial class HelicopterEyes
{
	// Chapter Two: hiding in the helicopter works like the bed button (key R). With the rotor fixed, fuel in and the key
	// found, entering the first time without reading the manual shows ThisCanEndBadlyText.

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
				underBedCam.transform.localEulerAngles = new Vector3(0f, 165f, 0f);
				PlayerHiding = true;
				crouchButton.SetActive(false);
				dropButtonHolder.SetActive(false);
				shootButtonHolder.SetActive(false);
				shootGunButtonHolder.SetActive(false);
				throwButtonHolder.SetActive(false);
				pickupButton.SetActive(false);
				openDoorButton.SetActive(false);
				handholdObjects.SetActive(false);
				StartButton.SetActive(true);
				((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).InOutHeli();
				if (((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).rotorIsFixed && ((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).gasolineHeliOK && ((InventoryController)gameController.GetComponent(typeof(InventoryController))).havehelicopterKey && !((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).playerReadManual && !showTextOnes)
				{
					showTextOnes = true;
					ThisCanEndBadlyText.SetActive(true);
				}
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
				player.transform.localEulerAngles = new Vector3(0f, -180f, 0f);
				playerCam.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
				((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).resetMouse();
				PlayerHiding = false;
				crouchButton.SetActive(true);
				dropButtonHolder.SetActive(true);
				shootButtonHolder.SetActive(true);
				shootGunButtonHolder.SetActive(true);
				throwButtonHolder.SetActive(true);
				handholdObjects.SetActive(true);
				StartButton.SetActive(false);
				((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).InOutHeli();
			}
		}
		if (button != null)
		{
			button.sprite = PlayerHiding ? UnhideTexture : hideTexture;
		}
	}
}
