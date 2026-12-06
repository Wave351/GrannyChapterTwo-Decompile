using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/graphicsSettings.c (Granny: Chapter Two, IL2CPP x64).
public partial class graphicsSettings
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		if (PlayerPrefs.GetInt("graphSettings") == 0)
		{
			dropdownOptions.value = 0;
		}
		else if (PlayerPrefs.GetInt("graphSettings") == 1)
		{
			dropdownOptions.value = 1;
		}
		else if (PlayerPrefs.GetInt("graphSettings") == 2)
		{
			dropdownOptions.value = 2;
		}
	}

	public void SetQuality(int qualityindex)
	{
		QualitySettings.SetQualityLevel(qualityindex);
		switch (qualityindex)
		{
		case 0:
			PlayerPrefs.SetInt("graphSettings", 0);
			break;
		case 1:
			PlayerPrefs.SetInt("graphSettings", 1);
			break;
		case 2:
			PlayerPrefs.SetInt("graphSettings", 2);
			break;
		}
	}

	private void Update()
	{
	}
}
