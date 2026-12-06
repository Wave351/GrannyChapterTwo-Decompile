using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/throwHandGrenadeButton.c (Granny: Chapter Two, IL2CPP x64).
public partial class throwHandGrenadeButton
{
	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	private void TaskOnClick()
	{
		((InventoryController)Inventory.GetComponent(typeof(InventoryController))).ThrowHandGrenade();
	}
}
