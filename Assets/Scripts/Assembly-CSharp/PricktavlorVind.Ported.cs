using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/PricktavlorVind.c (Granny: Chapter Two, IL2CPP x64).
public partial class PricktavlorVind
{
	// Chapter Two: the attic shooting targets. Each hit target stops, plays its "Dead" animation, turns its lamp green and
	// plays its hit sound. The third hit opens the door lock and stops the targets. plattorAnimStop stops all three clips
	// on Pricktavla1, as the original does.

	public virtual void tavla1()
	{
		skjutCounter += 1f;
		skjutplatta1Dead = true;
		lamp1.gameObject.GetComponent<Renderer>().material.color = new Color(0f, 1f, 0f, 1f);
		Pricktavla1.GetComponent<Animation>().Stop("Skjutplatta1");
		Pricktavla1.GetComponent<Animation>().Play("Skjutplatta1Dead");
		hitSound1.SetActive(true);
		Pricktavla1.gameObject.tag = "Untagged";
		allTargetsHit();
	}

	public virtual void tavla2()
	{
		skjutCounter += 1f;
		skjutplatta2Dead = true;
		lamp2.gameObject.GetComponent<Renderer>().material.color = new Color(0f, 1f, 0f, 1f);
		Pricktavla2.GetComponent<Animation>().Stop("Skjutplatta2");
		Pricktavla2.GetComponent<Animation>().Play("Skjutplatta2Dead");
		hitSound2.SetActive(true);
		Pricktavla2.gameObject.tag = "Untagged";
		allTargetsHit();
	}

	public virtual void tavla3()
	{
		skjutCounter += 1f;
		skjutplatta3Dead = true;
		lamp3.gameObject.GetComponent<Renderer>().material.color = new Color(0f, 1f, 0f, 1f);
		Pricktavla3.GetComponent<Animation>().Stop("Skjutplatta3");
		Pricktavla3.GetComponent<Animation>().Play("Skjutplatta3Dead");
		hitSound3.SetActive(true);
		Pricktavla3.gameObject.tag = "Untagged";
		allTargetsHit();
	}

	// The original repeats this block inline at the end of tavla1/2/3.
	private void allTargetsHit()
	{
		if (skjutCounter == 3f)
		{
			door.gameObject.tag = "innerdoorClosed";
			doorLock.gameObject.GetComponent<Animation>().Play("tavelLockOpen");
			doorUnlockSound.SetActive(true);
			spawnAmmoButton.gameObject.tag = "Untagged";
			plattorAnimStop();
		}
	}

	public virtual void plattorAnimStart()
	{
		if (!skjutplatta1Dead)
		{
			Pricktavla1.GetComponent<Animation>().Play("Skjutplatta1");
			skjutplattorSound.SetActive(true);
		}
		if (!skjutplatta2Dead)
		{
			Pricktavla2.GetComponent<Animation>().Play("Skjutplatta2");
			skjutplattorSound.SetActive(true);
		}
		if (!skjutplatta3Dead)
		{
			Pricktavla3.GetComponent<Animation>().Play("Skjutplatta3");
			skjutplattorSound.SetActive(true);
		}
	}

	public virtual void plattorAnimStop()
	{
		Pricktavla1.GetComponent<Animation>().Stop("Skjutplatta1");
		Pricktavla1.GetComponent<Animation>().Stop("Skjutplatta2");
		Pricktavla1.GetComponent<Animation>().Stop("Skjutplatta3");
		skjutplattorSound.SetActive(false);
	}
}
