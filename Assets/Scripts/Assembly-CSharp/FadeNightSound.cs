using System;
using UnityEngine;

[Serializable]
public partial class FadeNightSound : MonoBehaviour
{
	public AudioClip nightSound;
	public float volume;
	public bool fading;
	public bool soundLow;
	public bool soundHigh;
	public bool gameStart;
}
