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

// Ported from Annotated-Pseudocode/motorhuvLoss.c (Granny: Chapter Two, IL2CPP x64).
public partial class motorhuvLoss
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "car" && !MotorhuvLoss)
		{
			MotorhuvLoss = true;
			motorhuv.transform.parent = null;
			((Rigidbody)motorhuv.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
			motorhuv.gameObject.tag = "Untagged";
			yield return new WaitForSeconds(8f);
			UnityEngine.Object.Destroy(motorhuv);
		}
	}
}
