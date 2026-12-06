using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/FootMotorCode.c (Granny: Chapter Two, IL2CPP x64).
public partial class FootMotorCode
{
	// Ported from Annotated-Pseudocode/FootMotorCode.c (Granny: Chapter Two, IL2CPP x64); ootii Bone Controller demo scene script.

	public FootMotorCode()
	{
		mHuman3Position = Vector3.zero;
		mPlatform1Position = Vector3.zero;
		mPlatform2Position = Vector3.zero;
	}

	private void Start()
	{
		mHuman3 = GameObject.Find("Human3");
		if (mHuman3 != null)
		{
			mHuman3Position = mHuman3.transform.position;
		}
		mPlatform1 = GameObject.Find("Platform1");
		mPlatform1Position = mPlatform1.transform.position;
		mPlatform2 = GameObject.Find("Platform2");
		mPlatform2Position = mPlatform2.transform.position;
	}

	public override void Update()
	{
		mPlatform1.transform.position = Vector3.Lerp(mPlatform1.transform.position, mPlatform1Position + Vector3.up * mPlatformOffset * 0.15f, 0.1f);
		mPlatform2.transform.position = Vector3.Lerp(mPlatform2.transform.position, mPlatform2Position + Vector3.up * mPlatformOffset * 0.15f, 0.1f);
		if (mHuman3 != null && mHuman3.transform.position.y < -8f)
		{
			mHuman3.transform.position = mHuman3Position;
		}
		base.Update();
	}

	public void RaisePlatform(float rValue)
	{
		mPlatformOffset = rValue;
	}

	public override void NextDemo()
	{
		SceneManager.LoadScene("FootMotorInverted");
	}

	public override void EnableMotors()
	{
		base.EnableMotors();
		EnableMotors("Human1", mIsMotorEnabled);
		EnableMotors("Human2", mIsMotorEnabled);
		EnableMotors("Human3", mIsMotorEnabled);
	}

	public override void DisableMotors()
	{
		base.DisableMotors();
		EnableMotors("Human1", mIsMotorEnabled);
		EnableMotors("Human2", mIsMotorEnabled);
		EnableMotors("Human3", mIsMotorEnabled);
	}
}
