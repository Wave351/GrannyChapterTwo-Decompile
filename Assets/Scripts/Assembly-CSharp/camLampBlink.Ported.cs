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

// Ported from Annotated-Pseudocode/camLampBlink.c (Granny: Chapter Two, IL2CPP x64).
public partial class camLampBlink
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (startBlink)
		{
			startBlink = false;
			StartCoroutine(blinking());
		}
	}

	public virtual IEnumerator blinking()
	{
		if (!soundOff)
		{
			base.gameObject.GetComponent<Renderer>().material.mainTexture = grey;
			yield return new WaitForSeconds(0.5f);
			base.gameObject.GetComponent<Renderer>().material.mainTexture = red;
			if (!soundOff)
			{
				GetComponent<AudioSource>().PlayOneShot(pipljud);
			}
			yield return new WaitForSeconds(0.5f);
			startBlink = true;
		}
		else
		{
			base.gameObject.GetComponent<Renderer>().material.mainTexture = grey;
		}
	}
}
