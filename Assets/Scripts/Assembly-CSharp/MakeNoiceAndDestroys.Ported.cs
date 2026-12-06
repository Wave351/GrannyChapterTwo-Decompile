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

public partial class MakeNoiceAndDestroys
{
	// Ported from Annotated-Pseudocode/MakeNoiceAndDestroys.c (Granny: Chapter Two, IL2CPP x64). Same alert pattern as
	// ChristmasTreeFalls, then the object stops colliding and its trigger is switched off.
	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if ((!(other.gameObject.tag == "golv") && !(other.gameObject.tag == "concrete") && !(other.gameObject.tag == "balkong")) || noicePlayed)
		{
			yield break;
		}
		noicePlayed = true;
		GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
		if (PlayerPrefs.GetInt("grannygrampsboth") != 2)
		{
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).grannyHearObject = true;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).startTimerSearch = false;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).GrannySearching = false;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).resetSafeTimer = false;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).timerSearch = 0f;
		}
		if ((bool)GameObject.Find("TempNavObjects(Clone)"))
		{
			GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
			UnityEngine.Object.Instantiate(spawnObject, base.transform.position, base.transform.rotation);
			yield return new WaitForSeconds(0.5f);
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
		}
		else if ((bool)GameObject.Find("TempNavObjects(Clone)Old"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
		}
		else
		{
			UnityEngine.Object.Instantiate(spawnObject, base.transform.position, base.transform.rotation);
		}
		ParentObject.GetComponent<BoxCollider>().enabled = false;
		((Rigidbody)ParentObject.GetComponent(typeof(Rigidbody))).isKinematic = true;
		yield return new WaitForSeconds(5f);
		trigger.SetActive(false);
	}
}
