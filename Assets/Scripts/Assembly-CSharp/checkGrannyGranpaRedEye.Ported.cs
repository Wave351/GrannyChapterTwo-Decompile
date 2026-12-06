using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/checkGrannyGranpaRedEye.c (Granny: Chapter Two, IL2CPP x64).
public partial class checkGrannyGranpaRedEye
{
	// Chapter Two: after the baby is shot Granny's eyes turn red and Grandpa swaps to his red-eye model.

	private void Start()
	{
		if (((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).babyIsShot)
		{
			grannyEyeColor.gameObject.GetComponent<Renderer>().material.color = new Color(1f, 0f, 0f, 1f);
		}
		if (((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).babyIsShot)
		{
			granpaWhiteEyes.SetActive(false);
			granpaRedEyes.SetActive(true);
		}
	}
}
