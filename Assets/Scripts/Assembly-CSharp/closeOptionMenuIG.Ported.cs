using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/closeOptionMenuIG.c (Granny: Chapter Two, IL2CPP x64).
public partial class closeOptionMenuIG
{
	// Chapter Two: a UI Button (btn1.onClick -> TaskOnClick) replaces 1.2's GUITexture touch test.

	public virtual void Start()
	{
		saveSensitivityData saveSensitivityData = (saveSensitivityData)savedValue.GetComponent(typeof(saveSensitivityData));
		btn1.onClick.AddListener(TaskOnClick);
	}

	public virtual void TaskOnClick()
	{
		saveSensitivityData saveSensitivityData = (saveSensitivityData)savedValue.GetComponent(typeof(saveSensitivityData));
		Time.timeScale = 1f;
		optionMenu.SetActive(false);
		optionButton.SetActive(true);
		joystick.SetActive(true);
		crouchButton.SetActive(true);
		bedButtons.SetActive(true);
		carControls.SetActive(true);
		PlayerPrefs.SetInt("slideData", (int)saveSensitivityData.sliderValue);
		((backgroundSound)soundHolder.GetComponent(typeof(backgroundSound))).buttonClick();
	}
}
