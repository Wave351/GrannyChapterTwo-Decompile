using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/musicControll.c (Granny: Chapter Two, IL2CPP x64).
public partial class musicControll
{
	// Chapter Two: switches music holder objects (nightmare music + spiders when NightMareOnOff is 1) and enables
	// Granny/Grandpa from DiffData 4 (neither) or grannygrampsboth (0 both, 1 Granny, 2 Grandpa).

	private void Start()
	{
		if (PlayerPrefs.GetInt("musikOnOff") == 0)
		{
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				NightmareMusicHolder.SetActive(true);
				Spiders.SetActive(true);
			}
			else
			{
				musicHolder.SetActive(true);
			}
		}
		else
		{
			NightmareMusicHolder.SetActive(false);
			musicHolder.SetActive(false);
		}
		if (PlayerPrefs.GetInt("DiffData") == 4)
		{
			Granny.SetActive(false);
			Grandpa.SetActive(false);
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") == 0)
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
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			Spiders.SetActive(true);
		}
	}

	public virtual void setMusicOff()
	{
		PlayerPrefs.SetInt("musikOnOff", 1);
		NightmareMusicHolder.SetActive(false);
		musicHolder.SetActive(false);
	}

	public virtual void setMusicOn()
	{
		PlayerPrefs.SetInt("musikOnOff", 0);
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			NightmareMusicHolder.SetActive(true);
		}
		else
		{
			musicHolder.SetActive(true);
		}
	}
}
