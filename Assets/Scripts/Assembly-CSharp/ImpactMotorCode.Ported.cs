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

// Ported from Annotated-Pseudocode/ImpactMotorCode.c (Granny: Chapter Two, IL2CPP x64).
public partial class ImpactMotorCode
{
	// Ported from Annotated-Pseudocode/ImpactMotorCode.c (Granny: Chapter Two, IL2CPP x64); ootii Bone Controller demo scene script.
	public ImpactMotorCode()
	{
		mPower = 0.05f;
		mGun1Position = Vector3.zero;
		mArrowMass = 0.0195f;
		mArrowSpeed = 83.2f;
		mArrowRange = 5.4f;
	}

	private void Start()
	{
		mGun1 = GameObject.Find("Gun 1");
		mGun1Position = mGun1.transform.position;
		mHuman1 = GameObject.Find("Human 1");
		mHuman2 = GameObject.Find("Human 2");
	}

	public override void Update()
	{
		Vector3 lHitPoint = Vector3.zero;
		Vector3 lHitPoint2 = Vector3.zero;
		if (mHuman1Motor == null)
		{
			mHuman1Motor = mHuman1.GetComponent<BoneController>().GetMotor<ImpactMotor>();
		}
		if (mHuman2Motor == null)
		{
			mHuman2Motor = mHuman2.GetComponent<BoneController>().GetMotor<ImpactMotor>();
		}
		if (mGun1 != null)
		{
			// The aim line is yellow until a shot hits, then red.
			Color color = new Color(1f, 0.921569f, 0.0156863f, 1f);
			float alpha = 0.5f;
			bool gun1IsActive = mGun1IsActive;
			Vector3 b = mGun1Position + Vector3.up * mGun1Up * 0.75f + Vector3.right * mGun1Right;
			mGun1.transform.position = Vector3.Lerp(mGun1.transform.position, b, 0.1f);
			if (mHuman1Motor != null)
			{
				lHitPoint = Vector3.zero;
				if (!gun1IsActive)
				{
					if (mHuman1Motor.Raycast(mGun1.transform.position, mGun1.transform.forward * mArrowSpeed, mArrowRange, false, ref lHitPoint) != null)
					{
						DebugDraw.DrawSphereOverlay(lHitPoint, 0.02f, new Color(1f, 0.921569f, 0.0156863f, 1f), alpha);
					}
				}
				else
				{
					mHuman1Motor.Power = mPower;
					if (mHuman1Motor.RaycastImpact(mGun1.transform.position, mGun1.transform.forward * mArrowSpeed, mArrowRange, mArrowMass, false, ref lHitPoint) != null)
					{
						color = new Color(1f, 0f, 0f, 1f);
						DebugDraw.DrawSphereOverlay(lHitPoint, 0.02f, Color.red, 1f);
						alpha = 1f;
					}
					mGun1IsActive = false;
				}
			}
			if (mHuman2Motor != null)
			{
				lHitPoint2 = Vector3.zero;
				if (!gun1IsActive)
				{
					if (mHuman2Motor.Raycast(mGun1.transform.position, mGun1.transform.forward * mArrowSpeed, mArrowRange, false, ref lHitPoint2) != null)
					{
						DebugDraw.DrawSphereOverlay(lHitPoint2, 0.02f, color, alpha);
					}
				}
				else
				{
					mHuman2Motor.Power = mPower;
					if (mHuman2Motor.RaycastImpact(mGun1.transform.position, mGun1.transform.forward * mArrowSpeed, mArrowRange, mArrowMass, false, ref lHitPoint2) != null)
					{
						color = new Color(1f, 0f, 0f, 1f);
						DebugDraw.DrawSphereOverlay(lHitPoint2, 0.02f, Color.red, 1f);
						alpha = 1f;
					}
					mGun1IsActive = false;
				}
			}
			DebugDraw.DrawLine(mGun1.transform.position, mGun1.transform.position + mGun1.transform.forward * mArrowRange, 0.01f, color, alpha);
		}
		base.Update();
	}

	public void SetPower(float rValue)
	{
		mPower = rValue;
	}

	public void MoveGunUp(float rValue)
	{
		mGun1Up = rValue;
	}

	public void MoveGunRight(float rValue)
	{
		mGun1Right = rValue;
	}

	public void ShootGun()
	{
		mGun1IsActive = !mGun1IsActive;
	}

	public override void NextDemo()
	{
		SceneManager.LoadScene("JointLimits");
	}

	public override void EnableMotors()
	{
		base.EnableMotors();
		EnableMotors("Goblin", mIsMotorEnabled);
		EnableMotors("Human 1", mIsMotorEnabled);
		EnableMotors("Human 2", mIsMotorEnabled);
		EnableMotors("Dinosaur", mIsMotorEnabled);
	}

	public override void DisableMotors()
	{
		base.DisableMotors();
		EnableMotors("Goblin", mIsMotorEnabled);
		EnableMotors("Human 1", mIsMotorEnabled);
		EnableMotors("Human 2", mIsMotorEnabled);
		EnableMotors("Dinosaur", mIsMotorEnabled);
	}
}
