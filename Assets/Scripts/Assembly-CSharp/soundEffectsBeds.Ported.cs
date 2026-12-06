using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/soundEffectsBeds.c (Granny: Chapter Two, IL2CPP x64).
public partial class soundEffectsBeds
{
	// Chapter Two plays the clip at the bed's position instead of through its AudioSource.
	public virtual void Start()
	{
	}

	public virtual void playerCaught()
	{
		AudioSource.PlayClipAtPoint(PCaught, base.transform.position);
	}
}
