using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class GrannyBreak : MonoBehaviour
{
	public GameObject parent;
	public GameObject gameController;
	public GameObject top;
	public GameObject head;
	public GameObject leftArm;
	public GameObject RightArm;
	public AudioClip crashLjud;
	public bool haveBreaked;
	public float fadeStartTime;
}
