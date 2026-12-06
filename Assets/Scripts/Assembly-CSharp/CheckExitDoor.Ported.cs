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

// Ported from Annotated-Pseudocode/CheckExitDoor.c (Granny: Chapter Two, IL2CPP x64).
public partial class CheckExitDoor
{
	// Chapter Two escape routes. Update: once per difficulty it shows the extra padlocks on the exit door (Hard: the
	// hard lock, plus the extreme one with "twoLocksOnOff"; Easy/Normal/Extreme/Practice: both locks only with
	// "twoLocksOnOff", Extreme always), and in practice mode hides Granny and Grandpa; every frame it hides whichever
	// of them is not in the game ("grannygrampsboth" 1 = Granny only, 2 = Grandpa only).
	// openExitdoor: the main door opens when the planks, padlock, electricity, cage and handle are all done.
	// The original repeats the same check in a separate branch per difficulty and "twoLocksOnOff"; every branch is the same.
	// checkTheBoat: needs petrol, spark plug and steering wheel, the gate opened and the boat key; Practice plays the
	// short ending. checkTheHelicopter: needs the rotor and fuel and the helicopter key; without reading the manual the
	// helicopter crashes and the player wakes up hurt (day-4 walk) next to it.

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		int diff = PlayerPrefs.GetInt("DiffData");
		if (diff == 1)
		{
			if (!easyDiff && PlayerPrefs.GetInt("twoLocksOnOff") == 1)
			{
				extraLockExtreme.SetActive(true);
				extraLockHard.SetActive(true);
				easyDiff = true;
				hardLockActivated = true;
			}
		}
		else if (diff == 0)
		{
			if (!normalDiff)
			{
				normalDiff = true;
				if (PlayerPrefs.GetInt("twoLocksOnOff") == 1)
				{
					extraLockExtreme.SetActive(true);
					extraLockHard.SetActive(true);
					hardLockActivated = true;
				}
			}
		}
		else if (diff == 2)
		{
			if (!hardDiff)
			{
				hardDiff = true;
				extraLockHard.SetActive(true);
				hardLockActivated = true;
				if (PlayerPrefs.GetInt("twoLocksOnOff") == 1)
				{
					extraLockExtreme.SetActive(true);
				}
			}
		}
		else if (diff == 3)
		{
			if (!extremeDiff)
			{
				extremeDiff = true;
				extraLockExtreme.SetActive(true);
				extraLockHard.SetActive(true);
				hardLockActivated = true;
			}
		}
		else if (diff == 4 && !practiceDiff)
		{
			practiceDiff = true;
			if (PlayerPrefs.GetInt("twoLocksOnOff") == 1)
			{
				extraLockExtreme.SetActive(true);
				extraLockHard.SetActive(true);
				hardLockActivated = true;
			}
			hideGranny();
			hideGranpa();
		}
		if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
		{
			hideGranpa();
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
		{
			hideGranny();
		}
	}

	private void hideGranny()
	{
		Granny.GetComponent<Collider>().enabled = false;
		GrannySkin.GetComponent<Renderer>().enabled = false;
		GrannyBone.SetActive(false);
	}

	private void hideGranpa()
	{
		Granpa.GetComponent<Collider>().enabled = false;
		GranpaSkin.GetComponent<Renderer>().enabled = false;
		GranpaBone.SetActive(false);
	}

	private void showText(GameObject text)
	{
		text.SetActive(true);
		PickUp pickUp = (PickUp)seeHolder.GetComponent(typeof(PickUp));
		pickUp.textTimerOnOff = true;
		pickUp.textTimer = 0f;
	}

