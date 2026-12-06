using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/PlayerWithBaby.c (Granny: Chapter Two, IL2CPP x64).
public partial class PlayerWithBaby
{
	// Chapter Two: tells the baby who is near it (player, Granny, Grandpa); Granny also learns she is with the baby.

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((EnemyAIBaby)baby.GetComponent(typeof(EnemyAIBaby))).playerwithBaby = true;
		}
		if (other.gameObject.tag == "granny")
		{
			((EnemyAIBaby)baby.GetComponent(typeof(EnemyAIBaby))).grannyIsHear = true;
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).grannyIsWithBaby = true;
		}
		if (other.gameObject.tag == "granpa")
		{
			((EnemyAIBaby)baby.GetComponent(typeof(EnemyAIBaby))).granpaIsHere = true;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((EnemyAIBaby)baby.GetComponent(typeof(EnemyAIBaby))).playerwithBaby = false;
		}
		if (other.gameObject.tag == "granny")
		{
			((EnemyAIBaby)baby.GetComponent(typeof(EnemyAIBaby))).grannyIsHear = false;
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).grannyIsWithBaby = false;
		}
		if (other.gameObject.tag == "granpa")
		{
			((EnemyAIBaby)baby.GetComponent(typeof(EnemyAIBaby))).granpaIsHere = false;
		}
	}
}
