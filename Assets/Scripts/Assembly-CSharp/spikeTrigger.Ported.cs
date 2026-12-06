using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/spikeTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class spikeTrigger
{
	private void Start()
	{
		granny = GameObject.Find("GrannyParent");
		granpa = GameObject.Find("GranpaParent");
		player = GameObject.Find("Player");
		playerHukaKnapp = GameObject.Find("PlayerHukarSigButton");
	}

	private void Update()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "granny")
		{
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).hitByIronLady = true;
		}
		if (other.gameObject.tag == "granpa")
		{
			((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).hitByIronLady = true;
		}
		if (other.gameObject.tag == "Player")
		{
			((playerCaught)player.GetComponent(typeof(playerCaught))).PlayerGetTortyr = true;
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerGetCaught = true;
			((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).playerGetCaught = true;
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).monsterGetPlayer = true;
			((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).monsterGetPlayer = true;
			((playerCrawl)playerHukaKnapp.GetComponent(typeof(playerCrawl))).standUp();
		}
	}
}
