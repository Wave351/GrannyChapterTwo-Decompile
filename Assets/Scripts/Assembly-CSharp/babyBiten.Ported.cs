using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Ported from Annotated-Pseudocode/babyBiten.c (Granny: Chapter Two, IL2CPP x64).
public partial class babyBiten
{
	private void Update()
	{
		if (bloodBitenON)
		{
			bloodScreenBiten.canvasRenderer.SetAlpha(1f);
			startFade = false;
			timer += Time.deltaTime;
			if (timer > 5f)
			{
				timer = 0f;
				bloodBitenON = false;
				startFade = true;
			}
		}
		if (startFade)
		{
			bloodScreenBiten.CrossFadeAlpha(0f, 1f, false);
			if (bloodScreenBiten.canvasRenderer.GetAlpha() < 0.1f)
			{
				startFade = false;
				bloodScreenBitenTexture.SetActive(false);
			}
		}
	}

	public virtual void bitenHit()
	{
		StartCoroutine(bitenTimer());
		bloodScreenBiten.canvasRenderer.SetAlpha(1f);
	}

	public virtual IEnumerator bitenTimer()
	{
		yield return new WaitForSeconds(0.8f);
		bloodScreenBitenTexture.SetActive(true);
		yield return new WaitForSeconds(3f);
		bloodBitenON = true;
	}
}
