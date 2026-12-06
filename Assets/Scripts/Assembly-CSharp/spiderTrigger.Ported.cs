using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/spiderTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class spiderTrigger
{
	// Chapter Two: OnTriggerEnter starts the hunt; leaving the trigger while the spider is out (not biting, not in the
	// nest) stops it, sets spiderResetNow and shows spiderbackOfPoint.

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !((spiderControll)Spider.GetComponent(typeof(spiderControll))).SpiderBitePlayer)
		{
			((spiderControll)Spider.GetComponent(typeof(spiderControll))).huntPlayer = true;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player" && !((spiderControll)Spider.GetComponent(typeof(spiderControll))).SpiderBitePlayer && !((spiderControll)Spider.GetComponent(typeof(spiderControll))).spiderInNest)
		{
			((spiderControll)Spider.GetComponent(typeof(spiderControll))).huntPlayer = false;
			((spiderControll)Spider.GetComponent(typeof(spiderControll))).spiderResetNow = true;
			spiderbackOfPoint.SetActive(true);
		}
	}
}
