using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/fadeMusic.c (Granny: Chapter Two, IL2CPP x64).
public partial class fadeMusic
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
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
		if (momHunting)
		{
			if (!stopFade)
			{
				GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - 0.2f * Time.deltaTime;
				if (GetComponent<AudioSource>().volume <= 0f)
				{
					stopFade = true;
					GetComponent<AudioSource>().volume = 0f;
					playMusic = false;
				}
			}
		}
		else if (!momHunting && stopFade)
		{
			playMusic = true;
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume + 0.2f * Time.deltaTime;
			if (GetComponent<AudioSource>().volume > 0.3f)
			{
				stopFade = false;
				GetComponent<AudioSource>().volume = 0.3f;
			}
		}
	}
}
