using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/GrannySounds.c (Granny: Chapter Two, IL2CPP x64).
public partial class GrannySounds
{
	public virtual void Start()
	{
	}

	public virtual void startGrannySound()
	{
		AudioSource audioSource = GetComponent<AudioSource>();
		audioSource.resource = Talk[UnityEngine.Random.Range(0, Talk.Length)];
		GetComponent<AudioSource>().Play();
	}

	public virtual void grannySkrattar()
	{
		AudioSource audioSource = GetComponent<AudioSource>();
		audioSource.resource = See[UnityEngine.Random.Range(0, See.Length)];
		GetComponent<AudioSource>().Play();
	}
}
