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

// Ported from Annotated-Pseudocode/OpenCloseDoors.c (Granny: Chapter Two, IL2CPP x64).
public partial class OpenCloseDoors
{
	// Granny 1.2's inner door as Chapter Two's house door: HouseDoor* animations, 0.6 s timers, and the two lock colliders untagged while the door moves and tagged "placedoorlock" once it is closed.

	public virtual void Start()
	{
		if (PlayerPrefs.GetInt("DiffData") == 4)
		{
			obs = GetComponent<NavMeshObstacle>();
			obs.enabled = false;
		}
	}

	public virtual void Update()
	{
		if (!DoorOpen && GetComponent<Animation>().IsPlaying("HouseDoorOpen"))
		{
			if (base.gameObject.tag == "HouseDoorLocked")
			{
				GetComponent<AudioSource>().PlayOneShot(doorUnLockedLjud);
			}
			else
			{
				GetComponent<AudioSource>().PlayOneShot(doorOpen);
			}
			DoorOpen = true;
			DoorMoving = true;
			base.gameObject.tag = "Untagged";
			Innerdoor.carving = base.enabled;
			StartCoroutine(timerDooropen());
			doorlockCollider1.gameObject.tag = "Untagged";
			doorlockCollider2.gameObject.tag = "Untagged";
		}
		if (DoorOpen && GetComponent<Animation>().IsPlaying("HouseDoorClose"))
		{
			GetComponent<AudioSource>().PlayOneShot(doorClose);
			DoorOpen = false;
			DoorMoving = true;
			base.gameObject.tag = "Untagged";
			StartCoroutine(timerDoorclosed());
			doorlockCollider1.gameObject.tag = "Untagged";
			doorlockCollider2.gameObject.tag = "Untagged";
		}
		if (!DoorOpen && GetComponent<Animation>().IsPlaying("HouseDoorLocked") && !doorLocked)
		{
			doorLocked = true;
			GetComponent<AudioSource>().PlayOneShot(doorLockedLjud);
			StartCoroutine(timerDoorlocked());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(0.6f);
		base.gameObject.tag = "innerdoorOpen";
		DoorMoving = false;
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(0.6f);
		base.gameObject.tag = "innerdoorClosed";
		Innerdoor.carving = !base.enabled;
		doorLocked = false;
		DoorMoving = false;
		doorlockCollider1.gameObject.tag = "placedoorlock";
		doorlockCollider2.gameObject.tag = "placedoorlock";
	}

	public virtual IEnumerator timerDoorlocked()
	{
		yield return new WaitForSeconds(1f);
		doorLocked = false;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (DoorMoving)
		{
			if (other.gameObject.tag == "Player")
			{
				Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), true);
			}
		}
		else if (!DoorMoving)
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), false);
		}
	}
}
