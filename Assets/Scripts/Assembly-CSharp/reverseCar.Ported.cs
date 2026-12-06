using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/reverseCar.c (Granny: Chapter Two, IL2CPP x64).
public partial class reverseCar
{
	// Chapter Two: UI Button (TaskOnClick) instead of the S key; sets checkTheCar.carMoving first.

	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	public virtual void TaskOnClick()
	{
		((checkTheCar)gameController.GetComponent(typeof(checkTheCar))).carMoving = true;
		if (!reverse1Played)
		{
			carAnimation.GetComponent<Animation>().Play("CarReverse");
			reverseButton.SetActive(false);
			reverse1Played = true;
		}
		else
		{
			carAnimation.GetComponent<Animation>().Play("CarReverse2");
			reverseButton.SetActive(false);
		}
		outOffCarButton.SetActive(false);
		carReverseSound1.SetActive(true);
		engineOnSound.SetActive(false);
		frontCrashSound.SetActive(false);
		frontCrashSound2.SetActive(false);
		CarHitTriggers.SetActive(true);
		optionButton.SetActive(false);
	}
}
