using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/FetchAds.c (Granny: Chapter Two, IL2CPP x64).
public partial class FetchAds
{
	public virtual void toMainMenu()
	{
		Time.timeScale = 1f;
		blackScreen.SetActive(true);
		granny.SetActive(false);
		granpa.SetActive(false);
		SceneManager.LoadScene("Menu");
	}

	public virtual void readyToMainMenu()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene("Menu");
	}
}
