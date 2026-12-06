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

// Ported from Annotated-Pseudocode/playerInBeartrap.c (Granny: Chapter Two, IL2CPP x64).
public partial class playerInBeartrap
{
	// Chapter Two: playerBiten/bitenTimer became playerGranpaHit/hitGranpaTimer (0.7 s delay). It resets the
	// bloodScreenBiten alpha but then shows the *hit* texture and sets bloodHitON, as the original does.

	public virtual void Update()
	{
		if (bloodON)
		{
			bloodScreen.CrossFadeAlpha(0f, 0.8f, false);
			if (bloodScreen.canvasRenderer.GetAlpha() < 0.1f)
			{
				bloodON = false;
				bloodScreenTexture.SetActive(false);
			}
		}
		if (bloodHitON)
		{
			bloodScreenHit.CrossFadeAlpha(0f, 0.8f, false);
			if (bloodScreenHit.canvasRenderer.GetAlpha() < 0.1f)
			{
				bloodHitON = false;
				bloodScreenHitTexture.SetActive(false);
			}
		}
		if (bloodBitenON)
		{
			bloodScreenBiten.CrossFadeAlpha(0f, 0.8f, false);
			if (bloodScreenBiten.canvasRenderer.GetAlpha() < 0.1f)
			{
				bloodBitenON = false;
				bloodScreenBitenTexture.SetActive(false);
			}
		}
	}

	public virtual void playerStuck()
	{
		StartCoroutine(stuckTimer());
		bloodScreen.canvasRenderer.SetAlpha(1f);
	}

	public virtual void playerHit()
	{
		StartCoroutine(hitTimer());
		bloodScreenHit.canvasRenderer.SetAlpha(1f);
	}

	public virtual void playerGranpaHit()
	{
		StartCoroutine(hitGranpaTimer());
		bloodScreenBiten.canvasRenderer.SetAlpha(1f);
	}

	public virtual IEnumerator stuckTimer()
	{
		bloodScreenTexture.SetActive(true);
		yield return new WaitForSeconds(3f);
		bloodON = true;
	}

	public virtual IEnumerator hitTimer()
	{
		yield return new WaitForSeconds(0.8f);
		bloodScreenHitTexture.SetActive(true);
		yield return new WaitForSeconds(3f);
		bloodHitON = true;
	}

	public virtual IEnumerator hitGranpaTimer()
	{
		yield return new WaitForSeconds(0.7f);
		bloodScreenHitTexture.SetActive(true);
		yield return new WaitForSeconds(3f);
		bloodHitON = true;
	}
}
