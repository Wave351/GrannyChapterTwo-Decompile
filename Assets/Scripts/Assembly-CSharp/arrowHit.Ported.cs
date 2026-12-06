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

// Ported from Annotated-Pseudocode/arrowHit.c (Granny: Chapter Two, IL2CPP x64).
public partial class arrowHit
{
	// Chapter Two (taser dart): sticks in Granny/Grandpa/the baby, turns on the electricity effect and drops a pickup dart
	// 3 s later. On Grandpa's bed (granpasoffa) it shocks the sleeping Grandpa ("sleepingElectric"), and 3 s later
	// swaps him for a ragdoll and calls EnemyAIGrandpa.granpaSoffaHitByArrow(). Also opens the window button and hits
	// the torture tub and pin boards. Update re-finds its references every frame. The dart stops reacting after 2 s
	// (timer).

	public virtual IEnumerator Start()
	{
		yield return new WaitForSeconds(2f);
		timer = true;
	}

	public virtual void Update()
	{
		Granny = GameObject.Find("GrannyParent");
		Granpa = GameObject.Find("GranpaParent");
		Baby = GameObject.Find("SlendrinaBaby");
		gameController = GameObject.Find("GameController");
		granpaSleepingAnim = GameObject.Find("GrannySleepingAnim");
		GranpaSoffa = GameObject.Find("GranpaOnBed");
		GranpaSoffaHitBody = GameObject.Find("GrandpaHitBody");
		snarkLjud = GameObject.Find("SnarkSound");
		zzzzzzz = GameObject.Find("Sleep_Z");
		burvindGaller = GameObject.Find("BurDoorVind");
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (timer)
		{
			yield break;
		}
		if (other.gameObject.tag == "granny" && !((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).hitByArrow && !noMoreHit)
		{
			noMoreHit = true;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).hitByArrow = true;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).babyIsShot = false;
			electricity.SetActive(true);
			stickInto(other);
			yield return new WaitForSeconds(3f);
			UnityEngine.Object.Instantiate(Taserarrow, base.transform.position, base.transform.rotation);
			UnityEngine.Object.Destroy(base.gameObject);
			yield break;
		}
		if (other.gameObject.tag == "granpa" && !((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).hitByArrow && !noMoreHit)
		{
			noMoreHit = true;
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).hitByArrow = true;
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).babyIsShot = false;
			electricity.SetActive(true);
			stickInto(other);
			yield return new WaitForSeconds(3f);
			UnityEngine.Object.Instantiate(Taserarrow, base.transform.position, base.transform.rotation);
			UnityEngine.Object.Destroy(base.gameObject);
			yield break;
		}
		if (other.gameObject.tag == "Baby" && !((EnemyAIBaby)Baby.GetComponent(typeof(EnemyAIBaby))).hitByArrow && !noMoreHit)
		{
			noMoreHit = true;
			((EnemyAIBaby)Baby.GetComponent(typeof(EnemyAIBaby))).hitByArrow = true;
			electricity.SetActive(true);
			stickInto(other);
			yield return new WaitForSeconds(3f);
			UnityEngine.Object.Instantiate(Taserarrow, base.transform.position, base.transform.rotation);
			UnityEngine.Object.Destroy(base.gameObject);
			yield break;
		}
		if (other.gameObject.tag == "granpasoffa" && !((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).hitByArrow && !noMoreHit)
		{
			noMoreHit = true;
			base.gameObject.tag = "Untagged";
			other.gameObject.tag = "Untagged";
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).hitByArrow = true;
			granpaSleepingAnim.GetComponent<Animation>().CrossFade("sleepingElectric");
			electricity.SetActive(true);
			snarkLjud.SetActive(false);
			zzzzzzz.SetActive(false);
			stickInto(other);
			StartCoroutine(grannyHitByArrow());
		}
		if (other.gameObject.tag == "shootbutton")
		{
			burvindGaller.GetComponent<Animation>().Play("GallerVindOpen");
			UnityEngine.Object.Destroy(other.gameObject);
		}
		if (other.gameObject.tag == "tortyrspak")
		{
			((tortyrtub)gameController.GetComponent(typeof(tortyrtub))).shootSpak();
		}
		else if (other.gameObject.tag == "pricktavla1")
		{
			((PricktavlorVind)gameController.GetComponent(typeof(PricktavlorVind))).tavla1();
		}
		else if (other.gameObject.tag == "pricktavla2")
		{
			((PricktavlorVind)gameController.GetComponent(typeof(PricktavlorVind))).tavla2();
		}
		else if (other.gameObject.tag == "pricktavla3")
		{
			((PricktavlorVind)gameController.GetComponent(typeof(PricktavlorVind))).tavla3();
		}
	}

	// The original inlines this in each hit branch.
	private void stickInto(Collider other)
	{
		((Rigidbody)base.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = true;
		base.transform.Translate(depth * Vector3.forward);
		base.transform.rotation = Quaternion.LookRotation(Vector3.right);
		UnityEngine.Object.Destroy(base.gameObject.GetComponent<Collider>());
		base.transform.parent = other.transform;
		((arrowHit)base.gameObject.GetComponent(typeof(arrowHit))).enabled = false;
	}

	public virtual IEnumerator grannyHitByArrow()
	{
		yield return new WaitForSeconds(3f);
		if (((playerDead)gameController.GetComponent(typeof(playerDead))).endSceneRunning)
		{
			yield break;
		}
		UnityEngine.Object.Instantiate(Taserarrow, base.transform.position, base.transform.rotation);
		UnityEngine.Object.Instantiate(grannyRagdoll, GranpaSoffa.transform.position, GranpaSoffa.transform.rotation);
		GranpaSoffaHitBody.gameObject.tag = "granpasoffa";
		GranpaSoffa.SetActive(false);
		((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).granpaSoffaHitByArrow();
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
