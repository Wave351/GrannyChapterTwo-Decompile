using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/pushRigidbody.c (Granny: Chapter Two, IL2CPP x64).
public partial class pushRigidbody
{
	// Granny 1.2 with Unity 6's linearVelocity (Chapter Two calls Rigidbody.set_linearVelocity) (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public pushRigidbody()
	{
		pushPower = 2f;
	}

	public virtual void OnControllerColliderHit(ControllerColliderHit hit)
	{
		Rigidbody attachedRigidbody = hit.collider.attachedRigidbody;
		if (!(attachedRigidbody == null) && !attachedRigidbody.isKinematic && !(hit.moveDirection.y < -0.3f))
		{
			Vector3 vector = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);
			attachedRigidbody.linearVelocity = vector * pushPower;
		}
	}
}
