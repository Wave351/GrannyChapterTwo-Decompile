using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/soundEffectsMenu.c (Granny: Chapter Two, IL2CPP x64).
public partial class soundEffectsMenu
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		Time.timeScale = 1f;
		AudioListener.pause = false;
		AudioListener.volume = 1f;
	}

	public virtual void buttonClick()
	{
		GetComponent<AudioSource>().PlayOneShot(knappLjud);
	}
}
