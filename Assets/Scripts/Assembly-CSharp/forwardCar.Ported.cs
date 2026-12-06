using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/forwardCar.c (Granny: Chapter Two, IL2CPP x64).
public partial class forwardCar
{
	// Chapter Two: UI Button (TaskOnClick) instead of the W key; sets checkTheCar.carMoving first.

	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	public virtual void TaskOnClick()
	{
		((checkTheCar)gameController.GetComponent(typeof(checkTheCar))).carMoving = true;
		if (((carFrontSensor)carSensorFront.GetComponent(typeof(carFrontSensor))).hitGaragedoorCounter == 2f)
		{
			carAnimation.GetComponent<Animation>().Play("CarEscape");
			forwardButton.SetActive(false);
			outOffCarButton.SetActive(false);
			carForwardSound.SetActive(true);
			optionButton.SetActive(false);
			escapeMusic.SetActive(true);
			mainMusic.SetActive(false);
		}
		else
		{
			carAnimation.GetComponent<Animation>().Play("CarForward");
			forwardButton.SetActive(false);
			outOffCarButton.SetActive(false);
			carForwardSound.SetActive(true);
			engineOnSound.SetActive(false);
			backCrashSound.SetActive(false);
			CarHitTriggers.SetActive(true);
			optionButton.SetActive(false);
		}
	}
}
