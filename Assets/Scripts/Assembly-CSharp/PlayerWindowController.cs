using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class PlayerWindowController : MonoBehaviour
{
	public GameObject player;
	public GameObject granny;
	public GameObject granpa;
	public GameObject window;
	public GameObject camIndoor;
	public GameObject camOutdoor;
	public Transform PlayerOutPos;
	public Transform PlayerInPos;
	public GameObject holeCollider;
	public GameObject SoundOut;
	public GameObject SoundIn;
}
