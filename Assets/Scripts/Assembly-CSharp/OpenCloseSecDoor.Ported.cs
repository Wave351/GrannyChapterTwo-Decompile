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

// Ported from Annotated-Pseudocode/OpenCloseSecDoor.c (Granny: Chapter Two, IL2CPP x64).
public partial class OpenCloseSecDoor
{
	// Chapter Two: secret/house door that can be locked. Opening a locked door ("innerdoorLocked") plays the unlock sound;
	// "HouseDoorLocked" plays the locked sound once a second. Door-lock colliders are "Untagged" while it moves and
	// "placedoorlock" once it is shut; closing restores tagName. No NavMeshObstacle on DiffData 4.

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
			if (base.gameObject.tag == "innerdoorLocked")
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
		yield return new WaitForSeconds(1f);
		base.gameObject.tag = "innerdoorOpen";
		DoorMoving = false;
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(1f);
		base.gameObject.tag = tagName;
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
		if (!DoorMoving)
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), false);
		}
		else if (other.gameObject.tag == "Player")
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), true);
		}
	}
}
