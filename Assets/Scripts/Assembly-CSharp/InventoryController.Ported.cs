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

// Ported from Annotated-Pseudocode/InventoryController.c (Granny: Chapter Two, IL2CPP x64).
public partial class InventoryController
{
	// Chapter Two: dropping the held item. CheckInventory is one else-if chain in the original (Avbitare first, hand
	// grenade last): it hides the held copy, clears its flag, spawns the world prefab at dropPoint and pushes it forward
	// by dropForce; the taser drops loaded if PickUp.havetaserGunArrow. Texts clear after 3 s. Meat respawns 30 s after
	// spawnNewMeat at one of three kitchen spots unless "NewSpawnMeat(Clone)" still exists.

	private void Start()
	{
		spawnMeatNumber = UnityEngine.Random.Range(1, 4);
		spawnMeatAt();
	}

	// Start and StartspawnNewMeat inline this in the original.
	private void spawnMeatAt()
	{
		GameObject spot;
		if (spawnMeatNumber == 1f)
		{
			spot = spawnMeat1;
		}
		else if (spawnMeatNumber == 2f)
		{
			spot = spawnMeat2;
		}
		else
		{
			if (spawnMeatNumber != 3f)
			{
				return;
			}
			spot = spawnMeat3;
		}
		UnityEngine.Object.Instantiate(newmeatKitchen, spot.transform.position, spot.transform.rotation);
	}

	private void Update()
	{
		if (textTimerOnOff)
		{
			textTimer += Time.deltaTime;
			if (textTimer > 3f)
			{
				textTimerOnOff = false;
				textTimer = 0f;
				((InventoryController)gameController.GetComponent(typeof(InventoryController))).NoText();
				((InventoryController)gameController.GetComponent(typeof(InventoryController))).NoObjectText();
			}
		}
	}

	public virtual void CheckInventory()
	{
		dropObjectButton.SetActive(false);
		Transform prefab;
		if (haveAvbitare)
		{
			avbitare.SetActive(false);
			haveAvbitare = false;
			prefab = newAvbitare;
		}
		else if (havedoorlock)
		{
			doorlock.SetActive(false);
			havedoorlock = false;
			prefab = newdoorlock;
		}
		else if (havecrowbar)
		{
			crowbar.SetActive(false);
			havecrowbar = false;
			prefab = newcrowbar;
		}
		else if (havesafekey)
		{
			safekey.SetActive(false);
			havesafekey = false;
			prefab = newsafekey;
		}
		else if (havepadlockkey)
		{
			padlockkey.SetActive(false);
			havepadlockkey = false;
			prefab = newpadlockkey;
		}
		else if (havehandle)
		{
			handle.SetActive(false);
			havehandle = false;
			prefab = newhandle;
		}
		else if (havesparkPlug)
		{
			sparkPlug.SetActive(false);
			havesparkPlug = false;
			prefab = newsparkPlug;
		}
		else if (haveboatKey)
		{
			boatKey.SetActive(false);
			haveboatKey = false;
			prefab = newboatKey;
		}
		else if (havegasCan)
		{
			gasCan.SetActive(false);
			havegasCan = false;
			prefab = newgasCan;
		}
		else if (haveshotGun)
		{
			shotGun.SetActive(false);
			haveshotGun = false;
			shootButton.SetActive(false);
			shootRay.SetActive(false);
			prefab = newshotGun;
		}
		else if (haveburWheel)
		{
			burWheel.SetActive(false);
			haveburWheel = false;
			prefab = newburWheel;
		}
		else if (haveboatRatt)
		{
			boatRatt.SetActive(false);
			haveboatRatt = false;
			prefab = newboatRatt;
		}
		else if (havetaserGun)
		{
			taserGun.SetActive(false);
			havetaserGun = false;
			shootTaserButton.SetActive(false);
			shootTaserRay.SetActive(false);
			prefab = ((PickUp)PickUpHolder.GetComponent(typeof(PickUp))).havetaserGunArrow ? newtaserGunLoaded : newtaserGun;
		}
		else if (haveweaponKey)
		{
			weaponKey.SetActive(false);
			haveweaponKey = false;
			prefab = newweaponKey;
		}
		else if (havesecurityKey)
		{
			securityKey.SetActive(false);
			havesecurityKey = false;
			prefab = newsecurityKey;
		}
		else if (havewrench)
		{
			wrench.SetActive(false);
			havewrench = false;
			prefab = newwrench;
		}
		else if (havespecialKey)
		{
			specialKey.SetActive(false);
			havespecialKey = false;
			prefab = newspecialKey;
		}
		else if (havevas)
		{
			vas.SetActive(false);
			havevas = false;
			prefab = newvas;
		}
		else if (havemeat)
		{
			meat.SetActive(false);
			havemeat = false;
			prefab = newmeat;
		}
		else if (havehelicopterKey)
		{
			helicopterKey.SetActive(false);
			havehelicopterKey = false;
			prefab = newhelicopterKey;
		}
		else if (haveductTape)
		{
			ductTape.SetActive(false);
			haveductTape = false;
			prefab = newductTape;
		}
		else if (havetavelbit1)
		{
			tavelbit1.SetActive(false);
			havetavelbit1 = false;
			prefab = newtavelbit1;
		}
		else if (havetavelbit2)
		{
			tavelbit2.SetActive(false);
			havetavelbit2 = false;
			prefab = newtavelbit2;
		}
		else if (havetavelbit3)
		{
			tavelbit3.SetActive(false);
			havetavelbit3 = false;
			prefab = newtavelbit3;
		}
		else if (haveglassFuse)
		{
			glassFuse.SetActive(false);
			haveglassFuse = false;
			prefab = newglassFuse;
		}
		else if (havehandgranat)
		{
			handgranat.SetActive(false);
			havehandgranat = false;
			throwButton.SetActive(false);
			prefab = newhandgranat;
		}
		else
		{
			textTimerOnOff = true;
			return;
		}
		dropObject = UnityEngine.Object.Instantiate(prefab, dropPoint.transform.position, dropPoint.transform.rotation);
		objectRB = dropObject.GetComponent<Rigidbody>();
		objectRB.AddRelativeForce(Vector3.forward * dropForce);
		textTimerOnOff = true;
	}

