using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class remoteLocktrigger
{
	// Ported from Annotated-Pseudocode/remoteLocktrigger.c (Granny: Chapter Two, IL2CPP x64).
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			playerNearDoorLock = true;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			playerNearDoorLock = false;
		}
	}
}
