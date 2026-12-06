using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/climbLadder.c (Granny: Chapter Two, IL2CPP x64).
public partial class climbLadder
{
	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((PlayerclimbLadder)player.GetComponent(typeof(PlayerclimbLadder))).playerclimbing = true;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((PlayerclimbLadder)player.GetComponent(typeof(PlayerclimbLadder))).playerclimbing = false;
			((PlayerclimbLadder)player.GetComponent(typeof(PlayerclimbLadder))).seeLadder = false;
		}
	}
}
