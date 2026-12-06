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

// Ported from Annotated-Pseudocode/MonsterTriggerBackyard.c (Granny: Chapter Two, IL2CPP x64).
public partial class MonsterTriggerBackyard
{
	// Chapter Two: the backyard pond. Like MonsterTrigger, but the monster rises 0.3 s after the player falls in (y 4.767)
	// and the mouse look is reset. Granny or Grandpa walking through it makes the monster splash at them for 3.3 s.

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
		if (GrannyGranpaPass || playerFaceMonster)
		{
			return;
		}
		if (other.gameObject.tag == "granny")
		{
			StartCoroutine(grannyPass());
			GrannyGranpaPass = true;
		}
		if (other.gameObject.tag == "granpa")
		{
			StartCoroutine(granpaPass());
			GrannyGranpaPass = true;
		}
	}

	public virtual IEnumerator grannyPass()
	{
		yield return new WaitForSeconds(0.3f);
		monster.transform.position = new Vector3(GrannyPosition.transform.position.x, 4.767f, GrannyPosition.transform.position.z);
		monster.SetActive(true);
		monsterAnim.GetComponent<Animation>().Play("Splash");
		monsterSplashSound.SetActive(true);
		yield return new WaitForSeconds(3.3f);
		GrannyGranpaPass = false;
		if (!playerFaceMonster && !((global::playerCaught)Player.GetComponent(typeof(global::playerCaught))).monsterTakePlayer)
		{
			monster.SetActive(false);
		}
	}

	public virtual IEnumerator granpaPass()
	{
		yield return new WaitForSeconds(0.3f);
		monster.transform.position = new Vector3(GranpaPosition.transform.position.x, 4.767f, GranpaPosition.transform.position.z);
		monster.SetActive(true);
		monsterAnim.GetComponent<Animation>().Play("Splash");
		monsterSplashSound.SetActive(true);
		yield return new WaitForSeconds(3.3f);
		GrannyGranpaPass = false;
		if (!playerFaceMonster && !((global::playerCaught)Player.GetComponent(typeof(global::playerCaught))).monsterTakePlayer)
		{
			monster.SetActive(false);
		}
	}

	public virtual IEnumerator readyToEat()
	{
		playerCaught = false;
		playerEaten = false;
		yield return new WaitForSeconds(0.3f);
		((global::playerCaught)Player.GetComponent(typeof(global::playerCaught))).monsterTakePlayer = true;
		((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerGetCaught = true;
		((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).playerGetCaught = true;
		PlayerHead.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		playerCam.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		((FirstPersonController_Egen)Player.GetComponent(typeof(FirstPersonController_Egen))).resetMouse();
		playerLookMonster.GetComponent<Animation>().Play("playerEaten");
		playerLookMonster.GetComponent<Animation>()["playerEaten"].speed = 1f;
		monster.transform.position = new Vector3(PlayerPosition.transform.position.x, 4.767f, PlayerPosition.transform.position.z);
		monster.SetActive(true);
		monsterSound.SetActive(true);
		monsterAnim.GetComponent<Animation>().Play("attack");
		waterSplash = false;
	}
}
