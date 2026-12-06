using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class clickPrivacyOption
{
	// Ported from Annotated-Pseudocode/clickPrivacyOption.c (Granny: Chapter Two, IL2CPP x64).
	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	private void TaskOnClick()
	{
		GDPRmenu.SetActive(true);
		menuButtons.SetActive(false);
	}
}
