using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/CNTouchpad.c (Granny: Chapter Two, IL2CPP x64).
public partial class CNTouchpad
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public CNTouchpad()
	{
		_isAlwaysNormalized = true;
	}

	public bool IsAlwaysNormalized
	{
		get
		{
			return _isAlwaysNormalized;
		}
		set
		{
			_isAlwaysNormalized = value;
		}
	}

	public Vector3 PreviousPosition { get; set; }

	protected virtual void Update()
	{
		Touch capturedTouch;
		if (!TweakIfNeeded() && IsTouchCaptured(out capturedTouch))
		{
			PreviousPosition = base.ParentCamera.ScreenToWorldPoint(capturedTouch.position);
		}
	}

	protected override void TweakControl(Vector2 touchPosition)
	{
		Vector3 vector = base.ParentCamera.ScreenToWorldPoint(touchPosition);
		Vector3 vector2 = vector - PreviousPosition;
		if (IsAlwaysNormalized)
		{
			vector2.Normalize();
		}
		base.CurrentAxisValues = vector2;
		OnControllerMoved(vector2);
		PreviousPosition = vector;
	}
}
