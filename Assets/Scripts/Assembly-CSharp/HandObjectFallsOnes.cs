using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class HandObjectFallsOnes : MonoBehaviour
{
	public GameObject Granny;
	public Transform spawnObject;
	public GameObject ParentObject;
	public AudioClip ObjectLjud;
	public Transform objectResetPos;
	public Transform objectResetPosMonster;
	private bool noSound;
	private bool noicePlayed;
}
