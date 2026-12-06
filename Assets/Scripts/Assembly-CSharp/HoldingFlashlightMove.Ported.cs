using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class HoldingFlashlightMove
{
	// Ported from Annotated-Pseudocode/handObjectMoves.c: identical-code folding exported this class's Start, Update
	// and constructor under handObjectMoves, so the body is the same as handObjectMoves.
	public HoldingFlashlightMove()
	{
		speed = 3f;
	}

	private void Start()
	{
		vectOffset = base.transform.position - goFollow.transform.position;
	}

	private void Update()
	{
		base.transform.position = goFollow.transform.position + vectOffset;
		base.transform.rotation = Quaternion.Slerp(base.transform.rotation, goFollow.transform.rotation, speed * Time.deltaTime);
	}
}
