using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/grannyClosePrisondoor.c (Granny: Chapter Two, IL2CPP x64).
public partial class grannyClosePrisondoor
{
	// Granny 1.2's logic without EnemyAIGranny.prisondoorClosed / playerInPrison, which Chapter Two removed.
	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "granny")
		{
			if (!playerEscaped && !((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).seePlayer && !firstTime)
			{
				firstTime = true;
				((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).grannyHearObject = false;
				((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).startTimerSearch = true;
				((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).timerSearch = 4f;
				noiceObjects.SetActive(false);
				((camLampBlink)camSound.GetComponent(typeof(camLampBlink))).soundOff = true;
			}
		}
		else if (other.gameObject.tag == "Player")
		{
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerHiding = false;
			playerEscaped = true;
		}
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "granny" && ((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).seePlayer && doorClosed)
		{
			doorClosed = false;
		}
	}
}
