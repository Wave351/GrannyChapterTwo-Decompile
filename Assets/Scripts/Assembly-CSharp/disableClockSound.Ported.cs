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

// Ported from Annotated-Pseudocode/disableClockSound.c (Granny: Chapter Two, IL2CPP x64).
public partial class disableClockSound
{
	private void OnEnable()
	{
		StartCoroutine(disableScript());
	}

	public virtual IEnumerator disableScript()
	{
		yield return new WaitForSeconds(2f);
		clock.gameObject.tag = "backyardclock";
		base.gameObject.SetActive(false);
	}
}
