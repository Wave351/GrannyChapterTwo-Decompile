using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/stopMusicMenu.c (Granny: Chapter Two, IL2CPP x64).
public partial class stopMusicMenu
{
	private void Start()
	{
		m_Toggle = GetComponent<Toggle>();
		m_Toggle.onValueChanged.AddListener(delegate
		{
			ToggleValueChanged(m_Toggle);
		});
		if (PlayerPrefs.GetInt("musikOnOff") == 0)
		{
			m_Toggle.GetComponent<Toggle>().isOn = true;
		}
		else if (PlayerPrefs.GetInt("musikOnOff") == 1)
		{
			m_Toggle.GetComponent<Toggle>().isOn = false;
		}
	}

	private void ToggleValueChanged(Toggle change)
	{
		if (!m_Toggle.isOn)
		{
			PlayerPrefs.SetInt("musikOnOff", 1);
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				musicHolderNightmare.SetActive(false);
			}
			else
			{
				musicHolder.SetActive(false);
			}
		}
		else
		{
			PlayerPrefs.SetInt("musikOnOff", 0);
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				musicHolderNightmare.SetActive(true);
			}
			else
			{
				musicHolder.SetActive(true);
			}
		}
	}
}
