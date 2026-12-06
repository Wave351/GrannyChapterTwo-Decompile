using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/SmoothFollow2D.c (Granny: Chapter Two, IL2CPP x64).
public partial class SmoothFollow2D
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public SmoothFollow2D()
	{
		smoothTime = 0.3f;
	}

	public virtual void Start()
	{
		thisTransform = base.transform;
	}

	public virtual void Update()
	{
		float x = Mathf.SmoothDamp(thisTransform.position.x, target.position.x, ref velocity.x, smoothTime);
		Vector3 position = thisTransform.position;
		position.x = x;
		thisTransform.position = position;
		float y = Mathf.SmoothDamp(thisTransform.position.y, target.position.y, ref velocity.y, smoothTime);
		Vector3 position2 = thisTransform.position;
		position2.y = y;
		thisTransform.position = position2;
	}
}
