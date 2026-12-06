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

// Ported from Annotated-Pseudocode/PlayerFallerIhop.c (Granny: Chapter Two, IL2CPP x64).
public partial class PlayerFallerIhop
{
	// Chapter Two: the player falling in (once) is pinned at this trigger's x/z at height 14.69954, counts as bitten by the
	// baby for Granny, Grandpa and playerCaught for 7.3 s, then the trigger turns itself off.

	private void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !ljudSpelats)
		{
			player.transform.position = new Vector3(base.transform.position.x, 14.69954f, base.transform.position.z);
			((playerCaught)player.GetComponent(typeof(playerCaught))).BabyBitePlayer = true;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).babyBitePlayer = true;
			((EnemyAIGrandpa)Grandpa.GetComponent(typeof(EnemyAIGrandpa))).babyBitePlayer = true;
			ljudSpelats = true;
			GetComponent<AudioSource>().PlayOneShot(plaskljud);
			StartCoroutine(ljudlength());
		}
	}

	public virtual IEnumerator ljudlength()
	{
		yield return new WaitForSeconds(7.3f);
		((playerCaught)player.GetComponent(typeof(playerCaught))).BabyBitePlayer = false;
		((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).babyBitePlayer = false;
		((EnemyAIGrandpa)Grandpa.GetComponent(typeof(EnemyAIGrandpa))).babyBitePlayer = false;
		base.gameObject.SetActive(false);
	}
}
