using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/vevarBrunnLjud.c (Granny: Chapter Two, IL2CPP x64).
public partial class vevarBrunnLjud
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		audioSource = GetComponent<AudioSource>();
	}

	public virtual void Update()
	{
		if (PlayerVevar)
		{
			if (!soundPlaying)
			{
				soundPlaying = true;
				audioSource.clip = vevLjud;
				audioSource.Play();
			}
		}
		else if (!PlayerVevar)
		{
			audioSource.Stop();
			soundPlaying = false;
		}
	}

	public virtual void vevar()
	{
		if (!PlayerVevar)
		{
			PlayerVevar = true;
			GetComponent<AudioSource>().clip = vevLjud;
			GetComponent<AudioSource>().Play();
		}
	}

	public virtual void vevarInte()
	{
		if (PlayerVevar)
		{
			PlayerVevar = false;
			GetComponent<AudioSource>().Stop();
		}
	}
}
