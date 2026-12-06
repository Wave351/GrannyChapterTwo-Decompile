using System;
using UnityEngine;

[Serializable]
[RequireComponent(typeof(Rigidbody))]
public partial class RollABall : MonoBehaviour
{
	public Vector3 tilt;
	public float speed;
	private float circ;
	private Vector3 previousPosition;
}
