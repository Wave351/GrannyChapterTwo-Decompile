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

public partial class BloodFaceRagdoll
{
	// Ported from Annotated-Pseudocode/BloodFaceRagdoll.c (Granny: Chapter Two, IL2CPP x64). playerHit's body is
	// exported as babyBiten$$bitenHit (identical-code folding).
	private void Start()
	{
		playerHit();
	}

	private void Update()
	{
		gameController = GameObject.Find("GameController");
		if (((flashlightController)gameController.GetComponent(typeof(flashlightController))).playerHaveFlashlight)
		{
			flashlight.SetActive(true);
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
	}

	public virtual void playerHit()
	{
		StartCoroutine(hitTimer());
		bloodScreenHit.canvasRenderer.SetAlpha(1f);
	}

	public virtual IEnumerator hitTimer()
	{
		yield return new WaitForSeconds(0.8f);
		bloodScreenHitTexture.SetActive(true);
		yield return new WaitForSeconds(3f);
		bloodHitON = true;
	}
}
