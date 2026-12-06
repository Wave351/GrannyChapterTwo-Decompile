using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/placePlankaHole.c (Granny: Chapter Two, IL2CPP x64).
public partial class placePlankaHole
{
	// Chapter Two: Start wires the UI Button, but TaskOnClick is empty (shared bare-`ret` RVA).

	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	public void TaskOnClick()
	{
	}
}
