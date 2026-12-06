using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class FootstepScript : MonoBehaviour
{
	public AudioClip[] footstepConcrete;
	public bool step;
	public bool startWalking;
	public float audioStepLengthWalk;
}
