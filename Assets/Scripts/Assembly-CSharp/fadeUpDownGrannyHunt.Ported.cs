using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/fadeUpDownGrannyHunt.c (Granny: Chapter Two, IL2CPP x64).
public partial class fadeUpDownGrannyHunt
{
	// Chapter Two: chase music for Granny and Grandpa. startFade means "ready to fade up": it is set once the music has
	// faded out and cleared once it reaches 0.35. While it plays, the in-game music holders fade down and back up after.

	public virtual void Update()
	{
		if (playerCaught)
		{
			musicOn = false;
			float speed = grannySmackPlayer ? 0.2f : 0.05f;
			((fadeIngameMusic)musicHolder.GetComponent(typeof(fadeIngameMusic))).fadeDown = false;
			((fadeIngameMusic)musicHolderNM.GetComponent(typeof(fadeIngameMusic))).fadeDown = false;
			((fadeIngameMusic)musicHolder.GetComponent(typeof(fadeIngameMusic))).fadeUp = true;
			((fadeIngameMusic)musicHolderNM.GetComponent(typeof(fadeIngameMusic))).fadeUp = true;
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - Time.deltaTime * speed;
			if (GetComponent<AudioSource>().volume == 0f)
			{
				startFade = false;
				GetComponent<AudioSource>().volume = 0f;
				GetComponent<AudioSource>().Stop();
				playerCaught = false;
				if (grannySmackPlayer)
				{
					grannySmackPlayer = false;
				}
			}
			return;
		}
		if (!grannyHunting && !grandpaHunting)
		{
			if (startFade)
			{
				return;
			}
			startMusic = false;
			((fadeIngameMusic)musicHolder.GetComponent(typeof(fadeIngameMusic))).fadeUp = true;
			((fadeIngameMusic)musicHolderNM.GetComponent(typeof(fadeIngameMusic))).fadeUp = true;
			((fadeIngameMusic)musicHolder.GetComponent(typeof(fadeIngameMusic))).fadeDown = false;
			((fadeIngameMusic)musicHolderNM.GetComponent(typeof(fadeIngameMusic))).fadeDown = false;
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - Time.deltaTime * 0.12f;
			if (GetComponent<AudioSource>().volume == 0f)
			{
				startFade = true;
				GetComponent<AudioSource>().volume = 0f;
				GetComponent<AudioSource>().Stop();
				playerCaught = false;
				grannyDead = false;
			}
			return;
		}
		if (!startFade)
		{
			return;
		}
		((fadeIngameMusic)musicHolder.GetComponent(typeof(fadeIngameMusic))).fadeUp = false;
		((fadeIngameMusic)musicHolderNM.GetComponent(typeof(fadeIngameMusic))).fadeUp = false;
		((fadeIngameMusic)musicHolder.GetComponent(typeof(fadeIngameMusic))).fadeDown = true;
		((fadeIngameMusic)musicHolderNM.GetComponent(typeof(fadeIngameMusic))).fadeDown = true;
		GetComponent<AudioSource>().volume = Time.deltaTime * 0.2f + GetComponent<AudioSource>().volume;
		if (GetComponent<AudioSource>().volume >= 0.35f)
		{
			startFade = false;
			GetComponent<AudioSource>().volume = 0.35f;
		}
		if (!startMusic)
		{
			startMusic = true;
			GetComponent<AudioSource>().Play();
		}
	}
}
