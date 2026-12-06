using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class ignoreCollider
{
	// Ported from Annotated-Pseudocode/ignoreCollider.c (Granny: Chapter Two, IL2CPP x64).
	private void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			Physics.IgnoreCollision(trap.GetComponent<Collider>(), other.GetComponent<CharacterController>(), true);
		}
	}
}
