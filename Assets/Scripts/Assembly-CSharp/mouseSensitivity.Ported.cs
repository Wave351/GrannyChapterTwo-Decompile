using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;

// Ported from Annotated-Pseudocode/mouseSensitivity.c (Granny: Chapter Two, IL2CPP x64).
public partial class mouseSensitivity
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	private void Start()
	{
		if (PlayerPrefs.GetFloat("MouseSens") != 0f)
		{
			m_slider.value = PlayerPrefs.GetFloat("MouseSens", 0f);
		}
		else
		{
			m_slider.value = 2f;
		}
	}

	public void MouseSens(float mouse)
	{
		((FirstPersonController_Egen)Player.GetComponent(typeof(FirstPersonController_Egen))).mouseSens = m_slider.value;
		PlayerPrefs.SetFloat("MouseSens", m_slider.value);
	}
}
