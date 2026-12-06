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

// Ported from Annotated-Pseudocode/playerCaughtUnderBed.c (Granny: Chapter Two, IL2CPP x64).
public partial class playerCaughtUnderBed
{
	// Chapter Two: the end of a day when the player is caught hiding under a bed. 1.7 s, then the hunt/teddy music is
	// marked caught and the screen fades to black (0.2 s); 2 s later soundHolder2 fades down and the baby's electric death
	// rewinds; 3 s later the shot death rewinds, the bed cameras/buttons are reset and the player is put back (taken,
	// inventory rechecked, Granny/Grandpa ragdolls flagged to their restart scripts); after 0.1 s everything is reset like
	// endDay (per "grannygrampsboth"), cleanUp/newDay run, resetDays is called and the bear traps are removed.

	private void resetBeds()
	{
		if (bedCam1Holder.activeSelf)
		{
			bedCam1.GetComponent<bedEyes>().lookAtGranny = false;
			bedCam1.GetComponent<bedEyes>().lookAtGranpa = false;
			bedCam1.transform.localEulerAngles = new Vector3(0f, -90f, 0f);
			bedCam1Holder.SetActive(false);
		}
		if (bedCam2Holder.activeSelf)
		{
			bedCam2.GetComponent<bedEyes2>().lookAtGranny = false;
			bedCam2.GetComponent<bedEyes2>().lookAtGranpa = false;
			bedCam2.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
			bedCam2Holder.SetActive(false);
		}
		if (bedCam3Holder.activeSelf)
		{
			bedCam3.GetComponent<bedEyes3>().lookAtGranny = false;
			bedCam3.GetComponent<bedEyes3>().lookAtGranpa = false;
			bedCam3.transform.localEulerAngles = new Vector3(0f, 270f, 0f);
			bedCam3Holder.SetActive(false);
		}
		if (bedCam4Holder.activeSelf)
		{
			bedCam4.GetComponent<bedEyes4>().lookAtGranny = false;
			bedCam4.GetComponent<bedEyes4>().lookAtGranpa = false;
			bedCam4.transform.localEulerAngles = new Vector3(0f, 270f, 0f);
			bedCam4Holder.SetActive(false);
		}
		if (bedButton1.activeSelf)
		{
			bedButton1.GetComponent<bedButton>().PlayerHiding = false;
			bedButton1.SetActive(false);
		}
		if (bedButton2.activeSelf)
		{
			bedButton2.GetComponent<bedButton2>().PlayerHiding = false;
			bedButton2.SetActive(false);
		}
		if (bedButton3.activeSelf)
		{
			bedButton3.GetComponent<bedButton3>().PlayerHiding = false;
			bedButton3.SetActive(false);
		}
		if (bedButton4.activeSelf)
		{
			bedButton4.GetComponent<bedButton4>().PlayerHiding = false;
			bedButton4.SetActive(false);
		}
	}

