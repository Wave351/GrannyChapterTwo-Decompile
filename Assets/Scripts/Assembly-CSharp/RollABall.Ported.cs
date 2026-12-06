using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/RollABall.c (Granny: Chapter Two, IL2CPP x64).
public partial class RollABall
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public RollABall()
	{
		tilt = Vector3.zero;
	}

	public virtual void Start()
	{
		circ = (float)Math.PI * 2f * GetComponent<Collider>().bounds.extents.x;
		previousPosition = base.transform.position;
	}

	public virtual void Update()
	{
		tilt.x = 0f - Input.acceleration.y;
		tilt.z = Input.acceleration.x;
		GetComponent<Rigidbody>().AddForce(tilt * speed * Time.deltaTime);
	}

	public virtual void LateUpdate()
	{
		Vector3 vector = base.transform.position - previousPosition;
		vector = new Vector3(vector.z, 0f, 0f - vector.x);
		base.transform.Rotate(vector / circ * 360f, Space.World);
		previousPosition = base.transform.position;
	}
}
