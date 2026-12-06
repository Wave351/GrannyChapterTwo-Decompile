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

// Ported from Annotated-Pseudocode/BearTrap.c (Granny: Chapter Two, IL2CPP x64).
public partial class BearTrap
{
	// Chapter Two: a placed trap snaps on the player or on dropped items (keys, weapons, tools...). Items make Granny
	// hear it and the trap despawns 20 s later. The player is held (walk speed 0, playerInBeartrap.playerStuck) and the
	// trap is retagged "BearTrapActivated". A shot trap (beartrapShot) snaps and despawns after 10 s. An untouched
	// trap despawns after 120 s. Landing on golv/balkong plays BeartrapOnFloor. Update re-finds its references every frame.

	public BearTrap()
	{
		timer = 120f;
	}

	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
		gameController = GameObject.Find("GameController");
		timerStart = true;
	}

	public virtual void Update()
	{
		footstepScriptHolder = GameObject.Find("Main Camera");
		player = GameObject.Find("Player");
		crawlButton = GameObject.Find("PlayerHukarSigButton");
		allBedButtons = GameObject.Find("AllHideBedPictures");
		if (timerStart && !playerStuck)
		{
			timer -= Time.deltaTime;
			if (timer < 0f)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
		if (beartrapShot)
		{
			beartrapShot = false;
			beartrapDestroyed();
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		string tag = other.gameObject.tag;
		if (tag != "Player")
		{
			if (tag == "vas" || tag == "taserarrow" || tag == "tasergun" || tag == "shotgun" || tag == "gascan" || tag == "boatkey" || tag == "padlockkey" || tag == "safekey" || tag == "crowbar" || tag == "avbitare" || tag == "doorLock" || tag == "handle" || tag == "sparkplug" || tag == "doorburwheel" || tag == "boatratt" || tag == "specialkey" || tag == "securitykey" || tag == "weaponkey" || tag == "wrench")
			{
				if (!beartrapOn)
				{
					beartrapOn = true;
					timer = 20f;
					snap();
					if (Granny != null)
					{
						((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).timerSearch = 0f;
						((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).grannyHearObject = true;
						((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).startTimerSearch = false;
						((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).GrannySearching = false;
					}
					if ((bool)GameObject.Find("TempNavObjects(Clone)"))
					{
						GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
					}
					else if ((bool)GameObject.Find("TempNavObjects(Clone)Old"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
					}
					UnityEngine.Object.Instantiate(spawnObject, base.transform.position, base.transform.rotation);
				}
			}
		}
		else if (timerStart && !beartrapOn)
		{
			beartrapOn = true;
			playerStuck = true;
			snap();
			if (Granny != null)
			{
				((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).timerSearch = 0f;
			}
			if (footstepScriptHolder != null)
			{
				((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).stopwalk();
			}
			if (player != null)
			{
				((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).m_WalkSpeed = 0f;
				((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).resetPlayerMovement();
				if (!((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).NotStand && crawlButton != null)
				{
					((playerCrawl)crawlButton.GetComponent(typeof(playerCrawl))).playerIsStuck = true;
				}
			}
			if (Granny != null)
			{
				((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).grannyHearObject = true;
				((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).startTimerSearch = false;
				((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).GrannySearching = false;
			}
			if (allBedButtons != null)
			{
				allBedButtons.SetActive(false);
			}
			if ((bool)GameObject.Find("TempNavObjects(Clone)"))
			{
				GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
				UnityEngine.Object.Instantiate(spawnObject, base.transform.position, base.transform.rotation);
			}
			else if ((bool)GameObject.Find("TempNavObjects(Clone)Old"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
			}
			else
			{
				UnityEngine.Object.Instantiate(spawnObject, base.transform.position, base.transform.rotation);
			}
			if (gameController != null)
			{
				((playerInBeartrap)gameController.GetComponent(typeof(playerInBeartrap))).playerStuck();
			}
			base.gameObject.transform.tag = "BearTrapActivated";
		}
		if (other.gameObject.tag == "golv" || other.gameObject.tag == "balkong")
		{
			GetComponent<AudioSource>().PlayOneShot(BeartrapOnFloor);
		}
	}

	public virtual void beartrapDestroyed()
	{
		if (beartrapOn)
		{
			return;
		}
		beartrapOn = true;
		timer = 10f;
		snap();
		if (Granny != null)
		{
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).timerSearch = 0f;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).grannyHearObject = true;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).startTimerSearch = false;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).GrannySearching = false;
		}
		if ((bool)GameObject.Find("TempNavObjects(Clone)"))
		{
			GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
		}
		else if ((bool)GameObject.Find("TempNavObjects(Clone)Old"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
			return;
		}
		UnityEngine.Object.Instantiate(spawnObject, base.transform.position, base.transform.rotation);
	}

	// The original inlines this in each snap path.
	private void snap()
	{
		((Rigidbody)base.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = true;
		base.gameObject.GetComponent<Animation>().Play("Beartrap");
		GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
	}
}
