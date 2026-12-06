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
using UnityEngine.PostProcessing;
using UnityStandardAssets.Characters.FirstPerson;

// Ported from Annotated-Pseudocode/startNewDay.c (Granny: Chapter Two, IL2CPP x64).
public partial class startNewDay
{
	// Chapter Two. Start: hides the cursor, applies VSync, difficulty extras (creaky floors, Granny's message in practice),
	// the saved sensitivity, one random grenade box, and one of five item layouts (OP1-OP5; "randomNR" 0 picks one at
	// random, otherwise the stored one, and each layout stores the next for the following game). Then the day 1 intro:
	// text fade in/out, Normal or Nightmare music/leaks/water and post-processing (contrast, bloom), wake up after 11 s.
	// newDay: days 2-5 show their text, respawn the teddy, play the wake-up animation and reset the player, Granny and
	// Grandpa; day 4 adds the blood screen and blood on the bed; day 5 always shows the "last day" text; day 6 starts a
	// game-over scene (DiffGOsceneData cycles 0-3; practice mode shows gameOverNoGranny).
	// In the original the per-day blocks are inlined; the helpers below are added. Each layout check reads
	// PlayerPrefs "DiffData" once more and ignores it; that dead read is left out.

	public virtual IEnumerator Start()
	{
		Cursor.visible = false;
		if (PlayerPrefs.GetInt("VSyncOnOff") == 1)
		{
			QualitySettings.vSyncCount = 1;
		}
		else if (PlayerPrefs.GetInt("VSyncOnOff") == 0)
		{
			QualitySettings.vSyncCount = 0;
		}
		int diff = PlayerPrefs.GetInt("DiffData");
		if (diff == 0 || diff == 2)
		{
			KnarrandeGolv.SetActive(true);
		}
		else if (diff == 3)
		{
			KnarrandeGolvExtreme.SetActive(true);
		}
		else if (diff == 4)
		{
			GrannyMessage.SetActive(true);
			KnarrandeGolv.SetActive(true);
		}
		scriptC = (saveSensitivityData)savedValue.GetComponent(typeof(saveSensitivityData));
		if (PlayerPrefs.GetInt("slideData") == 0)
		{
			scriptC.sliderValue = 150f;
		}
		else
		{
			scriptC.sliderValue = PlayerPrefs.GetInt("slideData");
		}
		RandomPlaceGranatBox = UnityEngine.Random.Range(1, 4);
		if (RandomPlaceGranatBox == 1f)
		{
			granatBox1.SetActive(true);
		}
		else if (RandomPlaceGranatBox == 2f)
		{
			granatBox2.SetActive(true);
		}
		else if (RandomPlaceGranatBox == 3f)
		{
			granatBox3.SetActive(true);
		}
		int layout = PlayerPrefs.GetInt("randomNR");
		if (layout == 0)
		{
			RandomNR = UnityEngine.Random.Range(1, 6);
			layout = (int)RandomNR;
		}
		switch (layout)
		{
		case 1:
			placeObjects1();
			break;
		case 2:
			placeObjects2();
			break;
		case 3:
			placeObjects3();
			break;
		case 4:
			placeObjects4();
			break;
		case 5:
			placeObjects5();
			break;
		}
		if (daysCounter == 0f)
		{
			daysCounter = 1f;
		}
		if (PlayerPrefs.GetInt("fogOnOff") == 1)
		{
			Wall_RoofLights.SetActive(false);
		}
		yield return new WaitForSeconds(5f);
		((SoundEffectsPlayerInBed)soundHolder.GetComponent(typeof(SoundEffectsPlayerInBed))).startTextSound();
		yield return StartCoroutine(FadeText1(0f, 1f, 2f));
		yield return new WaitForSeconds(2f);
		fadeTextSpeed = 1f;
		((backgroundSound)soundHolder2.GetComponent(typeof(backgroundSound))).fadeUp = true;
		yield return StartCoroutine(FadeText1(1f, 0f, 2f));
		day1Text.SetActive(false);
		animationHolder.GetComponent<Animation>().CrossFade("PlayerInBed");
		kliverUrBedLjud.SetActive(true);
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			musicHolderNightmare.SetActive(true);
			LeaksNightmare.SetActive(true);
			LeaksNormal.SetActive(false);
			WaterBackyardNormal.SetActive(false);
			WaterBackyardNightmare.SetActive(true);
			WaterKloakNormal.SetActive(false);
			WaterKloakNightmare.SetActive(true);
			setLook(0.65f, 0.1f);
		}
		else
		{
			musicHolder.SetActive(true);
			setLook(0.85f, 0.64f);
		}
		blackScreenTexture.CrossFadeAlpha(0f, 6f, false);
		yield return new WaitForSeconds(11f);
		playerInBed.SetActive(false);
		Player.SetActive(true);
		if (PlayerPrefs.GetInt("fogOnOff") == 1)
		{
			playerFlashlight.SetActive(true);
		}
		crouchButton.SetActive(true);
		allBedButtons.SetActive(true);
		if (PlayerPrefs.GetInt("DiffData") != 4 && PlayerPrefs.GetInt("grannygrampsboth") != 2)
		{
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).enabled = true;
		}
		if (PlayerPrefs.GetInt("DiffData") != 4 && PlayerPrefs.GetInt("grannygrampsboth") != 1)
		{
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).enabled = true;
		}
		((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).timer = 20f;
		((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).timer = 20f;
		mittPrick.SetActive(true);
		kliverUrBedLjud.SetActive(false);
		Cursor.visible = false;
		Screen.lockCursor = true;
	}

	private void placeObjects1()
	{
		OP1.SetActive(true);
		OP1_1.SetActive(true);
		OP1_2.SetActive(true);
		OP1_3.SetActive(true);
		OP1_4.SetActive(true);
		OP1_5.SetActive(true);
		OP1_6.SetActive(true);
		if (PlayerPrefs.GetInt("grannygrampsboth") == 1 || PlayerPrefs.GetInt("DiffData") == 4)
		{
			OP1_SecKey.SetActive(true);
		}
		if (PlayerPrefs.GetInt("DiffData") == 3 || PlayerPrefs.GetInt("twoLocksOnOff") == 1)
		{
			OP1_Extreme.SetActive(true);
		}
		PlayerPrefs.SetInt("randomNR", 2);
	}

	private void placeObjects2()
	{
		OP2.SetActive(true);
		OP2_1.SetActive(true);
		OP2_2.SetActive(true);
		if (PlayerPrefs.GetInt("grannygrampsboth") == 1 || PlayerPrefs.GetInt("DiffData") == 4)
		{
			OP2_SecKey.SetActive(true);
		}
		if (PlayerPrefs.GetInt("DiffData") == 3 || PlayerPrefs.GetInt("twoLocksOnOff") == 1)
		{
			OP2_Extreme.SetActive(true);
		}
		PlayerPrefs.SetInt("randomNR", 3);
	}

	private void placeObjects3()
	{
		OP3.SetActive(true);
		OP3_1.SetActive(true);
		OP3_2.SetActive(true);
		OP3_3.SetActive(true);
		OP3_4.SetActive(true);
		if (PlayerPrefs.GetInt("grannygrampsboth") == 1 || PlayerPrefs.GetInt("DiffData") == 4)
		{
			OP3_SecKey.SetActive(true);
		}
		if (PlayerPrefs.GetInt("DiffData") == 3 || PlayerPrefs.GetInt("twoLocksOnOff") == 1)
		{
			OP3_Extreme.SetActive(true);
		}
		PlayerPrefs.SetInt("randomNR", 4);
	}

	private void placeObjects4()
	{
		OP4.SetActive(true);
		OP4_1.SetActive(true);
		OP4_2.SetActive(true);
		OP4_3.SetActive(true);
		OP4_4.SetActive(true);
		if (PlayerPrefs.GetInt("grannygrampsboth") == 1 || PlayerPrefs.GetInt("DiffData") == 4)
		{
			OP4_SecKey.SetActive(true);
		}
		if (PlayerPrefs.GetInt("DiffData") == 3 || PlayerPrefs.GetInt("twoLocksOnOff") == 1)
		{
			OP4_Extreme.SetActive(true);
		}
		PlayerPrefs.SetInt("randomNR", 5);
	}

	private void placeObjects5()
	{
		OP5.SetActive(true);
		OP5_1.SetActive(true);
		OP5_2.SetActive(true);
		OP5_3.SetActive(true);
		if (PlayerPrefs.GetInt("grannygrampsboth") == 1 || PlayerPrefs.GetInt("DiffData") == 4)
		{
			OP5_SecKey.SetActive(true);
		}
		if (PlayerPrefs.GetInt("DiffData") == 3 || PlayerPrefs.GetInt("twoLocksOnOff") == 1)
		{
			OP5_Extreme.SetActive(true);
		}
		PlayerPrefs.SetInt("randomNR", 1);
	}

	// Color grading contrast and bloom intensity of the post-processing profile.
	private void setLook(float contrast, float bloomIntensity)
	{
		ColorGradingModel.Settings grading = CC.colorGrading.settings;
		grading.basic.contrast = contrast;
		CC.colorGrading.settings = grading;
		BloomModel.Settings bloom = CC.bloom.settings;
		bloom.bloom.intensity = bloomIntensity;
		CC.bloom.settings = bloom;
	}

	public virtual IEnumerator FadeText1(float startLevel, float endLevel, float duration)
	{
		for (float t = 0f; t < 1f; t += Time.deltaTime * fadeTextSpeed)
		{
			Color color = day1.color;
			color.a = Mathf.Lerp(startLevel, endLevel, t);
			day1.color = color;
			yield return null;
		}
	}

	public virtual IEnumerator FadeText2(float startLevel, float endLevel, float duration)
	{
		for (float t = 0f; t < 1f; t += Time.deltaTime * fadeTextSpeed)
		{
			Color color = day2.color;
			color.a = Mathf.Lerp(startLevel, endLevel, t);
			day2.color = color;
			yield return null;
		}
	}

	public virtual IEnumerator FadeText3(float startLevel, float endLevel, float duration)
	{
		for (float t = 0f; t < 1f; t += Time.deltaTime * fadeTextSpeed)
		{
			Color color = day3.color;
			color.a = Mathf.Lerp(startLevel, endLevel, t);
			day3.color = color;
			yield return null;
		}
	}

	public virtual IEnumerator FadeText4(float startLevel, float endLevel, float duration)
	{
		for (float t = 0f; t < 1f; t += Time.deltaTime * fadeTextSpeed)
		{
			Color color = day4.color;
			color.a = Mathf.Lerp(startLevel, endLevel, t);
			day4.color = color;
			yield return null;
		}
	}

	public virtual IEnumerator FadeText5(float startLevel, float endLevel, float duration)
	{
		for (float t = 0f; t < 1f; t += Time.deltaTime * fadeTextSpeed)
		{
			Color color = day5.color;
			color.a = Mathf.Lerp(startLevel, endLevel, t);
			day5.color = color;
			yield return null;
		}
	}

	public virtual IEnumerator FadeText5LD(float startLevel, float endLevel, float duration)
	{
		for (float t = 0f; t < 1f; t += Time.deltaTime * fadeTextSpeed)
		{
			Color color = day5LastDay.color;
			color.a = Mathf.Lerp(startLevel, endLevel, t);
			day5LastDay.color = color;
			yield return null;
		}
	}

	public virtual IEnumerator FadeText6(float startLevel, float endLevel, float duration)
	{
		for (float t = 0f; t < 1f; t += Time.deltaTime * fadeTextSpeed)
		{
			Color color = day6.color;
			color.a = Mathf.Lerp(startLevel, endLevel, t);
			day6.color = color;
			yield return null;
		}
	}

	// Replaces the teddy if the player moved it (and Slendrina has not appeared); true when a new one was spawned.
	private bool respawnTeddy()
	{
		if (!slendrinaAppeard && (bool)GameObject.Find("Teddy(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("Teddy(Clone)"));
			UnityEngine.Object.Instantiate(Teddy, TeddyPos.position, TeddyPos.rotation);
			return true;
		}
		return false;
	}

	private void goToSleep(string bedAnimation)
	{
		animationHolder.GetComponent<Animation>().CrossFade(bedAnimation);
		animationHolder.GetComponent<Animation>()["PlayerInBed"].speed = 1f;
		kliverUrBedLjud.SetActive(true);
	}

	private void wakeUp(int day)
	{
		playerInBed.SetActive(false);
		Player.SetActive(true);
		if (PlayerPrefs.GetInt("fogOnOff") == 1)
		{
			playerFlashlight.SetActive(true);
		}
		crouchButton.SetActive(true);
		allBedButtons.SetActive(true);
		FirstPersonController_Egen fpc = (FirstPersonController_Egen)Player.GetComponent(typeof(FirstPersonController_Egen));
		Footsteps steps = (Footsteps)playerHead.GetComponent(typeof(Footsteps));
		if (day == 3)
		{
			fpc.day3 = true;
			steps.day3 = true;
		}
		else if (day == 4)
		{
			fpc.day3 = false;
			steps.day3 = false;
			fpc.day4 = true;
			steps.day4 = true;
		}
		fpc.playerCaught = false;
		fpc.resetMouse();
		playerCam.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		Player.transform.localEulerAngles = new Vector3(0f, -180f, 0f);
		EnemyAIGranny granny = (EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny));
		if (PlayerPrefs.GetInt("DiffData") != 4 && PlayerPrefs.GetInt("grannygrampsboth") != 2)
		{
			granny.enabled = true;
		}
		granny.timerBed = 0f;
		granny.playerNearGranny = false;
		granny.babyIsShot = false;
		granny.timer = 20f;
		GrannyEyeColor.gameObject.GetComponent<Renderer>().material.color = new Color(0.588f, 0.588f, 0.588f, 1f);
		mittPrick.SetActive(true);
		kliverUrBedLjud.SetActive(false);
		granny.playerHiding = false;
		EnemyAIGrandpa granpa = (EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa));
		if (PlayerPrefs.GetInt("DiffData") != 4 && PlayerPrefs.GetInt("grannygrampsboth") != 1)
		{
			granpa.enabled = true;
		}
		granpa.timerBed = 0f;
		granpa.playerNearGranny = false;
		granpa.playerHiding = false;
		granpa.babyIsShot = false;
		granpa.timer = 20f;
		if (day == 3 || day == 5)
		{
			AudioListener.pause = false;
			Time.timeScale = 1f;
		}
		Cursor.visible = false;
		Screen.lockCursor = true;
	}

	public virtual IEnumerator newDay()
	{
		daysCounter += 1f;
		playerHead.GetComponent<Animation>().enabled = true;
		clipPlaneHolder.SetActive(true);
		Footsteps steps = (Footsteps)playerHead.GetComponent(typeof(Footsteps));
		steps.walkConcrete = true;
		steps.walkMatta = false;
		steps.walkWater = false;
		steps.playerCrouching = false;
		playerLandHardSound.SetActive(false);
		Player.GetComponent<CharacterController>().enabled = true;
		cameraShakeAnim.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		if (daysCounter == 2f)
		{
			fadeTextSpeed = 3f;
			((SoundEffectsPlayerInBed)soundHolder.GetComponent(typeof(SoundEffectsPlayerInBed))).startTextSound();
			yield return StartCoroutine(FadeText2(0f, 1f, 2f));
			yield return new WaitForSeconds(2f);
			if (respawnTeddy())
			{
				yield return new WaitForSeconds(0.5f);
				GameObject.Find("Teddy(Clone)").transform.name = "Teddy";
			}
			fadeTextSpeed = 1f;
			((backgroundSound)soundHolder2.GetComponent(typeof(backgroundSound))).fadeUp = true;
			yield return StartCoroutine(FadeText2(1f, 0f, 2f));
			allBedButtons.SetActive(false);
			day2Text.SetActive(false);
			goToSleep("PlayerInBed2");
			blackScreenTexture.CrossFadeAlpha(0f, 6f, false);
			yield return new WaitForSeconds(11f);
			wakeUp(2);
		}
		else if (daysCounter == 3f)
		{
			fadeTextSpeed = 3f;
			((SoundEffectsPlayerInBed)soundHolder.GetComponent(typeof(SoundEffectsPlayerInBed))).startTextSound();
			yield return StartCoroutine(FadeText3(0f, 1f, 2f));
			yield return new WaitForSeconds(2f);
			if (respawnTeddy())
			{
				yield return new WaitForSeconds(0.5f);
				GameObject.Find("Teddy(Clone)").transform.name = "Teddy";
			}
			fadeTextSpeed = 1f;
			((backgroundSound)soundHolder2.GetComponent(typeof(backgroundSound))).fadeUp = true;
			yield return StartCoroutine(FadeText3(1f, 0f, 2f));
			day3Text.SetActive(false);
			goToSleep("PlayerInBed3");
			blackScreenTexture.CrossFadeAlpha(0f, 6f, false);
			yield return new WaitForSeconds(11f);
			wakeUp(3);
		}
		else if (daysCounter == 4f)
		{
			fadeTextSpeed = 3f;
			((SoundEffectsPlayerInBed)soundHolder.GetComponent(typeof(SoundEffectsPlayerInBed))).startTextSound();
			yield return StartCoroutine(FadeText4(0f, 1f, 2f));
			yield return new WaitForSeconds(2f);
			if (respawnTeddy())
			{
				yield return new WaitForSeconds(0.5f);
				GameObject.Find("Teddy(Clone)").transform.name = "Teddy";
			}
			fadeTextSpeed = 1f;
			((backgroundSound)soundHolder2.GetComponent(typeof(backgroundSound))).fadeUp = true;
			yield return StartCoroutine(FadeText4(1f, 0f, 2f));
			allBedButtons.SetActive(false);
			day4Text.SetActive(false);
			goToSleep("PlayerInBed2");
			bloodscreenDay4.SetActive(true);
			bloodOnBed.SetActive(true);
			blackScreenTexture.CrossFadeAlpha(0f, 6f, false);
			yield return new WaitForSeconds(11f);
			wakeUp(4);
		}
		else if (daysCounter == 5f)
		{
			fadeTextSpeed = 3f;
			((SoundEffectsPlayerInBed)soundHolder.GetComponent(typeof(SoundEffectsPlayerInBed))).startTextSound();
			// Both difficulty branches of the original show the "last day" text.
			yield return StartCoroutine(FadeText5LD(0f, 1f, 2f));
			yield return new WaitForSeconds(2f);
			fadeTextSpeed = 1f;
			((backgroundSound)soundHolder2.GetComponent(typeof(backgroundSound))).fadeUp = true;
			yield return StartCoroutine(FadeText5LD(1f, 0f, 2f));
			allBedButtons.SetActive(false);
			day5LastDayText.SetActive(false);
			if (respawnTeddy())
			{
				yield return new WaitForSeconds(0.5f);
				GameObject.Find("Teddy(Clone)").transform.name = "Teddy";
			}
			goToSleep("PlayerInBed");
			blackScreenTexture.CrossFadeAlpha(0f, 6f, false);
			yield return new WaitForSeconds(11f);
			wakeUp(5);
		}
		else if (daysCounter == 6f)
		{
			playerDead dead = (playerDead)gameController.GetComponent(typeof(playerDead));
			if (PlayerPrefs.GetInt("DiffData") == 4)
			{
				StartCoroutine(dead.gameOverNoGranny());
			}
			else if (PlayerPrefs.GetInt("DiffGOsceneData") == 0)
			{
				PlayerPrefs.SetInt("DiffGOsceneData", 1);
				StartCoroutine(dead.startEndScene());
			}
			else if (PlayerPrefs.GetInt("DiffGOsceneData") == 1)
			{
				PlayerPrefs.SetInt("DiffGOsceneData", 2);
				StartCoroutine(dead.startEndScene2());
			}
			else if (PlayerPrefs.GetInt("DiffGOsceneData") == 2)
			{
				PlayerPrefs.SetInt("DiffGOsceneData", 3);
				StartCoroutine(dead.startEndScene3());
			}
			else if (PlayerPrefs.GetInt("DiffGOsceneData") == 3)
			{
				PlayerPrefs.SetInt("DiffGOsceneData", 0);
				StartCoroutine(dead.startEndScene4());
			}
		}
	}
}
