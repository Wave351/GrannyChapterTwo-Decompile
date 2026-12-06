using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class prisonDoorOpenClose : MonoBehaviour
{
	public bool DoorOpen;
	public bool DoorMoving;
	public AudioClip doorOpen;
	public AudioClip doorClose;
	public AudioClip doorLockedLjud;
	public bool doorLocked;
	public bool sprint1Bort;
	public bool sprint2Bort;
	public GameObject sprint1;
	public GameObject sprint2;
	public bool doorFree;
	public GameObject sparcle1;
	public GameObject sparcle2;
	public GameObject galler;
	public GameObject gallerColliders;
	public GameObject doorTrigger;
	public GameObject camSeeTrigger;
	public GameObject camSound;
	public GameObject bottomCollider;
	public bool doorOpenAgain;
	public GameObject granny;
}
