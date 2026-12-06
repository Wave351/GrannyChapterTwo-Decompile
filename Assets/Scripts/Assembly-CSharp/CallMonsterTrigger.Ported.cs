using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/CallMonsterTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class CallMonsterTrigger
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "weapon")
		{
			Sound.SetActive(true);
		}
	}
}
