using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public partial class OpenCloseKitchenDoor1 : MonoBehaviour
{
	public bool DoorOpen;
	public NavMeshObstacle Innerdoor;
	public AudioClip doorLjud;
	public AudioClip doorLjudClose;
}
