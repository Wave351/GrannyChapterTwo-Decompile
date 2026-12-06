using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/LocksOnOff.c (Granny: Chapter Two, IL2CPP x64).
public partial class LocksOnOff
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		m_Toggle = GetComponent<Toggle>();
		m_Toggle.onValueChanged.AddListener(delegate
		{
			ToggleValueChanged(m_Toggle);
		});
		if (PlayerPrefs.GetInt("twoLocksOnOff") == 0)
		{
			if (PlayerPrefs.GetInt("fogOnExtreme") == 0)
			{
				m_Toggle.GetComponent<Toggle>().isOn = false;
			}
		}
		else if (PlayerPrefs.GetInt("twoLocksOnOff") == 1)
		{
			m_Toggle.GetComponent<Toggle>().isOn = true;
		}
	}

	public virtual void Update()
	{
		if (PlayerPrefs.GetInt("twoLocksOnOff") == 0)
		{
			if (PlayerPrefs.GetInt("fogOnExtreme") == 0)
			{
				m_Toggle.GetComponent<Toggle>().isOn = false;
			}
		}
		else if (PlayerPrefs.GetInt("twoLocksOnOff") == 1)
		{
			m_Toggle.GetComponent<Toggle>().isOn = true;
		}
	}

	private void ToggleValueChanged(Toggle change)
	{
		if (m_Toggle.isOn)
		{
			m_Toggle.GetComponent<Toggle>().isOn = true;
			if (PlayerPrefs.GetInt("fogOnExtreme") == 0)
			{
				PlayerPrefs.SetInt("twoLocksOnOff", 1);
			}
		}
		else
		{
			twoLocksOnOff = true;
			m_Toggle.GetComponent<Toggle>().isOn = false;
			PlayerPrefs.SetInt("twoLocksOnOff", 0);
		}
	}
}
