using System;
using UnityEngine;

[Serializable]
public partial class SmoothFollow2D : MonoBehaviour
{
	public Transform target;
	public float smoothTime;
	private Transform thisTransform;
	private Vector2 velocity;
}
