using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class flashlightController
{
	// Ported from Annotated-Pseudocode/flashlightController.c (Granny: Chapter Two, IL2CPP x64).
	private void Start()
	{
	}

	private void Update()
	{
		if (!Player.activeSelf)
		{
			flashlightPlayer.SetActive(false);
		}
		else if (PlayerEyes.activeSelf && playerHaveFlashlight)
		{
			flashlightPlayer.SetActive(true);
		}
		else
		{
			flashlightPlayer.SetActive(false);
		}
	}
}
