using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/VSyncOnOff.c (Granny: Chapter Two, IL2CPP x64).
public partial class VSyncOnOff
{
	private void Start()
	{
		m_Toggle = GetComponent<Toggle>();
		int vsync = PlayerPrefs.GetInt("VSyncOnOff", 1);
		m_Toggle.SetIsOnWithoutNotify(vsync == 1);
		m_Toggle.onValueChanged.AddListener(ToggleValueChanged);
		ApplyVSync(vsync == 1);
	}

	private void ToggleValueChanged(bool isOn)
	{
		PlayerPrefs.SetInt("VSyncOnOff", isOn ? 1 : 0);
		PlayerPrefs.Save();
		ApplyVSync(isOn);
	}

	private void ApplyVSync(bool isOn)
	{
		if (!isOn)
		{
			QualitySettings.vSyncCount = 0;
			Application.targetFrameRate = 60;
		}
		else
		{
			QualitySettings.vSyncCount = 1;
			Application.targetFrameRate = -1;
		}
	}

	private void OnDestroy()
	{
		if (m_Toggle != null)
		{
			m_Toggle.onValueChanged.RemoveListener(ToggleValueChanged);
		}
	}
}
