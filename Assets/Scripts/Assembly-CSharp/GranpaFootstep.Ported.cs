using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/GranpaFootstep.c (Granny: Chapter Two, IL2CPP x64).
public partial class GranpaFootstep
{
	// Chapter Two: silent in Practice (DiffData 4) and Granny-only (grannygrampsboth 1).

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
	}

	public virtual void step()
	{
		if (PlayerPrefs.GetInt("DiffData") != 4 && PlayerPrefs.GetInt("grannygrampsboth") != 1)
		{
			AudioClip[] clips = walkGrus ? footstepGrusGranpa : footstepGranpa;
			int num = UnityEngine.Random.Range(0, clips.Length);
			GetComponent<AudioSource>().PlayOneShot(clips[num]);
		}
	}
}
