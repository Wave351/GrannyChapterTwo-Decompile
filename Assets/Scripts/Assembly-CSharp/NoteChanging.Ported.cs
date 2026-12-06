using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/NoteChanging.c (Granny: Chapter Two, IL2CPP x64).
public partial class NoteChanging
{
	private void Start()
	{
		rend = GetComponent<Renderer>();
		RandomNR = UnityEngine.Random.Range(1, 5);
		if (RandomNR == 1f)
		{
			rend.material.mainTexture = Note1;
		}
		else if (RandomNR == 2f)
		{
			rend.material.mainTexture = Note2;
		}
		else if (RandomNR == 3f)
		{
			rend.material.mainTexture = Note3;
		}
		else if (RandomNR == 4f)
		{
			rend.material.mainTexture = Note4;
		}
	}
}
