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

// Ported from Annotated-Pseudocode/ThrowGrenade.c (Granny: Chapter Two, IL2CPP x64).
public partial class ThrowGrenade
{
	private void Start()
	{
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(0) && !((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).menuEnabled)
		{
			((InventoryController)Inventory.GetComponent(typeof(InventoryController))).ThrowHandGrenade();
		}
	}
}
