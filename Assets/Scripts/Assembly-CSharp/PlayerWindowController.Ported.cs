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

// Ported from Annotated-Pseudocode/PlayerWindowController.c (Granny: Chapter Two, IL2CPP x64).
public partial class PlayerWindowController
{
	// Chapter Two: clears seePlayer on both Granny and Grandpa, no crouch button, holeCollider no longer touched,
	// "windowOpenClose" (lower-case w), both spawns wait 1.2 s.

	public virtual void Start()
	{
	}

	public virtual void jumpOut()
	{
		((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).seePlayer = false;
		((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).seePlayer = false;
		player.SetActive(false);
		camIndoor.SetActive(true);
		window.gameObject.GetComponent<Animation>().Play("windowOpenClose");
		camIndoor.gameObject.GetComponent<Animation>().Play("CamInToOut");
		((backgroundSound)SoundOut.GetComponent(typeof(backgroundSound))).fadeDown = true;
		((backgroundSound)SoundIn.GetComponent(typeof(backgroundSound))).fadeUp = true;
		StartCoroutine(playerSpawnOutside());
	}

	public virtual void jumpIn()
	{
		((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).seePlayer = false;
		((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).seePlayer = false;
		player.SetActive(false);
		camOutdoor.SetActive(true);
		window.gameObject.GetComponent<Animation>().Play("windowOpenClose");
		camOutdoor.gameObject.GetComponent<Animation>().Play("CamOutToIn");
		((backgroundSound)SoundIn.GetComponent(typeof(backgroundSound))).fadeDown = true;
		((backgroundSound)SoundOut.GetComponent(typeof(backgroundSound))).fadeUp = true;
		StartCoroutine(playerSpawnInside());
	}

	public virtual IEnumerator playerSpawnOutside()
	{
		yield return new WaitForSeconds(1.2f);
		player.transform.position = PlayerOutPos.position;
		player.transform.localEulerAngles = new Vector3(0f, -180f, 0f);
		player.SetActive(true);
		camIndoor.SetActive(false);
	}

	public virtual IEnumerator playerSpawnInside()
	{
		yield return new WaitForSeconds(1.2f);
		player.transform.position = PlayerInPos.position;
		player.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		player.SetActive(true);
		camOutdoor.SetActive(false);
	}
}
