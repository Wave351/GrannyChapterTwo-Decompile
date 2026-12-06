using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/activatePlaskTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class activatePlaskTrigger
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			plaskTrigger.SetActive(true);
			otherTrigger.SetActive(false);
			otherTrigger2.SetActive(false);
		}
	}
}
