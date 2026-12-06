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

// Ported from Annotated-Pseudocode/disableScript.c (Granny: Chapter Two, IL2CPP x64).
public partial class disableScript
{
	private void OnEnable()
	{
		StartCoroutine(DisableScript());
	}

	public virtual IEnumerator DisableScript()
	{
		yield return new WaitForSeconds(2f);
		base.gameObject.SetActive(false);
	}
}
