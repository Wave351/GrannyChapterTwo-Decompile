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

// Ported from Annotated-Pseudocode/openCloseIronlady.c (Granny: Chapter Two, IL2CPP x64).
public partial class openCloseIronlady
{
	// Chapter Two: the iron maiden's two doors (horizontal H, vertical V). Opening hides that door's blocker; closing shows it
	// and plays the sound. Both hide the blockers again 0.5 s later. "HDopen" calls playOpenSound() without StartCoroutine,
	// as the original does (confirmed in disasm), so that coroutine never runs there and DoorMoving stays set.

	private void Start()
	{
	}

	private void Update()
	{
		if (DoorMoving)
		{
			return;
		}
		if (GetComponent<Animation>().IsPlaying("HDopen"))
		{
			playOpenSound();
			doorH.SetActive(false);
			DoorMoving = true;
			StartCoroutine(timerDoorMoving());
		}
		if (GetComponent<Animation>().IsPlaying("HDclose"))
		{
			doorH.SetActive(true);
			DoorMoving = true;
			StartCoroutine(playOpenSound());
			StartCoroutine(timerDoorMoving());
		}
		if (GetComponent<Animation>().IsPlaying("VDopen"))
		{
			doorV.SetActive(false);
			DoorMoving = true;
			StartCoroutine(timerDoorMoving());
		}
		if (GetComponent<Animation>().IsPlaying("VDclose"))
		{
			doorV.SetActive(true);
			DoorMoving = true;
			StartCoroutine(playOpenSound());
			StartCoroutine(timerDoorMoving());
		}
	}

	public virtual IEnumerator timerDoorMoving()
	{
		yield return new WaitForSeconds(0.5f);
		doorH.SetActive(false);
		doorV.SetActive(false);
	}

	public virtual IEnumerator playOpenSound()
	{
		if (!soundPlay)
		{
			soundPlay = true;
			GetComponent<AudioSource>().PlayOneShot(doorOpenClose);
		}
		yield return new WaitForSeconds(3f);
		DoorMoving = false;
		soundPlay = false;
	}
}
