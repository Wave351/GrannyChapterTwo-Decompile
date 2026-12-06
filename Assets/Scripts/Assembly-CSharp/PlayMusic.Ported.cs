using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/PlayMusic.c (Granny: Chapter Two, IL2CPP x64).
public partial class PlayMusic
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		GetComponent<AudioSource>().Play();
	}

	public virtual void fadeUp()
	{
		GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume + 0.2f * Time.deltaTime;
	}

	public virtual void fadeDown()
	{
		GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - 0.2f * Time.deltaTime;
	}

	public virtual void stopAudio()
	{
		GetComponent<AudioSource>().Stop();
	}
}
