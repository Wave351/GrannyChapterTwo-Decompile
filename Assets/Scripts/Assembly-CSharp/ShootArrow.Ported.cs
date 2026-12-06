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

// Ported from Annotated-Pseudocode/ShootArrow.c (Granny: Chapter Two, IL2CPP x64).
public partial class ShootArrow
{
	// Chapter Two (taser gun): clears PickUp.havetaserGunArrow, spawns the dart 2 m in front of this transform and
	// sends it along bulletSpawn.forward at 40 (no aiming at the ray hit, no loaded/unloaded models).

	public virtual void Update()
	{
		if (Input.GetMouseButtonDown(0) && !((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).menuEnabled && laddad.activeSelf)
		{
			shooting = true;
		}
		RaycastHit hitInfo = default(RaycastHit);
		Vector3 direction = SeeRay.transform.TransformDirection(Vector3.forward);
		if (Physics.Raycast(SeeRay.transform.position, direction, out hitInfo, 100f) && shooting)
		{
			shooting = false;
			shootButton.SetActive(false);
			Arrow.SetActive(false);
			((PickUp)pickUpHolder.GetComponent(typeof(PickUp))).havetaserGunArrow = false;
			Rigidbody rigidbody = UnityEngine.Object.Instantiate(arrow, bulletSpawn.transform.position, bulletSpawn.transform.rotation);
			rigidbody.transform.position = base.transform.position + bulletSpawn.transform.forward * 2f;
			rigidbody.GetComponent<Rigidbody>().linearVelocity = bulletSpawn.transform.forward * 40f;
			((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).CrossbowShoot();
		}
	}
}
