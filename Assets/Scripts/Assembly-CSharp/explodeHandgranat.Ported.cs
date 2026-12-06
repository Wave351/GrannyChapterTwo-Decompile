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

// Ported from Annotated-Pseudocode/explodeHandgranat.c (Granny: Chapter Two, IL2CPP x64).
public partial class explodeHandgranat
{
	public virtual IEnumerator Start()
	{
		yield return new WaitForSeconds(time);
		explodeNow();
	}

	public virtual void explodeNow()
	{
		explosion.SetActive(true);
		parent.GetComponent<Renderer>().enabled = false;
		UnityEngine.Object.Instantiate(grannyHearSound, new Vector3(parent.transform.position.x, parent.transform.position.y, parent.transform.position.z), parent.transform.rotation);
	}
}
