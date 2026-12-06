using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/TextInactivate.c (Granny: Chapter Two, IL2CPP x64).
public partial class TextInactivate
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public TextInactivate()
	{
		timer = 3f;
	}

	public virtual void Start()
	{
		float y = 14.15f;
		Vector3 localPosition = base.transform.localPosition;
		localPosition.y = y;
		base.transform.localPosition = localPosition;
		travelDown = true;
	}

	public virtual void Update()
	{
		if (travelDown)
		{
			timer -= Time.deltaTime;
			float y = base.transform.localPosition.y - 0.001f;
			Vector3 localPosition = base.transform.localPosition;
			localPosition.y = y;
			base.transform.localPosition = localPosition;
		}
		if (timer < 0f)
		{
			travelDown = false;
			timer = 3f;
			float y2 = 14.15f;
			Vector3 localPosition2 = base.transform.localPosition;
			localPosition2.y = y2;
			base.transform.localPosition = localPosition2;
			base.gameObject.SetActive(false);
		}
	}
}
