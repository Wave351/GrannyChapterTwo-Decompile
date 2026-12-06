using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/maniacBreath.c (Granny: Chapter Two, IL2CPP x64).
public partial class maniacBreath
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		AudioSource component = GetComponent<AudioSource>();
		GetComponent<AudioSource>().Play();
		component.clip = breathSlow;
	}

	public virtual void stopAudio()
	{
	}

	public virtual void maniacBreathSlow()
	{
		GetComponent<AudioSource>().clip = breathSlow;
		GetComponent<AudioSource>().Play();
	}

	public virtual void maniacBreathFast()
	{
		GetComponent<AudioSource>().clip = breathFast;
		GetComponent<AudioSource>().Play();
	}

	public virtual void maniachurt()
	{
		GetComponent<AudioSource>().clip = hurt;
		GetComponent<AudioSource>().Play();
	}

	public virtual void maniafreezed()
	{
		GetComponent<AudioSource>().clip = freezed;
		GetComponent<AudioSource>().Play();
	}
}
