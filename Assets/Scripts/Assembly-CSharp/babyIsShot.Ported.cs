using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/babyIsShot.c (Granny: Chapter Two, IL2CPP x64).
public partial class babyIsShot
{
	// Chapter Two: shooting the baby angers whoever is still active (not knocked out, not asleep).

	public virtual void babyIsShotCheck()
	{
		if (playerWin || PlayerPrefs.GetInt("DiffData") == 4)
		{
			return;
		}
		EnemyAIGranny enemyAIGranny = (EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny));
		if (!enemyAIGranny.ragdollSpawn && !enemyAIGranny.hitByArrow && !enemyAIGranny.hitByGun && !enemyAIGranny.hitByIronLady)
		{
			enemyAIGranny.babyIsShot = true;
		}
		EnemyAIGrandpa enemyAIGrandpa = (EnemyAIGrandpa)grandpa.GetComponent(typeof(EnemyAIGrandpa));
		if (!enemyAIGrandpa.ragdollSpawn && !enemyAIGrandpa.hitByGun && !enemyAIGrandpa.hitByArrow && !enemyAIGrandpa.hitByIronLady && !enemyAIGrandpa.granpaSleeping)
		{
			enemyAIGrandpa.babyIsShot = true;
		}
	}
}
