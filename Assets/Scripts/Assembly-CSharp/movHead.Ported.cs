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

// Ported from Annotated-Pseudocode/movHead.c (Granny: Chapter Two, IL2CPP x64).
public partial class movHead
{
	// Granny 1.2 with Chapter Two's changes applied (checked against the pseudocode).
	public virtual IEnumerator Start()
	{
		head.GetComponent<Image>().sprite = headR;
		yield return new WaitForSeconds(10f);
		head.GetComponent<Image>().sprite = headL;
		yield return new WaitForSeconds(10f);
		head.GetComponent<Image>().sprite = headR;
		headMove = true;
	}

	public virtual void Update()
	{
		if (headMove)
		{
			headMove = false;
			StartCoroutine(moveHead());
		}
	}

	public virtual IEnumerator moveHead()
	{
		yield return new WaitForSeconds(10f);
		head.GetComponent<Image>().sprite = headL;
		yield return new WaitForSeconds(10f);
		head.GetComponent<Image>().sprite = headR;
		headMove = true;
	}
}
