using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Ported from Annotated-Pseudocode/Controller3DExample.c (Granny: Chapter Two, IL2CPP x64).
public partial class Controller3DExample
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public Controller3DExample()
	{
		movementSpeed = 5f;
	}

	private void Start()
	{
		_characterController = GetComponent<CharacterController>();
		_mainCameraTransform = Camera.main.GetComponent<Transform>();
		_transformCache = GetComponent<Transform>();
		_playerTransform = _transformCache.Find("Cocoon");
	}

	private void Update()
	{
		Vector3 movement = new Vector3(MovementJoystick.GetAxis("Horizontal"), 0f, MovementJoystick.GetAxis("Vertical"));
		CommonMovementMethod(movement);
	}

	private void MoveWithEvent(Vector3 inputMovement)
	{
		Vector3 movement = new Vector3(inputMovement.x, 0f, inputMovement.y);
		CommonMovementMethod(movement);
	}

	private void CommonMovementMethod(Vector3 movement)
	{
		movement = _mainCameraTransform.TransformDirection(movement);
		movement.y = 0f;
		movement.Normalize();
		FaceDirection(movement);
		_characterController.Move(movement * movementSpeed * Time.deltaTime);
	}

	public void FaceDirection(Vector3 direction)
	{
		StopCoroutine("RotateCoroutine");
		StartCoroutine("RotateCoroutine", direction);
	}

	private IEnumerator RotateCoroutine(Vector3 direction)
	{
		if (!(direction == Vector3.zero))
		{
			Quaternion lookRotation = Quaternion.LookRotation(direction);
			do
			{
				_playerTransform.rotation = Quaternion.Lerp(_playerTransform.rotation, lookRotation, Time.deltaTime * 15f);
				yield return null;
			}
			while ((direction - _playerTransform.forward).sqrMagnitude > 0.2f);
		}
	}
}
