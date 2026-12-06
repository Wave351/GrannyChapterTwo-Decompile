using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/pressOpenDoor.c (Granny: Chapter Two, IL2CPP x64).
public partial class pressOpenDoor
{
	// Chapter Two: UI Button (TaskOnClick).

	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	public virtual void TaskOnClick()
	{
		((openDoors)doorScriptHolder.GetComponent(typeof(openDoors))).openTheDoor = true;
		((openDoors)doorScriptHolder.GetComponent(typeof(openDoors))).playSound = false;
	}
}
