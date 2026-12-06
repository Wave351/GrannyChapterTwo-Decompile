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

// Ported from Annotated-Pseudocode/explodeTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class explodeTrigger
{
	// Chapter Two: the explosion hits Granny, Grandpa (also on his sofa), the baby and the player; each hit starts
	// noMoreExplosion (1 s, then grannyHit and the sound trigger off). Also knocks loose the Tavla* boards and plays
	// the monster scream on MonsterTrigger. Start disables the trigger after 1 s.

	public virtual IEnumerator Start()
	{
		Granny = GameObject.Find("GrannyParent");
		Granpa = GameObject.Find("GranpaParent");
		Player = GameObject.Find("Player");
		Baby = GameObject.Find("SlendrinaBaby");
		gameController = GameObject.Find("GameController");
		shotGunHolder = GameObject.Find("GunRay_MainCamera");
		yield return new WaitForSeconds(1f);
		grannyHit = true;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (grannyHit)
		{
			return;
		}
		if (other.gameObject.tag == "granny" && !((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).playerGetCaught)
		{
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).hitByGun = true;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).babyIsShot = false;
			StartCoroutine(noMoreExplosion());
		}
		// The original checks Granny's playerGetCaught here too.
		if (other.gameObject.tag == "granpa" && !((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).playerGetCaught)
		{
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).hitByGun = true;
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).babyIsShot = false;
			StartCoroutine(noMoreExplosion());
		}
		if (other.gameObject.tag == "granpasoffa")
		{
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).hitByGun = true;
			((shootGun)shotGunHolder.GetComponent(typeof(shootGun))).grannyHitByGun();
			StartCoroutine(noMoreExplosion());
		}
		if (other.gameObject.tag == "Baby")
		{
			((EnemyAIBaby)Baby.GetComponent(typeof(EnemyAIBaby))).hitByGun = true;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).babyIsShot = true;
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).babyIsShot = true;
			StartCoroutine(noMoreExplosion());
		}
		if (other.gameObject.tag == "Player")
		{
			((playerCaught)Player.GetComponent(typeof(playerCaught))).explodingPlayer = true;
			// The original calls the stuckTimer() coroutine method without StartCoroutine (vtable slot 8, result
			// discarded), so it does nothing; kept as in the original.
			((playerInBeartrap)gameController.GetComponent(typeof(playerInBeartrap))).stuckTimer();
			StartCoroutine(noMoreExplosion());
		}
		if (other.gameObject.name == "MonsterTrigger")
		{
			GetComponent<AudioSource>().PlayOneShot(Monsterscream);
		}
		string n = other.gameObject.name;
		if (n == "TavlaTVroom" || n == "TavlaTVroom(Clone)")
		{
			((Rigidbody)other.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
		}
		if (other.gameObject.name == "TavlaTrappRoom" || other.gameObject.name == "TavlaTrappRoom(Clone)")
		{
			((Rigidbody)other.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
		}
		if (other.gameObject.name == "TavlaTrappa" || other.gameObject.name == "TavlaTrappa(Clone)")
		{
			((Rigidbody)other.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
		}
		if (other.gameObject.name == "TavlaToa" || other.gameObject.name == "TavlaToa(Clone)")
		{
			((Rigidbody)other.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
		}
		if (other.gameObject.name == "TavlaPL2" || other.gameObject.name == "TavlaPL2(Clone)")
		{
			((Rigidbody)other.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
		}
	}

	public virtual IEnumerator noMoreExplosion()
	{
		yield return new WaitForSeconds(1f);
		grannyHit = true;
		soundTrigger.SetActive(false);
	}
}
