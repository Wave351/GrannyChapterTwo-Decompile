using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/GrannyPlaceMeat.c (Granny: Chapter Two, IL2CPP x64).
public partial class GrannyPlaceMeat
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "granny" && ((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).grannyHearObject)
		{
			Meat.SetActive(true);
			((EnemyAIBaby)baby.GetComponent(typeof(EnemyAIBaby))).meatOnPlate = true;
		}
		if (other.gameObject.tag == "Baby")
		{
			((EnemyAIBaby)baby.GetComponent(typeof(EnemyAIBaby))).babyVidPlate = true;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Baby")
		{
			((EnemyAIBaby)baby.GetComponent(typeof(EnemyAIBaby))).babyVidPlate = false;
		}
	}
}
