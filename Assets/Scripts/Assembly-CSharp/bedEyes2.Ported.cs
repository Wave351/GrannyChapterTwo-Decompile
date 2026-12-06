using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/bedEyes2.c (Granny: Chapter Two, IL2CPP x64).
public partial class bedEyes2
{
	// Chapter Two: faces Granny when Grandpa's grannyGetPlayer is set, or Grandpa when Granny's granpaGetPlayer is set.

	public virtual void Start()
	{
		base.transform.localEulerAngles = new Vector3(0f, -180f, 0f);
		playerStop = GameObject.Find("BedCam2");
	}

	public virtual void Update()
	{
		if (((EnemyAIGrandpa)granpa.GetComponent(typeof(EnemyAIGrandpa))).grannyGetPlayer)
		{
			if (lookAtGranny)
			{
				faceGrannyBed();
			}
		}
		else if (((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).granpaGetPlayer && lookAtGranpa)
		{
			faceGranpaBed();
		}
	}

	public virtual void faceGrannyBed()
	{
		Vector3 target = granny.position - base.transform.position;
		float maxRadiansDelta = speed * Time.deltaTime;
		Vector3 vector = Vector3.RotateTowards(base.transform.forward, target, maxRadiansDelta, 0f);
		Debug.DrawRay(base.transform.position, vector, Color.red);
		base.transform.rotation = Quaternion.LookRotation(vector);
	}

	public virtual void faceGranpaBed()
	{
		Vector3 target = granpa.position - base.transform.position;
		float maxRadiansDelta = speed * Time.deltaTime;
		Vector3 vector = Vector3.RotateTowards(base.transform.forward, target, maxRadiansDelta, 0f);
		Debug.DrawRay(base.transform.position, vector, Color.red);
		base.transform.rotation = Quaternion.LookRotation(vector);
	}
}
