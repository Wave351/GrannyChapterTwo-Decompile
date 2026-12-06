using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class spiderRay
{
	// Ported from Annotated-Pseudocode/spiderRay.c (Granny: Chapter Two, IL2CPP x64).
	private void Start()
	{
	}

	private void FixedUpdate()
	{
		RaycastHit hitInfo;
		if (Physics.Raycast(checkWalls.transform.position, checkWalls.transform.forward, out hitInfo, 0.7f))
		{
			Debug.DrawRay(checkWalls.transform.position, checkWalls.transform.forward, Color.yellow);
			seWall = hitInfo.collider.tag == "walls";
		}
	}
}
