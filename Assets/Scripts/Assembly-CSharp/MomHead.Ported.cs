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

// Ported from Annotated-Pseudocode/MomHead.c (Granny: Chapter Two, IL2CPP x64).
public partial class MomHead
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (faceReady && !faceNot)
		{
			faceReady = false;
			momFaceScare.SetActive(true);
			StartCoroutine(faceScare());
		}
	}

	public virtual IEnumerator faceScare()
	{
		yield return new WaitForSeconds(0.1f);
		momFaceScare.SetActive(false);
		faceNot = true;
	}
}
