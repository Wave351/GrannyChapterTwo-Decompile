using System;
using UnityEngine;

[Serializable]
public partial class ZoomCamera : MonoBehaviour
{
	public Transform origin;
	public float zoom;
	public float zoomMin;
	public float zoomMax;
	public float seekTime;
	public bool smoothZoomIn;
	private Vector3 defaultLocalPosition;
	private Transform thisTransform;
	private float currentZoom;
	private float targetZoom;
	private float zoomVelocity;
}
