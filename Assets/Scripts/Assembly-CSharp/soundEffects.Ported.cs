using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/soundEffects.c (Granny: Chapter Two, IL2CPP x64).
public partial class soundEffects
{
	// Chapter Two: every method plays one clip through the cached AudioSource (field `audio`).

	public virtual void Start()
	{
		audio = GetComponent<AudioSource>();
	}

	public virtual void playerCaught()
	{
		audio.PlayOneShot(PCaught);
	}

	public virtual void playerCaughtNightmare()
	{
		audio.PlayOneShot(PCaughtNightmare);
	}

	public virtual void openExitDoor()
	{
		audio.PlayOneShot(exitDoorOpen);
	}

	public virtual void playerGetHit()
	{
		audio.PlayOneShot(playerHit);
	}

	public virtual void hukarSig()
	{
		audio.PlayOneShot(hukaSig);
	}

	public virtual void standUp()
	{
		audio.PlayOneShot(stand);
	}

	public virtual void underBed()
	{
		audio.PlayOneShot(bedNer);
	}

	public virtual void fromBed()
	{
		audio.PlayOneShot(bedUpp);
	}

	public virtual void manakinLook()
	{
		audio.PlayOneShot(manakin);
	}

	public virtual void CrossbowShoot()
	{
		audio.PlayOneShot(taserGunShoot);
	}

	public virtual void CrossbowLoad()
	{
		audio.PlayOneShot(taserGunLoad);
	}

	public virtual void CoffinIn()
	{
		audio.PlayOneShot(inCoffin);
	}

	public virtual void CoffinUt()
	{
		audio.PlayOneShot(OutCoffin);
	}

	public virtual void playerLandSound()
	{
		audio.PlayOneShot(landSound);
	}

	public virtual void playerLandBRSound()
	{
		audio.PlayOneShot(landBRSound);
	}

	public virtual void playerFallFloor()
	{
		audio.PlayOneShot(fallFloor);
	}

	public virtual void GunShoot()
	{
		audio.PlayOneShot(gunShot);
	}

	public virtual void GunShootOpen()
	{
		audio.PlayOneShot(gunShotOpen);
	}

	public virtual void loadShotgun()
	{
		audio.PlayOneShot(shotgunLoad);
	}

	public virtual void emptyShotgun()
	{
		audio.PlayOneShot(shotgunEmpty);
	}

	public virtual void loadedPickup()
	{
		audio.PlayOneShot(pickUpLoaded);
	}

	public virtual void clickStartButton()
	{
		audio.PlayOneShot(ClickStartButton);
	}

	public virtual void landInWater()
	{
		audio.PlayOneShot(plaskljud);
	}

	public virtual void TurnOnCam()
	{
		audio.PlayOneShot(turnOnCameras);
	}

	public virtual void SwitchCam()
	{
		audio.PlayOneShot(switchCam);
	}

	public virtual void InOutHeli()
	{
		audio.PlayOneShot(inoutHeli);
	}

	public virtual void playerLandJumpSound()
	{
		audio.PlayOneShot(landJumpSound);
	}
}
