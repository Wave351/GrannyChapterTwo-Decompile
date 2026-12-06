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

// Ported from Annotated-Pseudocode/noiceObjectGrannyGranpa.c (Granny: Chapter Two, IL2CPP x64).
public partial class noiceObjectGrannyGranpa
{
	// Chapter Two: a falling object heard by both (Granny unless grannygrampsboth 2, Grandpa unless 1). Each gets a nav
	// target at their own spawn point (GrannySP/GranpaSP); then the object stops colliding and is destroyed after 5 s.

	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
		Granpa = GameObject.Find("GranpaParent");
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (!(other.gameObject.tag == "golv") && !(other.gameObject.tag == "concrete") && !(other.gameObject.tag == "balkong"))
		{
			yield break;
		}
		if (PlayerPrefs.GetInt("grannygrampsboth") != 2)
		{
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).grannyHearObject = true;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).startTimerSearch = false;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).GrannySearching = false;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).resetSafeTimer = false;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).timerSearch = 0f;
		}
		if (PlayerPrefs.GetInt("grannygrampsboth") != 1)
		{
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).grannyHearObject = true;
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).startTimerSearch = false;
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).GrannySearching = false;
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).resetSafeTimer = false;
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).timerSearch = 0f;
		}
		if ((bool)GameObject.Find("TempNavObjects(Clone)"))
		{
			GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
			UnityEngine.Object.Instantiate(spawnObject, GrannySP.transform.position, GrannySP.transform.rotation);
			yield return new WaitForSeconds(0.5f);
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
		}
		else if ((bool)GameObject.Find("TempNavObjects(Clone)Old"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
		}
		else
		{
			UnityEngine.Object.Instantiate(spawnObject, GrannySP.transform.position, GrannySP.transform.rotation);
		}
		if ((bool)GameObject.Find("TempNavObjectsGranpa(Clone)"))
		{
			GameObject.Find("TempNavObjectsGranpa(Clone)").transform.name = "TempNavObjectsGranpa(Clone)Old";
			UnityEngine.Object.Instantiate(spawnObjectGranpa, GranpaSP.transform.position, GranpaSP.transform.rotation);
			yield return new WaitForSeconds(0.5f);
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjectsGranpa(Clone)Old"));
		}
		else if ((bool)GameObject.Find("TempNavObjectsGranpa(Clone)Old"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjectsGranpa(Clone)Old"));
		}
		else
		{
			UnityEngine.Object.Instantiate(spawnObjectGranpa, GranpaSP.transform.position, GranpaSP.transform.rotation);
		}
		base.gameObject.GetComponent<BoxCollider>().enabled = false;
		((Rigidbody)base.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = true;
		StartCoroutine(destroy());
	}

	public virtual IEnumerator destroy()
	{
		yield return new WaitForSeconds(5f);
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
