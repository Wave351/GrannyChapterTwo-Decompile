using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ChristmasScript.c (Granny: Chapter Two, IL2CPP x64).
public partial class ChristmasScript
{
	private void Start()
	{
		ChristmasHolder = GameObject.Find("ItsTimeForChristmas");
		if (((ItsTimeForChristmas)ChristmasHolder.GetComponent(typeof(ItsTimeForChristmas))).itIsChristmas)
		{
			itsChristmas = true;
		}
		if (itsChristmas)
		{
			for (int i = 0; i < christmasStuff.Length; i++)
			{
				christmasStuff[i].SetActive(true);
			}
		}
	}
}
