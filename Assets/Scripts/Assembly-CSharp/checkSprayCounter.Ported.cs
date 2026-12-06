using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class checkSprayCounter
{
	// Ported from Annotated-Pseudocode/checkSprayCounter.c (Granny: Chapter Two, IL2CPP x64).
	public checkSprayCounter()
	{
		sprayCounter = 5f;
	}

	private void Start()
	{
	}

	public virtual void Update()
	{
		if (textTimerOnOff)
		{
			textTimer += Time.deltaTime;
			if (textTimer > 3f)
			{
				textTimerOnOff = false;
				textTimer = 0f;
				sprayEmptyText.SetActive(false);
			}
		}
	}

	public virtual void checkingSpray()
	{
		textTimer = 0f;
		sprayEmptyText.SetActive(true);
		textTimerOnOff = true;
	}
}
