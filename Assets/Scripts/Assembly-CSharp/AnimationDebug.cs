using System;
using UnityEngine;

[Serializable]
[RequireComponent(typeof(AnimationController))]
public partial class AnimationDebug : MonoBehaviour
{
	private AnimationController animationController;
	private CharacterController character;
}
