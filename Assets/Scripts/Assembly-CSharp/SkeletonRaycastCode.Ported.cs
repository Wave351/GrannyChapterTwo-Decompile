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
using com.ootii.Utilities.Debug;

// Ported from Annotated-Pseudocode/SkeletonRaycastCode.c (Granny: Chapter Two, IL2CPP x64).
public partial class SkeletonRaycastCode
{
	// Ported from Annotated-Pseudocode/SkeletonRaycastCode.c (Granny: Chapter Two, IL2CPP x64); ootii Bone Controller demo scene script.
	public SkeletonRaycastCode()
	{
		mGun1Position = Vector3.zero;
		mGun1IsActive = true;
		mHitPoint = Vector3.zero;
	}

	private void Start()
	{
		mGun1 = GameObject.Find("Gun 1");
		mGun1Position = mGun1.transform.position;
		mHuman = GameObject.Find("Human");
		mSkeleton = mHuman.GetComponent<BoneController>();
	}

	public override void Update()
	{
		if (mSkeleton == null || mGun1 == null)
		{
			return;
		}
		Vector3 b = mGun1Position + Vector3.up * mGun1Up * 0.75f + Vector3.right * mGun1Right * 0.5f;
		mGun1.transform.position = Vector3.Lerp(mGun1.transform.position, b, 0.1f);
		if (mGun1IsActive)
		{
			mSkeleton.TestRayCollision(mGun1.transform.position, mGun1.transform.forward, 4f, out mHitBone, out mHitPoint);
		}
		Color white = Color.white;
		if (mHitBone != null && mHitPoint != Vector3.zero)
		{
			white = Color.red;
		}
		DebugDraw.DrawLine(mGun1.transform.position, mGun1.transform.position + mGun1.transform.forward * 4f, 0.01f, white, 1f);
		base.Update();
	}

	public void MoveGunUp(float rValue)
	{
		mGun1Up = rValue;
		mHitBone = null;
	}

	public void MoveGunRight(float rValue)
	{
		mGun1Right = rValue;
		mHitBone = null;
	}

	public override void NextDemo()
	{
		SceneManager.LoadScene("ImpactMotor");
	}

	public override void EnableMotors()
	{
		base.EnableMotors();
		EnableMotors("Goblin", mIsMotorEnabled);
		EnableMotors("Human", mIsMotorEnabled);
		EnableMotors("Dinosaur", mIsMotorEnabled);
	}

	public override void DisableMotors()
	{
		base.DisableMotors();
		EnableMotors("Goblin", mIsMotorEnabled);
		EnableMotors("Human", mIsMotorEnabled);
		EnableMotors("Dinosaur", mIsMotorEnabled);
	}
}
