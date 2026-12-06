using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/RandomKofotPlace.c (Granny: Chapter Two, IL2CPP x64).
public partial class RandomKofotPlace
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		number = UnityEngine.Random.Range(1, 4);
		if (number == 1)
		{
			kofotPlace1.SetActive(true);
		}
		else if (number == 2)
		{
			kofotPlace2.SetActive(true);
		}
		else if (number == 3)
		{
			kofotPlace3.SetActive(true);
		}
	}
}
