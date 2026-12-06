using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/FadeHuntMusic.c (Granny: Chapter Two, IL2CPP x64).
public partial class FadeHuntMusic
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		GetComponent<AudioSource>().clip = huntingMusic;
	}

	public virtual void Update()
	{
		if (playMusic)
		{
			if (!musicOn)
			{
				musicOn = true;
				GetComponent<AudioSource>().Play();
			}
		}
		else if (!playMusic && musicOn)
		{
			musicOn = false;
			GetComponent<AudioSource>().Stop();
		}
		if (momHunt)
		{
			if (!stopFade)
			{
				playMusic = true;
				((fadeMusic)musicHolder.GetComponent(typeof(fadeMusic))).momHunting = true;
				GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume + 0.3f * Time.deltaTime;
				if (GetComponent<AudioSource>().volume > 0.5f)
				{
					stopFade = true;
					GetComponent<AudioSource>().volume = 0.5f;
				}
			}
		}
		else if (!momHunt && stopFade)
		{
			((fadeMusic)musicHolder.GetComponent(typeof(fadeMusic))).momHunting = false;
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - 0.1f * Time.deltaTime;
			if (GetComponent<AudioSource>().volume <= 0f)
			{
				stopFade = false;
				GetComponent<AudioSource>().volume = 0f;
				playMusic = false;
			}
		}
	}

	public virtual void fightSlendrina()
	{
		GetComponent<AudioSource>().clip = fightSlendrinaMusic;
	}

	public virtual void NotfightSlendrina()
	{
		GetComponent<AudioSource>().clip = huntingMusic;
	}

	public virtual void headHuntStarts()
	{
		GetComponent<AudioSource>().clip = headHuntMusic;
	}

	public virtual void bookMusicStarts()
	{
		GetComponent<AudioSource>().clip = bookMusic;
		GetComponent<AudioSource>().loop = false;
	}
}
