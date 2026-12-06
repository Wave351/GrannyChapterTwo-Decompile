using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/enableDisableCarve.c (Granny: Chapter Two, IL2CPP x64).
public partial class enableDisableCarve
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		Innerdoor = GetComponent<NavMeshObstacle>();
	}

	public virtual void Update()
	{
		if (doorOpenCarve)
		{
			Innerdoor.carving = base.enabled;
		}
		else if (!doorOpenCarve)
		{
			Innerdoor.carving = !base.enabled;
		}
	}
}
