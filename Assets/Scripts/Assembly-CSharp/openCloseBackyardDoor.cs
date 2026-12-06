using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public partial class openCloseBackyardDoor : MonoBehaviour
{
	public GameObject animHolder;
	public bool DoorOpen;
	public bool DoorMoving;
	public NavMeshObstacle Innerdoor;
	public AudioClip doorOpen;
	public AudioClip doorClose;
	public NavMeshObstacle obs;
}
