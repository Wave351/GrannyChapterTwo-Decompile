using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/PlaceDoorLock.c (Granny: Chapter Two, IL2CPP x64).
public partial class PlaceDoorLock
{
	// Chapter Two: a placed door lock holds the door ("playerLockedDoor") for 20 s on DiffData 2, 10 s on 3, else 45 s,
	// then drops back as a pickup. Picking it up (InventoryController.havedoorlock) frees the door at once.

	private void Start()
	{
		if (PlayerPrefs.GetInt("DiffData") == 2)
		{
			time = 20f;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 3)
		{
			time = 10f;
		}
		else
		{
			time = 45f;
		}
		gameController = GameObject.Find("GameController");
	}

	private void Update()
	{
		if (!lockInPlace)
		{
			return;
		}
		release = GameObject.FindWithTag("doorLock");
		doorLockTimer += Time.deltaTime;
		if (doorLockTimer >= time)
		{
			lockInPlace = false;
			UnityEngine.Object.Destroy(release);
			door.gameObject.tag = tagName;
			UnityEngine.Object.Instantiate(doorLock, doorLockSP.position, doorLockSP.rotation);
		}
		if (((InventoryController)gameController.GetComponent(typeof(InventoryController))).havedoorlock)
		{
			lockInPlace = false;
			door.gameObject.tag = tagName;
		}
	}

	public void placeLock()
	{
		doorLockTimer = 0f;
		UnityEngine.Object.Instantiate(doorLockInPlace, doorLockSP.position, doorLockSP.rotation);
		door.gameObject.tag = "playerLockedDoor";
		lockInPlace = true;
	}

	public void releaseLock()
	{
		UnityEngine.Object.Destroy(release);
		door.gameObject.tag = tagName;
		UnityEngine.Object.Instantiate(doorLock, doorLockSP.position, doorLockSP.rotation);
	}
}
