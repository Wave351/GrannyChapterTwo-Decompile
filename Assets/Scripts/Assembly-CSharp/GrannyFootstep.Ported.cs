using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/GrannyFootstep.c (Granny: Chapter Two, IL2CPP x64).
public partial class GrannyFootstep
{
	// Granny 1.2 with Chapter Two's changes applied (checked against the pseudocode).
	public virtual void Start()
	{
	}

	public virtual void Update()
	{
	}

	public virtual void step()
	{
		if (PlayerPrefs.GetInt("DiffData") == 4 || PlayerPrefs.GetInt("grannygrampsboth") == 2)
		{
			return;
		}
		if (!walkGrus)
		{
			int num = UnityEngine.Random.Range(0, footstepGranny.Length);
			GetComponent<AudioSource>().PlayOneShot(footstepGranny[num]);
		}
		else if (walkGrus)
		{
			int num2 = UnityEngine.Random.Range(0, footstepGrusGranny.Length);
			GetComponent<AudioSource>().PlayOneShot(footstepGrusGranny[num2]);
		}
	}
}
