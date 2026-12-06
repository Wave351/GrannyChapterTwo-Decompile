using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class spiderHuntPlayer
{
	// Ported from Annotated-Pseudocode/spiderHuntPlayer.c (Granny: Chapter Two, IL2CPP x64).
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !((spiderControll)Spider.GetComponent(typeof(spiderControll))).SpiderBitePlayer)
		{
			largeTrigger.SetActive(true);
			startTrigger.SetActive(false);
		}
	}
}
