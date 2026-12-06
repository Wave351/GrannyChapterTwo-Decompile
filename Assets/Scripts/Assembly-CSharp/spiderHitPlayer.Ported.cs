using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/spiderHitPlayer.c (Granny: Chapter Two, IL2CPP x64).
public partial class spiderHitPlayer
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void Update()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((spiderControll)Spider.GetComponent(typeof(spiderControll))).huntPlayer = false;
			((spiderControll)Spider.GetComponent(typeof(spiderControll))).playerDead();
			((playerCaught)Player.GetComponent(typeof(playerCaught))).spiderBitePlayer = true;
		}
	}
}
