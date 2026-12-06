using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/BoneChainDragMotorCode.c (Granny: Chapter Two, IL2CPP x64).
public partial class BoneChainDragMotorCode
{
	// Ported from Annotated-Pseudocode/BoneChainDragMotorCode.c (Granny: Chapter Two, IL2CPP x64); ootii Bone Controller demo scene script.
	private void Start()
	{
		mDinosaur = GameObject.Find("Dinosaur");
	}

	public void RotateDinosaur(float rPercent)
	{
		mDinosaur.transform.rotation = Quaternion.Euler(0f, rPercent * 360f, 0f);
	}

	public override void NextDemo()
	{
		SceneManager.LoadScene("LimbReachMotor");
	}

	public override void EnableMotors()
	{
		base.EnableMotors();
		EnableMotors("Goblin", mIsMotorEnabled);
		EnableMotors("Drag Sphere", mIsMotorEnabled);
		EnableMotors("Dinosaur", mIsMotorEnabled);
	}

	public override void DisableMotors()
	{
		base.DisableMotors();
		EnableMotors("Goblin", mIsMotorEnabled);
		EnableMotors("Drag Sphere", mIsMotorEnabled);
		EnableMotors("Dinosaur", mIsMotorEnabled);
	}
}
