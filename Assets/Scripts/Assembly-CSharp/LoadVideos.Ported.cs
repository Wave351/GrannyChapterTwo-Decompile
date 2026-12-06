using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class LoadVideos
{
	// Ported from Annotated-Pseudocode/LoadVideos.c (Granny: Chapter Two, IL2CPP x64).
	public virtual void Start()
	{
		AudioListener.volume = 1f;
		AudioListener.pause = false;
	}
}
