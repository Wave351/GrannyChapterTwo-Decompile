using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/changeTextureNightmareMenu.c (Granny: Chapter Two, IL2CPP x64).
public partial class changeTextureNightmareMenu
{
	private void Start()
	{
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			GetComponent<Renderer>().material.mainTexture = nightmareTexture;
		}
		else
		{
			GetComponent<Renderer>().material.mainTexture = normalTexture;
		}
	}
}
