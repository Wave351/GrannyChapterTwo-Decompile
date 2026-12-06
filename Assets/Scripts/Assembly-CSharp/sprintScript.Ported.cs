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

// Ported from Annotated-Pseudocode/sprintScript.c (Granny: Chapter Two, IL2CPP x64).
public partial class sprintScript
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (GetComponent<Animation>().IsPlaying("sprintAnim") && !sprintGone)
		{
			sprintGone = true;
			StartCoroutine(sprintTimer());
		}
	}

	public virtual IEnumerator sprintTimer()
	{
		yield return new WaitForSeconds(1f);
		((Rigidbody)GetComponent(typeof(Rigidbody))).isKinematic = false;
		sparcle1.SetActive(false);
		yield return new WaitForSeconds(5f);
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
