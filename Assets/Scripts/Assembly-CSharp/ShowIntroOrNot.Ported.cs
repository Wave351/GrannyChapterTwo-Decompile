using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ShowIntroOrNot.c (Granny: Chapter Two, IL2CPP x64).
public partial class ShowIntroOrNot
{
	public void Start()
	{
		if (PlayerPrefs.GetInt("introOnOff") == 0)
		{
			m_Toggle.GetComponent<Toggle>().isOn = true;
		}
		else if (PlayerPrefs.GetInt("introOnOff") == 1)
		{
			m_Toggle.GetComponent<Toggle>().isOn = false;
		}
	}

	public void ToggleValueChanged()
	{
		if (!m_Toggle.isOn)
		{
			PlayerPrefs.SetInt("introOnOff", 1);
			m_Toggle.GetComponent<Toggle>().isOn = false;
		}
		else
		{
			PlayerPrefs.SetInt("introOnOff", 0);
			m_Toggle.GetComponent<Toggle>().isOn = true;
		}
	}
}
