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

// Ported from Annotated-Pseudocode/OnMouseOver.c (Granny: Chapter Two, IL2CPP x64).
public partial class OnMouseOver
{
	// Chapter Two: resizes its own RectTransform; OnEnable, OnDisable and OnPointerExit all just call ResetSize.

	private void Awake()
	{
		rectTransform = GetComponent<RectTransform>();
	}

	private void OnEnable()
	{
		ResetSize();
	}

	private void OnDisable()
	{
		ResetSize();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (rectTransform != null)
		{
			rectTransform.sizeDelta = new Vector2(Bwidth, Bheight);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		ResetSize();
	}

	private void ResetSize()
	{
		if (rectTransform != null)
		{
			rectTransform.sizeDelta = new Vector2(width, height);
		}
	}
}
