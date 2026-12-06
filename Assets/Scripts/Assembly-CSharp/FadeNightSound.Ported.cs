using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/FadeNightSound.c (Granny: Chapter Two, IL2CPP x64).
public partial class FadeNightSound
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		gameStart = true;
	}

	public virtual void Update()
	{
		if (soundHigh && GetComponent<AudioSource>().volume < 0.4f)
		{
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume + 0.4f * Time.deltaTime;
			if (GetComponent<AudioSource>().volume > 0.4f)
			{
				soundHigh = false;
				GetComponent<AudioSource>().volume = 0.4f;
			}
		}
		if (soundLow && GetComponent<AudioSource>().volume <= 0.4f)
		{
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - 0.4f * Time.deltaTime;
			if (GetComponent<AudioSource>().volume < 0.15f)
			{
				soundLow = false;
				GetComponent<AudioSource>().volume = 0.15f;
			}
		}
		if (soundLow)
		{
			soundHigh = false;
		}
		if (soundHigh)
		{
			soundLow = false;
		}
		if (gameStart)
		{
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume + 0.05f * Time.deltaTime;
			if (GetComponent<AudioSource>().volume >= 0.4f)
			{
				gameStart = false;
				GetComponent<AudioSource>().volume = 0.4f;
			}
		}
	}

	public virtual void fadeUp()
	{
		soundHigh = true;
	}

	public virtual void fadeDown()
	{
		soundLow = true;
	}

	public virtual void stopAudio()
	{
		GetComponent<AudioSource>().Stop();
	}
}
