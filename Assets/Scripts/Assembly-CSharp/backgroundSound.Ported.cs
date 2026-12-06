using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/backgroundSound.c (Granny: Chapter Two, IL2CPP x64).
public partial class backgroundSound
{
	// Granny 1.2 with Chapter Two\'s changed constants (checked against the pseudocode).
	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (fadeUp)
		{
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume + Time.deltaTime * 0.3f;
			if (GetComponent<AudioSource>().volume > 0.4f)
			{
				fadeUp = false;
				GetComponent<AudioSource>().volume = 0.4f;
			}
		}
		if (fadeDown)
		{
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - Time.deltaTime * 0.3f;
			if (GetComponent<AudioSource>().volume == 0f)
			{
				fadeDown = false;
				GetComponent<AudioSource>().volume = 0f;
			}
		}
		if (fadeUp)
		{
			fadeDown = false;
		}
		else if (fadeDown)
		{
			fadeUp = false;
		}
	}

	public virtual void buttonClick()
	{
		GetComponent<AudioSource>().PlayOneShot(knappLjud);
	}
}
