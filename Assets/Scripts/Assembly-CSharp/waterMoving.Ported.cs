using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class waterMoving
{
	// Ported from Annotated-Pseudocode/waterMoving.c (Granny: Chapter Two, IL2CPP x64).
	public waterMoving()
	{
		Scrollx = 0.5f;
		Scrolly = 0.5f;
	}

	private void Update()
	{
		float x = Time.time * Scrollx;
		float y = Time.time * Scrolly;
		GetComponent<Renderer>().material.mainTextureOffset = new Vector2(x, y);
	}
}
