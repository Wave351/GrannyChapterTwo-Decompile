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

// Ported from Annotated-Pseudocode/theEndCarEscape.c (Granny: Chapter Two, IL2CPP x64).
public partial class theEndCarEscape
{
	// Chapter Two: marks the hunt music's grannyDead, shows theEndText after `time`, then FetchAds.toMainMenu()
	// after `time2`.

	public virtual IEnumerator Start()
	{
		((fadeUpDownGrannyHunt)GrannyHuntMusicHolder.GetComponent(typeof(fadeUpDownGrannyHunt))).grannyDead = true;
		yield return new WaitForSeconds(time);
		theEndText.SetActive(true);
		yield return new WaitForSeconds(time2);
		((FetchAds)GameController.GetComponent(typeof(FetchAds))).toMainMenu();
		PlayerPrefs.SetInt("teddyInPlace", 0);
	}
}
