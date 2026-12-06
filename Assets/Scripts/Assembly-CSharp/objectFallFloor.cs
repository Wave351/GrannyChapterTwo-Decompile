using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class objectFallFloor : MonoBehaviour
{
	public GameObject Granny;
	public Transform spawnObject;
	public GameObject ParentObject;
	public AudioClip ObjectLjud;
	public bool touchGround;
}
