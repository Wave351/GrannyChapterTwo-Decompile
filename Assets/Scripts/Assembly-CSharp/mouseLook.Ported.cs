using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/mouseLook.c (Granny: Chapter Two, IL2CPP x64).
public partial class mouseLook
{
	private void Start()
	{
	}

	private void Update()
	{
		float axis = Input.GetAxis("Mouse X");
		base.transform.Rotate(new Vector3(0f, axis, 0f));
	}
}
