using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/StartSnarkning.c (Granny: Chapter Two, IL2CPP x64).
public partial class StartSnarkning
{
	private void OnEnable()
	{
		gameController = GameObject.Find("GameController");
		if (((granpaRestart)gameController.GetComponent(typeof(granpaRestart))).SecurityKeyGone)
		{
			SecurityKey.SetActive(false);
		}
		snarkLjud.SetActive(true);
		zzzzzzz.SetActive(true);
	}
}
