using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/clickOptionButtonIG.c (Granny: Chapter Two, IL2CPP x64).
public partial class clickOptionButtonIG
{
	// Chapter Two: a UI Button (btn1.onClick -> TaskOnClick) replaces 1.2's GUITexture touch test.

	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	public virtual void TaskOnClick()
	{
		Time.timeScale = 0f;
		optionMenu.SetActive(true);
		optionButton.SetActive(false);
		joystick.SetActive(false);
		crouchButton.SetActive(false);
		bedButtons.SetActive(false);
		carControls.SetActive(false);
		((backgroundSound)soundHolder.GetComponent(typeof(backgroundSound))).buttonClick();
	}
}