	public virtual IEnumerator openExitdoor()
	{
		int diff = PlayerPrefs.GetInt("DiffData");
		if (diff < 0 || diff > 4)
		{
			yield break;
		}
		if (plankorBort && hangLockBort && electricityBort && burBort && handtagOK)
		{
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).enabled = false;
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).enabled = false;
			((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).stopwalk();
			FirstPersonController_Egen fpc = (FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen));
			fpc.m_WalkSpeed = 0f;
			fpc.playerEscape = true;
			crouchButton.SetActive(false);
			trapButton.SetActive(false);
			removeBar.fillAmount = 0f;
			trapBar.SetActive(false);
			Buttons.SetActive(false);
			HandHoldItems.SetActive(false);
			DropButton.SetActive(false);
			((openDoors)dooropener.GetComponent(typeof(openDoors))).playerTaken = true;
			((PickUp)seeHolder.GetComponent(typeof(PickUp))).playerTaken = true;
			((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).openExitDoor();
			blackScreenTexture.CrossFadeAlpha(1f, 0.1f, false);
			yield return new WaitForSeconds(5f);
			SceneManager.LoadScene("EndScene");
		}
		else
		{
			showText(CantopenDoorYetText);
		}
	}

	public virtual void checkTheBoat()
	{
		int diff = PlayerPrefs.GetInt("DiffData");
		if (diff < 0 || diff > 4)
		{
			return;
		}
		if (!gasolineOK || !sparkPlugOK || !rattBoatOK)
		{
			showText(CantStartTheBoatYetText);
		}
		else if (!grindBoatBort)
		{
			showText(needOpenGateFirts);
		}
		else if (!((InventoryController)InventoryController.GetComponent(typeof(InventoryController))).haveboatKey)
		{
			showText(needBoatKeyText);
		}
		else
		{
			Granny.SetActive(false);
			Granpa.SetActive(false);
			player.SetActive(false);
			playerInBoat.SetActive(true);
			crouchButton.SetActive(false);
			trapButton.SetActive(false);
			removeBar.fillAmount = 0f;
			trapBar.SetActive(false);
			Buttons.SetActive(false);
			HandHoldItems.SetActive(false);
			DropButton.SetActive(false);
			((openDoors)dooropener.GetComponent(typeof(openDoors))).playerTaken = true;
			((PickUp)seeHolder.GetComponent(typeof(PickUp))).playerTaken = true;
			if (diff == 4)
			{
				StartCoroutine(playerBoatGoPractice());
			}
			else
			{
				StartCoroutine(playerBoatGo());
			}
		}
	}

	public virtual void checkTheHelicopter()
	{
		if (!rotorIsFixed || !gasolineHeliOK)
		{
			CantStartTheHelicopterYetText.SetActive(true);
			return;
		}
		if (!((InventoryController)InventoryController.GetComponent(typeof(InventoryController))).havehelicopterKey)
		{
			needHelicopterKeyText.SetActive(true);
			return;
		}
		inOutHelicopterButton.SetActive(false);
		allBedButtons.SetActive(false);
		startHeliButton.SetActive(false);
		if (!playerReadManual)
		{
			helicopterLight.SetActive(true);
			StartCoroutine(playerHelicopterCrash());
			return;
		}
		Granny.SetActive(false);
		Granpa.SetActive(false);
		baby.SetActive(false);
		BGmusic.SetActive(false);
		BGmusicNightmare.SetActive(false);
		HelicopterEndMusic.SetActive(true);
		helicopterLight.SetActive(true);
		StartCoroutine(playerHelicopterGo());
	}

	// Turns on the end-scene Granny/Grandpa for the escape ending ("grannygrampsboth": 1 Granny, 2 Grandpa, else both).
	private void showEnemies(GameObject grannyEnd, GameObject granpaEnd)
	{
		int who = PlayerPrefs.GetInt("grannygrampsboth");
		if (who == 1)
		{
			grannyEnd.SetActive(true);
			return;
		}
		if (who != 2)
		{
			grannyEnd.SetActive(true);
		}
		granpaEnd.SetActive(true);
	}

	public virtual IEnumerator playerBoatGo()
	{
		fadeDownHuntSounds();
		pianoSound.SetActive(false);
		diskSound.SetActive(false);
		snarkSound.SetActive(false);
		BGmusic.SetActive(false);
		BGmusicNightmare.SetActive(false);
		startBoatGoSound.SetActive(true);
		escapeBoatMusic.SetActive(true);
		yield return new WaitForSeconds(1.2f);
		Boat.GetComponent<Animation>().Play("BoatGo");
		yield return new WaitForSeconds(1.5f);
		showEnemies(GrannyKloakEnd, GranpaKloakEnd);
		yield return new WaitForSeconds(2f);
		boat.SetActive(false);
		KloakEndCamera.SetActive(true);
		boatAwaySound.SetActive(true);
		monster.SetActive(true);
		monsterAnim.GetComponent<Animation>().Play("EndSpin");
		yield return new WaitForSeconds(7f);
		theEndText.SetActive(true);
		blackscreen.SetActive(true);
		yield return new WaitForSeconds(5f);
		readyToMainMenu();
	}

	public virtual IEnumerator playerBoatGoPractice()
	{
		monster.SetActive(false);
		pianoSound.SetActive(false);
		diskSound.SetActive(false);
		snarkSound.SetActive(false);
		BGmusic.SetActive(false);
		BGmusicNightmare.SetActive(false);
		startBoatGoSound.SetActive(true);
		escapeBoatMusic.SetActive(true);
		yield return new WaitForSeconds(1.2f);
		Boat.GetComponent<Animation>().Play("BoatGo");
		yield return new WaitForSeconds(1.5f);
		yield return new WaitForSeconds(2f);
		boat.SetActive(false);
		KloakEndCameraPractice.SetActive(true);
		boatAwaySound.SetActive(true);
		yield return new WaitForSeconds(5f);
		monster.SetActive(true);
		monsterAnim.GetComponent<Animation>().Play("EndSpin");
		yield return new WaitForSeconds(4f);
		theEndText.SetActive(true);
		blackscreen.SetActive(true);
		yield return new WaitForSeconds(5f);
		readyToMainMenu();
	}

	public virtual IEnumerator playerHelicopterGo()
	{
		fadeDownHuntSounds();
		helicopterLjud.SetActive(true);
		UtomhusLjud.SetActive(false);
		outsideLjudTemp.SetActive(true);
		helicopterShakeAnim.GetComponent<Animation>().Play("helicopterShake");
		helicopterRotorAnim.GetComponent<Animation>().Play("HelicopterRotor");
		helicopterRotorAnim.GetComponent<Animation>()["HelicopterRotor"].speed = 0.4f;
		yield return new WaitForSeconds(3f);
		helicopterRotorAnim.GetComponent<Animation>()["HelicopterRotor"].speed = 0.6f;
		yield return new WaitForSeconds(2f);
		helicopterRotorAnim.GetComponent<Animation>()["HelicopterRotor"].speed = 0.8f;
		yield return new WaitForSeconds(2f);
		helicopterRotorAnim.GetComponent<Animation>()["HelicopterRotor"].speed = 1f;
		yield return new WaitForSeconds(1f);
		helicopterRotorAnim.GetComponent<Animation>()["HelicopterRotor"].speed = 1.4f;
		yield return new WaitForSeconds(1f);
		helicopterRotorAnim.GetComponent<Animation>()["HelicopterRotor"].speed = 1.8f;
		yield return new WaitForSeconds(1f);
		helicopterRotorAnim.GetComponent<Animation>()["HelicopterRotor"].speed = 2.2f;
		yield return new WaitForSeconds(1f);
		helicopterAnim.GetComponent<Animation>().Play("HelicopterFly");
		yield return new WaitForSeconds(5.5f);
		if (PlayerPrefs.GetInt("DiffData") != 4)
		{
			showEnemies(GrannyHeliEnd, GranpaHeliEnd);
		}
		yield return new WaitForSeconds(9.5f);
		theEndText.SetActive(true);
		blackscreen.SetActive(true);
		yield return new WaitForSeconds(5f);
		readyToMainMenu();
	}

	public virtual IEnumerator playerHelicopterCrash()
	{
		helicopterCrashLjud.SetActive(true);
		UtomhusLjud.SetActive(false);
		outsideLjudTemp.SetActive(true);
		helicopterShakeAnim.GetComponent<Animation>().Play("helicopterShake");
		helicopterRotorAnim.GetComponent<Animation>().Play("HelicopterRotor");
		helicopterRotorAnim.GetComponent<Animation>()["HelicopterRotor"].speed = 0.4f;
		yield return new WaitForSeconds(3f);
		helicopterRotorAnim.GetComponent<Animation>()["HelicopterRotor"].speed = 0.6f;
		yield return new WaitForSeconds(2f);
		helicopterRotorAnim.GetComponent<Animation>()["HelicopterRotor"].speed = 0.8f;
		yield return new WaitForSeconds(2f);
		helicopterRotorAnim.GetComponent<Animation>()["HelicopterRotor"].speed = 1f;
		yield return new WaitForSeconds(1f);
		helicopterRotorAnim.GetComponent<Animation>()["HelicopterRotor"].speed = 1.4f;
		yield return new WaitForSeconds(1f);
		helicopterRotorAnim.GetComponent<Animation>()["HelicopterRotor"].speed = 1.8f;
		yield return new WaitForSeconds(1f);
		helicopterRotorAnim.GetComponent<Animation>()["HelicopterRotor"].speed = 2.2f;
		yield return new WaitForSeconds(1f);
		helicopterAnim.GetComponent<Animation>().Play("HelicopterCrash");
		yield return new WaitForSeconds(10f);
		sparks.SetActive(true);
		yield return new WaitForSeconds(1f);
		helicopterRotorAnim.GetComponent<Animation>().Stop("HelicopterRotor");
		helicopterRotorAnim.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		helicopterShakeAnim.GetComponent<Animation>().Stop("helicopterShake");
		yield return new WaitForSeconds(1f);
		blackScreenTexture.CrossFadeAlpha(1f, 0.1f, false);
		((InventoryController)gameController.GetComponent(typeof(InventoryController))).CheckInventory();
		helicopterLight.SetActive(false);
		yield return new WaitForSeconds(1f);
		yield return new WaitForSeconds(4f);
		player.transform.position = PlayerReStartPos.position;
		PlayerInsideHeli.SetActive(false);
		player.SetActive(true);
		((playerCrawl)CrouchButtonParent.GetComponent(typeof(playerCrawl))).standUp();
		((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).stopwalk();
		FirstPersonController_Egen fpc = (FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen));
		fpc.m_WalkSpeed = 0f;
		fpc.playerCaught = true;
		fpc.disableMouse();
		fpc.enabled = false;
		yield return new WaitForSeconds(0.1f);
		fadeUpDownTeddyMusic heartbeat = (fadeUpDownTeddyMusic)babyHeartbeatHolder.GetComponent(typeof(fadeUpDownTeddyMusic));
		heartbeat.grandpaChasing = false;
		heartbeat.grannyChasing = false;
		footstepScriptHolder.GetComponent<Animation>()["babyBite"].speed = 0.8f;
		footstepScriptHolder.GetComponent<Animation>().CrossFade("babyBite");
		HeliFireAndColl.SetActive(true);
		// Hurt after the crash: the day-4 walk.
		fpc.day3 = false;
		fpc.day4 = true;
		Footsteps steps = (Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps));
		steps.day3 = false;
		steps.day4 = true;
		yield return new WaitForSeconds(3.3f);
		outsideLjudTemp.SetActive(false);
		UtomhusLjud.SetActive(true);
		player.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
		playerCam.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		if (PlayerPrefs.GetInt("fogOnOff") == 1)
		{
			FlashlightHolder.SetActive(true);
		}
		blackScreenTexture.CrossFadeAlpha(0f, 0.3f, false);
		((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).babyIsShot = false;
		((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).babyIsShot = false;
		yield return new WaitForSeconds(6.5f);
		CrouchButtonParent.SetActive(true);
		ShootTaserButtonParent.SetActive(true);
		ShootGunButtonParent.SetActive(true);
		ThrowButtonParent.SetActive(true);
		HandHoldObjects.SetActive(true);
		allBedButtons.SetActive(true);
		DropButtonParent.SetActive(true);
		fpc.m_WalkSpeed = 6f;
		fpc.playerCaught = false;
		fpc.enabled = true;
		fpc.resetMouse();
	}

	public virtual void readyToMainMenu()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene("Menu");
	}

	public virtual void fadeDownHuntSounds()
	{
		((babyIsShot)gameController.GetComponent(typeof(babyIsShot))).playerWin = true;
		fadeUpDownTeddyMusic heartbeat = (fadeUpDownTeddyMusic)babyHeartbeatHolder.GetComponent(typeof(fadeUpDownTeddyMusic));
		heartbeat.grandpaChasing = false;
		heartbeat.grannyChasing = false;
		((fadeUpDownGrannyHunt)GrannyHuntMusicHolderNightmare.GetComponent(typeof(fadeUpDownGrannyHunt))).playerCaught = true;
		((fadeUpDownGrannyHunt)GrannyHuntMusicHolder.GetComponent(typeof(fadeUpDownGrannyHunt))).playerCaught = true;
	}
}
