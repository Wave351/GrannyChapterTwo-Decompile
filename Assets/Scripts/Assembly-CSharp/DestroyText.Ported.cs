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

// Ported from Annotated-Pseudocode/DestroyText.c (Granny: Chapter Two, IL2CPP x64).
public partial class DestroyText
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual IEnumerator Start()
	{
		yield return new WaitForSeconds(3f);
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
