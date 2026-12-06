using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/RandomDunkPlace.c (Granny: Chapter Two, IL2CPP x64).
public partial class RandomDunkPlace
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		number = UnityEngine.Random.Range(1, 5);
		if (number == 1)
		{
			dunkPlace1.SetActive(true);
		}
		else if (number == 2)
		{
			dunkPlace2.SetActive(true);
		}
		else if (number == 3)
		{
			dunkPlace3.SetActive(true);
		}
		else if (number == 4)
		{
			dunkPlace4.SetActive(true);
		}
	}
}
