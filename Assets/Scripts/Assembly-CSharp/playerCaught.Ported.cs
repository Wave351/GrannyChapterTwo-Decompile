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

// Ported from Annotated-Pseudocode/playerCaught.c (Granny: Chapter Two, IL2CPP x64).
public partial class playerCaught
{
	// Chapter Two. Update: while the player is up, clears the under-bed hiding flags of Granny and Grandpa; starts the
	// death/catch coroutine for whichever flag is set (Granny, Grandpa, monster, electricity, torture, explosion,
	// fall, baby bite); narrows the camera FOV during a catch; turns the player's eyes towards Granny/Grandpa.
	// Each catch stops the player, hides the action buttons and quiet sounds, clears the inventory and starts
	// endDay.EndDay. The baby bite only stuns: after 7.5 s the player gets up again with the day-4 walk.
	// Which buttons, sounds and checks each coroutine uses differs slightly in the original; that is kept as found
	// (for example faceGranpa plays a catch sound only in Nightmare mode, and checks Granny's "caught last time").

	public virtual void Start()
	{
		playerStop = GameObject.Find("Main Camera");
	}

	public virtual void Update()
	{
		if (player.activeSelf)
		{
			EnemyAIGranny g = (EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny));
			g.playerHidingUnderBed = false;
			g.hidingUnderBed1 = false;
			g.hidingUnderBed2 = false;
			g.hidingUnderBed3 = false;
			g.hidingUnderBed4 = false;
			EnemyAIGrandpa gp = (EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa));
			gp.playerHidingUnderBed = false;
			gp.hidingUnderBed1 = false;
			gp.hidingUnderBed2 = false;
			gp.hidingUnderBed3 = false;
			gp.hidingUnderBed4 = false;
		}
		if (grannyTakePlayer)
		{
			StartCoroutine(faceGranny());
		}
		if (granpaTakePlayer)
		{
			StartCoroutine(faceGranpa());
		}
		if (monsterTakePlayer)
		{
			StartCoroutine(faceMonster());
		}
		if (PlayerGetsElectric)
		{
			PlayerGetsElectric = false;
			StartCoroutine(PlayerElectric());
		}
		if (PlayerGetTortyr)
		{
			PlayerGetTortyr = false;
			StartCoroutine(PlayerTortyr());
		}
		if (explodingPlayer && !grannyTakePlayer && !spiderBitePlayer)
		{
			StartCoroutine(playerExplode());
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).dontHitPlayer = true;
			((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).dontHitPlayer = true;
		}
		if (BabyBitePlayer && !playerIsBiten)
		{
			BabyBitePlayer = false;
			playerIsBiten = true;
			StartCoroutine(babyBite());
		}
		if (playerFallDead && !grannyTakePlayer && !granpaTakePlayer)
		{
			StartCoroutine(fallingDead());
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).dontHitPlayer = true;
			((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).dontHitPlayer = true;
		}
		if (startFOV)
		{
			if (playerStop.GetComponent<Camera>().fieldOfView <= 30f)
			{
				stopFOV = true;
				startFOV = false;
			}
			if (!stopFOV)
			{
				playerStop.GetComponent<Camera>().fieldOfView = playerStop.GetComponent<Camera>().fieldOfView - Time.deltaTime * 100f;
			}
		}
		if (startFOVGranpa)
		{
			if (playerStop.GetComponent<Camera>().fieldOfView <= 50f)
			{
				startFOVGranpa = false;
				stopFOVGranpa = true;
			}
			if (!stopFOVGranpa)
			{
				playerStop.GetComponent<Camera>().fieldOfView = playerStop.GetComponent<Camera>().fieldOfView - Time.deltaTime * 100f;
			}
		}
		if (grannyTakePlayer)
		{
			playerEye.GetComponent<Animation>().enabled = false;
			lookAt(grannyEye);
		}
		if (granpaTakePlayer)
		{
			playerEye.GetComponent<Animation>().enabled = false;
			lookAt(granpaEye);
		}
	}

	private void lookAt(Transform eye)
	{
		Vector3 newDir = Vector3.RotateTowards(playerEye.forward, eye.position - playerEye.position, speed * Time.deltaTime, 0f);
		playerEye.rotation = Quaternion.LookRotation(newDir);
	}

	// Stops the player: footsteps off, walk speed 0, FPC caught flag set.
	private FirstPersonController_Egen stopPlayer()
	{
		((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).stopwalk();
		FirstPersonController_Egen fpc = (FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen));
		fpc.m_WalkSpeed = 0f;
		fpc.playerCaught = true;
		return fpc;
	}

	private void hideButtons(bool boatButton)
	{
		duckaKnapp.SetActive(false);
		trapButton.SetActive(false);
		removeBar.fillAmount = 0f;
		trapBar.SetActive(false);
		bedButton1.SetActive(false);
		bedButton2.SetActive(false);
		bedButton3.SetActive(false);
		bedButton4.SetActive(false);
		if (boatButton)
		{
			startBoatButton.SetActive(false);
		}
		pianoSound.SetActive(false);
		diskSound.SetActive(false);
	}

	// The electric-shock catch keeps the snark sound while Grandpa is electrocuted.
	private void hideSnark(bool unlessGranpaElectric)
	{
		if (!unlessGranpaElectric || !((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).granpaElectric)
		{
			snarkSound.SetActive(false);
		}
	}

	private void takePlayer()
	{
		((openDoors)dooropener.GetComponent(typeof(openDoors))).playerTaken = true;
		((PickUp)seeHolder.GetComponent(typeof(PickUp))).playerTaken = true;
	}

	private void clearInventory()
	{
		InventoryController inventory = (InventoryController)gameController.GetComponent(typeof(InventoryController));
		inventory.CheckInventory();
		inventory.NoObjectText();
	}

	// Last life: the FPC plays its caught sequence and both restart scripts mark the player dead.
	private void lastLifeCaught()
	{
		((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).PlayerGetsCaught();
		((grannyRestart)gameController.GetComponent(typeof(grannyRestart))).playerDead = true;
		((granpaRestart)gameController.GetComponent(typeof(granpaRestart))).playerDead = true;
	}

	private bool caughtLastTime()
	{
		return ((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerCaughtLastTime;
	}

	private void ragdollDead(bool checkGranpa)
	{
		if (((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).ragdollSpawn)
		{
			((grannyRestart)gameController.GetComponent(typeof(grannyRestart))).playerDead = true;
		}
		if (checkGranpa && ((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).ragdollSpawn)
		{
			((granpaRestart)gameController.GetComponent(typeof(granpaRestart))).playerDead = true;
		}
	}

	private void endTheDay()
	{
		StartCoroutine(((endDay)gameController.GetComponent(typeof(endDay))).EndDay());
	}

	public virtual IEnumerator faceGranny()
	{
		lookAt(grannyEye);
		stopPlayer();
		((playerInBeartrap)gameController.GetComponent(typeof(playerInBeartrap))).playerHit();
		((PlayerclimbLadder)stegeController.GetComponent(typeof(PlayerclimbLadder))).playerGetCaught = true;
		hideButtons(true);
		hideSnark(true);
		takePlayer();
		clearInventory();
		if (!soundPlaying)
		{
			soundPlaying = true;
			soundEffects sounds = (soundEffects)soundHolder.GetComponent(typeof(soundEffects));
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				sounds.playerCaughtNightmare();
			}
			else
			{
				sounds.playerCaught();
			}
		}
		if (caughtLastTime())
		{
			yield return new WaitForSeconds(0.75f);
			if (!explodingPlayer)
			{
				lastLifeCaught();
			}
		}
		if (((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).ragdollSpawn)
		{
			((granpaRestart)gameController.GetComponent(typeof(granpaRestart))).playerDead = true;
		}
		if (((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).ragdollSpawn)
		{
			((grannyRestart)gameController.GetComponent(typeof(grannyRestart))).playerDead = true;
		}
		yield return new WaitForSeconds(0.2f);
		grannyTakePlayer = false;
		granpaTakePlayer = false;
		monsterTakePlayer = false;
		explodingPlayer = false;
		endTheDay();
	}

	public virtual IEnumerator faceGranpa()
	{
		lookAt(granpaEye);
		stopPlayer();
		((playerInBeartrap)gameController.GetComponent(typeof(playerInBeartrap))).playerGranpaHit();
		((PlayerclimbLadder)stegeController.GetComponent(typeof(PlayerclimbLadder))).playerGetCaught = true;
		hideButtons(true);
		hideSnark(false);
		takePlayer();
		clearInventory();
		if (!soundPlaying)
		{
			soundPlaying = true;
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).playerCaughtNightmare();
			}
		}
		if (caughtLastTime())
		{
			yield return new WaitForSeconds(0.75f);
			if (!explodingPlayer)
			{
				lastLifeCaught();
			}
		}
		ragdollDead(false);
		yield return new WaitForSeconds(0.2f);
		grannyTakePlayer = false;
		granpaTakePlayer = false;
		monsterTakePlayer = false;
		endTheDay();
	}

	public virtual IEnumerator PlayerElectric()
	{
		stopPlayer();
		headAnim.GetComponent<Animation>().CrossFade("playerElectric");
		hideButtons(false);
		hideSnark(true);
		takePlayer();
		clearInventory();
		if (caughtLastTime() && !explodingPlayer)
		{
			lastLifeCaught();
		}
		ragdollDead(true);
		yield return new WaitForSeconds(4.1f);
		blackScreenMonsterEat.SetActive(true);
		grannyTakePlayer = false;
		granpaTakePlayer = false;
		monsterTakePlayer = false;
		explodingPlayer = false;
		endTheDay();
	}

	public virtual IEnumerator faceMonster()
	{
		FirstPersonController_Egen fpc = stopPlayer();
		fpc.resetMouse();
		((playerInBeartrap)gameController.GetComponent(typeof(playerInBeartrap))).playerStuck();
		hideButtons(true);
		hideSnark(false);
		takePlayer();
		((InventoryController)gameController.GetComponent(typeof(InventoryController))).CheckInventory();
		ragdollDead(true);
		yield return new WaitForSeconds(3.8f);
		blackScreenMonsterEat.SetActive(true);
		grannyTakePlayer = false;
		granpaTakePlayer = false;
		monsterTakePlayer = false;
		explodingPlayer = false;
		endTheDay();
	}

	public virtual IEnumerator PlayerTortyr()
	{
		stopPlayer();
		((playerInBeartrap)gameController.GetComponent(typeof(playerInBeartrap))).playerStuck();
		hideButtons(false);
		hideSnark(false);
		takePlayer();
		clearInventory();
		if (caughtLastTime() && !explodingPlayer)
		{
			lastLifeCaught();
		}
		ragdollDead(true);
		yield return new WaitForSeconds(1.5f);
		yield return new WaitForSeconds(2.6f);
		blackScreenMonsterEat.SetActive(true);
		grannyTakePlayer = false;
		granpaTakePlayer = false;
		monsterTakePlayer = false;
		explodingPlayer = false;
		endTheDay();
	}

	public virtual IEnumerator playerExplode()
	{
		stopPlayer();
		((playerInBeartrap)gameController.GetComponent(typeof(playerInBeartrap))).playerStuck();
		((playerCrawl)playerHukaKnapp.GetComponent(typeof(playerCrawl))).standUp();
		duckaKnapp.SetActive(false);
		trapButton.SetActive(false);
		removeBar.fillAmount = 0f;
		trapBar.SetActive(false);
		bedButton1.SetActive(false);
		bedButton2.SetActive(false);
		bedButton3.SetActive(false);
		bedButton4.SetActive(false);
		helicopterButton.SetActive(false);
		startBoatButton.SetActive(false);
		pianoSound.SetActive(false);
		diskSound.SetActive(false);
		hideSnark(true);
		takePlayer();
		clearInventory();
		if (caughtLastTime())
		{
			lastLifeCaught();
		}
		yield return new WaitForSeconds(0.2f);
		grannyTakePlayer = false;
		spiderBitePlayer = false;
		explodingPlayer = false;
		monsterTakePlayer = false;
		endTheDay();
	}

	public virtual IEnumerator fallingDead()
	{
		stopPlayer();
		((playerInBeartrap)gameController.GetComponent(typeof(playerInBeartrap))).playerStuck();
		((playerCrawl)playerHukaKnapp.GetComponent(typeof(playerCrawl))).standUp();
		removeBar.fillAmount = 0f;
		trapBar.SetActive(false);
		bedButton1.SetActive(false);
		bedButton2.SetActive(false);
		bedButton3.SetActive(false);
		takePlayer();
		clearInventory();
		if (caughtLastTime() && !explodingPlayer)
		{
			lastLifeCaught();
		}
		if (((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).ragdollSpawn)
		{
			((grannyRestart)gameController.GetComponent(typeof(grannyRestart))).playerFallDead = true;
		}
		if (((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).ragdollSpawn)
		{
			((granpaRestart)gameController.GetComponent(typeof(granpaRestart))).playerFallDead = true;
		}
		yield return new WaitForSeconds(0.2f);
		grannyTakePlayer = false;
		spiderBitePlayer = false;
		explodingPlayer = false;
		playerFallDead = false;
		endTheDay();
	}

	public virtual IEnumerator babyBite()
	{
		FirstPersonController_Egen fpc = stopPlayer();
		fpc.resetMouse();
		fpc.enabled = false;
		((playerInBeartrap)gameController.GetComponent(typeof(playerInBeartrap))).playerStuck();
		((playerCrawl)playerHukaKnapp.GetComponent(typeof(playerCrawl))).standUp();
		MainCam.GetComponent<Animation>()["babyBite"].speed = 1f;
		MainCam.GetComponent<Animation>().CrossFade("babyBite");
		hideButtons(false);
		hideSnark(false);
		takePlayer();
		((InventoryController)gameController.GetComponent(typeof(InventoryController))).CheckInventory();
		yield return new WaitForSeconds(7.5f);
		PlayerReturnAfterbabyBite();
	}

	// After the baby bite the player walks hurt (day-4 walk) for the rest of the game.
	public virtual void PlayerReturnAfterbabyBite()
	{
		FirstPersonController_Egen fpc = (FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen));
		Footsteps steps = (Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps));
		fpc.enabled = true;
		fpc.day3 = false;
		steps.day3 = false;
		fpc.day4 = true;
		steps.day4 = true;
		fpc.m_WalkSpeed = 6f;
		fpc.playerCaught = false;
		steps.playerCrouching = false;
		duckaKnapp.SetActive(true);
		trapButton.SetActive(true);
		removeBar.fillAmount = 0f;
		trapBar.SetActive(true);
		((openDoors)dooropener.GetComponent(typeof(openDoors))).playerTaken = false;
		((PickUp)seeHolder.GetComponent(typeof(PickUp))).playerTaken = false;
		BabyBitePlayer = false;
		playerIsBiten = false;
	}
}
