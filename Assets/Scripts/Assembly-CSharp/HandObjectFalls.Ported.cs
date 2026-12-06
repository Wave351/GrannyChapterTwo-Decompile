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

// Ported from Annotated-Pseudocode/HandObjectFalls.c (Granny: Chapter Two, IL2CPP x64).
public partial class HandObjectFalls
{
	// Chapter Two: a mat ("matta") silences the object; golv/concrete/balkong make the noise once (noicePlayed,
	// later hits only replay the clip). Granny hears it unless only Grandpa is enabled (grannygrampsboth 2).
	// golvVind/walls/outsideTak just play the clip; reset floors hand the object to LostItemResetManager.

	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
		GameObject gameController = GameObject.Find("GameController");
		if (gameController != null)
		{
			lostItemResetManager = gameController.GetComponent<LostItemResetManager>();
		}
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "matta")
		{
			noSound = true;
		}
		if (other.gameObject.tag == "golv" || other.gameObject.tag == "concrete" || other.gameObject.tag == "balkong")
		{
			if (!noSound)
			{
				if (!noicePlayed)
				{
					noicePlayed = true;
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
				else
				{
					GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
				}
			}
		}
		if (other.gameObject.tag == "golvVind" || other.gameObject.tag == "walls" || other.gameObject.tag == "outsideTak")
		{
			if (!noSound)
			{
				GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
			}
		}
		else if (!(other.gameObject.tag == "Player") && (other.gameObject.CompareTag("resetfloor") || other.gameObject.CompareTag("objectresetfloor")) && lostItemResetManager != null)
		{
			lostItemResetManager.ResetLostItem(ParentObject);
		}
	}
}