	public virtual IEnumerator EndDayUnderBed()
	{
		mittPrick.SetActive(false);
		((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).babyIsShot = false;
		((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).babyIsShot = false;
		yield return new WaitForSeconds(1.7f);
		((fadeUpDownGrannyHunt)grannyHuntMusicHolder.GetComponent(typeof(fadeUpDownGrannyHunt))).playerCaught = true;
		((fadeUpDownGrannyHunt)grannyHuntMusicHolderNightmare.GetComponent(typeof(fadeUpDownGrannyHunt))).playerCaught = true;
		((fadeUpDownTeddyMusic)teddyMusicHolder.GetComponent(typeof(fadeUpDownTeddyMusic))).playerCaught = true;
		((fadeUpDownTeddyMusic)teddyMusicHolder.GetComponent(typeof(fadeUpDownTeddyMusic))).grandpaChasing = false;
		((fadeUpDownTeddyMusic)teddyMusicHolder.GetComponent(typeof(fadeUpDownTeddyMusic))).grannyChasing = false;
		blackScreenTexture.CrossFadeAlpha(1f, 0.2f, false);
		yield return new WaitForSeconds(2f);
		((backgroundSound)soundHolder2.GetComponent(typeof(backgroundSound))).fadeDown = true;
		babyAnim.GetComponent<Animation>().Play("deadelec");
		babyAnim.GetComponent<Animation>()["deadelec"].speed = -50f;
		yield return new WaitForSeconds(3f);
		babyAnim.GetComponent<Animation>().Play("deadshot");
		babyAnim.GetComponent<Animation>()["deadshot"].speed = -50f;
		allBedButtons.SetActive(true);
		resetBeds();
		Player.SetActive(true);
		((openDoors)DoorHolder.GetComponent(typeof(openDoors))).playerTaken = true;
		((PickUp)PickUpHolder.GetComponent(typeof(PickUp))).playerTaken = true;
		((InventoryController)gameController.GetComponent(typeof(InventoryController))).CheckInventory();
		if (((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).ragdollSpawn)
		{
			((granpaRestart)gameController.GetComponent(typeof(granpaRestart))).playerDead = true;
		}
		if (((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).ragdollSpawn)
		{
			((grannyRestart)gameController.GetComponent(typeof(grannyRestart))).playerDead = true;
		}
		playerCam.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		Player.transform.localEulerAngles = new Vector3(0f, -180f, 0f);
		((FirstPersonController_Egen)Player.GetComponent(typeof(FirstPersonController_Egen))).resetMouse();
		((PickUp)PickUpHolder.GetComponent(typeof(PickUp))).dropObject = true;
		yield return new WaitForSeconds(0.1f);
		((openDoors)DoorHolder.GetComponent(typeof(openDoors))).playerTaken = false;
		((PickUp)PickUpHolder.GetComponent(typeof(PickUp))).playerTaken = false;
		((Footsteps)playerCam.GetComponent(typeof(Footsteps))).playerCrouching = false;
		playerHead.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		Player.SetActive(false);
		PlayerFlashlight.SetActive(false);
		dropButtonHolder.SetActive(true);
		shootButtonHolder.SetActive(true);
		shootStunButtonHolder.SetActive(true);
		dropButton.SetActive(false);
		playerInBedCam.SetActive(true);
		Player.transform.position = PlayerStartPos.position;
		Player.transform.rotation = PlayerStartPos.rotation;
		int who = PlayerPrefs.GetInt("grannygrampsboth");
		if (who == 0 || who == 1)
		{
			Granny.SetActive(false);
			Granny.transform.position = GrannyStartPos.position;
			Granny.SetActive(true);
		}
		if (who == 0 || who == 2)
		{
			Granpa.SetActive(false);
			Granpa.transform.position = GranpaStartPos.position;
			Granpa.SetActive(true);
		}
		crouchButton.SetActive(false);
		allBedButtons.SetActive(true);
		resetBeds();
		EnemyAIGranny granny = (EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny));
		granny.playerGetCaught = false;
		granny.attackingPlayer = false;
		granny.huntPlayer = false;
		granny.enabled = false;
		granny.grannyLookUnderBed = false;
		granny.hidingUnderBed1 = false;
		granny.hidingUnderBed2 = false;
		granny.hidingUnderBed3 = false;
		granny.hidingUnderBed4 = false;
		granny.playerHidingUnderBed = false;
		granny.playerInHole = false;
		granny.granpaGetPlayer = false;
		granny.monsterGetPlayer = false;
		granny.grannyHearObject = false;
		granny.waypointStop = false;
		granny.timer = 20f;
		granny.seePlayerTimer = false;
		granny.resetSafeTimer = false;
		granny.grannyIsWithBaby = false;
		EnemyAIGrandpa granpa = (EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa));
		granpa.playerGetCaught = false;
		granpa.attackingPlayer = false;
		granpa.huntPlayer = false;
		granpa.enabled = false;
		granpa.grannyLookUnderBed = false;
		granpa.hidingUnderBed1 = false;
		granpa.hidingUnderBed2 = false;
		granpa.hidingUnderBed3 = false;
		granpa.hidingUnderBed4 = false;
		granpa.playerHidingUnderBed = false;
		granpa.playerInHole = false;
		granpa.grannyGetPlayer = false;
		granpa.monsterGetPlayer = false;
		granpa.granpaSleeping = false;
		granpa.ragdollSpawn = false;
		granpa.hitByGun = false;
		granpa.grannyHearObject = false;
		granpa.timer = 20f;
		granpa.seePlayerTimer = false;
		granpa.resetSafeTimer = false;
		EnemyAIBaby babyAI = (EnemyAIBaby)baby.GetComponent(typeof(EnemyAIBaby));
		babyAI.playerNear = false;
		babyAI.babyHunting = false;
		babyAI.playerwithBaby = false;
		babyAI.playerDead = false;
		babyAI.pause = false;
		babyAI.grannyIsHear = false;
		babyAI.granpaIsHere = false;
		babyAI.babyDead = false;
		babyAI.hitByArrow = false;
		babyAI.hitByGun = false;
		babyAI.navComponent.speed = 3f;
		babyAnim.GetComponent<Animation>().Stop("deadelec");
		babyAnim.GetComponent<Animation>().Stop("deadshot");
		babyAnim.GetComponent<Animation>()["deadelec"].speed = 1f;
		babyAnim.GetComponent<Animation>()["deadshot"].speed = 1f;
		((MonsterTrigger)monstertrigger.GetComponent(typeof(MonsterTrigger))).playerCaught = false;
		((MonsterTrigger)monstertrigger.GetComponent(typeof(MonsterTrigger))).playerFaceMonster = false;
		((MonsterTriggerBackyard)monstertrigger2.GetComponent(typeof(MonsterTriggerBackyard))).playerCaught = false;
		((MonsterTriggerBackyard)monstertrigger2.GetComponent(typeof(MonsterTriggerBackyard))).playerFaceMonster = false;
		mittPrick.SetActive(false);
		playerBedAnim.GetComponent<Animation>().Play("PlayerInBed");
		playerBedAnim.GetComponent<Animation>()["PlayerInBed"].speed = -50f;
		StartCoroutine(((furnitureControlls)furnitureHolder.GetComponent(typeof(furnitureControlls))).cleanUp());
		StartCoroutine(((startNewDay)daysCountHolder.GetComponent(typeof(startNewDay))).newDay());
		((resetDay)daysCountHolder.GetComponent(typeof(resetDay))).resetDays();
		beartrapDestroy();
	}

	public virtual void beartrapDestroy()
	{
		foreach (GameObject go in UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
		{
			if (go != null && go.name == "BearTrap(Clone)")
			{
				UnityEngine.Object.Destroy(go);
			}
		}
		foreach (GameObject go in UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
		{
			if (go == null)
			{
				break;
			}
			if (go.name == "BearTrapOrganic(Clone)")
			{
				UnityEngine.Object.Destroy(go);
			}
		}
	}
}
