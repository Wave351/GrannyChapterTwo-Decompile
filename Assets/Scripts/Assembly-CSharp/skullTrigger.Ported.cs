using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class skullTrigger
{
	// Ported from Annotated-Pseudocode/skullTrigger.c (Granny: Chapter Two, IL2CPP x64).
	private void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !skullFallen)
		{
			skullFallen = true;
			((Rigidbody)skull.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
		}
	}
}
