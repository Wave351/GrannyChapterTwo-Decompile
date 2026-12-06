using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/grannySeePlayerTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class grannySeePlayerTrigger
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player" && ((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerNearGranny)
		{
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).seePlayer = true;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player" && ((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerNearGranny)
		{
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).seePlayer = true;
		}
	}
}
