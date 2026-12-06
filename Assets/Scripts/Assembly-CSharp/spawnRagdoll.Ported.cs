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

// Ported from Annotated-Pseudocode/spawnRagdoll.c (Granny: Chapter Two, IL2CPP x64).
public partial class spawnRagdoll
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual IEnumerator Start()
	{
		yield return new WaitForSeconds(5f);
		UnityEngine.Object.Instantiate(grannyRagdoll, base.transform.position, base.transform.rotation);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public virtual void Update()
	{
	}
}
