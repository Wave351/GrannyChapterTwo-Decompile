using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/destroyBats.c (Granny: Chapter Two, IL2CPP x64).
public partial class destroyBats
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		timer = 2f;
	}

	public virtual void Update()
	{
		if (bats.activeSelf)
		{
			timer -= Time.deltaTime;
		}
		if (timer < 0f)
		{
			timer = 2f;
			bats.SetActive(false);
		}
	}
}
