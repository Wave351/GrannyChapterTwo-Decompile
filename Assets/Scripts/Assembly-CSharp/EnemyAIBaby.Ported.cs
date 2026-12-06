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

// Ported from Annotated-Pseudocode/EnemyAIBaby.c (Granny: Chapter Two, IL2CPP x64).
public partial class EnemyAIBaby
{
	// Chapter Two: the baby (Angelene). Reconstructed from a goto-heavy FixedUpdate; the joins and every "pick the next
	// spot" table were checked in the disassembly. Summary:
	// - Every 60 s (Safetimer) it picks a spot from WhatToDoNumber (1-9): <2 bell, 2-3 bed, 4-6 outhouse, 7-9 outside bur.
	//   Arriving there it sleeps / rings the clock / stays in the outhouse / stays at the bur, then leaves for the next spot;
	//   each state has its own table (see nextSpot*). Too far from the nest (distancePoint > 13.2) sends it back to bed.
	// - Shot by the crossbow (hitByArrow) or the gun (hitByGun) it dies once ("deadelec"/"deadshot") and calls
	//   babyIsShot.babyIsShotCheck.
	// - With the player carrying it near the nest: 3-10 m away it hunts the player (speed 5, walk 1.8); under 3 m it bites
	//   (unless the player has meat, which makes it wait) and PlayerReturnAfterbabyBite sends it back to bed.
	// - Meat on the plate draws it to platePoint to eat for 6 s. Granny 5-12 m away with grannyIsHear/granpaIsHere makes it
	//   walk to her. When the player is dead it goes back to bed once (pause).
	// PlayerReturnAfterbabyBite is called without StartCoroutine when the baby gets too far, so it does nothing there; that
	// is in the original.

	private void Start()
	{
		navComponent = base.transform.GetComponent(typeof(NavMeshAgent)) as NavMeshAgent;
		target = bedPoint;
		navComponent.speed = 3f;
		walkAnim(1f);
	}

	private void walkAnim(float speed)
	{
		animationHolder.GetComponent<Animation>().CrossFade("walk");
		animationHolder.GetComponent<Animation>()["walk"].speed = speed;
	}

	private void stopWith(string clip)
	{
		navComponent.speed = 0f;
		animationHolder.GetComponent<Animation>().CrossFade(clip);
	}

	private void setColliders(bool on)
	{
		Collider1.GetComponent<Collider>().enabled = on;
		Collider2.GetComponent<Collider>().enabled = on;
		breathSound.SetActive(on);
	}

	private void die(string clip)
	{
		babyDead = true;
		stopWith(clip);
		Collider1.GetComponent<Collider>().enabled = false;
		Collider2.GetComponent<Collider>().enabled = false;
		breathSound.SetActive(false);
		DieSound.SetActive(true);
		slendrinaHead.SetActive(true);
		((babyIsShot)GameController.GetComponent(typeof(babyIsShot))).babyIsShotCheck();
	}

	private void startHunt()
	{
		playerNear = true;
		babyHunting = true;
		sleeping = false;
		ringingBell = false;
		eatingMeat = false;
		meatOnPlate = false;
		Meat.SetActive(false);
		target = player;
		navComponent.speed = 5f;
		walkAnim(1.8f);
		SeeSound.SetActive(true);
		Safetimer = 0f;
	}

	private void backToBed()
	{
		target = bedPoint;
		babyHunting = false;
		playerNear = false;
		toFar = false;
		timer = 0f;
		navComponent.speed = 3f;
		walkAnim(1f);
	}

	private void rollNext()
	{
		sleepNumber = UnityEngine.Random.Range(10, 35);
		WhatToDoNumber = UnityEngine.Random.Range(1, 10);
		Safetimer = 0f;
	}

	// After eating, after the outside bur and when idle for 6 s.
	private Transform nextSpotDefault()
	{
		if (WhatToDoNumber < 2f)
		{
			return bellPoint;
		}
		if (WhatToDoNumber > 1f && WhatToDoNumber < 4f)
		{
			return bedPoint;
		}
		if (WhatToDoNumber > 3f && WhatToDoNumber < 7f)
		{
			return outHousePoint;
		}
		if (WhatToDoNumber > 6f && WhatToDoNumber < 10f)
		{
			return bedPoint;
		}
		return null;
	}

