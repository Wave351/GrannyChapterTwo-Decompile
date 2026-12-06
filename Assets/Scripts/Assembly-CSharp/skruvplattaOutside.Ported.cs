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

// Ported from Annotated-Pseudocode/skruvplattaOutside.c (Granny: Chapter Two, IL2CPP x64).
public partial class skruvplattaOutside
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (skruv1 && skruv2 && skruv3 && skruv4 && !skruvBorta)
		{
			skruvBorta = true;
			StartCoroutine(plattaFaller());
		}
	}

	public virtual IEnumerator plattaFaller()
	{
		yield return new WaitForSeconds(1f);
		((Rigidbody)base.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
	}

	public virtual IEnumerator Screw1Bort()
	{
		yield return new WaitForSeconds(0.8f);
		UnityEngine.Object.Destroy(Screw1);
	}

	public virtual IEnumerator Screw2Bort()
	{
		yield return new WaitForSeconds(0.8f);
		UnityEngine.Object.Destroy(Screw2);
	}

	public virtual IEnumerator Screw3Bort()
	{
		yield return new WaitForSeconds(0.8f);
		UnityEngine.Object.Destroy(Screw3);
	}

	public virtual IEnumerator Screw4Bort()
	{
		yield return new WaitForSeconds(0.8f);
		UnityEngine.Object.Destroy(Screw4);
	}
}
