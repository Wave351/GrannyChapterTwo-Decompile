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

// Ported from Annotated-Pseudocode/PickUp.c (Granny: Chapter Two, IL2CPP x64).
public partial class PickUp
{
	// Chapter Two pickup/use ray (rewritten from Granny 1.2: inventory flags live on InventoryController, which also
	// drops the held item via CheckInventory). E arms pickUp while the 4.5 m SeeRay points at something usable,
	// releasing E clears it, Space drops the held item. The tag dispatch has three tiers, as in the original:
	//  - item pickups (avbitare ... flashlight): no audio() call afterwards;
	//  - uses (placedoorlock, woodlock ... fixrotor): each ends with audio(), which clears playSound;
	//  - anything else: vinddoorbom/litenbom/Untagged and unknown tags end with NoObjectText();
	//    "smalldoorLocked" only clears readyPickUp.
	// "Need X" messages: first-tier ones only show the text, second-tier ones also reset textTimer (both run for 3 s,
	// then InventoryController.NoText()). Branch differences (texts left on, sounds) are kept as compiled.

	public virtual void Start()
	{
		layerMask = ~(int)layerMask;
	}

	private InventoryController Inv()
	{
		return (InventoryController)gameController.GetComponent(typeof(InventoryController));
	}

	private CheckExitDoor Exit()
	{
		return (CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor));
	}

	private AudioSource Sound()
	{
		return GetComponent<AudioSource>();
	}

	// LAB_1803fb545 in the original: show a message for textTimer seconds.
	private void ShowText(GameObject text)
	{
		text.SetActive(true);
		textTimerOnOff = true;
	}

	// LAB_1803f5563: second-tier message (timer restarted, then audio()).
	private void ShowTextRestart(GameObject text)
	{
		textTimer = 0f;
		text.SetActive(true);
		textTimerOnOff = true;
		audio();
	}

	// Common end of a first-tier pickup: hide the item text, play the pickup clip.
	private void PickedUp(GameObject item, GameObject text, AudioClip clip)
	{
		item.SetActive(true);
		dropObjectButton.SetActive(true);
		mittenRing.SetActive(false);
		text.SetActive(false);
		Sound().PlayOneShot(clip);
	}

	// LAB_1803f9791: item shown, mitten ring hidden twice, item text left as is.
	private void PickedUpKeepText(GameObject item)
	{
		item.SetActive(true);
		dropObjectButton.SetActive(true);
		mittenRing.SetActive(false);
		mittenRing.SetActive(false);
		Sound().PlayOneShot(plockaUppObject);
	}

	private void Looking(GameObject text)
	{
		readyPickUp = true;
		mittenRing.SetActive(true);
		if (text != null)
		{
			text.SetActive(true);
		}
	}

	public virtual void Update()
	{
		if (Input.GetKeyDown(KeyCode.E))
		{
			if (!((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).menuEnabled && readyPickUp)
			{
				pickUp = true;
			}
		}
		else if (Input.GetKeyUp(KeyCode.E))
		{
			readyPickUp = false;
			pickUp = false;
		}
		else if (Input.GetKeyDown(KeyCode.Space) && !((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).menuEnabled && dropObjectButton.activeSelf)
		{
			Inv().CheckInventory();
			Inv().NoObjectText();
		}
		Vector3 direction = SeeRay.transform.TransformDirection(Vector3.forward);
		if (!playerTaken)
		{
			RaycastHit hit;
			if (!Physics.Raycast(SeeRay.transform.position, direction, out hit, 4.5f, layerMask))
			{
				readyPickUp = false;
				mittenRing.SetActive(false);
				spinnSymbol.SetActive(false);
				Inv().NoObjectText();
			}
			else
			{
				HandleHit(hit);
			}
		}
		else
		{
			readyPickUp = false;
			spinnSymbol.SetActive(false);
		}
		if (textTimerOnOff)
		{
			textTimer += Time.deltaTime;
			if (textTimer > 3f)
			{
				textTimerOnOff = false;
				textTimer = 0f;
				Inv().NoText();
			}
		}
	}

	private void HandleHit(RaycastHit hit)
	{
		GameObject target = hit.collider.gameObject;
		string tag = target.tag;
		InventoryController inv;
		if (tag == "avbitare")
		{
			Looking(AvbitarTongText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().haveAvbitare = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUp(avbitare, AvbitarTongText, plockaUppObject);
			}
		}
		else if (tag == "doorLock")
		{
			Looking(DoorLockText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havedoorlock = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUp(doorlock, DoorLockText, plockaUppObject);
			}
		}
		else if (tag == "crowbar")
		{
			Looking(CrowbarText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havecrowbar = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUp(crowbar, CrowbarText, plockaUppCrowbar);
			}
		}
		else if (tag == "safekey")
		{
			Looking(safeKeyText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havesafekey = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUp(safekey, safeKeyText, plockaUppNyckel);
			}
		}
		else if (tag == "padlockkey")
		{
			Looking(PadlockkeyText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havepadlockkey = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUp(padlockkey, PadlockkeyText, plockaUppNyckel);
			}
		}
		else if (tag == "handle")
		{
			Looking(handleText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havehandle = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUp(handle, handleText, plockaUppObject);
			}
		}
		else if (tag == "sparkplug")
		{
			Looking(sparkPlugText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havesparkPlug = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUp(sparkPlug, sparkPlugText, plockaUppObject);
			}
		}
		else if (tag == "boatkey")
		{
			Looking(boatKeyText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().haveboatKey = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUp(boatKey, boatKeyText, plockaUppObject);
			}
		}
		else if (tag == "gascan")
		{
			Looking(gasCanText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havegasCan = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUp(gasCan, gasCanText, plockaUppGascan);
			}
		}
		else if (tag == "shotgun")
		{
			Looking(ShotgunText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().haveshotGun = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				shotGun.SetActive(true);
				checkShotgun gun = (checkShotgun)gameController.GetComponent(typeof(checkShotgun));
				soundEffects sounds = (soundEffects)soundHolder.GetComponent(typeof(soundEffects));
				if (!gun.Loaded)
				{
					oldShotgunAnim.GetComponent<Animation>().Play("OpenEmpty");
					shootButton.SetActive(false);
					shootRay.SetActive(false);
					sounds.emptyShotgun();
				}
				else
				{
					oldShotgunAnim.GetComponent<Animation>().Play("Load");
					shootButton.SetActive(true);
					shootRay.SetActive(true);
					sounds.loadedPickup();
				}
				dropObjectButton.SetActive(true);
				mittenRing.SetActive(false);
				ShotgunText.SetActive(false);
				Sound().PlayOneShot(plockaUppObject);
			}
		}
		else if (tag == "ammo")
		{
			Looking(AmmoText);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().haveshotGun)
				{
					Inv().NoText();
					ShowText(NeedShotgunText);
					return;
				}
				checkShotgun gun = (checkShotgun)gameController.GetComponent(typeof(checkShotgun));
				if (gun.HowMuchAmmo < 2f)
				{
					gun.HowMuchAmmo += 1f;
					((checkShotgun)gameController.GetComponent(typeof(checkShotgun))).Loaded = true;
					((shootGun)shootRay.GetComponent(typeof(shootGun))).readyToShoot = true;
					UnityEngine.Object.Destroy(hit.collider.gameObject);
					shootButton.SetActive(true);
					shootRay.SetActive(true);
					oldShotgunAnim.GetComponent<Animation>().Play("Load");
					mittenRing.SetActive(false);
					AmmoText.SetActive(false);
					Sound().PlayOneShot(plockaUppObject);
					((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).loadShotgun();
				}
				else if (((checkShotgun)gameController.GetComponent(typeof(checkShotgun))).HowMuchAmmo == 2f)
				{
					oldShotgunLoaded = true;
					ShowText(ShotgunLoadedText);
				}
			}
		}
		else if (tag == "doorburwheel")
		{
			Looking(burwheelText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().haveburWheel = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUp(burWheel, burwheelText, plockaUppObject);
			}
		}
		else if (tag == "boatratt")
		{
			Looking(boatRattText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().haveboatRatt = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUp(boatRatt, boatRattText, plockaUppObject);
			}
		}
		else if (tag == "tasergun")
		{
			Looking(taserGunText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havetaserGun = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				taserGun.SetActive(true);
				if (!havetaserGunArrow)
				{
					taserGunArrow.SetActive(false);
				}
				else
				{
					taserGunArrow.SetActive(true);
					shootTaserButton.SetActive(true);
					shootTaserRay.SetActive(true);
				}
				dropObjectButton.SetActive(true);
				mittenRing.SetActive(false);
				taserGunText.SetActive(false);
				Sound().PlayOneShot(plockaUppObject);
			}
		}
		else if (tag == "taserarrow")
		{
			Looking(taserGunAmmoText);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().havetaserGun)
				{
					ShowText(NeedtaserGunText);
				}
				else if (!havetaserGunArrow)
				{
					havetaserGunArrow = true;
					taserGunArrow.SetActive(true);
					shootTaserButton.SetActive(true);
					shootTaserRay.SetActive(true);
					taserGunAmmoText.SetActive(false);
					UnityEngine.Object.Destroy(hit.collider.gameObject);
				}
				else
				{
					ShowText(TaserGunLoadedText);
				}
			}
		}
		else if (tag == "weaponkey")
		{
			Looking(weaponKeyText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().haveweaponKey = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUp(weaponKey, weaponKeyText, plockaUppObject);
			}
		}
		else if (tag == "securitykey")
		{
			Looking(securityKeyText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havesecurityKey = true;
				((granpaRestart)gameController.GetComponent(typeof(granpaRestart))).SecurityKeyGone = true;
				((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).haveSecurityKey = false;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUp(securityKey, securityKeyText, plockaUppObject);
			}
		}
		else if (tag == "wrench")
		{
			Looking(wrenchText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havewrench = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUp(wrench, wrenchText, plockaUppObject);
			}
		}
		else if (tag == "specialkey")
		{
			Looking(specialKeyText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havespecialKey = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUp(specialKey, specialKeyText, plockaUppObject);
			}
		}
		else if (tag == "vas")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havevas = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUpKeepText(vas);
			}
		}
		else if (tag == "meat")
		{
			Looking(meatText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havemeat = true;
				Inv().spawnNewMeat();
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUpKeepText(meat);
			}
		}
		else if (tag == "helicopterkey")
		{
			Looking(helicopterkeyText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havehelicopterKey = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUpKeepText(helicopterKey);
			}
		}
		else if (tag == "ducttape")
		{
			Looking(ducttapeText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().haveductTape = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUpKeepText(ductTape);
			}
		}
		else if (tag == "tavlabit1")
		{
			Looking(tavlabitText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havetavelbit1 = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUpKeepText(tavelbit1);
			}
		}
		else if (tag == "tavlabit2")
		{
			Looking(tavlabitText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havetavelbit2 = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUpKeepText(tavelbit2);
			}
		}
		else if (tag == "tavlabit3")
		{
			Looking(tavlabitText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havetavelbit3 = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUpKeepText(tavelbit3);
			}
		}
		else if (tag == "glassfuse")
		{
			Looking(glassfuseText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().haveglassFuse = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				PickedUpKeepText(glassFuse);
			}
		}
		else if (tag == "helimanual")
		{
			Looking(helicopterManualText);
			if (pickUp)
			{
				pickUp = false;
				Exit().playerReadManual = true;
				helicopterSymbol.SetActive(true);
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				mittenRing.SetActive(false);
				Sound().PlayOneShot(readHeliManual);
				helicopterManualText.SetActive(false);
				ShowText(youCanControlHelicopterText);
			}
		}
		else if (tag == "handgranat")
		{
			Looking(handgrenadeText);
			if (pickUp)
			{
				pickUp = false;
				Inv().CheckInventory();
				Inv().havehandgranat = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
				throwButton.SetActive(true);
				PickedUpKeepText(handgranat);
			}
		}
		else if (tag == "flashlight")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				flashlightPlayer.SetActive(true);
				startLightPlayer.SetActive(false);
				Exit().playerHaveFlashlight = true;
				UnityEngine.Object.Destroy(hit.collider.gameObject);
			}
		}
		else
		{
			if (!HandleUse(hit, tag))
			{
				return;
			}
			audio();
		}
	}

	// Second and third tier. Returns false where the original jumps past the closing audio() call.
	private bool HandleUse(RaycastHit hit, string tag)
	{
		GameObject target = hit.collider.gameObject;
		if (tag == "placedoorlock")
		{
			if (Inv().havedoorlock)
			{
				readyPickUp = true;
				mittenRing.SetActive(true);
			}
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().havedoorlock)
				{
					Inv().NoText();
					textTimer = 0f;
					audio();
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					target.GetComponent<PlaceDoorLock>().placeLock();
					doorlock.SetActive(false);
					Inv().havedoorlock = false;
					Sound().PlayOneShot(placeDoorLockSound);
					pickUp = false;
					dropObject = false;
					dropObjectButton.SetActive(false);
					mittenRing.SetActive(false);
				}
			}
		}
		else if (tag == "woodlock")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().havecrowbar)
				{
					Inv().NoText();
					ShowTextRestart(NeedCrowbarText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					target.GetComponent<Animation>().Play("openWoodlock");
					Sound().PlayOneShot(breakWoodlock);
					target.tag = "Untagged";
				}
			}
		}
		else if (tag == "kabel")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().haveAvbitare)
				{
					Inv().NoText();
					ShowTextRestart(NeedCuttingPliersText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					Exit().electricityBort = true;
					electricityHolder.SetActive(false);
					greenLamp.SetActive(true);
					redLamp.SetActive(false);
					kabelAv.SetActive(true);
					target.SetActive(false);
					Sound().PlayOneShot(klippKabelSound);
				}
			}
		}
		else if (tag == "chain")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().haveAvbitare)
				{
					Inv().NoText();
					ShowTextRestart(NeedCuttingPliersText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					if (chainCounter < 1f)
					{
						chainCounter += 1f;
						target.GetComponent<Animation>().Play("CutChain");
						target.GetComponent<BoxCollider>().enabled = false;
					}
					else
					{
						if (chainCounter != 1f)
						{
							return true;
						}
						target.GetComponent<Animation>().Play("CutChain");
						target.GetComponent<BoxCollider>().enabled = false;
						boxLockVind.GetComponent<Rigidbody>().isKinematic = false;
						PushboxLockVind.SetActive(true);
						NOS.SetActive(true);
					}
					Sound().PlayOneShot(breakWoodlock);
				}
			}
		}
		else if (tag == "planka")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().havecrowbar)
				{
					Inv().NoText();
					ShowTextRestart(NeedCrowbarText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					if (plankaCounter <= 1f)
					{
						plankaCounter += 1f;
						((Rigidbody)target.GetComponent(typeof(Rigidbody))).isKinematic = false;
						target.tag = "Untagged";
						Sound().PlayOneShot(breakWoodlock);
						if (plankaCounter == 2f)
						{
							Exit().plankorBort = true;
						}
					}
				}
			}
		}
		else if (tag == "padlock")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().havepadlockkey)
				{
					Inv().NoText();
					ShowTextRestart(NeedPadlockKeyText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					Exit().hangLockBort = true;
					((Rigidbody)target.GetComponent(typeof(Rigidbody))).isKinematic = false;
					target.tag = "Untagged";
					chainMainDoor.GetComponent<Animation>().Play("ChainMainDoor");
					Sound().PlayOneShot(removePadlockSound);
				}
			}
		}
		else if (tag == "padlockkloak")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().havepadlockkey)
				{
					Inv().NoText();
					ShowTextRestart(NeedPadlockKeyText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					((Rigidbody)target.GetComponent(typeof(Rigidbody))).isKinematic = false;
					kloakSpak.SetActive(true);
					target.tag = "Untagged";
					kloakLockerDoor.gameObject.tag = "kloaklocker";
					Sound().PlayOneShot(removePadlockSound);
				}
			}
		}
		else if (tag == "kloaklocker")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!playSound)
				{
					playSound = true;
					target.GetComponent<Animation>().Play("kloakLockerOpen");
					target.tag = "Untagged";
					Sound().PlayOneShot(openKloakLockerSound);
				}
			}
		}
		else if (tag == "kloakspak")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!playSound)
				{
					playSound = true;
					Exit().grindBoatBort = true;
					target.GetComponent<Animation>().Play("kloakSpak");
					grindKloak.gameObject.GetComponent<Animation>().Play("GrindKloakOpen");
					GrindWaterSound.SetActive(true);
					target.tag = "Untagged";
					Sound().PlayOneShot(PullKloakSpakSound);
				}
			}
		}
		else if (tag == "handwheelplace")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().haveburWheel)
				{
					Inv().NoText();
					ShowTextRestart(NeedHandWheelText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					Inv().haveburWheel = false;
					handWheelInPlace.SetActive(true);
					handWheelInPlaceGlow.SetActive(false);
					burWheel.SetActive(false);
					target.tag = "Untagged";
					pickUp = false;
					dropObject = false;
					dropObjectButton.SetActive(false);
					mittenRing.SetActive(false);
					Sound().PlayOneShot(placeHandWheelSound);
				}
			}
		}
		else if (tag == "handwheelspinn")
		{
			readyPickUp = true;
			spinnSymbol.SetActive(true);
			mittenRing.SetActive(true);
			if (pickUp)
			{
				pickUp = false;
				if (!playSound)
				{
					bool symbol;
					if (!Exit().hardLockActivated)
					{
						playSound = true;
						Exit().burBort = true;
						target.GetComponent<Animation>().Play("handWheelSpinn");
						target.tag = "Untagged";
						symbol = false;
					}
					else
					{
						if (!hardLockOK)
						{
							target.GetComponent<Animation>().Play("handWheelBlocked");
							Inv().NoText();
							Sound().PlayOneShot(blockedHandWheelSound);
							ShowTextRestart(CantDoThatYetText);
							return false;
						}
						playSound = true;
						Exit().burBort = true;
						target.GetComponent<Animation>().Play("handWheelSpinn");
						target.tag = "Untagged";
						// The original shows the spin symbol again on this path.
						symbol = true;
					}
					spinnSymbol.SetActive(symbol);
					pickUp = false;
					mittenRing.SetActive(false);
					Sound().PlayOneShot(spinnHandWheelSound);
					StartCoroutine(OpenBurDoor());
				}
			}
		}
		else if (tag == "doorhandleplace")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().havehandle)
				{
					Inv().NoText();
					ShowTextRestart(NeedDoorHandleText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					Exit().handtagOK = true;
					handle.SetActive(false);
					Inv().havehandle = false;
					target.tag = "LeaveHouse";
					doorHandleMainDoor.SetActive(true);
					doorHandleMainDoorGlow.SetActive(false);
					pickUp = false;
					dropObject = false;
					dropObjectButton.SetActive(false);
					Sound().PlayOneShot(placeHandtagSound);
				}
			}
		}
		else if (tag == "LeaveHouse")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!playSound)
				{
					playSound = true;
					StartCoroutine(Exit().openExitdoor());
					Sound().PlayOneShot(tryckNerHandtagSound);
				}
			}
		}
		else if (tag == "boatrattplace")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().haveboatRatt)
				{
					Inv().NoText();
					ShowTextRestart(NeedboatRattText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					Exit().rattBoatOK = true;
					boatRatt.SetActive(false);
					Inv().haveboatRatt = false;
					target.tag = "Untagged";
					boatRattInPlace.SetActive(true);
					dropObjectButton.SetActive(false);
					Sound().PlayOneShot(boatrattInPlaceSound);
				}
			}
		}
		else if (tag == "safedoor")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().havesafekey)
				{
					Sound().PlayOneShot(safeDoorLockedSound);
					Inv().NoText();
					ShowTextRestart(NeedSafeKeyText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					target.GetComponent<Animation>().Play("SafeDoorOpen");
					target.tag = "Untagged";
					Sound().PlayOneShot(safeDoorSound);
				}
			}
		}
		else if (tag == "sparkplugplace")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().havesparkPlug)
				{
					Inv().NoText();
					ShowTextRestart(NeedSparkPlugText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					Exit().sparkPlugOK = true;
					Inv().havesparkPlug = false;
					sparkPlugInPlace.SetActive(true);
					sparkPlug.SetActive(false);
					target.tag = "Untagged";
					PlacedEnd();
				}
			}
		}
		else if (tag == "gasolineplace" || tag == "gasolineplaceHeli")
		{
			// Filling itself is done by fillingFuel; this only shows the hint.
			readyPickUp = true;
			mittenRing.SetActive(!Inv().havegasCan);
			if (pickUp)
			{
				pickUp = false;
				if (Inv().havegasCan)
				{
					mittenRing.SetActive(false);
				}
				else
				{
					Inv().NoText();
					ShowTextRestart(NeedGasolineText);
					return false;
				}
			}
		}
		else if (tag == "weaponlockerdoor")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().haveweaponKey)
				{
					Inv().NoText();
					ShowTextRestart(NeedweaponKeyText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					target.GetComponent<Animation>().Play("WeaponLockerDoorOpen");
					target.tag = "Untagged";
					Sound().PlayOneShot(openWeaponDoorSound);
					placeExtraAmmoBur();
				}
			}
		}
		else if (tag == "screw")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().havewrench)
				{
					Inv().NoText();
					ShowTextRestart(NeedwrenchText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					hardLockOK = true;
					target.GetComponent<Animation>().Play("screwOut");
					target.tag = "Untagged";
					Sound().PlayOneShot(screwSound);
				}
			}
		}
		else if (tag == "specialkeyhole")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().havespecialKey)
				{
					Inv().NoText();
					ShowTextRestart(NeedspecialKeyText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					specialKeyInPlace.SetActive(true);
					target.tag = "Untagged";
					Inv().havespecialKey = false;
					specialKey.SetActive(false);
					ExtremeLockGaller.gameObject.GetComponent<Animation>().Play("ExtremeGallerOpen");
					ExtremeNavStopper.SetActive(false);
					pickUp = false;
					dropObject = false;
					dropObjectButton.SetActive(false);
					mittenRing.SetActive(false);
					Sound().PlayOneShot(specialKeyInPlaceSound);
				}
			}
		}
		else if (tag == "plate")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().havemeat)
				{
					Inv().NoText();
					ShowTextRestart(DirtyPlateText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					((EnemyAIBaby)baby.GetComponent(typeof(EnemyAIBaby))).meatOnPlate = true;
					meatOnPlate.SetActive(true);
					Inv().havemeat = false;
					meat.SetActive(false);
					pickUp = false;
					dropObject = false;
					dropObjectButton.SetActive(false);
					mittenRing.SetActive(false);
					Sound().PlayOneShot(placeMeatSound);
				}
			}
		}
		else if (tag == "screwBY")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().havewrench)
				{
					Inv().NoText();
					ShowTextRestart(NeedwrenchText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					target.GetComponent<Animation>().Play("screwOut");
					target.tag = "Untagged";
					Sound().PlayOneShot(screwSound);
					StartCoroutine(relaseBackyardLucka());
				}
			}
		}
		else if (tag == "diary")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!playSound)
				{
					playSound = true;
					target.GetComponent<Animation>().Play("diaryMove");
					target.tag = "Untagged";
					Sound().PlayOneShot(diaryMoveSound);
					StartCoroutine(bokhyllaMoves());
				}
			}
		}
		else if (tag == "pictureholder")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				InventoryController inv = Inv();
				GameObject piece;
				if (inv.havetavelbit1)
				{
					if (playSound)
					{
						return true;
					}
					playSound = true;
					tavelbit1InPlace.SetActive(true);
					Inv().havetavelbit1 = false;
					piece = tavelbit1;
				}
				else if (inv.havetavelbit2)
				{
					if (playSound)
					{
						return true;
					}
					playSound = true;
					tavelbit2InPlace.SetActive(true);
					Inv().havetavelbit2 = false;
					piece = tavelbit2;
				}
				else if (inv.havetavelbit3)
				{
					if (playSound)
					{
						return true;
					}
					playSound = true;
					tavelbit3InPlace.SetActive(true);
					Inv().havetavelbit3 = false;
					piece = tavelbit3;
				}
				else
				{
					Inv().NoText();
					ShowTextRestart(somethingMissingHereText);
					return false;
				}
				piece.SetActive(false);
				tavlaBitarCounter += 1f;
				if (tavlaBitarCounter == 3f)
				{
					target.tag = "Untagged";
					tavelbitdoor.gameObject.tag = "innerdoorClosed";
					tavelbitdoorLock.gameObject.GetComponent<Animation>().Play("tavelLockOpen");
					Sound().PlayOneShot(tavelbitdoorLockSound);
				}
				PlacedEnd();
			}
		}
		else if (tag == "glassfuseholder")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().haveglassFuse)
				{
					Inv().NoText();
					ShowTextRestart(NeedGlassfuseText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					glassfuseInPlace.SetActive(true);
					target.tag = "Untagged";
					Inv().haveglassFuse = false;
					glassFuse.SetActive(false);
					((FallluckaTrigger)falluckaTrigger.GetComponent(typeof(FallluckaTrigger))).falluckaDisarmed = true;
					falluckaLampa.gameObject.GetComponent<Renderer>().material.color = new Color(0f, 1f, 0f, 1f);
					falluckaLockedSound.SetActive(true);
					pickUp = false;
					dropObject = false;
					dropObjectButton.SetActive(false);
					mittenRing.SetActive(false);
					Sound().PlayOneShot(sparkPlugInPlaceSound);
				}
			}
		}
		else if (tag == "fixrotor")
		{
			Looking(null);
			if (pickUp)
			{
				pickUp = false;
				if (!Inv().haveductTape)
				{
					Inv().NoText();
					ShowTextRestart(NeedToFixThatText);
					return false;
				}
				if (!playSound)
				{
					playSound = true;
					Exit().rotorIsFixed = true;
					Inv().haveductTape = false;
					ductTape.SetActive(false);
					heliRotorFixed.SetActive(true);
					heliRotorBroken.SetActive(false);
					pickUp = false;
					dropObject = false;
					dropObjectButton.SetActive(false);
					mittenRing.SetActive(false);
					Sound().PlayOneShot(tejparRotor);
				}
			}
		}
		else
		{
			if (tag == "vinddoorbom")
			{
				Looking(null);
				if (pickUp)
				{
					pickUp = false;
					target.GetComponent<Animation>().Play("VindDoorBomOpen");
					Sound().PlayOneShot(bomSound);
					doorVindBom.gameObject.tag = "innerdoorClosed";
					mittenRing.SetActive(false);
					target.tag = "Untagged";
				}
			}
			else if (tag == "litenbom")
			{
				Looking(null);
				if (pickUp)
				{
					pickUp = false;
					target.GetComponent<Animation>().Play("litenBomOpen");
					Sound().PlayOneShot(bomSound);
					doorSovrumBom.gameObject.tag = "innerdoorClosed";
					mittenRing.SetActive(false);
					doorSovrumCarve.SetActive(false);
					target.tag = "Untagged";
				}
			}
			else if (tag == "Untagged")
			{
				readyPickUp = false;
				mittenRing.SetActive(false);
				spinnSymbol.SetActive(false);
			}
			else if (tag != "golv" && tag != "grus" && tag != "car" && tag == "smalldoorLocked")
			{
				readyPickUp = false;
				return false;
			}
			Inv().NoObjectText();
			return false;
		}
		return true;
	}

	// LAB_1803f5e71: shared end of sparkplugplace and pictureholder.
	private void PlacedEnd()
	{
		pickUp = false;
		dropObject = false;
		dropObjectButton.SetActive(false);
		mittenRing.SetActive(false);
		Sound().PlayOneShot(sparkPlugInPlaceSound);
	}

	public virtual IEnumerator OpenBurDoor()
	{
		yield return new WaitForSeconds(1.8f);
		burDoorClosed.SetActive(false);
		burDoorOpen.SetActive(true);
	}

	public virtual void placeExtraAmmoBur()
	{
		int diff = PlayerPrefs.GetInt("DiffData");
		if (diff == 0 || (diff != 1 && diff != 2 && diff != 3 && PlayerPrefs.GetInt("DiffData") == 4))
		{
			extraAmmo1.SetActive(true);
			extraAmmo2.SetActive(true);
			extraAmmo3.SetActive(true);
		}
		else if (diff == 1)
		{
			extraAmmo1.SetActive(true);
			extraAmmo2.SetActive(true);
			extraAmmo3.SetActive(true);
			extraAmmo4.SetActive(true);
			extraAmmo5.SetActive(true);
		}
		else if (diff == 2)
		{
			extraAmmo1.SetActive(true);
		}
	}

	public virtual void audio()
	{
		playSound = false;
	}

	public virtual IEnumerator bokhyllaMoves()
	{
		yield return new WaitForSeconds(2f);
		Bokhylla.GetComponent<Animation>().Play("BokhyllaMove");
		BokhyllaSound.SetActive(true);
		yield return new WaitForSeconds(5f);
		BokhyllaSound.SetActive(false);
	}

	public virtual IEnumerator relaseBackyardLucka()
	{
		yield return new WaitForSeconds(1.1f);
		vevBackyard.GetComponent<Animation>().Play("Vevlucka");
		vevBackyardSound.SetActive(true);
		stopWaterUppe.SetActive(false);
		stopWaterNere.SetActive(true);
		monsterBackyard.SetActive(false);
	}
}
