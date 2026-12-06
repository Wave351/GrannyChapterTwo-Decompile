using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class CreatureMovement
{
	// Ported from Annotated-Pseudocode/CreatureMovement.c (Granny: Chapter Two, IL2CPP x64).
	private void Awake()
	{
		myTransform = base.transform;
		rb = GetComponent<Rigidbody>();
	}

	private void Start()
	{
		target = GameObject.FindGameObjectWithTag("Player").transform;
		maxDistance = 2;
		aggroDistance = 10;
	}

	private void Update()
	{
		dir = (target.position - rb.position).normalized;
		base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.LookRotation(dir), (float)rotationSpeed * Time.deltaTime);
		if (Vector3.Distance(target.position, myTransform.position) < (float)aggroDistance && Vector3.Distance(target.position, myTransform.position) > (float)maxDistance)
		{
			rb.MovePosition(base.transform.position + base.transform.forward * moveSpeed * Time.deltaTime);
		}
	}

	private void FixedUpdate()
	{
		rb.AddForce(dir * rotationSpeed);
	}
}
