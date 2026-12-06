using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/insideCarButton.c (Granny: Chapter Two, IL2CPP x64).
public partial class insideCarButton
{
	// Chapter Two: UI Button (TaskOnClick) instead of the R key; only clears Granny's playerNearGranny (no car-hiding
	// flags), hides/shows the joystick and the spray/shoot holders, resets the pepper spray; no hide or car-out sounds.

	public virtual void Start()
	{
		button.sprite = hideTexture;
		PlayerHiding = false;
		btn1.onClick.AddListener(TaskOnClick);
	}

	public virtual void TaskOnClick()
	{
		if (!PlayerHiding)
		{
			player.SetActive(false);
			PlayerHiding = true;
			inCoffin.SetActive(true);
			underBedCam.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerNearGranny = false;
			joystick.SetActive(false);
			crouchButton.SetActive(false);
			dropButtonHolder.SetActive(false);
			shootButtonHolder.SetActive(false);
			shootGunButtonHolder.SetActive(false);
			sprayButtonHolder.SetActive(false);
			pickupButton.SetActive(false);
			openDoorButton.SetActive(false);
			mittenRing.SetActive(false);
			startButton.SetActive(true);
			engineOffSound.SetActive(false);
			objectsHolder.SetActive(false);
		}
		else
		{
			inCoffin.SetActive(false);
			player.transform.position = playerPosition.transform.position;
			player.SetActive(true);
			player.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
			PlayerHiding = false;
			joystick.SetActive(true);
			crouchButton.SetActive(true);
			dropButtonHolder.SetActive(true);
			shootButtonHolder.SetActive(true);
			shootGunButtonHolder.SetActive(true);
			sprayButtonHolder.SetActive(true);
			spraySoundholder.SetActive(false);
			sprayParticle.SetActive(false);
			((sprayPepper)sprayButton.GetComponent(typeof(sprayPepper))).sprayTime = false;
			startButton.SetActive(false);
			reverseButton.SetActive(false);
			forwardButton.SetActive(false);
			objectsHolder.SetActive(true);
			if (((checkTheCar)gameController.GetComponent(typeof(checkTheCar))).engineOn)
			{
				engineOffSound.SetActive(true);
				engineOnSound.SetActive(false);
				engineStartSound.SetActive(false);
				((checkTheCar)gameController.GetComponent(typeof(checkTheCar))).engineOn = false;
			}
		}
		if (!PlayerHiding)
		{
			button.sprite = hideTexture;
		}
		else
		{
			button.sprite = UnhideTexture;
		}
	}
}
