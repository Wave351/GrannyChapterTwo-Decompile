using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/AreYouSureNo.c (Granny: Chapter Two, IL2CPP x64).
public partial class AreYouSureNo
{
	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	private void TaskOnClick()
	{
		OptionMenu.SetActive(true);
		AreYouSureText.SetActive(false);
		((backgroundSound)soundHolder.GetComponent(typeof(backgroundSound))).buttonClick();
	}
}
