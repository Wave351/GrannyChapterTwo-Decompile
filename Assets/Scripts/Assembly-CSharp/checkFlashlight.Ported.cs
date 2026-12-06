using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/checkFlashlight.c (Granny: Chapter Two, IL2CPP x64).
public partial class checkFlashlight
{
	private void OnEnable()
	{
		flashlightPlayer.SetActive(PlayerPrefs.GetInt("fogOnOff", 0) == 1);
	}
}
