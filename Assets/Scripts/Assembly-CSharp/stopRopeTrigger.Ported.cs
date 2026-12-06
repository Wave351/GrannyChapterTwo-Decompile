using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/stopRopeTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class stopRopeTrigger
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "stoprope")
		{
			((playerVevar)vevaHolder.GetComponent(typeof(playerVevar))).noMoreVev = true;
			((playerVevar)vevaHolder.GetComponent(typeof(playerVevar))).playerHoldButton = false;
			vev.gameObject.tag = "Untagged";
			vevButton.SetActive(false);
			((vevarBrunnLjud)brunnsLjud.GetComponent(typeof(vevarBrunnLjud))).PlayerVevar = false;
		}
	}
}
