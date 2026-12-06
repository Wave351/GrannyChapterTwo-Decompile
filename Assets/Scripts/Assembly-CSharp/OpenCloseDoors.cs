using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public partial class OpenCloseDoors : MonoBehaviour
{
	public bool DoorOpen;
	public bool DoorMoving;
	public NavMeshObstacle Innerdoor;
	public AudioClip doorOpen;
	public AudioClip doorClose;
	public AudioClip doorLockedLjud;
	public AudioClip doorUnLockedLjud;
	public bool doorLocked;
	public NavMeshObstacle obs;
	public GameObject doorlockCollider1;
	public GameObject doorlockCollider2;
}
