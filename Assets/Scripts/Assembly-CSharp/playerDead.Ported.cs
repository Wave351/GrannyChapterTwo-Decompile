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

// Ported from Annotated-Pseudocode/playerDead.c (Granny: Chapter Two, IL2CPP x64).
public partial class playerDead
{
	// Chapter Two: the game-over scenes. Each clears ragdolls and chase music, hides the house sounds, Granny, Grandpa, the
	// baby and the helicopter symbol, shows its own GameOverScene, fades the music holders, fades the black screen out and
	// plays its sequence before FetchAds.toMainMenu: 1 = torture tub (tortyrtub.shootSpak), 2 = well monster, 3 = baby eats
	// the player, 4 = electrocution. Of the three background holders, two get fadeDown and the third fadeUp, which holder
	// differs per scene; that is what the original does. gameOverNoGranny just shows the end text.

	public virtual void Start()
	{
	}

	// Every end scene inlines these steps (scene 1 destroys the ragdolls first).
	private void clearChase()
	{
		((fadeUpDownTeddyMusic)babyHeartbeatHolder.GetComponent(typeof(fadeUpDownTeddyMusic))).grandpaChasing = false;
		((fadeUpDownTeddyMusic)babyHeartbeatHolder.GetComponent(typeof(fadeUpDownTeddyMusic))).grannyChasing = false;
	}

	private void destroyRagdolls()
	{
		if ((bool)GameObject.Find("GrannyRagdoll(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdoll(Clone)"));
		}
		if ((bool)GameObject.Find("GrannyRagdollShoot(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdollShoot(Clone)"));
		}
		if ((bool)GameObject.Find("GranpaRagdoll(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("GranpaRagdoll(Clone)"));
		}
		if ((bool)GameObject.Find("GranpaRagdollShoot(Clone)"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("GranpaRagdollShoot(Clone)"));
		}
	}

	private void hideHouse()
	{
		playerInBed.SetActive(false);
		pianoSound.SetActive(false);
		diskSound.SetActive(false);
		snarkSound.SetActive(false);
		granny.SetActive(false);
		granpa.SetActive(false);
		baby.SetActive(false);
		helicopterSymbol.SetActive(false);
	}

	private void fadeSounds(GameObject down1, GameObject down2, GameObject up)
	{
		musicHolder.SetActive(false);
		NightmareMusicHolder.SetActive(false);
		((backgroundSound)down1.GetComponent(typeof(backgroundSound))).fadeDown = true;
		((backgroundSound)down2.GetComponent(typeof(backgroundSound))).fadeDown = true;
		((backgroundSound)up.GetComponent(typeof(backgroundSound))).fadeUp = true;
		blackScreenTexture.CrossFadeAlpha(0f, 2f, false);
	}

	public virtual IEnumerator startEndScene()
	{
		destroyRagdolls();
		clearChase();
		hideHouse();
		GameOverScene1.SetActive(true);
		fadeSounds(OutsideSoundHolder, kloakSoundHolder, backgroundSoundHolder);
		yield return new WaitForSeconds(12.2f);
		((tortyrtub)gameController.GetComponent(typeof(tortyrtub))).shootSpak();
		yield return new WaitForSeconds(0.8f);
		blackScreenTextureEnd.SetActive(true);
		gameOverText.SetActive(true);
		yield return new WaitForSeconds(1f);
		grannyLaughSound.SetActive(true);
		yield return new WaitForSeconds(6f);
		((FetchAds)gameController.GetComponent(typeof(FetchAds))).toMainMenu();
	}

	public virtual IEnumerator startEndScene2()
	{
		clearChase();
		destroyRagdolls();
		hideHouse();
		monster.transform.position = monsterPos.position;
		GameOverScene2.SetActive(true);
		fadeSounds(OutsideSoundHolder, backgroundSoundHolder, kloakSoundHolder);
		yield return new WaitForSeconds(2f);
		monster.SetActive(true);
		monsterSplashSound.SetActive(true);
		yield return new WaitForSeconds(15f);
		monsterAttackSound.SetActive(true);
		monsterAnim.gameObject.GetComponent<Animation>().Play("attack");
		yield return new WaitForSeconds(2.8f);
		blackScreenTextureEnd.SetActive(true);
		gameOverText.SetActive(true);
		yield return new WaitForSeconds(2.8f);
		granpaLaugh.SetActive(true);
		yield return new WaitForSeconds(5f);
		((FetchAds)gameController.GetComponent(typeof(FetchAds))).toMainMenu();
	}

	public virtual IEnumerator startEndScene3()
	{
		clearChase();
		destroyRagdolls();
		hideHouse();
		GameOverScene3.SetActive(true);
		fadeSounds(kloakSoundHolder, backgroundSoundHolder, OutsideSoundHolder);
		yield return new WaitForSeconds(8f);
		meatOnGround.SetActive(true);
		yield return new WaitForSeconds(4.8f);
		babyScreamSound.SetActive(true);
		babyAnimEndScene.gameObject.GetComponent<Animation>().Play("walk");
		babyAnimEndScene.GetComponent<Animation>()["walk"].speed = 2f;
		yield return new WaitForSeconds(0.9f);
		blackScreenTextureEnd.SetActive(true);
		gameOverText.SetActive(true);
		babyEatSound.SetActive(true);
		yield return new WaitForSeconds(6f);
		((FetchAds)gameController.GetComponent(typeof(FetchAds))).toMainMenu();
	}

	public virtual IEnumerator startEndScene4()
	{
		clearChase();
		destroyRagdolls();
		Electric.SetActive(false);
		burlockUppe.SetActive(false);
		burlockNere.SetActive(true);
		hideHouse();
		GameOverScene4.SetActive(true);
		fadeSounds(OutsideSoundHolder, kloakSoundHolder, backgroundSoundHolder);
		yield return new WaitForSeconds(13.5f);
		HitTakLjud.SetActive(true);
		yield return new WaitForSeconds(1.8f);
		grandpaSound.SetActive(true);
		yield return new WaitForSeconds(4.2f);
		Electric.SetActive(true);
		yield return new WaitForSeconds(1f);
		smoke.SetActive(true);
		yield return new WaitForSeconds(6f);
		blackScreenTextureEnd.SetActive(true);
		gameOverText.SetActive(true);
		yield return new WaitForSeconds(1f);
		grannyLaughSound2.SetActive(true);
		yield return new WaitForSeconds(6f);
		((FetchAds)gameController.GetComponent(typeof(FetchAds))).toMainMenu();
	}

	public virtual IEnumerator gameOverNoGranny()
	{
		helicopterSymbol.SetActive(false);
		blackScreenTextureEnd.SetActive(true);
		gameOverText.SetActive(true);
		yield return new WaitForSeconds(4f);
		yield return new WaitForSeconds(3f);
		((FetchAds)gameController.GetComponent(typeof(FetchAds))).toMainMenu();
	}
}
