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
using com.ootii.Actors.BoneControllers;

// Ported from Annotated-Pseudocode/endDay.c (Granny: Chapter Two, IL2CPP x64).
public partial class endDay
{
	// Chapter Two: the end of a day after the player is caught. Fades the house sounds down, clears babyIsShot on both,
	// waits 2 s, marks the hunt/teddy music as caught, fades to black (0.8 s), waits 2 s, rewinds the death animations
	// (player eaten, baby electric, monster attack) at speed -50, waits 3 s, then resets the player, ladder, doors,
	// pickups, buttons, Granny/Grandpa (per "grannygrampsboth": 0 both, 1 Granny, 2 Grandpa), the baby, the monster and
	// the music, starts furnitureControlls.cleanUp and startNewDay.newDay, calls resetDay.resetDays and removes all bear
	// traps. enDayStart blocks a second run until it ends.

	public virtual IEnumerator EndDay()
	{
		if (enDayStart)
		{
			yield break;
		}
		((backgroundSound)backgroundSound.GetComponent(typeof(backgroundSound))).fadeDown = true;
		((backgroundSound)outsideSound.GetComponent(typeof(backgroundSound))).fadeDown = true;
		((backgroundSound)kloakSound.GetComponent(typeof(backgroundSound))).fadeDown = true;
		((backgroundSound)vindSound.GetComponent(typeof(backgroundSound))).fadeDown = true;
		((backgroundSound)OutsidevindSound.GetComponent(typeof(backgroundSound))).fadeDown = true;
		((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).babyIsShot = false;
		((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).babyIsShot = false;
		enDayStart = true;
		yield return new WaitForSeconds(2f);
		playerStop = GameObject.Find("Main Camera");
		((fadeUpDownGrannyHunt)grannyHuntMusicHolder.GetComponent(typeof(fadeUpDownGrannyHunt))).playerCaught = true;
		((fadeUpDownGrannyHunt)grannyHuntMusicHolderNightmare.GetComponent(typeof(fadeUpDownGrannyHunt))).playerCaught = true;
		((fadeUpDownTeddyMusic)teddyMusicHolder.GetComponent(typeof(fadeUpDownTeddyMusic))).playerCaught = true;
		((fadeUpDownTeddyMusic)teddyMusicHolder.GetComponent(typeof(fadeUpDownTeddyMusic))).grandpaChasing = false;
		((fadeUpDownTeddyMusic)teddyMusicHolder.GetComponent(typeof(fadeUpDownTeddyMusic))).grannyChasing = false;
		((InventoryController)gameController.GetComponent(typeof(InventoryController))).NoText();
		((InventoryController)gameController.GetComponent(typeof(InventoryController))).NoObjectText();
		blackScreenTexture.CrossFadeAlpha(1f, 0.8f, false);
		yield return new WaitForSeconds(2f);
		playerMonsterAnim.GetComponent<Animation>().Play("playerEaten");
		playerMonsterAnim.GetComponent<Animation>()["playerEaten"].speed = -50f;
		babyAnim.GetComponent<Animation>().Play("deadelec");
		babyAnim.GetComponent<Animation>()["deadelec"].speed = -50f;
		monsterAnim.GetComponent<Animation>().Play("attack");
		monsterAnim.GetComponent<Animation>()["attack"].speed = -50f;
		yield return new WaitForSeconds(3f);
		babyAnim.GetComponent<Animation>().Play("deadshot");
		babyAnim.GetComponent<Animation>()["deadshot"].speed = -50f;
		blackScreenMonsterEat.SetActive(false);
		playerInBedCam.SetActive(true);
		playerCam.GetComponent<Camera>().fieldOfView = 65f;
		if ((bool)GameObject.Find("PlayerRagdoll(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("PlayerRagdoll(Clone)"));
		}
		playerCam.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		Player.transform.localEulerAngles = new Vector3(0f, -180f, 0f);
		FirstPersonController_Egen fpc = (FirstPersonController_Egen)Player.GetComponent(typeof(FirstPersonController_Egen));
		fpc.m_WalkSpeed = 6f;
		fpc.resetMouse();
		fpc.ragdollIsHere = false;
		fpc.playerCaught = false;
		fpc.playerLandHard = false;
		PlayerclimbLadder ladder = (PlayerclimbLadder)stegeController.GetComponent(typeof(PlayerclimbLadder));
		ladder.playerGetCaught = false;
		ladder.reset = false;
		ladder.playerclimbing = false;
		ladder.OkToClimb = false;
		playerHead.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		((openDoors)DoorHolder.GetComponent(typeof(openDoors))).playerTaken = false;
		((PickUp)PickUpHolder.GetComponent(typeof(PickUp))).playerTaken = false;
		((PickUp)PickUpHolder.GetComponent(typeof(PickUp))).dropObject = false;
		((global::playerCaught)Player.GetComponent(typeof(global::playerCaught))).soundPlaying = false;
		((playerCrawl)playerHukarSigButton.GetComponent(typeof(playerCrawl))).standUp();
		((Footsteps)playerCam.GetComponent(typeof(Footsteps))).playerCrouching = false;
		((playerCrawl)playerHukarSigButton.GetComponent(typeof(playerCrawl))).playerIsStuck = false;
		Player.SetActive(false);
		PlayerFlashlight.SetActive(false);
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
		bedButton1.SetActive(false);
		bedButton2.SetActive(false);
		bedButton3.SetActive(false);
		bedButton4.SetActive(false);
		helicopterButton.SetActive(false);
		dropButtonHolder.SetActive(true);
		shootButtonHolder.SetActive(true);
		shootStunButtonHolder.SetActive(true);
		trapButton.SetActive(true);
		trapBar.SetActive(true);
		trapButtonUI.enabled = false;
		EnemyAIGranny granny = (EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny));
		granny.playerGetCaught = false;
		granny.attackingPlayer = false;
		granny.huntPlayer = false;
		granny.enabled = false;
		granny.dontHitPlayer = false;
		granny.playerInHole = false;
		granny.GrannyGonnaSmack = false;
		granny.granpaGetPlayer = false;
		granny.monsterGetPlayer = false;
		granny.hitByArrow = false;
		granny.hitByIronLady = false;
		granny.grannyHearObject = false;
		granny.waypointStop = true;
		granny.timer = 20f;
		granny.seePlayerTimer = false;
		granny.resetSafeTimer = false;
		granny.GrannyMoving = false;
		granny.grannyIsWithBaby = false;
		GrannyboneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
		EnemyAIGrandpa granpa = (EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa));
		granpa.playerGetCaught = false;
		granpa.attackingPlayer = false;
		granpa.huntPlayer = false;
		granpa.enabled = false;
		granpa.dontHitPlayer = false;
		granpa.playerInHole = false;
		granpa.GrannyGonnaSmack = false;
		granpa.grannyGetPlayer = false;
		granpa.waypointStop = true;
		granpa.monsterGetPlayer = false;
		granpa.granpaSleeping = false;
		granpa.ragdollSpawn = false;
		granpa.hitByGun = false;
		granpa.granpaElectric = false;
		granpa.hitByArrow = false;
		granpa.hitByIronLady = false;
		granpa.grannyHearObject = false;
		granpa.granpaGuarding = false;
		granpa.granpaGuardingSeePlayer = false;
		granpa.timer = 20f;
		granpa.seePlayerTimer = false;
		granpa.resetSafeTimer = false;
		granpa.GrannyMoving = false;
		GranpaboneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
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
		granpaVisible.SetActive(true);
		GranpaEyes.SetActive(true);
		monster.SetActive(false);
		monsterSound.SetActive(false);
		((MonsterTrigger)monstertrigger.GetComponent(typeof(MonsterTrigger))).playerCaught = false;
		((MonsterTrigger)monstertrigger.GetComponent(typeof(MonsterTrigger))).playerFaceMonster = false;
		((MonsterTriggerBackyard)monstertrigger2.GetComponent(typeof(MonsterTriggerBackyard))).playerCaught = false;
		((MonsterTriggerBackyard)monstertrigger2.GetComponent(typeof(MonsterTriggerBackyard))).playerFaceMonster = false;
		monster.transform.position = monsterStartPosition.transform.position;
		monsterAnim.GetComponent<Animation>().Stop("attack");
		monsterAnim.GetComponent<Animation>()["attack"].speed = 1f;
		GrannyEyeLock.SetActive(false);
		GrannyBlindSensor.SetActive(false);
		playerMonsterAnim.GetComponent<Animation>().Stop("playerElectric");
		playerMonsterAnim.GetComponent<Animation>()["playerEaten"].speed = 1f;
		mittPrick.SetActive(false);
		playerBedAnim.GetComponent<Animation>().Play("PlayerInBed");
		playerBedAnim.GetComponent<Animation>()["PlayerInBed"].speed = -50f;
		StartCoroutine(((furnitureControlls)furnitureHolder.GetComponent(typeof(furnitureControlls))).cleanUp());
		StartCoroutine(((startNewDay)daysCountHolder.GetComponent(typeof(startNewDay))).newDay());
		((resetDay)daysCountHolder.GetComponent(typeof(resetDay))).resetDays();
		((backgroundSound)kloakSound.GetComponent(typeof(backgroundSound))).fadeDown = true;
		((backgroundSound)outsideSound.GetComponent(typeof(backgroundSound))).fadeDown = true;
		((backgroundSound)vindSound.GetComponent(typeof(backgroundSound))).fadeDown = true;
		((backgroundSound)backgroundSound.GetComponent(typeof(backgroundSound))).fadeUp = true;
		((fadeUpDownTeddyMusic)teddyMusicHolder.GetComponent(typeof(fadeUpDownTeddyMusic))).playerCaught = false;
		beartrapDestroy();
		enDayStart = false;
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
