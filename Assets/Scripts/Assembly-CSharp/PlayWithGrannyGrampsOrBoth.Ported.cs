using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/PlayWithGrannyGrampsOrBoth.c (Granny: Chapter Two, IL2CPP x64).
public partial class PlayWithGrannyGrampsOrBoth
{
	public virtual void Start()
	{
		if (PlayerPrefs.GetInt("grannygrampsboth") == 0)
		{
			dropdownOptions.value = 0;
			Granny.SetActive(true);
			Grandpa.SetActive(true);
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
		{
			dropdownOptions.value = 1;
			Granny.SetActive(true);
			Grandpa.SetActive(false);
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
		{
			dropdownOptions.value = 2;
			Granny.SetActive(false);
			Grandpa.SetActive(true);
		}
	}

	public virtual void PlayWithGrannyGrampsOrBothOptions()
	{
		if (dropdownOptions.value == 0)
		{
			PlayerPrefs.SetInt("grannygrampsboth", 0);
			Granny.SetActive(true);
			Grandpa.SetActive(true);
		}
		else if (dropdownOptions.value == 1)
		{
			PlayerPrefs.SetInt("grannygrampsboth", 1);
			Granny.SetActive(true);
			Grandpa.SetActive(false);
		}
		else if (dropdownOptions.value == 2)
		{
			PlayerPrefs.SetInt("grannygrampsboth", 2);
			Granny.SetActive(false);
			Grandpa.SetActive(true);
		}
	}
}
