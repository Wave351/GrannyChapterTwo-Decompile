using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/clickNoButton.c (Granny: Chapter Two, IL2CPP x64).
public partial class clickNoButton
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	private void TaskOnClick()
	{
		btn1.GetComponent<RectTransform>().sizeDelta = new Vector2(width, height);
		AreYouSureMenu.SetActive(false);
		menuButton.interactable = true;
		ResumeButton.interactable = true;
	}
}
