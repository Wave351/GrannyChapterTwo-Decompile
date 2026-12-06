using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/movePlatta.c (Granny: Chapter Two, IL2CPP x64).
public partial class movePlatta
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		RaycastHit hitInfo = default(RaycastHit);
		for (int i = 0; i < Input.touchCount; i++)
		{
			if (Input.GetTouch(i).phase == TouchPhase.Began)
			{
				Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(i).position);
				if (Physics.Raycast(ray, out hitInfo, 8f) && hitInfo.collider.gameObject.tag == "platta")
				{
					((plattaflyttas)hitInfo.collider.gameObject.GetComponent(typeof(plattaflyttas))).MovePlatta();
					Debug.Log("Moving platta");
				}
			}
		}
	}
}
