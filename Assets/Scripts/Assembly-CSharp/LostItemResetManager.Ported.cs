using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/LostItemResetManager.c (Granny: Chapter Two, IL2CPP x64).
public partial class LostItemResetManager
{
	// Chapter Two: the first freeWellResets lost items go back to the monster's well; after that each reset has a growing
	// chance (start 25%, +10% each, max 75%) to go to the dinner table instead.

	public LostItemResetManager()
	{
		freeWellResets = 2;
		spiderCellarStartChance = 25f;
		spiderCellarChanceIncrease = 10f;
		maxSpiderCellarChance = 75f;
	}

	public void ResetLostItem(GameObject item)
	{
		if (item == null)
		{
			return;
		}
		resetCount++;
		if (resetCount > freeWellResets)
		{
			float chance = (float)(resetCount - freeWellResets - 1) * spiderCellarChanceIncrease + spiderCellarStartChance;
			if (chance < 0f)
			{
				chance = 0f;
			}
			else if (chance > maxSpiderCellarChance)
			{
				chance = maxSpiderCellarChance;
			}
			if (UnityEngine.Random.Range(0f, 100f) < chance && objectResetPosDinnerTable != null)
			{
				item.transform.position = objectResetPosDinnerTable.position;
				if (objectResetToDinnerTableText != null)
				{
					objectResetToDinnerTableText.SetActive(true);
				}
				return;
			}
		}
		if (objectResetPosMonster != null)
		{
			item.transform.position = objectResetPosMonster.position;
			if (objectResetToMonsterText != null)
			{
				objectResetToMonsterText.SetActive(true);
			}
		}
	}

	public void ResetCounter()
	{
		resetCount = 0;
	}
}
