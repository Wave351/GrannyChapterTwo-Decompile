using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Ported from Annotated-Pseudocode/organicBeartrap.c (Granny: Chapter Two, IL2CPP x64).
public partial class organicBeartrap
{
	private void Start()
	{
		StartCoroutine(StartAnim());
	}

	private IEnumerator StartAnim()
	{
		yield return new WaitForSeconds(2f);
		base.gameObject.GetComponent<Animation>().Play("BeartrapLive");
	}

	public virtual void Update()
	{
		if (((BearTrap)base.gameObject.GetComponent(typeof(BearTrap))).beartrapOn)
		{
			base.gameObject.GetComponent<Animation>().Stop("BeartrapLive");
		}
	}
}
