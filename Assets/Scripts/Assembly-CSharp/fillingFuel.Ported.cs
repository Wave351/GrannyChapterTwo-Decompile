using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/fillingFuel.c (Granny: Chapter Two, IL2CPP x64).
public partial class fillingFuel
{
	// Chapter Two: 4 m ray at "gasolineplace" (sets CheckExitDoor.gasolineOK, tank lock animations) or
	// "gasolineplaceHeli" (gasolineHeliOK, resets the bar); needs InventoryController.havegasCan, else shows the
	// pick-up button. The filled spot is untagged instead of destroyed. golv/concrete/Untagged or no hit reset the UI.

	public virtual void Start()
	{
		layerMask = ~layerMask.value;
	}

	public virtual void Update()
	{
		RaycastHit hitInfo = default(RaycastHit);
		if (noMoreFill)
		{
			return;
		}
		Vector3 direction = doorRay.transform.TransformDirection(Vector3.forward);
		if (playerTaken || !Physics.Raycast(doorRay.transform.position, direction, out hitInfo, 4f, layerMask))
		{
			resetFilling();
			return;
		}
		string tag = hitInfo.collider.gameObject.tag;
		if (tag == "gasolineplace" || hitInfo.collider.gameObject.tag == "gasolineplaceHeli")
		{
			bool heli = !(tag == "gasolineplace");
			if (!((InventoryController)gameController.GetComponent(typeof(InventoryController))).havegasCan)
			{
				fillingGasSoundHolder.SetActive(false);
				fillFuelMeter.SetActive(false);
				fillFuelButton.SetActive(false);
				pickUpButton.SetActive(true);
				return;
			}
			fillFuelMeter.SetActive(true);
			fillFuelButton.SetActive(true);
			if (!playerHoldButton)
			{
				fillingGasSoundHolder.SetActive(false);
				return;
			}
			fillingGasSoundHolder.SetActive(true);
			if (!heli && !tanklockAnimPlayed)
			{
				tanklockAnimPlayed = true;
				tanklockAnim.GetComponent<Animation>().Play("tanklockOpen");
			}
			fillFuealBar.fillAmount = Time.deltaTime * 0.1f + fillFuealBar.fillAmount;
			if (fillFuealBar.fillAmount < 1f)
			{
				return;
			}
			if (!heli)
			{
				((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).gasolineOK = true;
				fillFuelMeter.SetActive(false);
				fillFuelButton.SetActive(false);
				hitInfo.collider.gameObject.tag = "Untagged";
				tanklockAnim.GetComponent<Animation>().Play("tanklockClose");
				fillingGasSoundHolder.SetActive(false);
			}
			else
			{
				((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).gasolineHeliOK = true;
				fillFuelMeter.SetActive(false);
				fillFuelButton.SetActive(false);
				hitInfo.collider.gameObject.tag = "Untagged";
				fillingGasSoundHolder.SetActive(false);
				fillFuealBar.fillAmount = 0f;
			}
		}
		else if (tag == "golv" || hitInfo.collider.gameObject.tag == "concrete" || hitInfo.collider.gameObject.tag == "Untagged")
		{
			resetFilling();
		}
	}

	// The original inlines this block at each reset.
	private void resetFilling()
	{
		fillFuelButton.SetActive(false);
		fillFuelMeter.SetActive(false);
		playerHoldButton = false;
		fillingGasSoundHolder.SetActive(false);
	}
}
