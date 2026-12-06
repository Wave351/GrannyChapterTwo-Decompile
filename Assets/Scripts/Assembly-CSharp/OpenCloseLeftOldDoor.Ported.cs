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

// Ported from Annotated-Pseudocode/OpenCloseLeftOldDoor.c (Granny: Chapter Two, IL2CPP x64).
public partial class OpenCloseLeftOldDoor
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (!DoorOpen && GetComponent<Animation>().IsPlaying("InnerdoorLeftOpen"))
		{
			DoorOpen = true;
			base.gameObject.tag = "Untagged";
			((enableDisableCarve)doorStop.GetComponent(typeof(enableDisableCarve))).doorOpenCarve = true;
			GetComponent<Collider>().enabled = false;
			StartCoroutine(timerDooropen());
		}
		if (DoorOpen && GetComponent<Animation>().IsPlaying("InnerdoorLeftClose"))
		{
			DoorOpen = false;
			base.gameObject.tag = "Untagged";
			((enableDisableCarve)doorStop.GetComponent(typeof(enableDisableCarve))).doorOpenCarve = false;
			GetComponent<Collider>().enabled = false;
			StartCoroutine(timerDoorclosed());
		}
		if (DoorBlocked)
		{
			base.gameObject.tag = "doorLockedNoKey";
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(2f);
		base.gameObject.tag = "doorLeftOpen";
		GetComponent<Collider>().enabled = true;
	}

	public virtual IEnumerator timerDoorclosed()
	{
		if (!DoorBlocked)
		{
			yield return new WaitForSeconds(2f);
			base.gameObject.tag = "doorLeftClosed";
			GetComponent<Collider>().enabled = true;
		}
		else
		{
			yield return new WaitForSeconds(1f);
			GetComponent<Collider>().enabled = true;
		}
	}
}
