using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/LastPlayerSighting.c (Granny: Chapter Two, IL2CPP x64).
public partial class LastPlayerSighting
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public LastPlayerSighting()
	{
		position = new Vector3(1000f, 1000f, 1000f);
		resetPosition = new Vector3(1000f, 1000f, 1000f);
		lightHighIntensity = 0.25f;
		fadeSpeed = 7f;
		musicFadeSpeed = 1f;
	}

	public virtual void Awake()
	{
	}

	public virtual void Update()
	{
		SwitchAlarms();
		MusicFading();
	}

	public virtual void SwitchAlarms()
	{
		float num = 0f;
		if (position != resetPosition)
		{
			num = lightLowIntensity;
		}
		else
		{
			num = lightHighIntensity;
		}
	}

	public virtual void MusicFading()
	{
		if (!(position != resetPosition))
		{
		}
	}
}
