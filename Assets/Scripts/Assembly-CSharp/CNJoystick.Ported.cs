using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/CNJoystick.c (Granny: Chapter Two, IL2CPP x64).
public partial class CNJoystick
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public CNJoystick()
	{
		_dragRadius = 1.5f;
		_snapsToFinger = true;
	}

	public float DragRadius
	{
		get
		{
			return _dragRadius;
		}
		set
		{
			_dragRadius = value;
		}
	}

	public bool SnapsToFinger
	{
		get
		{
			return _snapsToFinger;
		}
		set
		{
			_snapsToFinger = value;
		}
	}

	public bool IsHiddenIfNotTweaking
	{
		get
		{
			return _isHiddenIfNotTweaking;
		}
		set
		{
			_isHiddenIfNotTweaking = value;
		}
	}

	public override void OnEnable()
	{
		base.OnEnable();
		_stickTransform = base.TransformCache.Find("Stick").GetComponent<Transform>();
		_baseTransform = base.TransformCache.Find("Base").GetComponent<Transform>();
		_stickGameObject = _stickTransform.gameObject;
		_baseGameObject = _baseTransform.gameObject;
		if (IsHiddenIfNotTweaking)
		{
			_baseGameObject.gameObject.SetActive(false);
			_stickGameObject.gameObject.SetActive(false);
		}
		else
		{
			_baseGameObject.gameObject.SetActive(true);
			_stickGameObject.gameObject.SetActive(true);
		}
	}

	protected override void ResetControlState()
	{
		base.ResetControlState();
		Transform stickTransform = _stickTransform;
		Vector3 zero = Vector3.zero;
		_baseTransform.localPosition = zero;
		stickTransform.localPosition = zero;
	}

	protected override void OnFingerLifted()
	{
		base.OnFingerLifted();
		if (IsHiddenIfNotTweaking)
		{
			_baseGameObject.gameObject.SetActive(false);
			_stickGameObject.gameObject.SetActive(false);
		}
	}

	protected override void OnFingerTouched()
	{
		base.OnFingerTouched();
		if (IsHiddenIfNotTweaking)
		{
			_baseGameObject.gameObject.SetActive(true);
			_stickGameObject.gameObject.SetActive(true);
		}
	}

	protected virtual void Update()
	{
		Touch capturedTouch;
		if (!TweakIfNeeded() && IsTouchCaptured(out capturedTouch))
		{
			PlaceJoystickBaseUnderTheFinger(capturedTouch);
		}
	}

	protected override void TweakControl(Vector2 touchPosition)
	{
		Vector3 vector = base.ParentCamera.ScreenToWorldPoint(touchPosition);
		Vector3 vector2 = vector - _baseTransform.position;
		if (vector2.sqrMagnitude > DragRadius * DragRadius)
		{
			vector2.Normalize();
			_stickTransform.position = _baseTransform.position + vector2 * DragRadius;
		}
		else
		{
			_stickTransform.position = vector;
		}
		base.CurrentAxisValues = vector2;
		OnControllerMoved(vector2);
	}

	protected virtual void PlaceJoystickBaseUnderTheFinger(Touch touch)
	{
		if (_snapsToFinger)
		{
			Transform stickTransform = _stickTransform;
			Vector3 position = base.ParentCamera.ScreenToWorldPoint(touch.position);
			_baseTransform.position = position;
			stickTransform.position = position;
		}
	}
}
