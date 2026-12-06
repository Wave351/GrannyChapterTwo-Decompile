using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/closeSecDoor.c (Granny: Chapter Two, IL2CPP x64).
public partial class closeSecDoor
{
	private void Start()
	{
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if ((other.gameObject.tag == "granpa" || other.gameObject.tag == "granny") && securityDoor.gameObject.tag == "innerdoorOpen")
		{
			securityDoor.gameObject.GetComponent<Animation>().Play("HouseDoorClose");
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			landarTrigger.SetActive(false);
		}
	}
}
