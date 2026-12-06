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

// Ported from Annotated-Pseudocode/openDoors.c (Granny: Chapter Two, IL2CPP x64).
public partial class openDoors
{
	// Chapter Two: the "use" ray (4 m from doorRay, inverted layerMask). E or the open button sets openTheDoor; whatever
	// the ray hits decides what happens, as one else-if chain on the hit tag: doors, lockers, drawers, cabins, the camera
	// system (cambutton turns it on, camchange cycles 1-5), microwave/piano/radio callers, the torture lever, the window
	// (PlayerWindowController jumpOut/jumpIn), the backyard clock, ammo and the grenade box. A locked security door opens
	// with the security key (OpenCloseSecDoor.tagName becomes "innerdoorClosed"), otherwise shows its text for 3 s.
	// Nothing hit or an unknown tag hides the button. One-shot items (microwave, piano lid, clock hatches,
	// bathroom cabinet, grenade box) untag themselves after use.

	public virtual void Start()
	{
		layerMask = ~(int)layerMask;
	}

	private Animation hitAnimation(RaycastHit hit)
	{
		return hit.collider.gameObject.GetComponent<Animation>();
	}

	private void showText(GameObject text)
	{
		((InventoryController)gameController.GetComponent(typeof(InventoryController))).NoText();
		textTimer = 0f;
		text.SetActive(true);
		textTimerOnOff = true;
	}

