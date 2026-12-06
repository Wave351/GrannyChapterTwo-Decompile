using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/CNThrowableTouchpad.c (Granny: Chapter Two, IL2CPP x64).
public partial class CNThrowableTouchpad
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public CNThrowableTouchpad()
	{
		_speedDecay = 0.9f;
	}

	public float SpeedDecay
	{
		get
		{
			return _speedDecay;
		}
		set
		{
			_speedDecay = value;
		}
	}

	protected override void ResetControlState()
	{
		base.IsCurrentlyTweaking = false;
		OnFingerLifted();
	}

	protected override void Update()
	{
		base.Update();
		if (base.CurrentAxisValues.sqrMagnitude <= 0.001f)
		{
			base.CurrentAxisValues = Vector2.zero;
			return;
		}
		base.CurrentAxisValues *= SpeedDecay;
		OnControllerMoved(base.CurrentAxisValues);
	}
}
