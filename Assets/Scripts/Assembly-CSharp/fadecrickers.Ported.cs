using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Ported from Annotated-Pseudocode/fadecrickers.c (Granny: Chapter Two, IL2CPP x64).
public partial class fadecrickers
{
	// Granny 1.2 with Chapter Two\'s changed constants (checked against the pseudocode).
	public virtual IEnumerator Start()
	{
		yield return new WaitForSeconds(7f);
		startFade = true;
	}

	public virtual void Update()
	{
		if (startFade)
		{
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume + 0.2f * Time.deltaTime;
		}
	}
}
