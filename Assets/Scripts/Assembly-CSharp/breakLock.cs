using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class breakLock : MonoBehaviour
{
	public bool breaking;
	public float dropForce;
	public float torque;
	private Transform dropObject;
	private Rigidbody objectRB;
	public AudioClip breakSound;
}
