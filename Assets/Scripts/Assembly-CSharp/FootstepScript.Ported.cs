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

// Ported from Annotated-Pseudocode/FootstepScript.c (Granny: Chapter Two, IL2CPP x64).
public partial class FootstepScript
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public FootstepScript()
	{
		step = true;
		startWalking = true;
		audioStepLengthWalk = 0.45f;
	}

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (startWalking && !step)
		{
			step = true;
			StartCoroutine(Playerwalk());
		}
	}

	public virtual void walk()
	{
		startWalking = true;
	}

	public virtual IEnumerator Playerwalk()
	{
		if (step)
		{
			step = false;
			GetComponent<AudioSource>().clip = footstepConcrete[UnityEngine.Random.Range(0, footstepConcrete.Length)];
			GetComponent<AudioSource>().volume = 1f;
			GetComponent<AudioSource>().Play();
			yield return new WaitForSeconds(audioStepLengthWalk);
			step = true;
		}
	}

	public virtual void stopwalk()
	{
		startWalking = false;
		step = false;
		GetComponent<AudioSource>().Stop();
	}
}
