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

public partial class CrowControl
{
	// Ported from Annotated-Pseudocode/CrowControl.c and its CrowControl._*_d__NN.c coroutine files (Granny: Chapter Two,
	// IL2CPP x64).
	private void Start()
	{
		CrowAnimHolder = CrowAnimHolder.gameObject.GetComponent<Animator>();
		CrowAnimHolder.Play("CrowIdle");
	}

	private void Update()
	{
		if (CrowStartEat && !isFlying)
		{
			isFlying = true;
			StartCoroutine(crowStartFly());
		}
		if (playerSteal && !isAttacking && !isFlying)
		{
			isAttacking = true;
			StartCoroutine(crowProtectItem());
		}
		if (shootInBur && !crowGetShoot && !isFlying)
		{
			crowGetShoot = true;
			StartCoroutine(crowStartFlyShoot());
		}
	}

	public virtual IEnumerator crowStartFly()
	{
		if (!burdoorIsOpen)
		{
			burdoorIsOpen = true;
			BurDoor.GetComponent<Animation>().Play("BurDoorOpen");
			BurDoor.gameObject.tag = "Untagged";
		}
		Seed.SetActive(true);
		CrowBur.SetActive(false);
		CrowFlyEat.SetActive(true);
		crowGone.SetActive(false);
		CrowFlyAnim.GetComponent<Animation>().CrossFade("FlyEat");
		yield return new WaitForSeconds(1.1f);
		CrowEat.SetActive(true);
		CrowFlyEat.SetActive(false);
		yield return new WaitForSeconds(3f);
		Seed.SetActive(false);
		yield return new WaitForSeconds(2f);
		CrowEat.SetActive(false);
		CrowFlyBack.SetActive(true);
		CrowFlyAnim.GetComponent<Animation>().CrossFade("CrowFlyBack");
		yield return new WaitForSeconds(1.1f);
		CrowFlyBack.SetActive(false);
		CrowBur.SetActive(true);
		crowGone.SetActive(true);
		CrowAnimHolder.Play("CrowIdle");
		CrowStartEat = false;
		isFlying = false;
		seedPlate.gameObject.tag = "birdseedplate";
	}

	public virtual IEnumerator crowProtectItem()
	{
		CrowAnimHolder.Play("Attack");
		yield return new WaitForSeconds(1.5f);
		CrowAnimHolder.Play("CrowIdle");
		isAttacking = false;
		playerSteal = false;
		UnityEngine.Object.Instantiate(GrannyHear, GrannyHearSP.position, GrannyHearSP.rotation);
	}

	public virtual IEnumerator crowStartFlyShoot()
	{
		if (crowNotShotAgain)
		{
			GetComponent<AudioSource>().PlayOneShot(crowShootLjud, 0.7f);
			shootInBur = false;
			crowGetShoot = false;
			yield break;
		}
		crowNotShotAgain = true;
		if (!burdoorIsOpen)
		{
			burdoorIsOpen = true;
			BurDoor.GetComponent<Animation>().Play("BurDoorOpen");
			BurDoor.gameObject.tag = "Untagged";
		}
		CrowBur.SetActive(false);
		CrowFlyEat.SetActive(true);
		GetComponent<AudioSource>().PlayOneShot(crowShootLjud, 0.7f);
		CrowFlyAnim.GetComponent<Animation>().CrossFade("crowShootOut");
		yield return new WaitForSeconds(0.3f);
		CrowFlyAnim.GetComponent<Animation>().CrossFade("crowShootIn");
		CrowFlyEat.SetActive(false);
		CrowFlyBack.SetActive(true);
		yield return new WaitForSeconds(0.3f);
		CrowFlyBack.SetActive(false);
		CrowBur.SetActive(true);
		CrowAnimHolder.Play("CrowIdle");
		shootInBur = false;
		crowGetShoot = false;
	}
}
