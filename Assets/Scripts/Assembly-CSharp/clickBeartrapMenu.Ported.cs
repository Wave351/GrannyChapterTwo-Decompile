using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/clickBeartrapMenu.c (Granny: Chapter Two, IL2CPP x64).
public partial class clickBeartrapMenu
{
	// Chapter Two: UI Button (TaskOnClick) instead of IPointerClickHandler; no Granny "Look" animation.

	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	public void TaskOnClick()
	{
		if (!beartrapOK)
		{
			beartrapOK = true;
			beartrapClose.SetActive(true);
			((ButtonClicks)SoundHolder.GetComponent(typeof(ButtonClicks))).beartrap();
			beartrapOpen.SetActive(false);
		}
	}
}
