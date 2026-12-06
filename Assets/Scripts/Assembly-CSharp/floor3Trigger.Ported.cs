using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/floor3Trigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class floor3Trigger
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((checkMapFloor)gameController.GetComponent(typeof(checkMapFloor))).playerFloor3 = true;
			((checkMapFloor)gameController.GetComponent(typeof(checkMapFloor))).playerFloor1 = false;
			((checkMapFloor)gameController.GetComponent(typeof(checkMapFloor))).playerFloor2 = false;
		}
	}
}
