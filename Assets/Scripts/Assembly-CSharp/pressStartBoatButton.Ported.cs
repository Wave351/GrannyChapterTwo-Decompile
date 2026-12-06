using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/pressStartBoatButton.c (Granny: Chapter Two, IL2CPP x64).
public partial class pressStartBoatButton
{
	public virtual void Update()
	{
		if (Input.GetKeyDown(KeyCode.F))
		{
			((InventoryController)gameController.GetComponent(typeof(InventoryController))).NoText();
			((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).checkTheBoat();
			((soundEffects)sound.GetComponent(typeof(soundEffects))).clickStartButton();
		}
	}
}
