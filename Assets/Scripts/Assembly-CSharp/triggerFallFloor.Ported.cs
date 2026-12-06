using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/triggerFallFloor.c (Granny: Chapter Two, IL2CPP x64).
public partial class triggerFallFloor
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((Rigidbody)bit1.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
			((Rigidbody)bit2.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
			((Rigidbody)bit3.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
			((Rigidbody)bit4.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
			((placePlanka)placePlankTrigger.GetComponent(typeof(placePlanka))).holeOpen = true;
			((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).playerFallFloor();
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
