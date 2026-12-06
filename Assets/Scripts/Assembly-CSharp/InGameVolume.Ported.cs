using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Audio;

// Ported from Annotated-Pseudocode/InGameVolume.c (Granny: Chapter Two, IL2CPP x64).
public partial class InGameVolume
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	private void Start()
	{
		m_slider.value = PlayerPrefs.GetFloat("GameVolume", 0f);
	}

	public void SetVolume(float volume)
	{
		audioMixer.SetFloat("Volume", volume);
		PlayerPrefs.SetFloat("GameVolume", m_slider.value);
	}
}
