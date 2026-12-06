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

// Ported from Annotated-Pseudocode/slendrinaAppear.c (Granny: Chapter Two, IL2CPP x64).
public partial class slendrinaAppear
{
	// Chapter Two: after 10 s switches NosTexture to the transparent shader and fades it out, hides eyeLock,
	// destroys itself 5 s later.

	public virtual IEnumerator Start()
	{
		shader1 = Shader.Find("Standard");
		shader2 = Shader.Find("Legacy Shaders/Transparent/Diffuse");
		yield return new WaitForSeconds(10f);
		NosTexture.GetComponent<Renderer>().material.shader = shader2;
		SlendrinaAppear = true;
		fadeUpDown = true;
		eyeLock.SetActive(false);
		yield return new WaitForSeconds(5f);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public virtual void Update()
	{
		if (SlendrinaAppear && fadeUpDown)
		{
			float a = NosTexture.GetComponent<Renderer>().material.color.a - Time.deltaTime * 0.04f * fadeSpeed;
			Color color = NosTexture.GetComponent<Renderer>().material.color;
			color.a = a;
			NosTexture.GetComponent<Renderer>().material.color = color;
		}
	}
}
