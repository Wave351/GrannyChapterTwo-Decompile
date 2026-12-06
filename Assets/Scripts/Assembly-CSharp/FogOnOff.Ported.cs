using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/FogOnOff.c (Granny: Chapter Two, IL2CPP x64).
public partial class FogOnOff
{
	// Chapter Two: rewritten around Awake/OnEnable/OnDisable; the toggle stores fogOnOff (saved at once) and
	// RenderSettings.fog follows it. No fogOnExtreme.

	private void Awake()
	{
		m_Toggle = GetComponent<Toggle>();
		RenderSettings.fog = PlayerPrefs.GetInt("fogOnOff", 0) == 1;
	}

	private void OnEnable()
	{
		if (!(m_Toggle == null))
		{
			m_Toggle.SetIsOnWithoutNotify(PlayerPrefs.GetInt("fogOnOff", 0) == 1);
			m_Toggle.onValueChanged.AddListener(ToggleValueChanged);
		}
	}

	private void OnDisable()
	{
		if (m_Toggle != null)
		{
			m_Toggle.onValueChanged.RemoveListener(ToggleValueChanged);
		}
	}

	private void ToggleValueChanged(bool isOn)
	{
		PlayerPrefs.SetInt("fogOnOff", isOn ? 1 : 0);
		PlayerPrefs.Save();
		RenderSettings.fog = PlayerPrefs.GetInt("fogOnOff", 0) == 1;
	}

	private void ApplyFogSettings()
	{
		RenderSettings.fog = PlayerPrefs.GetInt("fogOnOff", 0) == 1;
	}
}
