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

// Ported from Annotated-Pseudocode/carbumberTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class carbumberTrigger
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((Rigidbody)base.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
			base.transform.parent = null;
			StartCoroutine(destroy());
		}
	}

	public virtual IEnumerator destroy()
	{
		yield return new WaitForSeconds(30f);
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
