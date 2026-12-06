using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class WaterReflection
{
	// Ported from Annotated-Pseudocode/WaterReflection.c (Granny: Chapter Two, IL2CPP x64): a planar reflection camera
	// that mirrors the main camera across reflectionPlane.
	public void Awake()
	{
		mainCamera = Camera.main;
		reflectionCamera = GetComponent<Camera>();
		Validate();
	}

	private void Update()
	{
		if (isReady)
		{
			RenderReflection();
		}
	}

	private void RenderReflection()
	{
		Vector3 forward = mainCamTransform.forward;
		Vector3 up = mainCamTransform.up;
		Vector3 position = mainCamTransform.position;
		position.y += verticalOffset;
		Vector3 direction = reflectionPlane.InverseTransformDirection(forward);
		Vector3 direction2 = reflectionPlane.InverseTransformDirection(up);
		Vector3 position2 = reflectionPlane.InverseTransformPoint(position);
		direction.y *= -1f;
		direction2.y *= -1f;
		position2.y *= -1f;
		forward = reflectionPlane.TransformDirection(direction);
		up = reflectionPlane.TransformDirection(direction2);
		position = reflectionPlane.TransformPoint(position2);
		reflectionCamTransform.position = position;
		reflectionCamTransform.LookAt(position + forward, up);
	}

	private void Validate()
	{
		if (mainCamera != null)
		{
			mainCamTransform = mainCamera.transform;
			isReady = true;
		}
		else
		{
			isReady = false;
		}
		if (reflectionCamera != null)
		{
			reflectionCamTransform = reflectionCamera.transform;
			isReady = true;
		}
		else
		{
			isReady = false;
		}
		if (isReady && copyCameraParamerers)
		{
			copyCameraParamerers = false;
			reflectionCamera.CopyFrom(mainCamera);
			reflectionCamera.targetTexture = outputTexture;
		}
	}
}
