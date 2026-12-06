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

public partial class GrannyBreak
{
	// Ported from Annotated-Pseudocode/GrannyBreak.c (Granny: Chapter Two, IL2CPP x64).
	public virtual IEnumerator Start()
	{
		gameController = GameObject.Find("GameController");
		if (PlayerPrefs.GetInt("DiffData") == 3)
		{
			yield return new WaitForSeconds(15f);
		}
		else
		{
			yield return new WaitForSeconds(fadeStartTime);
		}
		startBrake();
		StartCoroutine(Destroytimer());
	}

	public virtual void startBrake()
	{
		if (!haveBreaked)
		{
			haveBreaked = true;
			BreakApart();
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "golv" && !haveBreaked)
		{
			haveBreaked = true;
			BreakApart();
		}
	}

	// startBrake and OnTriggerEnter repeat this sequence inline in the original.
	private void BreakApart()
	{
		top.transform.GetComponent<MeshCollider>().convex = true;
		((Rigidbody)top.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
		((Rigidbody)head.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
		((Rigidbody)leftArm.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
		((Rigidbody)RightArm.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
		top.transform.parent = null;
		head.transform.parent = null;
		leftArm.transform.parent = null;
		RightArm.transform.parent = null;
		GetComponent<AudioSource>().PlayOneShot(crashLjud);
	}

	public virtual IEnumerator Destroytimer()
	{
		yield return new WaitForSeconds(5f);
		((grannyRestart)gameController.GetComponent(typeof(grannyRestart))).setTime();
		((grannyRestart)gameController.GetComponent(typeof(grannyRestart))).startTimer = true;
		UnityEngine.Object.Destroy(parent);
		UnityEngine.Object.Destroy(top);
		UnityEngine.Object.Destroy(head);
		UnityEngine.Object.Destroy(leftArm);
		UnityEngine.Object.Destroy(RightArm);
	}
}
