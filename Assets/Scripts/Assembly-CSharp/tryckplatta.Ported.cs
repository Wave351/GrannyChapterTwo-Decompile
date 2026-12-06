using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/tryckplatta.c (Granny: Chapter Two, IL2CPP x64).
public partial class tryckplatta
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Update()
	{
		if (ironKlumpOnPlace)
		{
			((doorSlide)slideDoor.GetComponent(typeof(doorSlide))).plattaTryck = true;
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !ironKlumpOnPlace)
		{
			((doorSlide)slideDoor.GetComponent(typeof(doorSlide))).plattaTryck = true;
			((haveObjects)standOnPlatta.GetComponent(typeof(haveObjects))).playerStandOnPlatta = true;
			AudioSource.PlayClipAtPoint(tryckplattaLjud, base.transform.position);
			((doorSlide)soundHolder.GetComponent(typeof(doorSlide))).StartSound();
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player" && !ironKlumpOnPlace)
		{
			((doorSlide)slideDoor.GetComponent(typeof(doorSlide))).plattaTryck = false;
			((haveObjects)standOnPlatta.GetComponent(typeof(haveObjects))).playerStandOnPlatta = false;
			((doorSlide)soundHolder.GetComponent(typeof(doorSlide))).StartSound();
		}
	}
}
