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

// Ported from Annotated-Pseudocode/FallluckaTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class FallluckaTrigger
{
	public virtual void Start()
	{
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player" && !falluckaDisarmed && !falluckaInActive)
		{
			falluckaInActive = true;
			fallLucka.gameObject.GetComponent<Animation>().Play("FalluckaNer");
			audioSource.PlayOneShot(open, 1f);
			StartCoroutine(FalluckaTimer());
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		_ = other.gameObject.tag == "Player";
	}

	public virtual IEnumerator FalluckaTimer()
	{
		yield return new WaitForSeconds(8f);
		fallLucka.gameObject.GetComponent<Animation>().Play("FalluckaUpp");
		audioSource.PlayOneShot(close, 1f);
		falluckaInActive = false;
	}
}
