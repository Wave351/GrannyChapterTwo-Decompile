using System;
using UnityEngine;

[Serializable]
public partial class EnemyEye : MonoBehaviour
{
	public LayerMask layerMask;
	public Transform myTransform;
	public Transform target;
	public Camera cam;
	public GameObject granny;
	public float seeRange;
	public GameObject playerCrouch;
}
