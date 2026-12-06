using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ChangeToNightmareColor.c (Granny: Chapter Two, IL2CPP x64).
public partial class ChangeToNightmareColor
{
	private void Start()
	{
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			base.gameObject.GetComponent<Renderer>().material.color = new Color(0.518868f, 0.276566f, 0.276566f, 1f);
			base.gameObject.GetComponent<Renderer>().material.SetFloat("_Metallic", 0.5f);
			base.gameObject.GetComponent<Renderer>().material.SetFloat("_Glossiness", 1f);
		}
	}
}
