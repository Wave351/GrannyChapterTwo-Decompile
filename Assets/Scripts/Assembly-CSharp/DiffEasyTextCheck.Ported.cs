using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/DiffEasyTextCheck.c (Granny: Chapter Two, IL2CPP x64).
public partial class DiffEasyTextCheck
{
	// Chapter Two: also drives the darker/extra-lock toggles, the enemy dropdown (grannygrampsboth) and which enemy
	// previews are shown; Hard and Extreme force both enemies; Practice hides both and resets grannygrampsboth.
	// Start also picks the main or dark light from fogOnOff.

	public virtual void Start()
	{
		if (PlayerPrefs.GetInt("fogOnExtreme") == 1)
		{
			extraLockToggle.isOn = true;
			extraLockToggle.interactable = false;
			return;
		}
		extraLockToggle.interactable = true;
		if (PlayerPrefs.GetInt("fogOnOff") == 1)
		{
			MainLight.SetActive(false);
			DarkLight.SetActive(true);
		}
		else
		{
			MainLight.SetActive(true);
			DarkLight.SetActive(false);
		}
	}

	public virtual void Update()
	{
		if (PlayerPrefs.GetInt("DiffData") == 0)
		{
			diffNormalText.SetActive(true);
			diffEasyText.SetActive(false);
			diffHardText.SetActive(false);
			diffExtremeText.SetActive(false);
			diffPractiseText.SetActive(false);
			darkerToggle.interactable = true;
			extraLockToggle.interactable = true;
			ChooseEnemy.SetActive(true);
			GrannyGrampsBothToggle.interactable = true;
			showChosenEnemies();
		}
		else if (PlayerPrefs.GetInt("DiffData") == 1)
		{
			diffEasyText.SetActive(true);
			diffHardText.SetActive(false);
			diffNormalText.SetActive(false);
			diffExtremeText.SetActive(false);
			diffPractiseText.SetActive(false);
			darkerToggle.interactable = true;
			extraLockToggle.interactable = true;
			ChooseEnemy.SetActive(true);
			GrannyGrampsBothToggle.interactable = true;
			showChosenEnemies();
		}
		else if (PlayerPrefs.GetInt("DiffData") == 2)
		{
			diffHardText.SetActive(true);
			diffEasyText.SetActive(false);
			diffNormalText.SetActive(false);
			diffExtremeText.SetActive(false);
			diffPractiseText.SetActive(false);
			darkerToggle.interactable = true;
			extraLockToggle.interactable = true;
			forceBothEnemies();
		}
		else if (PlayerPrefs.GetInt("DiffData") == 3)
		{
			diffExtremeText.SetActive(true);
			diffHardText.SetActive(false);
			diffEasyText.SetActive(false);
			diffNormalText.SetActive(false);
			diffPractiseText.SetActive(false);
			extraLockToggle.isOn = true;
			extraLockToggle.interactable = false;
			forceBothEnemies();
		}
		else if (PlayerPrefs.GetInt("DiffData") == 4)
		{
			diffPractiseText.SetActive(true);
			diffExtremeText.SetActive(false);
			diffHardText.SetActive(false);
			diffEasyText.SetActive(false);
			diffNormalText.SetActive(false);
			darkerToggle.interactable = true;
			extraLockToggle.interactable = true;
			PlayerPrefs.SetInt("grannygrampsboth", 0);
			GrannyGrampsBothToggle.value = 0;
			ChooseEnemy.SetActive(false);
			Granny.SetActive(false);
			Grandpa.SetActive(false);
		}
	}

	// The original inlines these blocks (shared jump targets).
	private void showChosenEnemies()
	{
		if (PlayerPrefs.GetInt("grannygrampsboth") == 0)
		{
			Granny.SetActive(true);
			Grandpa.SetActive(true);
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
		{
			Granny.SetActive(true);
			Grandpa.SetActive(false);
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
		{
			Granny.SetActive(false);
			Grandpa.SetActive(true);
		}
	}

	private void forceBothEnemies()
	{
		ChooseEnemy.SetActive(true);
		GrannyGrampsBothToggle.value = 0;
		GrannyGrampsBothToggle.interactable = false;
		Granny.SetActive(true);
		Grandpa.SetActive(true);
	}
}
