using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class triggerBalkongOut
{
	// Ported from Annotated-Pseudocode/triggerBalkongOut.c (Granny: Chapter Two, IL2CPP x64). OnTriggerexit keeps its
	// original spelling, so Unity never calls it.
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((backgroundSound)SoundOut.GetComponent(typeof(backgroundSound))).fadeDown = true;
			((backgroundSound)SoundIn.GetComponent(typeof(backgroundSound))).fadeUp = true;
			inOut = true;
		}
	}

	public virtual void OnTriggerexit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((backgroundSound)SoundIn.GetComponent(typeof(backgroundSound))).fadeDown = true;
			((backgroundSound)SoundOut.GetComponent(typeof(backgroundSound))).fadeUp = true;
			inOut = false;
		}
	}
}
