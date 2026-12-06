using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/disableKinematic.c (Granny: Chapter Two, IL2CPP x64).
public partial class disableKinematic
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !done)
		{
			done = true;
			((Rigidbody)base.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
			GetComponent<AudioSource>().PlayOneShot(sound);
		}
	}
}
