using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/disableScript2.c (Granny: Chapter Two, IL2CPP x64).
public partial class disableScript2
{
	private void OnEnable()
	{
		timer = true;
		time = 0f;
	}

	public virtual void Update()
	{
		if (timer)
		{
			time += Time.deltaTime;
			if (time >= 10f)
			{
				base.gameObject.SetActive(false);
			}
		}
	}
}
