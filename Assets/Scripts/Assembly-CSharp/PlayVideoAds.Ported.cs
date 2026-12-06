using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class PlayVideoAds
{
	// Ported from Annotated-Pseudocode/PlayVideoAds.c (Granny: Chapter Two, IL2CPP x64).
	public virtual void OnLevelWasLoaded(int level)
	{
		if (level == 0)
		{
			Time.timeScale = 1f;
			AudioListener.volume = 1f;
			AudioListener.pause = false;
		}
	}
}
