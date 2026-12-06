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

// Ported from Annotated-Pseudocode/activateRigi.c (Granny: Chapter Two, IL2CPP x64).
public partial class activateRigi
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !IsActivated)
		{
			IsActivated = true;
			((Rigidbody)base.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
			trigger.SetActive(true);
			StartCoroutine(destroy());
		}
	}

	public virtual IEnumerator destroy()
	{
		yield return new WaitForSeconds(20f);
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
