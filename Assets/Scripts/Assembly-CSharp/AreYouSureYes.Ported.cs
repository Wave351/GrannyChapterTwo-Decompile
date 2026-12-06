using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/AreYouSureYes.c (Granny: Chapter Two, IL2CPP x64).
public partial class AreYouSureYes
{
	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	private void TaskOnClick()
	{
		PlayerPrefs.SetInt("slideData", (int)((saveSensitivityData)savedValue.GetComponent(typeof(saveSensitivityData))).sliderValue);
		((backgroundSound)soundHolder.GetComponent(typeof(backgroundSound))).buttonClick();
		((FetchAds)gameController.GetComponent(typeof(FetchAds))).toMainMenu();
	}
}
