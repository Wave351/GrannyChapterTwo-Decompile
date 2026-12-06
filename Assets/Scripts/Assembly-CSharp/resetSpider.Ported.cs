using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/resetSpider.c (Granny: Chapter Two, IL2CPP x64).
public partial class resetSpider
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
		if (other.gameObject.tag == "Spider")
		{
			((spiderControll)Spider.GetComponent(typeof(spiderControll))).spiderInNest = true;
			((spiderControll)Spider.GetComponent(typeof(spiderControll))).spiderResetNow = false;
			((spiderControll)Spider.GetComponent(typeof(spiderControll))).foodTime = false;
			((spiderControll)Spider.GetComponent(typeof(spiderControll))).idle();
			SpiderTrigger1.SetActive(true);
			SpiderTrigger2.SetActive(false);
		}
	}
}
