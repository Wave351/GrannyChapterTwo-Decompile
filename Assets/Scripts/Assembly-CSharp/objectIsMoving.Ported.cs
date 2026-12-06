using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/objectIsMoving.c (Granny: Chapter Two, IL2CPP x64).
public partial class objectIsMoving
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.name == "ByroLoda")
		{
			base.transform.parent = other.transform;
		}
		else if (other.gameObject.name == "Loda")
		{
			base.transform.parent = other.transform;
		}
	}
}
