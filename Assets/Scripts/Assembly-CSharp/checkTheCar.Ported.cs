using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Ported from Annotated-Pseudocode/checkTheCar.c (Granny: Chapter Two, IL2CPP x64).
public partial class checkTheCar
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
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
				canNotStartCarText.SetActive(false);
				needCarKeyText.SetActive(false);
			}
		}
	}

	public virtual void startCar()
	{
		if (batteryOK && topplockOK && sparkplugOK && fuelOK && playerHaveCarKey && topplocksskruvar == 6f)
		{
			startButton.SetActive(false);
			StartCoroutine(startEngine());
			if (reverseOK)
			{
				reverseButton.SetActive(true);
				forwardButton.SetActive(false);
			}
			else if (forwardOK)
			{
				forwardButton.SetActive(true);
				reverseButton.SetActive(false);
			}
			else
			{
				reverseButton.SetActive(true);
				forwardButton.SetActive(false);
			}
		}
		else if (batteryOK && topplockOK && sparkplugOK && fuelOK && !playerHaveCarKey && topplocksskruvar == 6f)
		{
			textTimer = 0f;
			needCarKeyText.SetActive(true);
			textTimerOnOff = true;
		}
		else
		{
			textTimer = 0f;
			canNotStartCarText.SetActive(true);
			textTimerOnOff = true;
		}
	}

	public virtual IEnumerator startEngine()
	{
		engineOn = true;
		engineStartSound.SetActive(true);
		yield return new WaitForSeconds(0.6f);
		engineOnSound.SetActive(true);
	}
}
