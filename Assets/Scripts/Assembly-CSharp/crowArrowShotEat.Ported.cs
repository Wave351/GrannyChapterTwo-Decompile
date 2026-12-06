using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class crowArrowShotEat
{
	// Ported from Annotated-Pseudocode/crowArrowShotEat.c (Granny: Chapter Two, IL2CPP x64).
	private void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "arrow")
		{
			GetComponent<AudioSource>().PlayOneShot(crowShootLjud, 0.7f);
		}
	}
}
