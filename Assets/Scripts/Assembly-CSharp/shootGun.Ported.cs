using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;

// Ported from Annotated-Pseudocode/shootGun.c (Granny: Chapter Two, IL2CPP x64).
public partial class shootGun
{
	// Chapter Two: 25 m shotgun ray from SeeRay1. Ammo comes from checkShotgun.HowMuchAmmo (the last shell unloads it).
	// A noise prefab spawns at noiceDP on every shot. Hits: Granny/Grandpa (hitByGun), Grandpa's sofa
	// (grannyHitByGun: ragdoll on the sofa plus a "gone" text), the window button, bear traps, gas cans
	// (explode once), the torture tub, the baby, the three pin boards (PricktavlorVind.tavla1-3) and objectresetfloor
	// (monster sound in the water).

	public shootGun()
	{
		power = 500;
	}

	public virtual void Update()
	{
		if (Input.GetMouseButtonDown(0) && !((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).menuEnabled)
		{
			shooting = true;
		}
		RaycastHit hitInfo = default(RaycastHit);
		Vector3 vector = SeeRay1.transform.TransformDirection(Vector3.forward);
		readyToShootAgain = false;
		if (!shooting)
		{
			return;
		}
		shooting = false;
		if (!readyToShoot)
		{
			return;
		}
		shotgunAnim.GetComponent<Animation>().Play("Shoot");
		playerShootAnim.GetComponent<Animation>().Play("shootGun");
		((checkShotgun)gameController.GetComponent(typeof(checkShotgun))).HowMuchAmmo = ((checkShotgun)gameController.GetComponent(typeof(checkShotgun))).HowMuchAmmo - 1f;
		if (((checkShotgun)gameController.GetComponent(typeof(checkShotgun))).HowMuchAmmo < 1f)
		{
			shootButton.SetActive(false);
			readyToShoot = false;
			((checkShotgun)gameController.GetComponent(typeof(checkShotgun))).Loaded = false;
			shotgunAnim.GetComponent<Animation>().Play("ShootEmpty");
			((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).GunShootOpen();
		}
		else
		{
			((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).GunShoot();
		}
		UnityEngine.Object.Instantiate(grannyHearSound, noiceDP.transform.position, noiceDP.transform.rotation);
		if (!Physics.Raycast(SeeRay1.transform.position, vector, out hitInfo, 25f))
		{
			return;
		}
		if ((bool)hitInfo.rigidbody)
		{
			hitInfo.rigidbody.AddForceAtPosition(vector * power, hitInfo.point);
		}
		if (hitInfo.collider.gameObject.tag == "granny")
		{
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).hitByGun = true;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).babyIsShot = false;
		}
		else if (hitInfo.collider.gameObject.tag == "granpa")
		{
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).hitByGun = true;
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).babyIsShot = false;
		}
		else if (hitInfo.collider.gameObject.tag == "granpasoffa")
		{
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).hitByGun = true;
			grannyHitByGun();
		}
		else if (hitInfo.collider.gameObject.tag == "shootbutton")
		{
			burVindOpen.GetComponent<Animation>().Play("GallerVindOpen");
			UnityEngine.Object.Destroy(hitInfo.collider.gameObject);
		}
		else if (hitInfo.collider.gameObject.tag == "beartrap")
		{
			((BearTrap)hitInfo.collider.gameObject.GetComponent(typeof(BearTrap))).beartrapShot = true;
		}
		else if (hitInfo.collider.gameObject.tag == "gascan")
		{
			if (!shootingOnGascan)
			{
				shootingOnGascan = true;
				((explode)hitInfo.collider.gameObject.GetComponent(typeof(explode))).explodeNow();
			}
		}
		else if (hitInfo.collider.gameObject.tag == "tortyrspak")
		{
			((tortyrtub)gameController.GetComponent(typeof(tortyrtub))).shootSpak();
		}
		else if (hitInfo.collider.gameObject.tag == "Baby")
		{
			((EnemyAIBaby)Baby.GetComponent(typeof(EnemyAIBaby))).hitByGun = true;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).babyIsShot = true;
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).babyIsShot = true;
		}
		else if (hitInfo.collider.gameObject.tag == "pricktavla1")
		{
			((PricktavlorVind)gameController.GetComponent(typeof(PricktavlorVind))).tavla1();
		}
		else if (hitInfo.collider.gameObject.tag == "pricktavla2")
		{
			((PricktavlorVind)gameController.GetComponent(typeof(PricktavlorVind))).tavla2();
		}
		else if (hitInfo.collider.gameObject.tag == "pricktavla3")
		{
			((PricktavlorVind)gameController.GetComponent(typeof(PricktavlorVind))).tavla3();
		}
		else if (hitInfo.collider.gameObject.tag == "objectresetfloor")
		{
			monsterSoundWater.SetActive(true);
		}
	}

	public virtual void grannyHitByGun()
	{
		if (((playerDead)gameController.GetComponent(typeof(playerDead))).endSceneRunning)
		{
			return;
		}
		UnityEngine.Object.Instantiate(grannyForceRagdoll, GranpaSoffa.transform.position, GranpaSoffa.transform.rotation);
		GranpaSoffa.SetActive(false);
		if (PlayerPrefs.GetInt("DiffData") == 0)
		{
			((GrannyGoneText)grannyGoneNormalShotText.GetComponent(typeof(GrannyGoneText))).textOnOff = true;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 1)
		{
			((GrannyGoneText)grannyGoneEasyShotText.GetComponent(typeof(GrannyGoneText))).textOnOff = true;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 2)
		{
			((GrannyGoneText)grannyGoneHardShotText.GetComponent(typeof(GrannyGoneText))).textOnOff = true;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 3 || PlayerPrefs.GetInt("DiffData") == 5)
		{
			((GrannyGoneText)grannyGoneExtremeShotText.GetComponent(typeof(GrannyGoneText))).textOnOff = true;
		}
	}
}
