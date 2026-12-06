using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class SyncFlashlightActive
{
	// Ported from Annotated-Pseudocode/SyncFlashlightActive.c (Granny: Chapter Two, IL2CPP x64).
	private void OnEnable()
	{
		if (flashlightHolder != null)
		{
			flashlightHolder.SetActive(true);
		}
	}

	private void OnDisable()
	{
		if (flashlightHolder != null)
		{
			flashlightHolder.SetActive(false);
		}
	}
}
