using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/SkjutplattorAnimTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class SkjutplattorAnimTrigger
{
	public virtual void Start()
	{
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((PricktavlorVind)gameController.GetComponent(typeof(PricktavlorVind))).plattorAnimStart();
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((PricktavlorVind)gameController.GetComponent(typeof(PricktavlorVind))).plattorAnimStop();
		}
	}
}
