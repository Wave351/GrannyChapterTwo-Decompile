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

// Ported from Annotated-Pseudocode/NoiceObjectGranpa.c (Granny: Chapter Two, IL2CPP x64).
public partial class NoiceObjectGranpa
{
	// Chapter Two: noiceObjectFalls for Grandpa ("golv" only, TempNavObjectsGranpa). destroy() is started only when no new
	// nav target was handed over (the original's branches; no isKinematic change).

	public virtual void Start()
	{
		Granpa = GameObject.Find("GranpaParent");
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (!(other.gameObject.tag == "golv"))
		{
			yield break;
		}
		((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).grannyHearObject = true;
		((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).startTimerSearch = false;
		((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).GrannySearching = false;
		((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).resetSafeTimer = false;
		((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).timerSearch = 0f;
		if ((bool)GameObject.Find("TempNavObjectsGranpa(Clone)"))
		{
			GameObject.Find("TempNavObjectsGranpa(Clone)").transform.name = "TempNavObjectsGranpa(Clone)Old";
			UnityEngine.Object.Instantiate(spawnObject, base.transform.position, base.transform.rotation);
			yield return new WaitForSeconds(0.5f);
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjectsGranpa(Clone)Old"));
		}
		else if ((bool)GameObject.Find("TempNavObjectsGranpa(Clone)Old"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjectsGranpa(Clone)Old"));
			StartCoroutine(destroy());
		}
		else
		{
			UnityEngine.Object.Instantiate(spawnObject, base.transform.position, base.transform.rotation);
			StartCoroutine(destroy());
		}
	}

	public virtual IEnumerator destroy()
	{
		yield return new WaitForSeconds(5f);
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
