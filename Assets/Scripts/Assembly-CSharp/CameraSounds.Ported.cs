using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/CameraSounds.c (Granny: Chapter Two, IL2CPP x64).
public partial class CameraSounds
{
	public virtual void TurnOnCam()
	{
		GetComponent<AudioSource>().PlayOneShot(turnOnCameras);
	}

	public virtual void SwitchCam()
	{
		GetComponent<AudioSource>().PlayOneShot(switchCam);
	}
}
