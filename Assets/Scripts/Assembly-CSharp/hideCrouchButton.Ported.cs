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

// Ported from Annotated-Pseudocode/hideCrouchButton.c (Granny: Chapter Two, IL2CPP x64).
public partial class hideCrouchButton
{
	// Chapter Two: OnTriggerStay, and it sets FirstPersonController_Egen.NotStand (offset 0x1E3) instead of playerInhole.

	public virtual void Start()
	{
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).NotStand = true;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).NotStand = false;
		}
	}
}
