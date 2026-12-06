using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/EnemyEye.c (Granny: Chapter Two, IL2CPP x64).
public partial class EnemyEye
{
	// Chapter Two: fixed seeRange 600 (no difficulty or crouch scaling), no playerInPrison check; the default constructor sets no layerMask.

	public virtual void Start()
	{
		layerMask = ~layerMask;
		seeRange = 600f;
		cam = GetComponent<Camera>();
	}

	public virtual void Update()
	{
		RaycastHit hitInfo = default(RaycastHit);
		Vector3 vector = cam.WorldToViewportPoint(target.position);
		float sqrMagnitude = (target.position - myTransform.position).sqrMagnitude;
		if (!Physics.Linecast(myTransform.position, target.position, out hitInfo, layerMask))
		{
			return;
		}
		if (hitInfo.collider.gameObject.name == target.name)
		{
			if (!(sqrMagnitude < seeRange))
			{
				return;
			}
			if (vector.z > 0f && vector.x > 0f && vector.x < 1f && vector.y > 0f && vector.y < 1f)
			{
				if (!((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerInHole)
				{
					((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).seePlayer = true;
				}
			}
			else
			{
				((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).seePlayer = false;
			}
		}
		else
		{
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).seePlayer = false;
		}
	}
}
