using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public partial class OpenCloseSmallDoors : MonoBehaviour
{
	public bool DoorOpen;
	public bool DoorMoving;
	public NavMeshObstacle Innerdoor;
	public AudioClip doorOpen;
	public AudioClip doorClose;
	public bool doorLocked;
	public AudioClip doorLockedLjud;
	public NavMeshObstacle obs;
}
