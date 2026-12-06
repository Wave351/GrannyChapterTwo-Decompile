using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ClickContinueButton.c (Granny: Chapter Two, IL2CPP x64).
public partial class ClickContinueButton
{
	// Chapter Two: loads "Scene", shows the loading screen, plays the click and hides its own button.
	// buttonPressed is checked but never set in the original.

	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	private void TaskOnClick()
	{
		if (!buttonPressed)
		{
			SceneManager.LoadScene("Scene");
			LoadingScreen.SetActive(true);
			((ButtonClicks)ljudHolder.GetComponent(typeof(ButtonClicks))).clickButton();
			button.SetActive(false);
		}
	}
}
