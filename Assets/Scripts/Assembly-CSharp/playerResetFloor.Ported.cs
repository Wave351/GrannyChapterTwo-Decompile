using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/playerResetFloor.c (Granny: Chapter Two, IL2CPP x64).
public partial class playerResetFloor
{
	// Chapter Two: the reset also fades Sound1 down and Sound2 up; OnTriggerStay tracks which floor the player is on
	// (FloorPL1 / CellarFloor / Furniture4PL1 = first floor, FloorPL2 = second) for grannyRestart and granpaRestart.

	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "resetfloor")
		{
			player.transform.position = playerResetPos.position;
			((backgroundSound)Sound1.GetComponent(typeof(backgroundSound))).fadeDown = true;
			((backgroundSound)Sound2.GetComponent(typeof(backgroundSound))).fadeUp = true;
		}
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.name == "FloorPL1")
		{
			setFloor(true);
		}
		if (other.gameObject.name == "CellarFloor")
		{
			setFloor(true);
		}
		if (other.gameObject.name == "Furniture4PL1")
		{
			setFloor(true);
		}
		if (other.gameObject.name == "FloorPL2")
		{
			setFloor(false);
		}
	}

	// The original repeats these four assignments inline in each branch.
	private void setFloor(bool first)
	{
		((grannyRestart)gameController.GetComponent(typeof(grannyRestart))).playerOnFirstFloor = first;
		((grannyRestart)gameController.GetComponent(typeof(grannyRestart))).playerOnSecondFloor = !first;
		((granpaRestart)gameController.GetComponent(typeof(granpaRestart))).playerOnFirstFloor = first;
		((granpaRestart)gameController.GetComponent(typeof(granpaRestart))).playerOnSecondFloor = !first;
	}
}
