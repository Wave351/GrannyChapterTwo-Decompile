using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ChangeToNightmareColorMenu.c (Granny: Chapter Two, IL2CPP x64).
public partial class ChangeToNightmareColorMenu
{
	public void NightmareOn()
	{
		GetComponent<Renderer>().material.mainTexture = nightmareTexture;
	}

	public void NightmareOff()
	{
		GetComponent<Renderer>().material.mainTexture = normalTexture;
	}
}
