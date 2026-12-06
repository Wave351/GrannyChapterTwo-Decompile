using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/CinematicBars.c (Granny: Chapter Two, IL2CPP x64).
public partial class CinematicBars
{
	private void Awake()
	{
		GameObject gameObject = new GameObject("topBar", typeof(Image));
		gameObject.transform.SetParent(base.transform, false);
		gameObject.GetComponent<Image>().color = Color.black;
		topBar = gameObject.GetComponent<RectTransform>();
		topBar.anchorMin = new Vector2(0f, 1f);
		topBar.anchorMax = new Vector2(1f, 1f);
		topBar.sizeDelta = new Vector2(0f, 100f);
		gameObject = new GameObject("bottomBar", typeof(Image));
		gameObject.transform.SetParent(base.transform, false);
		gameObject.GetComponent<Image>().color = Color.black;
		bottomBar = gameObject.GetComponent<RectTransform>();
		bottomBar.anchorMin = new Vector2(0f, 0f);
		bottomBar.anchorMax = new Vector2(1f, 0f);
		bottomBar.sizeDelta = new Vector2(0f, 100f);
	}
}
