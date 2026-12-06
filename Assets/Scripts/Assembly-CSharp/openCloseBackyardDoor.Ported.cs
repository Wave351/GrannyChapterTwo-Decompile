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

// Ported from Annotated-Pseudocode/openCloseBackyardDoor.c (Granny: Chapter Two, IL2CPP x64).
public partial class openCloseBackyardDoor
{
	// Chapter Two: the backyard house door (0.6 s, innerdoorOpen/innerdoorClosed). No NavMeshObstacle on DiffData 4
	// (Practice). The baby opens it when it walks into the closed, still door.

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
			GetComponent<AudioSource>().PlayOneShot(doorOpen);
			DoorOpen = true;
			DoorMoving = true;
			base.gameObject.tag = "Untagged";
			Innerdoor.carving = base.enabled;
			StartCoroutine(timerDooropen());
		}
		if (DoorOpen && GetComponent<Animation>().IsPlaying("HouseDoorClose"))
		{
			GetComponent<AudioSource>().PlayOneShot(doorClose);
			DoorOpen = false;
			DoorMoving = true;
			base.gameObject.tag = "Untagged";
			StartCoroutine(timerDoorclosed());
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
		DoorMoving = false;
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
		if (other.gameObject.tag == "Baby" && !DoorMoving && !DoorOpen)
		{
			animHolder.GetComponent<Animation>().Play("HouseDoorOpen");
		}
	}
}
