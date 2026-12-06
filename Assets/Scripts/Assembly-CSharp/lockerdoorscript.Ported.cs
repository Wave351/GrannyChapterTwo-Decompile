using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/lockerdoorscript.c (Granny: Chapter Two, IL2CPP x64).
public partial class lockerdoorscript
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Update()
	{
		if (!doorOpen && GetComponent<Animation>().IsPlaying("LockerDoorOpen"))
		{
			doorOpen = true;
			base.gameObject.tag = "Untagged";
		}
		if (doorOpen && GetComponent<Animation>().IsPlaying("LockerDoorClose"))
		{
			doorOpen = false;
		}
	}
}
