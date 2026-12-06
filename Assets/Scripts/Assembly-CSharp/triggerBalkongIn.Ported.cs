using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class triggerBalkongIn
{
	// Ported from Annotated-Pseudocode/triggerBalkongIn.c (Granny: Chapter Two, IL2CPP x64).
	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((backgroundSound)SoundIn.GetComponent(typeof(backgroundSound))).fadeDown = true;
			((backgroundSound)SoundOut.GetComponent(typeof(backgroundSound))).fadeUp = true;
		}
	}
}
