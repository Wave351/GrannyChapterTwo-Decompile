using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.PostProcessing;

// Ported from Annotated-Pseudocode/ClickPlayButton.c (Granny: Chapter Two, IL2CPP x64).
public partial class ClickPlayButton
{
	// Chapter Two: depth of field off on the menu, on when Play opens the option buttons (no camera animation).

	public virtual void Start()
	{
		CC.depthOfField.enabled = false;
		btn1.onClick.AddListener(TaskOnClick);
	}

	private void TaskOnClick()
	{
		CC.depthOfField.enabled = true;
		allButtons.SetActive(false);
		OptionButtons.SetActive(true);
		((ButtonClicks)ljudHolder.GetComponent(typeof(ButtonClicks))).clickButton();
	}
}
