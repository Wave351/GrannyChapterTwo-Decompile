using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/coffinButtonBackyard.c (Granny: Chapter Two, IL2CPP x64).
public partial class coffinButtonBackyard
{
	// Chapter Two: UI Button (TaskOnClick) instead of the R key; camera y -180 inside, only clears Granny's
	// playerNearGranny, hides/shows the joystick and spray/shoot holders, resets the pepper spray, CoffinIn/CoffinUt sounds.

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
			underBedCam.transform.localEulerAngles = new Vector3(0f, -180f, 0f);
			coffinLock.transform.localEulerAngles = new Vector3(lockRotXNer, 0f, 0f);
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
			((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).CoffinIn();
		}
		else
		{
			inCoffin.SetActive(false);
			player.transform.position = playerPosition.transform.position;
			player.SetActive(true);
			player.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
			coffinLock.transform.localEulerAngles = new Vector3(lockRotXUpp, 0f, 0f);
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
			((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).CoffinUt();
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
