using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class ChangeToNightmareColorNoGloss
{
	// Ported from Annotated-Pseudocode/ChangeToNightmareColorNoGloss.c (Granny: Chapter Two, IL2CPP x64).
	private void Start()
	{
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			base.gameObject.GetComponent<Renderer>().material.color = new Color(0.688679f, 0f, 0f, 1f);
		}
	}
}
