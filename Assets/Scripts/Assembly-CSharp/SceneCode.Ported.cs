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
using com.ootii.Utilities;

// Ported from Annotated-Pseudocode/SceneCode.c (Granny: Chapter Two, IL2CPP x64).
public partial class SceneCode
{
	// Ported from Annotated-Pseudocode/SceneCode.c (Granny: Chapter Two, IL2CPP x64); ootii Bone Controller demo scene script.
	public SceneCode()
	{
		mIsMotorEnabled = true;
	}

	public virtual void Update()
	{
		if (ShowProfiling)
		{
			Profiler.ScreenWrite("", 5);
		}
	}

	public virtual void NextDemo()
	{
		SceneManager.LoadScene("BindPoseMotor");
	}

	public void ToggleMotors()
	{
		mIsMotorEnabled = !mIsMotorEnabled;
		if (mIsMotorEnabled)
		{
			EnableMotors();
		}
		else
		{
			DisableMotors();
		}
	}

	public virtual void EnableMotors()
	{
		mIsMotorEnabled = true;
		EnableMotors("Goblin", true);
		EnableMotors("Human", mIsMotorEnabled);
		EnableMotors("Dinosaur", mIsMotorEnabled);
		SetMotorState("(motors are on)");
	}

	public virtual void DisableMotors()
	{
		mIsMotorEnabled = false;
		EnableMotors("Goblin", false);
		EnableMotors("Human", mIsMotorEnabled);
		EnableMotors("Dinosaur", mIsMotorEnabled);
		SetMotorState("(motors are off)");
	}

	protected virtual void EnableMotors(string rName, bool rEnable)
	{
		GameObject gameObject = GameObject.Find(rName);
		if (!(gameObject != null))
		{
			return;
		}
		BoneController component = gameObject.GetComponent<BoneController>();
		if (component != null)
		{
			for (int i = 0; i < component.Motors.Count; i++)
			{
				component.Motors[i].IsEnabled = rEnable;
			}
		}
	}

	protected virtual void SetMotorState(string rText)
	{
		GameObject gameObject = GameObject.Find("Motor State");
		if (gameObject != null)
		{
			Text component = gameObject.GetComponent<Text>();
			if (component != null)
			{
				component.text = rText;
			}
		}
	}
}
