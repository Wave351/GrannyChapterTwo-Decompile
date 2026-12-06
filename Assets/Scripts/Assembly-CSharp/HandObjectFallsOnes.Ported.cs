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

// Ported from Annotated-Pseudocode/HandObjectFallsOnes.c (Granny: Chapter Two, IL2CPP x64).
public partial class HandObjectFallsOnes
{
	// Chapter Two: the older HandObjectFalls. A mat silences the object; golv/concrete/balkong alert Granny (unless only
	// Grandpa plays) and play the clip each time (noicePlayed is checked but never set). golvVind/walls only play the clip.
	// "resetfloor" moves ParentObject to ObjectResetPoint, "objectresetfloor" to ObjectResetPointMonster.

	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
		objectResetPos = GameObject.Find("ObjectResetPoint").transform;
		objectResetPosMonster = GameObject.Find("ObjectResetPointMonster").transform;
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "matta")
		{
			noSound = true;
		}
		if ((other.gameObject.tag == "golv" || other.gameObject.tag == "concrete" || other.gameObject.tag == "balkong") && !noSound && !noicePlayed)
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") != 2)
			{
				((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).grannyHearObject = true;
				((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).startTimerSearch = false;
				((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).GrannySearching = false;
				((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).resetSafeTimer = false;
				((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).timerSearch = 0f;
			}
			GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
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
		}
		if (other.gameObject.tag == "golvVind" || other.gameObject.tag == "walls")
		{
			if (!noSound)
			{
				GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
			}
		}
		else if (!(other.gameObject.tag == "Player"))
		{
			if (other.gameObject.tag == "resetfloor")
			{
				ParentObject.transform.position = objectResetPos.position;
			}
			else if (other.gameObject.tag == "objectresetfloor")
			{
				ParentObject.transform.position = objectResetPosMonster.position;
			}
		}
	}
}
