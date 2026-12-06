using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public partial class breakLock
{
	// Ported from Annotated-Pseudocode/breakLock.c (Granny: Chapter Two, IL2CPP x64).
	private void Start()
	{
	}

	private void Update()
	{
		objectRB = base.gameObject.GetComponent<Rigidbody>();
		float axis = Input.GetAxis("Horizontal");
		objectRB.AddRelativeTorque(Vector3.down * torque * axis);
		if (breaking)
		{
			breaking = false;
			objectRB = base.gameObject.GetComponent<Rigidbody>();
			objectRB.AddRelativeTorque(Vector3.down * torque * axis);
			StartCoroutine(timeDestroy());
			GetComponent<AudioSource>().PlayOneShot(breakSound);
		}
	}

	public virtual IEnumerator timeDestroy()
	{
		yield return new WaitForSeconds(5f);
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
