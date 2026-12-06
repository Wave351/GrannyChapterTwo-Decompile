using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ButtonClicks.c (Granny: Chapter Two, IL2CPP x64).
public partial class ButtonClicks
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void clickButton()
	{
		GetComponent<AudioSource>().PlayOneShot(buttonclick);
	}

	public virtual void beartrap()
	{
		GetComponent<AudioSource>().PlayOneShot(bearTrap);
	}
}