	public virtual void ThrowHandGrenade()
	{
		if (havehandgranat)
		{
			handgranat.SetActive(false);
			havehandgranat = false;
			throwButton.SetActive(false);
			dropButton.SetActive(false);
			dropObject = UnityEngine.Object.Instantiate(newhandgranatKastas, throwPoint.transform.position, throwPoint.transform.rotation);
			objectRB = dropObject.GetComponent<Rigidbody>();
			objectRB.AddRelativeForce(Vector3.forward * throwForce);
		}
	}

	public virtual void NoText()
	{
		GameObject[] texts = new GameObject[29]
		{
			NeedShotgunText, shotgunLoadedText, TaserGunLoadedText, NeedBoatKeyText, NeedCuttingPliersText, NeedCrowbarText,
			NeedPadlockKeyText, NeedGasolineText, NeedDoorHandleText, NeedHandWheelText, NeedSafeKeyText, NeedSparkPlugText,
			CantopenDoorYetText, NeedboatRattText, NeedtaserGunText, CantStartTheBoatYetText, NeedweaponKeyText,
			NeedsecurityKeyText, NeedwrenchText, NeedspecialKeyText, CantDoThatYetText, DirtyPlateText, needOpenGateFirst,
			somethingMissingHereText, youCanControlHelicopterText, NeedglassFuseText, NeedFixRotorBladeText,
			CantStartTheHelicopterYetText, ThisCanEndBadlyText
		};
		foreach (GameObject text in texts)
		{
			if (text == null)
			{
				return;
			}
			text.SetActive(false);
		}
		doorBlockedText.SetActive(false);
	}

	public virtual void NoObjectText()
	{
		GameObject[] texts = new GameObject[27]
		{
			pickUpButton, CrowbarText, PadlockKeyText, AvbitarTongText, SafeKeyText, DoorLockText, handleText, sparkPlugText,
			boatKeyText, gasCanText, shotGunText, ammoText, burWheelText, boatRattText, taserGunText, taserGunAmmoText,
			weaponKeyText, securityKeyText, wrenchText, specialKeyText, meatText, helicopterkeyText, ducttapeText,
			tavelbitText, glassfuseText, helicopterManualText, handgrenadeText
		};
		foreach (GameObject text in texts)
		{
			if (text == null)
			{
				return;
			}
			text.SetActive(false);
		}
	}

	public virtual void spawnNewMeat()
	{
		StartCoroutine(StartspawnNewMeat());
	}

	public virtual IEnumerator StartspawnNewMeat()
	{
		yield return new WaitForSeconds(30f);
		spawnMeatNumber = UnityEngine.Random.Range(1, 4);
		if (!(bool)GameObject.Find("NewSpawnMeat(Clone)"))
		{
			spawnMeatAt();
		}
	}
}
