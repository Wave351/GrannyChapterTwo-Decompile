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
using UnityStandardAssets.Characters.FirstPerson;

// Ported from Annotated-Pseudocode/MonsterTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class MonsterTrigger
{
	// Chapter Two: falling into the well. The player slows to walk speed 1 and counts as caught by both; 2.3 s later the head
	// and camera reset, the eaten animation plays and the monster rises at the player's x/z (y -10.513) and attacks.

	private void Start()
	{
	}

	private void Update()
	{
		if (!playerCaught && playerEaten)
		{
			playerCaught = true;
			StartCoroutine(readyToEat());
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			crouchButtonParent.SetActive(false);
			((FirstPersonController_Egen)Player.GetComponent(typeof(FirstPersonController_Egen))).m_WalkSpeed = 1f;
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerGetCaught = true;
			((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).playerGetCaught = true;
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).monsterGetPlayer = true;
			((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).monsterGetPlayer = true;
			if (!waterSplash)
			{
				waterSplash = true;
				((soundEffects)soundEffects.GetComponent(typeof(soundEffects))).landInWater();
			}
			playerEaten = true;
		}
	}

	public virtual IEnumerator readyToEat()
	{
		playerCaught = false;
		playerEaten = false;
		yield return new WaitForSeconds(2.3f);
		PlayerHead.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		playerCam.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		((global::playerCaught)Player.GetComponent(typeof(global::playerCaught))).monsterTakePlayer = true;
		((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerGetCaught = true;
		((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).playerGetCaught = true;
		PlayerHead.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		playerCam.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		playerLookMonster.GetComponent<Animation>().Play("playerEaten");
		playerLookMonster.GetComponent<Animation>()["playerEaten"].speed = 1f;
		monster.transform.position = new Vector3(PlayerPosition.transform.position.x, -10.513f, PlayerPosition.transform.position.z);
		monster.SetActive(true);
		monsterSound.SetActive(true);
		monsterAnim.GetComponent<Animation>().Play("attack");
		waterSplash = false;
	}
}
