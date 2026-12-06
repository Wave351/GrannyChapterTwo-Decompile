using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/SeeDooropener.c (Granny: Chapter Two, IL2CPP x64).
public partial class SeeDooropener
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		RaycastHit hitInfo = default(RaycastHit);
		Vector3 vector = yellowRay1.transform.TransformDirection(Vector3.forward);
		Debug.DrawRay(yellowRay1.transform.position, vector * 3f, Color.yellow);
		if (Physics.Raycast(yellowRay1.transform.position, vector, out hitInfo, 4f))
		{
			if (hitInfo.collider.gameObject.tag == "dooropener")
			{
				hitDoorButton.SetActive(true);
			}
			else if (hitInfo.collider.gameObject.tag == "Untagged")
			{
				hitDoorButton.SetActive(false);
			}
		}
		else
		{
			hitDoorButton.SetActive(false);
		}
	}
}
