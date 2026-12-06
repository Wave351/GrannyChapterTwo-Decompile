using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/seeDoors.c (Granny: Chapter Two, IL2CPP x64).
public partial class seeDoors
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void FixedUpdate()
	{
		RaycastHit raycastHit = default(RaycastHit);
		Vector3 vector = myTransform.TransformDirection(Vector3.forward);
		Debug.DrawLine(base.transform.position, vector, Color.green);
		if (Physics.Raycast(myTransform.position, vector, 3f) && raycastHit.collider.gameObject.tag != "innerdoorclosed")
		{
			MonoBehaviour.print("There is something in front of the object!");
		}
	}
}
