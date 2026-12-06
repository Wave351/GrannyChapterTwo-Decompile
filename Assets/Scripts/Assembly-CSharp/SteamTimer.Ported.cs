using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/SteamTimer.c (Granny: Chapter Two, IL2CPP x64).
public partial class SteamTimer
{
	private void OnEnable()
	{
		steamTimer = 0f;
	}

	private void Update()
	{
		if (base.gameObject.activeSelf)
		{
			steamTimer += Time.deltaTime;
			if (steamTimer >= 30f)
			{
				steamTimer = 0f;
				base.gameObject.SetActive(false);
			}
		}
	}
}
