using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/carHitGranny.c (Granny: Chapter Two, IL2CPP x64).
public partial class carHitGranny
{
	// Chapter Two dropped EnemyAIGranny.hitByCar: the trigger only compares the tag with "granny" and ignores the result.
	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		Granny = GameObject.Find("GrannyParent");
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "granny")
		{
		}
	}
}
