using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/disableText.c (Granny: Chapter Two, IL2CPP x64).
public partial class disableText
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((openDoors)ScriptHolder.GetComponent(typeof(openDoors))).noText = true;
		}
	}
}
