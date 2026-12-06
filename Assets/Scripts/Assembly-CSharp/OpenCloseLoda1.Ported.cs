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

// Ported from Annotated-Pseudocode/OpenCloseLoda1.c (Granny: Chapter Two, IL2CPP x64).
public partial class OpenCloseLoda1
{
	// Granny 1.2's drawer with Chapter Two's names, plus Start ignoring collisions between the drawer and the player.

	public virtual void Start()
	{
		Physics.IgnoreCollision(player.GetComponent<Collider>(), GetComponent<Collider>());
	}

	public virtual void Update()
	{
		if (!DoorOpen && GetComponent<Animation>().IsPlaying("drawerOpen"))
		{
			GetComponent<AudioSource>().PlayOneShot(LodaUt);
			DoorOpen = true;
			base.gameObject.tag = "Untagged";
			StartCoroutine(timerDooropen());
		}
		if (DoorOpen && GetComponent<Animation>().IsPlaying("drawerClose"))
		{
			GetComponent<AudioSource>().PlayOneShot(LodaIn);
			DoorOpen = false;
			base.gameObject.tag = "Untagged";
			StartCoroutine(timerDoorclosed());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(0.5f);
		base.gameObject.tag = "draweropen";
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(0.5f);
		base.gameObject.tag = "drawerclosed";
	}
}
