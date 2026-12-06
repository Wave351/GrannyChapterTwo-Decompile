using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/dropObjects.c (Granny: Chapter Two, IL2CPP x64).
public partial class dropObjects
{
	// Chapter Two: UI Button (TaskOnClick) that goes through the new InventoryController (vtable slots 4 and 7).

	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	public virtual void TaskOnClick()
	{
		((InventoryController)gameController.GetComponent(typeof(InventoryController))).CheckInventory();
		((InventoryController)gameController.GetComponent(typeof(InventoryController))).NoObjectText();
	}
}
