using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/dropDownOptions.c (Granny: Chapter Two, IL2CPP x64).
public partial class dropDownOptions
{
	// Granny 1.2 with Chapter Two's changes applied (checked against the pseudocode).
	public virtual void Start()
	{
		Time.timeScale = 1f;
		Cursor.visible = true;
		Screen.lockCursor = false;
		if (PlayerPrefs.GetInt("DiffData") == 0)
		{
			dropdownOptions.value = 2;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 1)
		{
			dropdownOptions.value = 3;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 2)
		{
			dropdownOptions.value = 1;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 3)
		{
			dropdownOptions.value = 0;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 4)
		{
			dropdownOptions.value = 4;
		}
	}

	public virtual void diffOptions()
	{
		if (dropdownOptions.value == 2)
		{
			normalModeOn = true;
			easyModeOn = false;
			hardModeOn = false;
			extremeModeOn = false;
			practiseModeOn = false;
			PlayerPrefs.SetInt("DiffData", 0);
		}
		else if (dropdownOptions.value == 3)
		{
			easyModeOn = true;
			normalModeOn = false;
			hardModeOn = false;
			extremeModeOn = false;
			practiseModeOn = false;
			PlayerPrefs.SetInt("DiffData", 1);
		}
		else if (dropdownOptions.value == 1)
		{
			hardModeOn = true;
			normalModeOn = false;
			easyModeOn = false;
			extremeModeOn = false;
			practiseModeOn = false;
			PlayerPrefs.SetInt("DiffData", 2);
		}
		else if (dropdownOptions.value == 0)
		{
			extremeModeOn = true;
			hardModeOn = false;
			normalModeOn = false;
			easyModeOn = false;
			practiseModeOn = false;
			PlayerPrefs.SetInt("DiffData", 3);
		}
		else if (dropdownOptions.value == 4)
		{
			practiseModeOn = true;
			hardModeOn = false;
			normalModeOn = false;
			easyModeOn = false;
			extremeModeOn = false;
			PlayerPrefs.SetInt("DiffData", 4);
		}
	}
}
