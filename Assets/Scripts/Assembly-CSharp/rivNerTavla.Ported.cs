using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/rivNerTavla.c (Granny: Chapter Two, IL2CPP x64).
public partial class rivNerTavla
{
	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" || other.gameObject.tag == "arrow")
		{
			((Rigidbody)base.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
		}
	}
}
