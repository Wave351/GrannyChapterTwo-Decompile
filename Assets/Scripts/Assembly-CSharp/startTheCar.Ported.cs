using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/startTheCar.c (Granny: Chapter Two, IL2CPP x64).
public partial class startTheCar
{
	// Chapter Two: UI Button (TaskOnClick) instead of the E key.

	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	public virtual void TaskOnClick()
	{
		((checkTheCar)gameController.GetComponent(typeof(checkTheCar))).startCar();
	}
}
