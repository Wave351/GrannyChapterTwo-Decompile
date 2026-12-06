using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class babyGoneToFar
{
	// Ported from Annotated-Pseudocode/babyGoneToFar.c (Granny: Chapter Two, IL2CPP x64).
	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Baby")
		{
			baby.GetComponent<EnemyAIBaby>().toFar = true;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Baby")
		{
			baby.GetComponent<EnemyAIBaby>().toFar = false;
		}
	}
}
