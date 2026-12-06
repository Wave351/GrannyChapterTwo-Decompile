using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class SpiderBackoff
{
	// Ported from Annotated-Pseudocode/SpiderBackoff.c (Granny: Chapter Two, IL2CPP x64).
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
			((spiderControll)Spider.GetComponent(typeof(spiderControll))).spiderResetNow = false;
			((spiderControll)Spider.GetComponent(typeof(spiderControll))).spiderBackoff = true;
			((spiderControll)Spider.GetComponent(typeof(spiderControll))).foodTime = false;
			((spiderControll)Spider.GetComponent(typeof(spiderControll))).idle();
			base.gameObject.SetActive(false);
		}
	}
}
