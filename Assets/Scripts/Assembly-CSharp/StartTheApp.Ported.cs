using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class StartTheApp
{
	// Ported from Annotated-Pseudocode/StartTheApp.c (Granny: Chapter Two, IL2CPP x64).
	public virtual void Start()
	{
		if (PlayerPrefs.GetInt("ADSon") != 0)
		{
			return;
		}
		if (PlayerPrefs.GetInt("GDPRoption") == 0)
		{
			GDPRmenu.SetActive(true);
			menuButtons.SetActive(false);
			iapButton.SetActive(false);
		}
		else
		{
			GDPRmenu.SetActive(false);
			menuButtons.SetActive(true);
			iapButton.SetActive(true);
		}
	}
}
