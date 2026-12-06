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

// Ported from Annotated-Pseudocode/PlayerclimbLadder.c (Granny: Chapter Two, IL2CPP x64).
public partial class PlayerclimbLadder
{
	// Chapter Two: a 1 m ray from eyeToLadder finds a "ladder" (shows the climb button, FPC.playerclimbing) or "noLadder".
	// While the climb button is held (playerStartclimbing) and the ladder is in view, the controller is turned off and
	// chController moves up by 1/climbingSpeed per second; at the top (playerIsUp) it moves forward by 1/walkOffLadderSpeed.
	// Getting caught resets everything once. Reconstructed from the original's goto-heavy Update.

	private void Start()
	{
		player = GameObject.Find("Player");
	}

	public virtual void Update()
	{
		if (playerGetCaught)
		{
			if (reset)
			{
				return;
			}
			reset = true;
			seeLadder = false;
			playerclimbing = false;
			playerStartclimbing = false;
			climbSound.SetActive(false);
			NotSeeAndNotClimb = false;
			climbButton.SetActive(false);
			((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).enabled = true;
			playerNotClimbing();
			return;
		}
		RaycastHit hitInfo = default(RaycastHit);
		if (Physics.Raycast(eyeToLadder.transform.position, base.transform.TransformDirection(Vector3.forward), out hitInfo, 1f))
		{
			if (hitInfo.collider.gameObject.tag == "ladder")
			{
				seeLadder = true;
				OkToClimb = true;
				((FirstPersonController_Egen)Player.GetComponent(typeof(FirstPersonController_Egen))).playerclimbing = true;
			}
			else if (hitInfo.collider.gameObject.tag == "noLadder")
			{
				seeLadder = false;
				((FirstPersonController_Egen)Player.GetComponent(typeof(FirstPersonController_Egen))).playerclimbing = false;
			}
		}
		else
		{
			seeLadder = false;
		}
		if (!OkToClimb)
		{
			return;
		}
		if (!playerclimbing)
		{
			if (seeLadder)
			{
				return;
			}
			if (NotSeeAndNotClimb)
			{
				NotSeeAndNotClimb = false;
				climbButton.SetActive(false);
				climbSound.SetActive(false);
			}
			playerStartclimbing = false;
			((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).enabled = true;
			climbSound.SetActive(false);
			return;
		}
		if (!seeLadder)
		{
			climbButton.SetActive(false);
			NotSeeAndNotClimb = true;
			climbSound.SetActive(false);
		}
		else
		{
			climbButton.SetActive(true);
			NotSeeAndNotClimb = true;
		}
		if (seeLadder && playerStartclimbing)
		{
			((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).enabled = false;
			chController.transform.position += Vector3.up / climbingSpeed * Time.deltaTime;
			climbSound.SetActive(true);
		}
		if (seeLadder)
		{
			return;
		}
		if (playerStartclimbing && playerIsUp)
		{
			((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).enabled = false;
			chController.transform.position += Vector3.forward / walkOffLadderSpeed * Time.deltaTime;
		}
		else
		{
			playerStartclimbing = false;
			((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).enabled = true;
		}
		climbSound.SetActive(false);
	}

	public virtual void playerClimbing()
	{
		climbButton.SetActive(true);
	}

	public virtual void playerNotClimbing()
	{
		climbButton.SetActive(false);
	}

	public virtual void climbButtonPressed()
	{
		playerStartclimbing = true;
	}
}
