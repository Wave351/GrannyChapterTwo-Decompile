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

public partial class sprayPepper
{
	// Ported from Annotated-Pseudocode/sprayPepper.c (Granny: Chapter Two, IL2CPP x64).
	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
		sprayTime = false;
	}

	private void TaskOnClick()
	{
		if (((checkSprayCounter)checkSpray.GetComponent(typeof(checkSprayCounter))).sprayCounter > 0f)
		{
			if (!sprayTime)
			{
				spray.SetActive(true);
				sprayTime = true;
				soundHolder.SetActive(true);
				((checkSprayCounter)checkSpray.GetComponent(typeof(checkSprayCounter))).sprayCounter -= 1f;
				StartCoroutine(time());
			}
		}
		else
		{
			((checkSprayCounter)checkSpray.GetComponent(typeof(checkSprayCounter))).checkingSpray();
		}
	}

	public virtual IEnumerator time()
	{
		yield return new WaitForSeconds(1f);
		spray.SetActive(false);
		sprayTime = false;
		soundHolder.SetActive(false);
	}
}
