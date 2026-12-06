using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/setGameQuality.c (Granny: Chapter Two, IL2CPP x64).
public partial class setGameQuality
{
	private void Start()
	{
		if (PlayerPrefs.GetInt("graphSettings") == 0)
		{
			QualitySettings.SetQualityLevel(1, true);
		}
		else if (PlayerPrefs.GetInt("graphSettings") == 1)
		{
			QualitySettings.SetQualityLevel(0, true);
		}
		else if (PlayerPrefs.GetInt("graphSettings") == 2)
		{
			QualitySettings.SetQualityLevel(2, true);
		}
	}
}
