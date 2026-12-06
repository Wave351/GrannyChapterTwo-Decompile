using System;
using UnityEngine;

[Serializable]
public partial class EnemyEyeGranpa : MonoBehaviour
{
	public LayerMask layerMask;
	public Transform myTransform;
	public Transform target;
	public Camera cam;
	public GameObject granpa;
	public float seeRange;
	public GameObject playerCrouch;
}
