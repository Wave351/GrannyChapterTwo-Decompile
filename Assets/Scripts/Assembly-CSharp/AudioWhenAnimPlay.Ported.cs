using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/AudioWhenAnimPlay.c (Granny: Chapter Two, IL2CPP x64).
public partial class AudioWhenAnimPlay
{
	private void Update()
	{
		if (!animstartPlay && GetComponent<Animation>().IsPlaying("GallerVindOpen"))
		{
			animstartPlay = true;
			gallerSound.SetActive(true);
		}
	}
}
