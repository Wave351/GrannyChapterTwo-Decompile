using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/soundEffects2.c (Granny: Chapter Two, IL2CPP x64).
public partial class soundEffects2
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		AudioSource component = GetComponent<AudioSource>();
		component.clip = sword;
	}

	public virtual void swordSwing()
	{
		GetComponent<AudioSource>().clip = sword;
		GetComponent<AudioSource>().Play();
	}

	public virtual void slendrinaPain()
	{
		GetComponent<AudioSource>().clip = pain;
		GetComponent<AudioSource>().Play();
	}

	public virtual void slendrinaDie()
	{
		GetComponent<AudioSource>().clip = die;
		GetComponent<AudioSource>().Play();
	}
}
