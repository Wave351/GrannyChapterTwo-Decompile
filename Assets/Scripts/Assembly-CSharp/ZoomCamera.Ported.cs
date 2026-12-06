using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ZoomCamera.c (Granny: Chapter Two, IL2CPP x64).
public partial class ZoomCamera
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public ZoomCamera()
	{
		zoomMin = -5f;
		zoomMax = 5f;
		seekTime = 1f;
	}

	public virtual void Start()
	{
		thisTransform = base.transform;
		defaultLocalPosition = thisTransform.localPosition;
		currentZoom = zoom;
	}

	public virtual void Update()
	{
		RaycastHit hitInfo = default(RaycastHit);
		zoom = Mathf.Clamp(zoom, zoomMin, zoomMax);
		int layerMask = -261;
		Vector3 position = origin.position;
		Vector3 position2 = defaultLocalPosition + thisTransform.parent.InverseTransformDirection(thisTransform.forward * zoom);
		Vector3 end = thisTransform.parent.TransformPoint(position2);
		if (Physics.Linecast(position, end, out hitInfo, layerMask))
		{
			Vector3 vector = hitInfo.point + thisTransform.TransformDirection(Vector3.forward);
			targetZoom = (vector - thisTransform.parent.TransformPoint(defaultLocalPosition)).magnitude;
		}
		else
		{
			targetZoom = zoom;
		}
		targetZoom = Mathf.Clamp(targetZoom, zoomMin, zoomMax);
		if (!smoothZoomIn && targetZoom - currentZoom > 0f)
		{
			currentZoom = targetZoom;
		}
		else
		{
			currentZoom = Mathf.SmoothDamp(currentZoom, targetZoom, ref zoomVelocity, seekTime);
		}
		position2 = defaultLocalPosition + thisTransform.parent.InverseTransformDirection(thisTransform.forward * currentZoom);
		thisTransform.localPosition = position2;
	}
}