	private Transform nextSpotAfterSleep()
	{
		if (WhatToDoNumber < 2f)
		{
			return bellPoint;
		}
		if (WhatToDoNumber > 1f && WhatToDoNumber < 4f)
		{
			return outHousePoint;
		}
		if (WhatToDoNumber > 3f && WhatToDoNumber < 7f)
		{
			return outHousePoint;
		}
		if (WhatToDoNumber > 6f && WhatToDoNumber < 10f)
		{
			return outsideBurPoint;
		}
		return null;
	}

	private Transform nextSpotAfterBell()
	{
		if (WhatToDoNumber < 2f)
		{
			return bedPoint;
		}
		if (WhatToDoNumber > 1f && WhatToDoNumber < 4f)
		{
			return bedPoint;
		}
		if (WhatToDoNumber > 3f && WhatToDoNumber < 7f)
		{
			return outHousePoint;
		}
		if (WhatToDoNumber > 6f && WhatToDoNumber < 10f)
		{
			return outsideBurPoint;
		}
		return null;
	}

	private Transform nextSpotAfterOutHouse()
	{
		if (WhatToDoNumber < 2f)
		{
			return bellPoint;
		}
		if (WhatToDoNumber > 1f && WhatToDoNumber < 4f)
		{
			return bedPoint;
		}
		if (WhatToDoNumber > 3f && WhatToDoNumber < 7f)
		{
			return outsideBurPoint;
		}
		if (WhatToDoNumber > 6f && WhatToDoNumber < 10f)
		{
			return outsideBurPoint;
		}
		return null;
	}

	private void goToNext(Transform next)
	{
		if (next != null)
		{
			target = next;
		}
		timer = 0f;
		SleepingAndRingingTimer = 0f;
		Safetimer = 0f;
		toFar = false;
		navComponent.speed = 3f;
		walkAnim(1f);
	}

	public virtual void FixedUpdate()
	{
		if (!hitByArrow && !hitByGun)
		{
			Safetimer += Time.deltaTime;
			if (Safetimer > 60f)
			{
				Safetimer = 0f;
				WhatToDoNumber = UnityEngine.Random.Range(1, 10);
				if (WhatToDoNumber < 2f)
				{
					target = bellPoint;
				}
				else if (WhatToDoNumber > 1f && WhatToDoNumber < 4f)
				{
					target = bedPoint;
				}
				else if (WhatToDoNumber > 3f && WhatToDoNumber < 7f)
				{
					target = outHousePoint;
				}
				else if (WhatToDoNumber > 6f && WhatToDoNumber < 10f)
				{
					target = outsideBurPoint;
				}
			}
			if (distanceNoNest > 13.2f)
			{
				target = bedPoint;
				navComponent.speed = 3f;
				walkAnim(1f);
			}
		}
		if (hitByArrow && !babyDead)
		{
			die("deadelec");
		}
		if (hitByGun && !babyDead)
		{
			die("deadshot");
		}
		if (!hitByArrow && !hitByGun)
		{
			setColliders(true);
			if (distance < 10f && babyHunting && !playerBiten && !meatOnPlate)
			{
				Vector3 toPlayer = player.position - base.transform.position;
				Vector3 forward = Vector3.RotateTowards(base.transform.forward, toPlayer, Time.deltaTime * 2f, 0f);
				base.transform.rotation = Quaternion.LookRotation(forward);
			}
			if (distanceGranny < 3f && distance > 10f && !babyHunting && !playerwithBaby && !playerBiten && !meatOnPlate)
			{
				Vector3 toGranny = granny.position - base.transform.position;
				Vector3 forward2 = Vector3.RotateTowards(base.transform.forward, toGranny, Time.deltaTime * 7f, 0f);
				base.transform.rotation = Quaternion.LookRotation(forward2);
			}
			distance = Vector3.Distance(player.position, base.transform.position);
			distanceNoNest = Vector3.Distance(distancePoint.position, base.transform.position);
			distanceGranny = Vector3.Distance(granny.position, base.transform.position);
			if (!playerDead)
			{
				aliveUpdate();
			}
		}
		if (playerDead && !pause)
		{
			target = bedPoint;
			pause = true;
			inOutHouse = false;
			outsideBur = false;
			ringingBell = false;
			timer = 0f;
			SleepingAndRingingTimer = 0f;
			Safetimer = 0f;
		}
		moveToTarget();
	}

