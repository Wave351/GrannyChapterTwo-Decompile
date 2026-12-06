using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/TeleportMonster.c (Granny: Chapter Two, IL2CPP x64).
public partial class TeleportMonster
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !((AIfollow)monster.GetComponent(typeof(AIfollow))).seePlayer)
		{
			monster.SetActive(false);
			monster.transform.position = teleportPoint.position;
			monster.SetActive(true);
		}
	}
}
