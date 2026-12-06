using System;
using UnityEngine;

[Serializable]
public partial class FollowTransform : MonoBehaviour
{
	public Transform targetTransform;
	public bool faceForward;
	private Transform thisTransform;
}
