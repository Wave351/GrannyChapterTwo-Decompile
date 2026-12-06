using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/FootMotorInvertedCode.c (Granny: Chapter Two, IL2CPP x64).
public partial class FootMotorInvertedCode
{
	// Ported from Annotated-Pseudocode/FootMotorInvertedCode.c (Granny: Chapter Two, IL2CPP x64); ootii Bone Controller demo scene script.

	public FootMotorInvertedCode()
	{
		mCubePosition = Vector3.zero;
	}

	private void Start()
	{
		mCube = GameObject.Find("Cube");
		mCubePosition = mCube.transform.position;
	}

	public override void Update()
	{
		Vector3 b = mCubePosition + new Vector3(mCubeX * 0.5f, mCubeY * 0.5f, 0f);
		mCube.transform.position = Vector3.Lerp(mCube.transform.position, b, 0.5f);
		base.Update();
	}

	public void MoveVertical(float rValue)
	{
		mCubeY = rValue;
	}

	public void MoveHorizontal(float rValue)
	{
		mCubeX = rValue;
	}

	public override void NextDemo()
	{
		SceneManager.LoadScene("BoneChainDragMotor");
	}

	public override void EnableMotors()
	{
		base.EnableMotors();
		EnableMotors("Human Down", mIsMotorEnabled);
		EnableMotors("Human Up", mIsMotorEnabled);
		EnableMotors("Human Left", mIsMotorEnabled);
		EnableMotors("Human Right", mIsMotorEnabled);
	}

	public override void DisableMotors()
	{
		base.DisableMotors();
		EnableMotors("Human Down", mIsMotorEnabled);
		EnableMotors("Human Up", mIsMotorEnabled);
		EnableMotors("Human Left", mIsMotorEnabled);
		EnableMotors("Human Right", mIsMotorEnabled);
	}
}
