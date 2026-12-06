using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/CalculatePathTest.c (Granny: Chapter Two, IL2CPP x64).
public partial class CalculatePathTest
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	private void OnDrawGizmos()
	{
		if (!(target == null))
		{
			NavMeshPath navMeshPath = new NavMeshPath();
			NavMesh.CalculatePath(base.transform.position, target.position, -1, navMeshPath);
			Gizmos.color = Color.red;
			Gizmos.DrawRay(base.transform.position, Vector3.up);
			Gizmos.DrawRay(target.transform.position, Vector3.up);
			Gizmos.color = Color.green;
			Vector3 vector = 0.2f * Vector3.up;
			for (int i = 1; i < navMeshPath.corners.Length; i++)
			{
				Gizmos.DrawLine(navMeshPath.corners[i - 1] + vector, navMeshPath.corners[i] + vector);
			}
		}
	}
}
