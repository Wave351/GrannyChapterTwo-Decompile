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

// Ported from Annotated-Pseudocode/clickResumeButton.c (Granny: Chapter Two, IL2CPP x64).
public partial class clickResumeButton
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	private void TaskOnClick()
	{
		Time.timeScale = 1f;
		Cursor.visible = false;
		Screen.lockCursor = true;
		((FirstPersonController_Egen)player.GetComponent(typeof(FirstPersonController_Egen))).menuEnabled = false;
		btn1.GetComponent<RectTransform>().sizeDelta = new Vector2(160f, 30f);
		optionMenu.SetActive(false);
	}
}
