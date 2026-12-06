using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class GunShoot
{
	// Ported from Annotated-Pseudocode/GunShoot.c (Granny: Chapter Two, IL2CPP x64).
	public GunShoot()
	{
		fireRate = 0.25f;
		weaponRange = 20f;
	}

	private void Start()
	{
		anim = GetComponent<Animator>();
		gunAim = GetComponentInParent<GunAim>();
	}

	private void Update()
	{
		if (Input.GetButtonDown("Fire1") && Time.time > nextFire && !gunAim.GetIsOutOfBounds())
		{
			nextFire = Time.time + fireRate;
			muzzleFlash.Play();
			cartridgeEjection.Play();
			anim.SetTrigger("Fire");
			RaycastHit hitInfo;
			if (Physics.Raycast(gunEnd.position, gunEnd.forward, out hitInfo, weaponRange))
			{
				HandleHit(hitInfo);
			}
		}
	}

	private void HandleHit(RaycastHit hit)
	{
		if (!(hit.collider.sharedMaterial != null))
		{
			return;
		}
		switch (hit.collider.sharedMaterial.name)
		{
		case "Metal":
			SpawnDecal(hit, metalHitEffect);
			break;
		case "Sand":
			SpawnDecal(hit, sandHitEffect);
			break;
		case "Stone":
			SpawnDecal(hit, stoneHitEffect);
			break;
		case "WaterFilledExtinguish":
			SpawnDecal(hit, waterLeakExtinguishEffect);
			SpawnDecal(hit, metalHitEffect);
			break;
		case "Wood":
			SpawnDecal(hit, woodHitEffect);
			break;
		case "Meat":
			SpawnDecal(hit, fleshHitEffects[UnityEngine.Random.Range(0, fleshHitEffects.Length)]);
			break;
		case "Character":
			SpawnDecal(hit, fleshHitEffects[UnityEngine.Random.Range(0, fleshHitEffects.Length)]);
			break;
		case "WaterFilled":
			SpawnDecal(hit, waterLeakEffect);
			SpawnDecal(hit, metalHitEffect);
			break;
		}
	}

	private void SpawnDecal(RaycastHit hit, GameObject prefab)
	{
		UnityEngine.Object.Instantiate(prefab, hit.point, Quaternion.LookRotation(hit.normal)).transform.SetParent(hit.collider.transform);
	}
}
