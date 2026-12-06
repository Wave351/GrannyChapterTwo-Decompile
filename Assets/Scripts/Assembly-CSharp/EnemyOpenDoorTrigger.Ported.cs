using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/EnemyOpenDoorTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class EnemyOpenDoorTrigger
{
	private void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if ((other.gameObject.tag == "granny" || other.gameObject.tag == "granpa") && base.gameObject.tag != "playerLockedDoor" && base.gameObject.tag != "innerdoorOpen")
		{
			base.gameObject.GetComponent<Animation>().Play("HouseDoorOpen");
		}
	}
}
