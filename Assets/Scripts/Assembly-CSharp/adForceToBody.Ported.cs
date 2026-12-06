using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/adForceToBody.c (Granny: Chapter Two, IL2CPP x64).
public partial class adForceToBody
{
	// Granny 1.2 with Chapter Two\'s changed constants (checked against the pseudocode).
	public virtual void Start()
	{
		player = GameObject.Find("Player");
		Vector3 vector = player.transform.position - base.transform.position;
		GetComponent<Rigidbody>().AddForce(-vector * 1000f);
	}

	public virtual void Update()
	{
	}
}
