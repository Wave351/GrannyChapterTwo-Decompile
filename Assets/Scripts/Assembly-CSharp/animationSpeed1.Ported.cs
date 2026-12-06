using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/animationSpeed1.c (Granny: Chapter Two, IL2CPP x64).
public partial class animationSpeed1
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		CameraAnim.GetComponent<Animation>()["EndBookCamera"].speed = 0.5f;
		CameraAnim.GetComponent<Animation>().Play("EndBookCamera");
	}

	public virtual void Update()
	{
	}
}
