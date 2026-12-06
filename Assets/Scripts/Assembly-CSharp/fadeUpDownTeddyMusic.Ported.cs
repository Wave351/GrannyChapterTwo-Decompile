using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/fadeUpDownTeddyMusic.c (Granny: Chapter Two, IL2CPP x64).
public partial class fadeUpDownTeddyMusic
{
	// Chapter Two: chase music driven by grannyChasing/grandpaChasing with Mathf.MoveTowards fades; the caught fade
	// clears both chasing flags and playerCaught. Update inlines the three fade methods.

	public fadeUpDownTeddyMusic()
	{
		maximumVolume = 0.7f;
		fadeUpSpeed = 0.2f;
		fadeDownSpeed = 0.1f;
		playerCaughtFadeSpeed = 0.05f;
	}

	private void Awake()
	{
		audioSource = GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (playerCaught)
		{
			FadeOutWhenPlayerCaught();
		}
		else if (grannyChasing || grandpaChasing)
		{
			FadeMusicUp();
		}
		else
		{
			FadeMusicDown();
		}
	}

	private void FadeMusicUp()
	{
		if (!audioSource.isPlaying)
		{
			audioSource.volume = 0f;
			audioSource.Play();
		}
		audioSource.volume = Mathf.MoveTowards(audioSource.volume, maximumVolume, fadeUpSpeed * Time.deltaTime);
	}

	private void FadeMusicDown()
	{
		audioSource.volume = Mathf.MoveTowards(audioSource.volume, 0f, fadeDownSpeed * Time.deltaTime);
		if (!(audioSource.volume > 0f))
		{
			audioSource.volume = 0f;
			if (audioSource.isPlaying)
			{
				audioSource.Stop();
			}
		}
	}

	private void FadeOutWhenPlayerCaught()
	{
		audioSource.volume = Mathf.MoveTowards(audioSource.volume, 0f, playerCaughtFadeSpeed * Time.deltaTime);
		if (!(audioSource.volume > 0f))
		{
			audioSource.volume = 0f;
			if (audioSource.isPlaying)
			{
				audioSource.Stop();
			}
			grannyChasing = false;
			grandpaChasing = false;
			playerCaught = false;
		}
	}
}
