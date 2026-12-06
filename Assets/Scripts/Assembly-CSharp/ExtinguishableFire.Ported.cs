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

public partial class ExtinguishableFire
{
	// Ported from Annotated-Pseudocode/ExtinguishableFire.c (Granny: Chapter Two, IL2CPP x64); Unity Particle Pack sample.
	private void Start()
	{
		m_isExtinguished = true;
		smokeParticleSystem.Stop();
		fireParticleSystem.Stop();
		StartCoroutine(StartingFire());
	}

	public void Extinguish()
	{
		if (!m_isExtinguished)
		{
			m_isExtinguished = true;
			StartCoroutine(Extinguishing());
		}
	}

	private IEnumerator Extinguishing()
	{
		fireParticleSystem.Stop();
		smokeParticleSystem.time = 0f;
		smokeParticleSystem.Play();
		for (float elapsedTime = 0f; elapsedTime < 2f; elapsedTime += Time.deltaTime)
		{
			float num = Mathf.Max(0f, 1f - elapsedTime * 0.5f);
			fireParticleSystem.transform.localScale = Vector3.one * num;
			yield return null;
		}
		yield return new WaitForSeconds(2f);
		smokeParticleSystem.Stop();
		fireParticleSystem.transform.localScale = Vector3.one;
		yield return new WaitForSeconds(4f);
		StartCoroutine(StartingFire());
	}

	private IEnumerator StartingFire()
	{
		smokeParticleSystem.Stop();
		fireParticleSystem.time = 0f;
		fireParticleSystem.Play();
		for (float elapsedTime = 0f; elapsedTime < 2f; elapsedTime += Time.deltaTime)
		{
			float num = Mathf.Min(1f, elapsedTime * 0.5f);
			fireParticleSystem.transform.localScale = Vector3.one * num;
			yield return null;
		}
		fireParticleSystem.transform.localScale = Vector3.one;
		m_isExtinguished = false;
	}
}
