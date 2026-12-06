using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/shootArrowButton.c (Granny: Chapter Two, IL2CPP x64).
public partial class shootArrowButton
{
	// Chapter Two: UI Button (TaskOnClick).

	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	public virtual void TaskOnClick()
	{
		((ShootArrow)shootHolder.GetComponent(typeof(ShootArrow))).shooting = true;
	}
}
