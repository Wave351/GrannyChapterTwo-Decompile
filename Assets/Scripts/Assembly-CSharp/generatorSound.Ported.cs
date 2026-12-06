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

// Ported from Annotated-Pseudocode/generatorSound.c (Granny: Chapter Two, IL2CPP x64).
public partial class generatorSound
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void startGen()
	{
		GetComponent<AudioSource>().PlayOneShot(generatorStart);
		StartCoroutine(genTimer());
	}

	public virtual void runGen()
	{
		GetComponent<AudioSource>().Play();
	}

	public virtual IEnumerator genTimer()
	{
		yield return new WaitForSeconds(2f);
		runGen();
	}
}
