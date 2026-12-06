using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class manikinMove : MonoBehaviour
{
	public bool startStopMoving;
	public bool soundPlayed;
	public Transform player;
	public int damping;
	public GameObject soundHolder;
	public GameObject gameController;
}
