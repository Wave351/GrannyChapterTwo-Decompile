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
using com.ootii.Cameras;
using com.ootii.Demos;

// Ported from Annotated-Pseudocode/RotationMotorCode.c (Granny: Chapter Two, IL2CPP x64).
public partial class RotationMotorCode
{
	// Ported from Annotated-Pseudocode/RotationMotorCode.c (Granny: Chapter Two, IL2CPP x64); ootii Bone Controller demo scene script.
	private void Start()
	{
		mShip = GameObject.Find("Ship");
		mCamera = GameObject.Find("Main Camera");
		WatchCamera();
	}

	public override void Update()
	{
		if (!mInitialized && mCamera.GetComponent<BoneController>() != null && mCamera.GetComponent<BoneController>().GetMotor<LookAtMotor>() != null)
		{
			WatchCamera();
			mInitialized = true;
		}
		if (mCameraState == 1)
		{
			mCamera.transform.localRotation = Quaternion.Euler(0f, 90f, 90f);
		}
		base.Update();
	}

	public void WatchCamera()
	{
		mCameraState = 0;
		mShip.GetComponent<PathFollower>().SpeedMultiplier = 1f;
		mCamera.GetComponent<FlyRig>().enabled = false;
		BoneController component = mCamera.GetComponent<BoneController>();
		if (component != null)
		{
			LookAtMotor motor = component.GetMotor<LookAtMotor>();
			if (motor != null)
			{
				motor.IsEnabled = true;
			}
		}
		mCamera.transform.parent = null;
		mCamera.transform.position = new Vector3(-3.011f, 3.965f, 0.88f);
		mCamera.transform.rotation = Quaternion.Euler(16.8f, 70f, 0f);
	}

	public void ShipCamera()
	{
		mCameraState = 1;
		mShip.GetComponent<PathFollower>().SpeedMultiplier = 0.65f;
		mCamera.GetComponent<FlyRig>().enabled = false;
		LookAtMotor motor = mCamera.GetComponent<BoneController>().GetMotor<LookAtMotor>();
		if (motor != null)
		{
			motor.IsEnabled = false;
			mCamera.transform.parent = mShip.transform;
			mCamera.transform.localPosition = new Vector3(-2f, 0f, 0.75f);
			mCamera.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		}
	}

	public void FreeCamera()
	{
		mCameraState = 2;
		mShip.GetComponent<PathFollower>().SpeedMultiplier = 1f;
		mCamera.GetComponent<FlyRig>().enabled = true;
		LookAtMotor motor = mCamera.GetComponent<BoneController>().GetMotor<LookAtMotor>();
		if (motor != null)
		{
			motor.IsEnabled = false;
			mCamera.transform.parent = null;
			mCamera.transform.position = new Vector3(-3.011f, 3.965f, 0.88f);
			mCamera.transform.rotation = Quaternion.Euler(16.8f, 70f, 0f);
		}
	}

	public override void NextDemo()
	{
		SceneManager.LoadScene("LookAtMotor");
	}

	public override void EnableMotors()
	{
		base.EnableMotors();
	}

	public override void DisableMotors()
	{
		base.DisableMotors();
	}
}
