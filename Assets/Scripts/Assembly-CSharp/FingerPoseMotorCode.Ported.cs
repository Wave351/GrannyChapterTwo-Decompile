using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using com.ootii.Actors.BoneControllers;

// Ported from Annotated-Pseudocode/FingerPoseMotorCode.c (Granny: Chapter Two, IL2CPP x64).
public partial class FingerPoseMotorCode
{
	// Ported from Annotated-Pseudocode/FingerPoseMotorCode.c (Granny: Chapter Two, IL2CPP x64); ootii Bone Controller demo scene script.
	private void Start()
	{
		mHuman = GameObject.Find("Human");
		FingerPoseMotor motor = mHuman.GetComponent<BoneController>().GetMotor<FingerPoseMotor>();
		motor.Weight = 1f;
		motor.RightCurl = 1f;
		mGoblin = GameObject.Find("Goblin");
		FingerPoseMotor motor2 = mGoblin.GetComponent<BoneController>().GetMotor<FingerPoseMotor>();
		motor2.Weight = 1f;
		motor2.RightCurl = 1f;
	}

	public void Weight(float rPercent)
	{
		mHuman.GetComponent<BoneController>().GetMotor<FingerPoseMotor>().Weight = rPercent;
		mGoblin.GetComponent<BoneController>().GetMotor<FingerPoseMotor>().Weight = rPercent;
	}

	public void CurlRightHand(float rPercent)
	{
		mHuman.GetComponent<BoneController>().GetMotor<FingerPoseMotor>().RightCurl = rPercent;
		mGoblin.GetComponent<BoneController>().GetMotor<FingerPoseMotor>().RightCurl = rPercent;
	}

	public void CurlRightThumb(float rPercent)
	{
		mHuman.GetComponent<BoneController>().GetMotor<FingerPoseMotor>().RightThumbCurl = rPercent;
		mGoblin.GetComponent<BoneController>().GetMotor<FingerPoseMotor>().RightThumbCurl = rPercent;
	}

	public void CurlRightIndex(float rPercent)
	{
		mHuman.GetComponent<BoneController>().GetMotor<FingerPoseMotor>().RightIndexCurl = rPercent;
		mGoblin.GetComponent<BoneController>().GetMotor<FingerPoseMotor>().RightIndexCurl = rPercent;
	}

	public void CurlRightMiddle(float rPercent)
	{
		mHuman.GetComponent<BoneController>().GetMotor<FingerPoseMotor>().RightMiddleCurl = rPercent;
		mGoblin.GetComponent<BoneController>().GetMotor<FingerPoseMotor>().RightMiddleCurl = rPercent;
	}

	public void CurlRightRing(float rPercent)
	{
		mHuman.GetComponent<BoneController>().GetMotor<FingerPoseMotor>().RightRingCurl = rPercent;
		mGoblin.GetComponent<BoneController>().GetMotor<FingerPoseMotor>().RightRingCurl = rPercent;
	}

	public void CurlRightLittle(float rPercent)
	{
		mHuman.GetComponent<BoneController>().GetMotor<FingerPoseMotor>().RightLittleCurl = rPercent;
		mGoblin.GetComponent<BoneController>().GetMotor<FingerPoseMotor>().RightLittleCurl = rPercent;
	}

	public override void NextDemo()
	{
		SceneManager.LoadScene("SkeletonRaycast");
	}

	public override void EnableMotors()
	{
		base.EnableMotors();
		EnableMotors("Goblin", mIsMotorEnabled);
		EnableMotors("Human", mIsMotorEnabled);
	}

	public override void DisableMotors()
	{
		base.DisableMotors();
		EnableMotors("Goblin", mIsMotorEnabled);
		EnableMotors("Human", mIsMotorEnabled);
	}
}
