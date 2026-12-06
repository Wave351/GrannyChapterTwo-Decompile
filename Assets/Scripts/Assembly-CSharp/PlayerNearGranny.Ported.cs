using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class PlayerNearGranny
{
	// Ported from Annotated-Pseudocode/PlayerNearGranny.c (Granny: Chapter Two, IL2CPP x64).
	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).seePlayer = true;
		}
	}
}