	// The !playerDead part of the original FixedUpdate.
	private void aliveUpdate()
	{
		setColliders(true);
		if (distanceNoNest < 13.2f && playerwithBaby && !playerBiten)
		{
			if (distance < 10f && distance > 3f)
			{
				if (!meatOnPlate && !grannyIsHear && !granpaIsHere)
				{
					startHunt();
				}
			}
			else if (distance < 3f)
			{
				if (((InventoryController)GameController.GetComponent(typeof(InventoryController))).havemeat)
				{
					stopWith("idle");
					toFar = false;
				}
				else if (!meatOnPlate && !grannyIsHear && !granpaIsHere)
				{
					playerBiten = true;
					((global::playerCaught)player.GetComponent(typeof(global::playerCaught))).BabyBitePlayer = true;
					((playerCrawl)playerHukaKnapp.GetComponent(typeof(playerCrawl))).standUp();
					((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).babyBitePlayer = true;
					((EnemyAIGrandpa)Grandpa.GetComponent(typeof(EnemyAIGrandpa))).babyBitePlayer = true;
					stopWith("attack");
					animationHolder.GetComponent<Animation>()["attack"].speed = 1.5f;
					StartCoroutine(PlayerReturnAfterbabyBite());
					biteAlert.SetActive(true);
					BiteSound.SetActive(true);
					Safetimer = 0f;
					bloodScreen.SetActive(true);
					((babyBiten)GameController.GetComponent(typeof(babyBiten))).timer = 0f;
					((babyBiten)GameController.GetComponent(typeof(babyBiten))).bloodBitenON = true;
				}
			}
			else if (distance > 10f)
			{
				playerNear = false;
			}
		}
		else if (distanceNoNest > 13.2f)
		{
			PlayerReturnAfterbabyBite();
			toFar = true;
			babyHunting = false;
			playerwithBaby = false;
			playerNear = false;
		}
		stateTimers();
		if (babyHunting && toFar && !playerwithBaby)
		{
			timer += Time.deltaTime;
			if (timer > 7f)
			{
				backToBed();
			}
		}
		if (!meatOnPlate)
		{
			if (PlayerPrefs.GetInt("DiffData") != 4 && !((InventoryController)GameController.GetComponent(typeof(InventoryController))).havemeat)
			{
				if (distanceGranny < 12f && distanceGranny > 5f)
				{
					if (!grannyIsHear && !granpaIsHere)
					{
						toFar = true;
						stopWith("idle");
						animationHolder.GetComponent<Animation>()["idle"].speed = 1f;
					}
					else if (!playerwithBaby)
					{
						target = granny;
						sleeping = false;
						ringingBell = false;
						inOutHouse = false;
						outsideBur = false;
						timer = 0f;
						SleepingAndRingingTimer = 0f;
						Safetimer = 0f;
						navComponent.speed = 3f;
						walkAnim(1f);
					}
				}
				else if (distanceGranny < 3f)
				{
					if (!grannyIsHear)
					{
						toFar = true;
					}
					stopWith("idle");
				}
			}
			if (toFar)
			{
				if (!playerwithBaby)
				{
					if (babyHunting)
					{
						timer += Time.deltaTime;
						if (timer > 7f)
						{
							backToBed();
						}
					}
				}
				else if (!playerBiten && !grannyIsHear && !granpaIsHere)
				{
					startHunt();
				}
			}
		}
		else if (!eatingMeat)
		{
			if (distance < 3f && babyVidPlate)
			{
				startEating();
			}
			else
			{
				target = platePoint;
				sleeping = false;
				navComponent.speed = 3f;
				walkAnim(1f);
			}
		}
	}

	private void startEating()
	{
		ringingBell = false;
		inOutHouse = false;
		outsideBur = false;
		eatingMeat = true;
		toFar = false;
		sleeping = false;
		timer = 0f;
		SleepingAndRingingTimer = 0f;
		stopWith("eat");
		EatSound.SetActive(true);
		rollNext();
	}

	private void stateTimers()
	{
		if (!grannyIsHear)
		{
			if (sleeping)
			{
				SleepingAndRingingTimer += Time.deltaTime;
				if (SleepingAndRingingTimer > sleepNumber)
				{
					sleeping = false;
					goToNext(nextSpotAfterSleep());
				}
				return;
			}
			if (ringingBell)
			{
				SleepingAndRingingTimer += Time.deltaTime;
				if (SleepingAndRingingTimer > 4f)
				{
					ringingBell = false;
					goToNext(nextSpotAfterBell());
				}
				return;
			}
			if (inOutHouse)
			{
				SleepingAndRingingTimer += Time.deltaTime;
				if (SleepingAndRingingTimer > sleepNumber)
				{
					inOutHouse = false;
					goToNext(nextSpotAfterOutHouse());
				}
				return;
			}
			if (outsideBur)
			{
				SleepingAndRingingTimer += Time.deltaTime;
				if (SleepingAndRingingTimer > sleepNumber)
				{
					outsideBur = false;
					goToNext(nextSpotDefault());
				}
				return;
			}
			if (!eatingMeat)
			{
				SleepingAndRingingTimer += Time.deltaTime;
				if (SleepingAndRingingTimer > 6f)
				{
					goToNext(nextSpotDefault());
				}
				return;
			}
		}
		if (eatingMeat)
		{
			SleepingAndRingingTimer += Time.deltaTime;
			if (SleepingAndRingingTimer > 6f)
			{
				eatingMeat = false;
				meatOnPlate = false;
				Meat.SetActive(false);
				goToNext(nextSpotDefault());
			}
		}
	}

	private void moveToTarget()
	{
		if (!(bool)target || hitByArrow || hitByGun)
		{
			return;
		}
		setColliders(true);
		navComponent.destination = target.position;
		if (navComponent.remainingDistance > navComponent.stoppingDistance || !navComponent.hasPath || navComponent.velocity.sqrMagnitude == 0f)
		{
			return;
		}
		babyHunting = false;
		if (target == bedPoint)
		{
			if (!sleeping)
			{
				sleeping = true;
				ringingBell = false;
				inOutHouse = false;
				outsideBur = false;
				eatingMeat = false;
				toFar = false;
				stopWith("sleep");
				rollNext();
			}
		}
		else if (target == bellPoint)
		{
			if (!ringingBell)
			{
				sleeping = false;
				ringingBell = true;
				inOutHouse = false;
				outsideBur = false;
				eatingMeat = false;
				toFar = false;
				stopWith("idle");
				rollNext();
				clock.GetComponent<Animation>().CrossFade("backyardClock");
				clockSound.SetActive(true);
			}
		}
		else if (target == outHousePoint)
		{
			if (!inOutHouse)
			{
				toFar = false;
				sleeping = false;
				ringingBell = false;
				inOutHouse = true;
				outsideBur = false;
				eatingMeat = false;
				stopWith("idle");
				rollNext();
			}
		}
		else if (target == outsideBurPoint)
		{
			if (!outsideBur)
			{
				sleeping = false;
				ringingBell = false;
				inOutHouse = false;
				outsideBur = true;
				eatingMeat = false;
				toFar = false;
				stopWith("idle");
				rollNext();
			}
		}
		else if (target == platePoint && !eatingMeat)
		{
			startEating();
		}
	}

	public virtual IEnumerator PlayerReturnAfterbabyBite()
	{
		yield return new WaitForSeconds(4f);
		target = bedPoint;
		navComponent.speed = 3f;
		walkAnim(1f);
		yield return new WaitForSeconds(3.3f);
		((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).babyBitePlayer = false;
		((EnemyAIGrandpa)Grandpa.GetComponent(typeof(EnemyAIGrandpa))).babyBitePlayer = false;
		yield return new WaitForSeconds(1.7f);
		playerBiten = false;
	}
}
