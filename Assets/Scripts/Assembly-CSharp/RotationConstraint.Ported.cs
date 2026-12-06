using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/RotationConstraint.c (Granny: Chapter Two, IL2CPP x64).
public partial class RotationConstraint
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		thisTransform = base.transform;
		switch (axis)
		{
		case ConstraintAxis.X:
			rotateAround = Vector3.right;
			break;
		case ConstraintAxis.Y:
			rotateAround = Vector3.up;
			break;
		case ConstraintAxis.Z:
			rotateAround = Vector3.forward;
			break;
		}
		Quaternion quaternion = Quaternion.AngleAxis(thisTransform.localRotation.eulerAngles[(int)axis], rotateAround);
		minQuaternion = quaternion * Quaternion.AngleAxis(min, rotateAround);
		maxQuaternion = quaternion * Quaternion.AngleAxis(max, rotateAround);
		range = max - min;
	}

	public virtual void LateUpdate()
	{
		Quaternion localRotation = thisTransform.localRotation;
		Quaternion a = Quaternion.AngleAxis(localRotation.eulerAngles[(int)axis], rotateAround);
		float num = Quaternion.Angle(a, minQuaternion);
		float num2 = Quaternion.Angle(a, maxQuaternion);
		if (!(num <= range) || !(num2 <= range))
		{
			Vector3 eulerAngles = localRotation.eulerAngles;
			if (num > num2)
			{
				eulerAngles[(int)axis] = maxQuaternion.eulerAngles[(int)axis];
			}
			else
			{
				eulerAngles[(int)axis] = minQuaternion.eulerAngles[(int)axis];
			}
			thisTransform.localEulerAngles = eulerAngles;
		}
	}
}
