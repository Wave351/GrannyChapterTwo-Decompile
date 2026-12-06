using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class HandObjectFalls : MonoBehaviour
{
	public GameObject Granny;
	public Transform spawnObject;
	public GameObject ParentObject;
	public AudioClip ObjectLjud;
	private bool noSound;
	private bool noicePlayed;
	private LostItemResetManager lostItemResetManager;
}
