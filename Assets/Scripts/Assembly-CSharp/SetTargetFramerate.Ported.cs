using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/SetTargetFramerate.c (Granny: Chapter Two, IL2CPP x64).
public partial class SetTargetFramerate
{
	private void Awake()
	{
		if (PlayerPrefs.GetInt("VSyncOnOff", 1) != 1)
		{
			QualitySettings.vSyncCount = 0;
			Application.targetFrameRate = 60;
		}
		else
		{
			QualitySettings.vSyncCount = 1;
			Application.targetFrameRate = -1;
		}
	}
}
