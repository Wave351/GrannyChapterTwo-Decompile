using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/maniacScream.c (Granny: Chapter Two, IL2CPP x64).
public partial class maniacScream
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		AudioSource component = GetComponent<AudioSource>();
	}

	public virtual void Update()
	{
	}

	public virtual void maniacSeePlayer()
	{
		GetComponent<AudioSource>().clip = seePlayerSound;
		GetComponent<AudioSource>().Play();
	}

	public virtual void swordHit()
	{
		AudioSource.PlayClipAtPoint(hitSword, base.transform.position);
	}

	public virtual void ManiacScream()
	{
		AudioSource.PlayClipAtPoint(scream, base.transform.position);
	}
}
