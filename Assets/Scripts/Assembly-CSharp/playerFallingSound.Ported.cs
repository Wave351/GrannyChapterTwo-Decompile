using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/playerFallingSound.c (Granny: Chapter Two, IL2CPP x64).
public partial class playerFallingSound
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Update()
	{
		if (!soundPlaying)
		{
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - 2f * Time.deltaTime;
		}
		if (soundPlaying && fadingSound)
		{
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume + 2.2f * Time.deltaTime;
			if (GetComponent<AudioSource>().volume >= 1f)
			{
				fadingSound = false;
			}
		}
	}

	public virtual void playerFalling()
	{
		if (!soundPlaying)
		{
			GetComponent<AudioSource>().clip = fallWindSound;
			GetComponent<AudioSource>().Play();
			soundPlaying = true;
			fadingSound = true;
		}
	}

	public virtual void playerFallingNot()
	{
		if (soundPlaying)
		{
			soundPlaying = false;
		}
	}
}
