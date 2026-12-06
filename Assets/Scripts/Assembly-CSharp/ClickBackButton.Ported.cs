using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ClickBackButton.c (Granny: Chapter Two, IL2CPP x64).
public partial class ClickBackButton
{
	// Chapter Two: UI Button (TaskOnClick): shows allButtons, hides OptionButtons, plays ButtonClicks.clickButton.

	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	public virtual void TaskOnClick()
	{
		allButtons.SetActive(true);
		OptionButtons.SetActive(false);
		((ButtonClicks)ljudHolder.GetComponent(typeof(ButtonClicks))).clickButton();
	}
}
