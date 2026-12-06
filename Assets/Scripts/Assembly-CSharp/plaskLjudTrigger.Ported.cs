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

// Ported from Annotated-Pseudocode/plaskLjudTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class plaskLjudTrigger
{
	private void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !ljudSpelats)
		{
			ljudSpelats = true;
			GetComponent<AudioSource>().PlayOneShot(plaskljud);
			StartCoroutine(ljudlength());
		}
	}

	public virtual IEnumerator ljudlength()
	{
		yield return new WaitForSeconds(1f);
		ljudSpelats = false;
		base.gameObject.SetActive(false);
	}
}
