using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class KartongMakeSound : MonoBehaviour
{
	public GameObject Granny;
	public Transform spawnObject;
	public GameObject ParentObject;
	public AudioClip ObjectLjud;
	public Transform objectResetPos;
	public bool haveMakedSound;
}
