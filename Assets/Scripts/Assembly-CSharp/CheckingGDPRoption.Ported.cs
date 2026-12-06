using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class CheckingGDPRoption
{
	// Ported from Annotated-Pseudocode/CheckingGDPRoption.c (Granny: Chapter Two, IL2CPP x64). Both buttons store the same answer.
	public void AcceptGdprButton()
	{
		GDPRmenu.SetActive(false);
		menuButtons.SetActive(true);
		PlayerPrefs.SetInt("GDPRoption", 1);
	}

	public void RejectGdprButton()
	{
		GDPRmenu.SetActive(false);
		menuButtons.SetActive(true);
		PlayerPrefs.SetInt("GDPRoption", 1);
	}
}
