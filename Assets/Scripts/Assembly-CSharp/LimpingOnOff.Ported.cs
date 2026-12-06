using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/LimpingOnOff.c (Granny: Chapter Two, IL2CPP x64).
public partial class LimpingOnOff
{
	public void Start()
	{
		if (PlayerPrefs.GetInt("limpingOnOff") == 0)
		{
			m_Toggle.isOn = true;
		}
		else if (PlayerPrefs.GetInt("limpingOnOff") == 1)
		{
			m_Toggle.isOn = false;
		}
	}

	public void ToggleValueChanged()
	{
		if (!m_Toggle.isOn)
		{
			PlayerPrefs.SetInt("limpingOnOff", 1);
			m_Toggle.isOn = false;
		}
		else
		{
			PlayerPrefs.SetInt("limpingOnOff", 0);
			m_Toggle.isOn = true;
		}
		PlayerPrefs.Save();
	}
}
