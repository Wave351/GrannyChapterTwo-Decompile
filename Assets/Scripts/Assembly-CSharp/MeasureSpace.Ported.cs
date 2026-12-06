using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class MeasureSpace
{
	// Ported from Annotated-Pseudocode/MeasureSpace.c (Granny: Chapter Two, IL2CPP x64): the NavMesh.FindClosestEdge
	// example from the Unity scripting reference.
	private void DrawCircle(Vector3 center, float radius, Color color)
	{
		Vector3 start = center + new Vector3(radius, 0f, 0f);
		for (int i = 0; i < 30; i++)
		{
			float f = (float)(i + 1) / 30f * 3.14159f * 2f;
			Vector3 vector = center + new Vector3(Mathf.Cos(f) * radius, 0f, Mathf.Sin(f) * radius);
			Debug.DrawLine(start, vector, color);
			start = vector;
		}
	}

	private void Update()
	{
		NavMeshHit hit;
		if (NavMesh.FindClosestEdge(base.transform.position, out hit, -1))
		{
			DrawCircle(base.transform.position, hit.distance, Color.red);
			Debug.DrawRay(hit.position, Vector3.up, Color.red);
		}
	}
}
