using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class OpenCloseDoorV : MonoBehaviour
{
	public bool doorOpen;
	public float doorHealth;
	public bool doorDead;
	public GameObject doorStop;
	public AudioClip doorDeadLjud;
}
