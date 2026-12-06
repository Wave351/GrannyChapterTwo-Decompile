using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/UpFromLadder.c (Granny: Chapter Two, IL2CPP x64).
public partial class UpFromLadder
{
	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((PlayerclimbLadder)player.GetComponent(typeof(PlayerclimbLadder))).playerIsUp = true;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((PlayerclimbLadder)player.GetComponent(typeof(PlayerclimbLadder))).playerIsUp = false;
		}
	}
}
