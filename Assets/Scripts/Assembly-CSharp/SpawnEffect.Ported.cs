using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class SpawnEffect
{
	// Ported from Annotated-Pseudocode/SpawnEffect.c (Granny: Chapter Two, IL2CPP x64); Unity Particle Pack sample.
	public SpawnEffect()
	{
		spawnEffectTime = 2f;
		pause = 1f;
	}

	private void Start()
	{
		shaderProperty = Shader.PropertyToID("_cutoff");
		_renderer = GetComponent<Renderer>();
		ps = GetComponentInChildren<ParticleSystem>();
		ParticleSystem.MainModule main = ps.main;
		main.duration = spawnEffectTime;
		ps.Play();
	}

	private void Update()
	{
		if (timer < spawnEffectTime + pause)
		{
			timer += Time.deltaTime;
		}
		else
		{
			ps.Play();
			timer = 0f;
		}
		_renderer.material.SetFloat(shaderProperty, fadeIn.Evaluate(Mathf.InverseLerp(0f, spawnEffectTime, timer)));
	}
}
