using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/clickQuitButton.c (Granny: Chapter Two, IL2CPP x64).
public partial class clickQuitButton
{
	// Chapter Two plays the shared button click before quitting and no longer moves the button.
	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	private void TaskOnClick()
	{
		((ButtonClicks)ljudHolder.GetComponent(typeof(ButtonClicks))).clickButton();
		Application.Quit();
	}
}
