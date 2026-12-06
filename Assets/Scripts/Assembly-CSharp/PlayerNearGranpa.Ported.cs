using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class PlayerNearGranpa
{
	// Ported from Annotated-Pseudocode/PlayerNearGranpa.c (Granny: Chapter Two, IL2CPP x64).
	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).seePlayer = true;
		}
	}
}
