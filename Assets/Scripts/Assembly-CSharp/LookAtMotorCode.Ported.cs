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

// Ported from Annotated-Pseudocode/LookAtMotorCode.c (Granny: Chapter Two, IL2CPP x64).
public partial class LookAtMotorCode
{
	// Ported from Annotated-Pseudocode/LookAtMotorCode.c (Granny: Chapter Two, IL2CPP x64); ootii Bone Controller demo scene script.
	public override void NextDemo()
	{
		SceneManager.LoadScene("SwingAtMotor");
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

	public void SetWeight(float rValue)
	{
		SetWeight("Human", rValue);
		SetWeight("Dinosaur", rValue);
		SetWeight("Goblin", rValue);
	}

	private void SetWeight(string rName, float rWeight)
	{
		GameObject gameObject = GameObject.Find(rName);
		if (gameObject == null)
		{
			return;
		}
		BoneController component = gameObject.GetComponent<BoneController>();
		if (!(component == null))
		{
			LookAtMotor motor = component.GetMotor<LookAtMotor>();
			if (motor != null)
			{
				motor.Weight = rWeight;
			}
		}
	}
}