	public virtual void Update()
	{
		if (Input.GetKeyDown(KeyCode.E) && !((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).menuEnabled && (bool)openDoorButton)
		{
			openTheDoor = true;
			playSound = false;
		}
		Vector3 direction = doorRay.transform.TransformDirection(Vector3.forward);
		RaycastHit hit;
		if (!playerTaken)
		{
			if (Physics.Raycast(doorRay.transform.position, direction, out hit, 4f, layerMask))
			{
				useHit(hit);
			}
			else
			{
				noHit();
			}
		}
		if (textTimerOnOff)
		{
			textTimer += Time.deltaTime;
			if (textTimer > 3f)
			{
				textTimerOnOff = false;
				textTimer = 0f;
				((InventoryController)gameController.GetComponent(typeof(InventoryController))).NoText();
			}
		}
	}

	private void noHit()
	{
		openDoorButton.SetActive(false);
		openTheDoor = false;
		if (mittenRingActive)
		{
			mittenRingActive = false;
		}
	}

	private void useHit(RaycastHit hit)
	{
		string tag = hit.collider.gameObject.tag;
		if (tag == "innerdoorClosed")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				hitAnimation(hit).Play("HouseDoorOpen");
			}
		}
		else if (tag == "innerdoorOpen")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				hitAnimation(hit).Play("HouseDoorClose");
			}
		}
		else if (tag == "innerdoorLocked")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor && !playSound)
			{
				playSound = true;
				if (((InventoryController)gameController.GetComponent(typeof(InventoryController))).havesecurityKey)
				{
					((OpenCloseSecDoor)securityDoor.GetComponent(typeof(OpenCloseSecDoor))).tagName = "innerdoorClosed";
					hitAnimation(hit).Play("HouseDoorOpen");
				}
				else
				{
					showText(NeedsecurityKeyText);
					hitAnimation(hit).Play("HouseDoorLocked");
				}
			}
		}
		else if (tag == "playerLockedDoor")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor && !playSound)
			{
				playSound = true;
				hitAnimation(hit).Play("HouseDoorLocked");
			}
		}
		else if (tag == "vinddoorblocked")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor && !playSound)
			{
				playSound = true;
				hitAnimation(hit).Play("HouseDoorLocked");
				if (!checkBlockedDoor && !noText)
				{
					checkBlockedDoor = true;
					showText(doorBlockedText);
				}
			}
		}
		else if (tag == "lockerdoorclosed")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("WardrobeOpen");
			}
		}
		else if (tag == "lockerdooropen")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("WardrobeClose");
			}
		}
		else if (tag == "cabinetdoorclosed")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("CabinetDoorOpen");
			}
		}
		else if (tag == "cabinetdooropen")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("CabinetDoorClose");
			}
		}
		else if (tag == "gardedoorclosed")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("GarderobOpen");
			}
		}
		else if (tag == "gardedooropen")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("GarderobClose");
			}
		}
		else if (tag == "kitchendoorclosed")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("KitchenDoorOpen");
			}
		}
		else if (tag == "kitchendoorOpen")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("KitchenDoorClose");
			}
		}
		else if (tag == "cambutton")
		{
			openDoorButton.SetActive(true);
			mittenRingActive = true;
			if (openTheDoor)
			{
				openTheDoor = false;
				mittenRingActive = false;
				hit.collider.gameObject.tag = "Untagged";
				camSwitchButton.gameObject.GetComponent<Animation>().Play("camSwitchUP");
				cameraController cc = (cameraController)gameController.GetComponent(typeof(cameraController));
				cc.AllCamsOn = true;
				cc.Guardingtimer = 50f;
				cc.cam1Active = true;
				securityCam1.SetActive(true);
				securityCam1Screen.SetActive(true);
				securityCamAnim1.gameObject.GetComponent<Animation>().Play("SecCamAnim");
				cc.cam5Active = false;
				cc.cam2Active = false;
				cc.cam3Active = false;
				cc.cam4Active = false;
				((CameraSounds)soundEffects.GetComponent(typeof(CameraSounds))).TurnOnCam();
			}
		}
		else if (tag == "camchange")
		{
			openDoorButton.SetActive(true);
			mittenRingActive = true;
			if (openTheDoor)
			{
				openTheDoor = false;
				mittenRingActive = false;
				((CameraSounds)soundEffects.GetComponent(typeof(CameraSounds))).SwitchCam();
				cameraController cc = (cameraController)gameController.GetComponent(typeof(cameraController));
				if (cc.cam1Active)
				{
					cc.cam1Active = false;
					cc.cam2Active = true;
					securityCam1.SetActive(false);
					securityCam1Screen.SetActive(false);
					securityCamAnim1.gameObject.GetComponent<Animation>().Stop("SecCamAnim");
					securityCam2.SetActive(true);
					securityCam2Screen.SetActive(true);
					securityCamAnim2.gameObject.GetComponent<Animation>().Play("SecCamAnim");
					cc.Camtimer = 0f;
				}
				else if (cc.cam2Active)
				{
					cc.cam2Active = false;
					cc.cam3Active = true;
					securityCam2.SetActive(false);
					securityCam2Screen.SetActive(false);
					securityCamAnim2.gameObject.GetComponent<Animation>().Stop("SecCamAnim");
					securityCam3.SetActive(true);
					securityCam3Screen.SetActive(true);
					securityCamAnim3.gameObject.GetComponent<Animation>().Play("SecCamAnim");
					cc.Camtimer = 0f;
				}
				else if (cc.cam3Active)
				{
					cc.cam3Active = false;
					cc.cam4Active = true;
					securityCam3.SetActive(false);
					securityCam3Screen.SetActive(false);
					securityCamAnim3.gameObject.GetComponent<Animation>().Stop("SecCamAnim");
					securityCam4.SetActive(true);
					securityCam4Screen.SetActive(true);
					securityCamAnim4.gameObject.GetComponent<Animation>().Play("SecCamAnim");
					cc.Camtimer = 0f;
				}
				else if (cc.cam4Active)
				{
					cc.cam4Active = false;
					cc.cam5Active = true;
					securityCam4.SetActive(false);
					securityCam4Screen.SetActive(false);
					securityCamAnim4.gameObject.GetComponent<Animation>().Stop("SecCamAnim");
					securityCam5.SetActive(true);
					securityCam5Screen.SetActive(true);
					securityCamAnim5.gameObject.GetComponent<Animation>().Play("SecCamAnim");
					cc.Camtimer = 0f;
				}
				else if (cc.cam5Active)
				{
					cc.cam5Active = false;
					cc.cam1Active = true;
					securityCam5.SetActive(false);
					securityCam5Screen.SetActive(false);
					securityCamAnim5.gameObject.GetComponent<Animation>().Stop("SecCamAnim");
					securityCam1.SetActive(true);
					securityCam1Screen.SetActive(true);
					securityCamAnim1.gameObject.GetComponent<Animation>().Play("SecCamAnim");
					cc.Camtimer = 0f;
				}
			}
		}
		else if (tag == "microdoor")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("microDoorOpen");
				GetComponent<AudioSource>().PlayOneShot(microDoorOpen);
				microCaller.SetActive(true);
				hit.collider.gameObject.tag = "Untagged";
			}
		}
		else if (tag == "drawerclosed")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("drawerOpen");
			}
		}
		else if (tag == "draweropen")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("drawerClose");
			}
		}
		else if (tag == "pianolucka")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("pianoOpen");
				GetComponent<AudioSource>().PlayOneShot(pianoLuckaOpen);
				hit.collider.gameObject.tag = "Untagged";
			}
		}
		else if (tag == "piano")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				GetComponent<AudioSource>().PlayOneShot(pianoSound);
				pianoCaller.SetActive(true);
			}
		}
		else if (tag == "radio")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				radioSound.SetActive(true);
			}
		}
		else if (tag == "tortyrspak")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				tortyrDoorH.gameObject.GetComponent<Animation>().Play("HDclose");
				tortyrDoorV.gameObject.GetComponent<Animation>().Play("VDclose");
				tortyrSpak.gameObject.GetComponent<Animation>().Play("Spak");
				tortyrSpakCollider.SetActive(false);
				GetComponent<AudioSource>().PlayOneShot(tortyrSpakSound);
				UnityEngine.Object.Instantiate(grannyHearSound, noiceDP.transform.position, noiceDP.transform.rotation);
				StartCoroutine(resetTortyr());
			}
		}
		else if (tag == "cabinLclose")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("DCdoorLopen");
			}
		}
		else if (tag == "cabinLopen")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("DCdoorLclose");
			}
		}
		else if (tag == "cabinRclose")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("DCdoorRopen");
			}
		}
		else if (tag == "cabinRopen")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("DCdoorRClose");
			}
		}
		else if (tag == "window")
		{
			if (!((playerCrawl)checkPcrouch.GetComponent(typeof(playerCrawl))).PlayerHukarSig)
			{
				if (canJumpOut)
				{
					openDoorButton.SetActive(true);
					if (openTheDoor && !playSound)
					{
						playSound = true;
						((PlayerWindowController)winController.GetComponent(typeof(PlayerWindowController))).jumpOut();
						openDoorButton.SetActive(false);
						canJumpOut = false;
						checkPcrouch.SetActive(false);
					}
				}
				else if (canJumpIn)
				{
					openDoorButton.SetActive(true);
					if (openTheDoor && !playSound)
					{
						playSound = true;
						((PlayerWindowController)winController.GetComponent(typeof(PlayerWindowController))).jumpIn();
						openDoorButton.SetActive(false);
						canJumpIn = false;
						checkPcrouch.SetActive(false);
					}
				}
				else
				{
					openDoorButton.SetActive(false);
				}
			}
		}
		else if (tag == "klocklucka")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("klockLuckaOpen");
				GetComponent<AudioSource>().PlayOneShot(klockLuckaOpen);
				hit.collider.gameObject.tag = "Untagged";
			}
		}
		else if (tag == "badrumsskop")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("badrumsSkopOpen");
				GetComponent<AudioSource>().PlayOneShot(badrumsskopDoorOpen);
				hit.collider.gameObject.tag = "Untagged";
			}
		}
		else if (tag == "backyardclock")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("backyardClock");
				backyardClock.SetActive(true);
				hit.collider.gameObject.tag = "Untagged";
			}
		}
		else if (tag == "newammo")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				UnityEngine.Object.Instantiate(spawnAmmo, ammoSpawnPoint.position, ammoSpawnPoint.rotation);
				GetComponent<AudioSource>().PlayOneShot(tortyrSpakSound);
			}
		}
		else if (tag == "granatbox")
		{
			openDoorButton.SetActive(true);
			if (openTheDoor)
			{
				openTheDoor = false;
				hitAnimation(hit).Play("granatboxOpen");
				GetComponent<AudioSource>().PlayOneShot(metalboxOpen);
				hit.collider.gameObject.tag = "Untagged";
			}
		}
		else
		{
			noHit();
		}
	}

	public virtual IEnumerator resetTortyr()
	{
		yield return new WaitForSeconds(3f);
		tortyrSpakCollider.SetActive(true);
	}
}
