using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class HeliHitGrannyGrandpa
{
	// Ported from Annotated-Pseudocode/HeliHitGrannyGrandpa.c (Granny: Chapter Two, IL2CPP x64).
	public virtual void OnTriggerEnter(Collider other)
	{
		if (!(other.gameObject.name == "HeliFront") || PlayerPrefs.GetInt("DiffData") == 4)
		{
			return;
		}
		if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
		{
			Granny.SetActive(false);
			UnityEngine.Object.Instantiate(grannyRagdoll, GrannyPos.transform.position, GrannyPos.transform.rotation);
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
		{
			Grandpa.SetActive(false);
			UnityEngine.Object.Instantiate(grandpaRagdoll, GrandpaPos.transform.position, GrandpaPos.transform.rotation);
		}
		else
		{
			Granny.SetActive(false);
			UnityEngine.Object.Instantiate(grannyRagdoll, GrannyPos.transform.position, GrannyPos.transform.rotation);
			Grandpa.SetActive(false);
			UnityEngine.Object.Instantiate(grandpaRagdoll, GrandpaPos.transform.position, GrandpaPos.transform.rotation);
		}
	}
}
