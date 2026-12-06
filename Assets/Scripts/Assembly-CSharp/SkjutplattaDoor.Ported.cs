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

public partial class SkjutplattaDoor
{
	// Ported from Annotated-Pseudocode/SkjutplattaDoor.c (Granny: Chapter Two, IL2CPP x64).
	private void Start()
	{
	}

	private void Update()
	{
		if (doorUnlocked)
		{
			doorUnlocked = false;
			steelDoor.gameObject.tag = "innerdoorClosed";
			lockDel1.gameObject.GetComponent<Animation>().Play("skjutPlatta");
			lockDel2.gameObject.GetComponent<Animation>().Play("skjutPlattaDel1");
			GetComponent<AudioSource>().PlayOneShot(unlockLjud);
			StartCoroutine(ljudlength());
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "arrow" && !doorUnlockedArrow)
		{
			doorUnlockedArrow = true;
			steelDoor.gameObject.tag = "innerdoorClosed";
			lockDel1.gameObject.GetComponent<Animation>().Play("skjutPlatta");
			lockDel2.gameObject.GetComponent<Animation>().Play("skjutPlattaDel1");
			GetComponent<AudioSource>().PlayOneShot(unlockLjud);
			StartCoroutine(ljudlength());
		}
	}

	public virtual IEnumerator ljudlength()
	{
		yield return new WaitForSeconds(1f);
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
