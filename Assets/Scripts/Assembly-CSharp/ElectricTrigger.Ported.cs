using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ElectricTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class ElectricTrigger
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((playerCaught)Player.GetComponent(typeof(playerCaught))).PlayerGetsElectric = true;
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerGetCaught = true;
			((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).playerGetCaught = true;
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).monsterGetPlayer = true;
			((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).monsterGetPlayer = true;
			((playerCrawl)playerHukaKnapp.GetComponent(typeof(playerCrawl))).standUp();
		}
	}
}
