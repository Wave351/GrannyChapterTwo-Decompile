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

public partial class DecalDestroyer
{
	// Ported from Annotated-Pseudocode/DecalDestroyer.c (Granny: Chapter Two, IL2CPP x64); Unity Bullet Impact sample.
	public DecalDestroyer()
	{
		lifeTime = 5f;
	}

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(lifeTime);
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
