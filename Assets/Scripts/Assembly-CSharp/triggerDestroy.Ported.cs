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

// Ported from Annotated-Pseudocode/triggerDestroy.c (Granny: Chapter Two, IL2CPP x64).
public partial class triggerDestroy
{
	public virtual void Start()
	{
		StartCoroutine(destroy());
	}

	public virtual IEnumerator destroy()
	{
		yield return new WaitForSeconds(20f);
		UnityEngine.Object.Destroy(Parent);
	}
}
