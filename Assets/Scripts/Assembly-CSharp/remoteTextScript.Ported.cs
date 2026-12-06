using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class remoteTextScript
{
	// Ported from Annotated-Pseudocode/remoteTextScript.c (Granny: Chapter Two, IL2CPP x64).
	private void Start()
	{
	}

	private void Update()
	{
		if (textTimerOnOff)
		{
			textTimer += Time.deltaTime;
			if (textTimer > 3f)
			{
				textTimerOnOff = false;
				textTimer = 0f;
				needToGetCloserText.SetActive(false);
			}
		}
	}
}
