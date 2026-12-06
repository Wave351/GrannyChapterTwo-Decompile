using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public partial class Controller3DExample : MonoBehaviour
{
	public const float ROTATE_SPEED = 15f;
	public float movementSpeed;
	public CNAbstractController MovementJoystick;
	private CharacterController _characterController;
	private Transform _mainCameraTransform;
	private Transform _transformCache;
	private Transform _playerTransform;
}
