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

// Ported from Annotated-Pseudocode/triggerForestSound.c (Granny: Chapter Two, IL2CPP x64).
public partial class triggerForestSound
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			soundHolder.SetActive(true);
			StartCoroutine(soundTimer());
		}
	}

	public virtual IEnumerator soundTimer()
	{
		yield return new WaitForSeconds(30f);
		soundHolder.SetActive(false);
	}
}
