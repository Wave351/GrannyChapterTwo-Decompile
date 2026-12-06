using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class CreatureMovementNM
{
	// Ported from Annotated-Pseudocode/CreatureMovementNM.c (Granny: Chapter Two, IL2CPP x64).
	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		smoothTilt = default(Quaternion);
	}

	private void Update()
	{
		if (target == null || Vector3.Distance(base.transform.position, target.position) < 5f)
		{
			target = targets[UnityEngine.Random.Range(0, targets.Length)];
			agent.SetDestination(target.position);
		}
		base.transform.TransformDirection(Vector3.down);
		RaycastHit hitInfo;
		if (Physics.Raycast(base.transform.position, -base.transform.up, out hitInfo))
		{
			_ = hitInfo.distance;
			Quaternion b = Quaternion.FromToRotation(base.transform.up, hitInfo.normal);
			smoothTilt = Quaternion.Slerp(smoothTilt, b, Time.deltaTime * 2f);
			base.transform.rotation = smoothTilt * base.transform.rotation;
		}
	}
}
