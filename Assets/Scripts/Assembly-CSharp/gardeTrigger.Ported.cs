using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/gardeTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class gardeTrigger
{
	// Chapter Two: OnTriggerStay, and Grandpa's playerHiding is set too.

	public virtual void Start()
	{
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerHiding = true;
			((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).playerHiding = true;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerHiding = false;
			((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).playerHiding = false;
		}
	}
}
