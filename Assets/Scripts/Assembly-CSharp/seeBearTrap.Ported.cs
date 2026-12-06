using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;

// Ported from Annotated-Pseudocode/seeBearTrap.c (Granny: Chapter Two, IL2CPP x64).
public partial class seeBearTrap
{
	// Chapter Two: 5 m ray, LayerMask field; after removing a trap the walk speed is 6 standing or 2.5 crouched,
	// playerCrawl.playerIsStuck is cleared and the organic sound plays in nightmare mode.

	public seeBearTrap()
	{
		layerMask = 256;
	}

	public virtual void Start()
	{
		layerMask = ~layerMask.value;
	}

	public virtual void Update()
	{
		RaycastHit hitInfo = default(RaycastHit);
		Vector3 direction = SeeRay.transform.TransformDirection(Vector3.forward);
		if (playerTaken)
		{
			return;
		}
		if (Physics.Raycast(SeeRay.transform.position, direction, out hitInfo, 5f, layerMask))
		{
			if (hitInfo.collider.gameObject.tag == "BearTrapActivated")
			{
				button.enabled = true;
				((removeBeartrap)button.GetComponent(typeof(removeBeartrap))).seeTrap = true;
				if (!destroyTrap)
				{
					return;
				}
				removeBar.fillAmount += Time.deltaTime * 0.5f;
				if (removeBar.fillAmount != 1f)
				{
					return;
				}
				removeBar.fillAmount = 0f;
				if (!(hitInfo.collider.gameObject.tag == "BearTrapActivated"))
				{
					return;
				}
				UnityEngine.Object.Destroy(hitInfo.collider.gameObject);
				if (!((playerCrawl)crawlButton.GetComponent(typeof(playerCrawl))).PlayerHukarSig)
				{
					((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).m_WalkSpeed = 6f;
				}
				else
				{
					((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).m_WalkSpeed = 2.5f;
				}
				allBedButtons.SetActive(true);
				((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).disableMouse();
				((removeBeartrap)button.GetComponent(typeof(removeBeartrap))).seeTrap = false;
				button.enabled = false;
				destroyTrap = false;
				((playerCrawl)crawlButton.GetComponent(typeof(playerCrawl))).playerIsStuck = false;
				if (PlayerPrefs.GetInt("NightMareOnOff") == 0)
				{
					GetComponent<AudioSource>().PlayOneShot(removeBeartrapSound);
				}
				else
				{
					GetComponent<AudioSource>().PlayOneShot(removeBeartrapOrganicSound);
				}
				return;
			}
			if (!(hitInfo.collider.gameObject.tag == "golv"))
			{
				return;
			}
		}
		((removeBeartrap)button.GetComponent(typeof(removeBeartrap))).seeTrap = false;
		button.enabled = false;
		destroyTrap = false;
	}
}
