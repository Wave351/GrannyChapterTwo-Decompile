using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/SteamScript.c (Granny: Chapter Two, IL2CPP x64).
public partial class SteamScript
{
	private void Start()
	{
		if (SteamManager.Initialized)
		{
			Debug.Log(Steamworks.SteamFriends.GetPersonaName());
		}
	}
}
