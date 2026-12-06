using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class UseRemote
{
	// Ported from Annotated-Pseudocode/UseRemote.c (Granny: Chapter Two, IL2CPP x64).
	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	public virtual void Update()
	{
	}

	private void TaskOnClick()
	{
		if (doorUnlocked)
		{
			return;
		}
		if (!((remoteLocktrigger)doorLock.GetComponent(typeof(remoteLocktrigger))).playerNearDoorLock)
		{
			needToGetCloserText.SetActive(true);
			((remoteTextScript)remoteTextHolder.GetComponent(typeof(remoteTextScript))).textTimer = 0f;
			((remoteTextScript)remoteTextHolder.GetComponent(typeof(remoteTextScript))).textTimerOnOff = true;
		}
		else
		{
			doorUnlocked = true;
			door.gameObject.tag = "smalldoorClosed";
			doorLockOpen.SetActive(true);
			doorLockClosed.SetActive(false);
			doorLockCollider.SetActive(false);
			lockSound.SetActive(true);
			lamp.material.SetColor("_Color", Color.green);
		}
	}
}
