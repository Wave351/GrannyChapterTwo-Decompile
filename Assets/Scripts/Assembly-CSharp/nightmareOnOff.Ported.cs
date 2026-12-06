using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/nightmareOnOff.c (Granny: Chapter Two, IL2CPP x64).
public partial class nightmareOnOff
{
	// Chapter Two: menu toggle for nightmare mode ("NightMareOnOff"). Switches ten menu objects' textures, the spiders and,
	// when music is on (musikOnOff 0), the nightmare/normal music holders. Update keeps the toggle in step with the pref.

	public virtual void Start()
	{
		m_Toggle = GetComponent<Toggle>();
		m_Toggle.onValueChanged.AddListener(delegate
		{
			ToggleValueChanged(m_Toggle);
		});
		if (PlayerPrefs.GetInt("NightMareOnOff") == 0)
		{
			m_Toggle.GetComponent<Toggle>().isOn = false;
		}
		else if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			m_Toggle.GetComponent<Toggle>().isOn = true;
		}
	}

	public virtual void Update()
	{
		if (PlayerPrefs.GetInt("NightMareOnOff") == 0)
		{
			m_Toggle.GetComponent<Toggle>().isOn = false;
		}
		else
		{
			m_Toggle.GetComponent<Toggle>().isOn = true;
		}
	}

	private void ToggleValueChanged(Toggle change)
	{
		bool on = m_Toggle.isOn;
		m_Toggle.GetComponent<Toggle>().isOn = on;
		PlayerPrefs.SetInt("NightMareOnOff", on ? 1 : 0);
		GameObject[] objects = new GameObject[10] { Object1, Object2, Object3, Object4, Object5, Object6, Object7, Object8, Object9, Object10 };
		foreach (GameObject obj in objects)
		{
			if (on)
			{
				((ChangeToNightmareColorMenu)obj.GetComponent(typeof(ChangeToNightmareColorMenu))).NightmareOn();
			}
			else
			{
				((ChangeToNightmareColorMenu)obj.GetComponent(typeof(ChangeToNightmareColorMenu))).NightmareOff();
			}
		}
		Spiders.SetActive(on);
		if (PlayerPrefs.GetInt("musikOnOff") == 0)
		{
			NightmareMusicHolder.SetActive(on);
			musicHolder.SetActive(!on);
		}
	}
}
