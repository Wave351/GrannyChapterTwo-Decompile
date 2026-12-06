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

// Ported from Annotated-Pseudocode/spiderControll.c (Granny: Chapter Two, IL2CPP x64).
public partial class spiderControll
{
	// Chapter Two: Animator-driven spider ("idle"/"Walk"/"attack"/"die"). It hunts the player or walks to the food.
	// After a reset it walks to spiderNotHuntPosition. After eating for 10 s, or 7 s of backing off, it runs back to
	// the nest. A bite makes Granny catch the player (playerFallDeath), and the spider returns to its start 1 s + 7 s later.

	public spiderControll()
	{
		spiderDeadTimer = 8f;
		spiderInNest = true;
	}

	public virtual void Start()
	{
		spider2AnimHolder = spider2AnimHolder.gameObject.GetComponent<Animator>();
		spider2AnimHolder.Play("idle");
	}

	public virtual void Update()
	{
		if (!spiderDead)
		{
			if (!spiderResetNow)
			{
				if (huntPlayer && !playerCaught)
				{
					spiderInNest = false;
					walkTowards(PlayerPos);
					foodCollider.SetActive(false);
					playerCollider.SetActive(true);
					running();
					if (!soundSeePlayed)
					{
						soundSeePlayed = true;
						((spiderSoundEffects)soundEffectHolder.GetComponent(typeof(spiderSoundEffects))).spiderSeePlayer();
					}
				}
				if (foodTime)
				{
					spiderInNest = false;
					base.transform.Translate(Vector3.forward * Time.deltaTime * 10f);
					base.transform.LookAt(FoodPlate);
					foodCollider.SetActive(true);
					playerCollider.SetActive(false);
					running();
				}
			}
			if (spiderResetNow && !spiderStartEat && !huntPlayer)
			{
				walkTowards(spiderNotHuntPosition);
				foodCollider.SetActive(true);
				playerCollider.SetActive(false);
				running();
			}
			if (spiderRunToNest && !spiderStartEat && !huntPlayer)
			{
				walkTowards(spiderNestPosition);
				foodCollider.SetActive(true);
				playerCollider.SetActive(false);
				running();
			}
		}
		if (spiderDead)
		{
			spiderDeadTimer -= Time.deltaTime;
			if (spiderDeadTimer <= 0f)
			{
				inactivateSpider.SetActive(false);
				inactivateSpiderTrigger.SetActive(false);
			}
		}
		if (spiderStartEat)
		{
			spiderEatTimer += Time.deltaTime;
			if (spiderEatTimer >= 10f)
			{
				spiderStartEat = false;
				spiderTrigger2.SetActive(true);
				meatOnPlate.SetActive(false);
				spiderRunToNest = true;
			}
		}
		if (spiderBackoff)
		{
			beforeBackToNestTimer += Time.deltaTime;
			if (beforeBackToNestTimer >= 7f)
			{
				spiderRunToNest = true;
				spiderBackoff = false;
				beforeBackToNestTimer = 0f;
			}
		}
	}

	// The original inlines this movement in each branch.
	private void walkTowards(Transform target)
	{
		base.transform.Translate(Vector3.forward * Time.deltaTime * spiderSpeed);
		Vector3 forward = target.position - base.transform.position;
		forward.y = 0f;
		Quaternion b = Quaternion.LookRotation(forward);
		base.transform.rotation = Quaternion.Slerp(base.transform.rotation, b, Time.deltaTime * damping);
	}

	public virtual void running()
	{
		if (!spiderDead)
		{
			spider2AnimHolder.Play("Walk");
		}
	}

	public virtual void attack()
	{
		if (!spiderDead)
		{
			spider2AnimHolder.Play("attack");
			playerDead();
		}
	}

	public virtual void idle()
	{
		if (!spiderDead)
		{
			spider2AnimHolder.Play("idle");
		}
	}

	public virtual void playerDead()
	{
		if (spiderDead || SpiderBitePlayer)
		{
			return;
		}
		foodCollider.SetActive(false);
		SpiderBitePlayer = true;
		((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).playerGetCaught = true;
		((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).playerFallDeath = true;
		huntPlayer = false;
		spider2AnimHolder.Play("attack");
		((playerCrawl)playerHukaKnapp.GetComponent(typeof(playerCrawl))).standUp();
		playerHukaKnappParent.SetActive(false);
		if (!soundAttackPlayed)
		{
			soundAttackPlayed = true;
			((spiderSoundEffects)soundEffectHolder.GetComponent(typeof(spiderSoundEffects))).spiderAttackPlayer();
		}
		StartCoroutine(spiderToStartPos());
	}

	public virtual IEnumerator spiderToStartPos()
	{
		if (spiderDead)
		{
			yield break;
		}
		yield return new WaitForSeconds(1f);
		spiderParent.transform.position = spiderPlayerPosition.position;
		spiderParent.transform.rotation = spiderPlayerPosition.rotation;
		yield return new WaitForSeconds(7f);
		spiderParent.transform.position = spiderStartPosition.position;
		spiderParent.transform.rotation = spiderStartPosition.rotation;
		spiderInNest = true;
		SpiderBitePlayer = false;
		soundSeePlayed = false;
		soundAttackPlayed = false;
		spiderTrigger2.SetActive(false);
		inactivateSpiderTrigger.SetActive(true);
		spider2AnimHolder.Play("idle");
	}

	public virtual void grannyCaughtPlayer()
	{
		if (!spiderDead)
		{
			playerCaught = true;
			spider2AnimHolder.Play("idle");
			spiderInNest = true;
			SpiderBitePlayer = false;
			soundSeePlayed = false;
			soundAttackPlayed = false;
			spiderTrigger2.SetActive(false);
			inactivateSpiderTrigger.SetActive(true);
		}
	}

	public virtual void grannyCaughtPlayerReset()
	{
		spiderParent.transform.position = spiderStartPosition.position;
		spiderParent.transform.rotation = spiderStartPosition.rotation;
		playerCaught = false;
		huntPlayer = false;
		spider2AnimHolder.Play("idle");
	}

	public virtual void spiderIsDead()
	{
		spiderDead = true;
		spider2AnimHolder.Play("die");
		SpiderBitePlayer = false;
		soundSeePlayed = false;
		soundAttackPlayed = false;
		foodCollider.SetActive(false);
		playerCollider.SetActive(false);
		spiderTrigger2.SetActive(false);
		if (!((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).ragdollSpawn)
		{
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).babyIsShot = true;
		}
		leavetrigger.SetActive(false);
		((spiderSoundEffects)soundEffectHolder.GetComponent(typeof(spiderSoundEffects))).spiderDie();
	}
}
