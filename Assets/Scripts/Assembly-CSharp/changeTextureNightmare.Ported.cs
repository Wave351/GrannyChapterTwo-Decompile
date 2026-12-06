using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/changeTextureNightmare.c (Granny: Chapter Two, IL2CPP x64).
public partial class changeTextureNightmare
{
	private void Start()
	{
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			GetComponent<Renderer>().material.mainTexture = nightmareTexture;
			base.gameObject.GetComponent<Renderer>().material.SetFloat("_Metallic", 0.5f);
			base.gameObject.GetComponent<Renderer>().material.SetFloat("_Glossiness", 1f);
		}
		else
		{
			GetComponent<Renderer>().material.mainTexture = normalTexture;
		}
	}
}
