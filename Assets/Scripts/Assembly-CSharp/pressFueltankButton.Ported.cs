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

// Ported from Annotated-Pseudocode/pressFueltankButton.c (Granny: Chapter Two, IL2CPP x64).
public partial class pressFueltankButton
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Update()
	{
		if (!((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).menuEnabled)
		{
			if (Input.GetKey(KeyCode.F))
			{
				((fillingFuel)fillFuelScriptHolder.GetComponent(typeof(fillingFuel))).playerHoldButton = true;
			}
			else
			{
				((fillingFuel)fillFuelScriptHolder.GetComponent(typeof(fillingFuel))).playerHoldButton = false;
			}
		}
	}
}
