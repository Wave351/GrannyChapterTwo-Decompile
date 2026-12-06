using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/JointLimitsCode.c (Granny: Chapter Two, IL2CPP x64).
public partial class JointLimitsCode
{
	// Ported from Annotated-Pseudocode/JointLimitsCode.c (Granny: Chapter Two, IL2CPP x64); ootii Bone Controller demo scene script.
	public override void NextDemo()
	{
		SceneManager.LoadScene("RotationMotor");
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
