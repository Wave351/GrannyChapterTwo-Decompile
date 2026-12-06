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

// Ported from Annotated-Pseudocode/SlendrinaLookAtPlayer.c (Granny: Chapter Two, IL2CPP x64).
public partial class SlendrinaLookAtPlayer
{
	// Chapter Two: Slendrina's head turns to the player. OnEnable starts a sequence that makes her textures transparent,
	// then fades her in and out (0.05 * fadeSpeed per second) for about 38 s before hiding ParentHead.

	private void OnEnable()
	{
		StartCoroutine(startSlendrinaHead());
	}

	public virtual IEnumerator startSlendrinaHead()
	{
		Color color = slendrinaTexture.GetComponent<Renderer>().material.color;
		color.a = 0f;
		slendrinaTexture.GetComponent<Renderer>().material.SetColor("_Color", color);
		Color color2 = slendrinaHairTexture.GetComponent<Renderer>().material.color;
		color2.a = 0f;
		slendrinaHairTexture.GetComponent<Renderer>().material.SetColor("_Color", color2);
		SlendrinaAppear = true;
		fadeUpDown = false;
		yield return new WaitForSeconds(5f);
		fadeUpDown = true;
		yield return new WaitForSeconds(4f);
		fadeUpDown = false;
		yield return new WaitForSeconds(4f);
		fadeUpDown = true;
		yield return new WaitForSeconds(5f);
		fadeUpDown = false;
		yield return new WaitForSeconds(4f);
		fadeUpDown = true;
		yield return new WaitForSeconds(3f);
		fadeUpDown = false;
		yield return new WaitForSeconds(5f);
		fadeUpDown = true;
		yield return new WaitForSeconds(8.5f);
		SlendrinaAppear = false;
		ParentHead.gameObject.SetActive(false);
	}

	private void Update()
	{
		base.transform.LookAt(target);
		base.transform.LookAt(target, Vector3.up);
		if (!SlendrinaAppear)
		{
			return;
		}
		float delta = Time.deltaTime * 0.05f * fadeSpeed;
		if (fadeUpDown)
		{
			delta = 0f - delta;
		}
		Color color = slendrinaTexture.GetComponent<Renderer>().material.color;
		color.a += delta;
		slendrinaTexture.GetComponent<Renderer>().material.SetColor("_Color", color);
		Color color2 = slendrinaHairTexture.GetComponent<Renderer>().material.color;
		color2.a += delta;
		slendrinaHairTexture.GetComponent<Renderer>().material.SetColor("_Color", color2);
	}
}
