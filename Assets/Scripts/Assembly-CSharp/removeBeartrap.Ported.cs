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

// Ported from Annotated-Pseudocode/removeBeartrap.c (Granny: Chapter Two, IL2CPP x64).
public partial class removeBeartrap
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public removeBeartrap()
	{
		layerMask = 256;
	}

	public virtual void Start()
	{
		removeBar.fillAmount = 0f;
	}

	public virtual void Update()
	{
		if (playerTaken)
		{
			return;
		}
		if (seeTrap)
		{
			if (!((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).menuEnabled)
			{
				if (Input.GetKey(KeyCode.F))
				{
					PressButton = true;
					((seeBearTrap)rayHolder.GetComponent(typeof(seeBearTrap))).destroyTrap = true;
				}
				else if (Input.GetKeyUp(KeyCode.F))
				{
					PressButton = false;
					((seeBearTrap)rayHolder.GetComponent(typeof(seeBearTrap))).destroyTrap = false;
				}
			}
			if (!PressButton)
			{
				removeBar.fillAmount -= 1f * Time.deltaTime;
				((seeBearTrap)rayHolder.GetComponent(typeof(seeBearTrap))).destroyTrap = false;
			}
		}
		else
		{
			removeBar.fillAmount = 0f;
			((seeBearTrap)rayHolder.GetComponent(typeof(seeBearTrap))).destroyTrap = false;
		}
	}
}
