using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Ported from Annotated-Pseudocode/vevaBrunnsVev.c (Granny: Chapter Two, IL2CPP x64).
public partial class vevaBrunnsVev
{
	// Chapter Two: held UI button (IPointerDown/Up) instead of the F key.

	public virtual void Start()
	{
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		isDown = true;
		((playerVevar)brunnsVevScriptHolder.GetComponent(typeof(playerVevar))).playerHoldButton = true;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		isDown = false;
		((playerVevar)brunnsVevScriptHolder.GetComponent(typeof(playerVevar))).playerHoldButton = false;
		((vevarBrunnLjud)brunnsLjud.GetComponent(typeof(vevarBrunnLjud))).PlayerVevar = false;
	}
}
