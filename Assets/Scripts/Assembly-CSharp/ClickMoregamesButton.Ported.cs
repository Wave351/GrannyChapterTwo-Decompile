using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ClickMoregamesButton.c (Granny: Chapter Two, IL2CPP x64).
public partial class ClickMoregamesButton
{
	// Chapter Two: UI Button (TaskOnClick) opens the store page, then plays the click sound.

	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	public virtual void TaskOnClick()
	{
		Application.OpenURL("http://play.google.com/store/apps/developer?id=DVloper");
		((ButtonClicks)ljudHolder.GetComponent(typeof(ButtonClicks))).clickButton();
	}
}
