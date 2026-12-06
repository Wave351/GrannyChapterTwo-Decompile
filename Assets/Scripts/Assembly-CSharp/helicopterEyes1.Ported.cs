using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/helicopterEyes1.c (Granny: Chapter Two, IL2CPP x64).
public partial class helicopterEyes1
{
	private void Update()
	{
		if (PlayerPrefs.GetInt("fogOnExtreme") == 1 || PlayerPrefs.GetInt("fogOnOff") == 1)
		{
			flashlightPlayer.SetActive(((CheckExitDoor)checkFlashlight.GetComponent(typeof(CheckExitDoor))).playerHaveFlashlight);
		}
		else
		{
			flashlightPlayer.SetActive(false);
			startlightPlayer.SetActive(true);
		}
	}
}
