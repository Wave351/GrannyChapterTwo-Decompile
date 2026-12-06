using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/disableGamobject.c (Granny: Chapter Two, IL2CPP x64).
public partial class disableGamobject
{
	public void Start()
	{
		_ = base.gameObject.activeSelf;
	}

	public void Update()
	{
		if (base.gameObject.activeSelf)
		{
			timer += Time.deltaTime;
			if (timer > setTime)
			{
				timer = 0f;
				base.gameObject.SetActive(false);
			}
		}
	}
}
