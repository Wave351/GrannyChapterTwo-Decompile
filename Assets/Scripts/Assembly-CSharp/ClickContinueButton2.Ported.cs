using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ClickContinueButton2.c (Granny: Chapter Two, IL2CPP x64).
public partial class ClickContinueButton2
{
	// Chapter Two: UI Button (TaskOnClick) loads "Scene" (introOnOff 1) or "IntroScene" (introOnOff 0) itself.
	// buttonPressed is checked but never set in the original.

	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	public virtual void TaskOnClick()
	{
		if (buttonPressed)
		{
			return;
		}
		if (PlayerPrefs.GetInt("introOnOff") == 1)
		{
			SceneManager.LoadScene("Scene");
		}
		else if (PlayerPrefs.GetInt("introOnOff") == 0)
		{
			SceneManager.LoadScene("IntroScene");
		}
		LoadingScreen.SetActive(true);
		allButtons.SetActive(false);
		((ButtonClicks)ljudHolder.GetComponent(typeof(ButtonClicks))).clickButton();
	}
}
