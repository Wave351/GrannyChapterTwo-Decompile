using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class SlendrinaLookAtPlayer : MonoBehaviour
{
	public Transform target;
	public bool SlendrinaAppear;
	public bool fadeUpDown;
	public float fadeSpeed;
	public GameObject ParentHead;
	public GameObject slendrinaTexture;
	public GameObject slendrinaHairTexture;
}
