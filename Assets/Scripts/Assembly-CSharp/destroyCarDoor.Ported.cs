using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/destroyCarDoor.c (Granny: Chapter Two, IL2CPP x64).
public partial class destroyCarDoor
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public destroyCarDoor()
	{
		brokenCardoorTimer = 20f;
	}

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (destroyBrokenCardorr)
		{
			brokenCardoorTimer -= Time.deltaTime;
			if (brokenCardoorTimer <= 0f)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}
}
