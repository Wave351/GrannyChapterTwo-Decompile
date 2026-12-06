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

// Ported from Annotated-Pseudocode/playerCrawl.c (Granny: Chapter Two, IL2CPP x64).
public partial class playerCrawl
{
	// Chapter Two: crouching plays the player's "PlayerHukarSig"/"PlayerReserSig" animations instead of resizing the
	// CharacterController, sets FirstPersonController_Egen.playerCrouch, walk speed 2.5/6 (unchanged while stuck in a
	// bear trap), head at y 1.672 / 1.794.

	public virtual void Start()
	{
	}

	public virtual void crouching()
	{
		if (!PlayerHukarSig)
		{
			player.GetComponent<Animation>().Play("PlayerHukarSig");
			if (!playerIsStuck)
			{
				((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).m_WalkSpeed = 2.5f;
				((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).playerCrouch = true;
			}
			playerHead.transform.transform.localPosition = new Vector3(0f, 1.672f, 0f);
			PlayerHukarSig = true;
			((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).hukarSig();
		}
		else
		{
			player.GetComponent<Animation>().Play("PlayerReserSig");
			if (!playerIsStuck)
			{
				((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).m_WalkSpeed = 6f;
			}
			((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).playerCrouch = false;
			playerHead.transform.transform.localPosition = new Vector3(0f, 1.794f, 0f);
			PlayerHukarSig = false;
			((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).standUp();
		}
	}

	public virtual void standUp()
	{
		player.GetComponent<Animation>().Play("PlayerReserSig");
		((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).m_WalkSpeed = 6f;
		((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).playerCrouch = false;
		playerHead.transform.transform.localPosition = new Vector3(0f, 1.794f, 0f);
		PlayerHukarSig = false;
		((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).standUp();
	}
}
