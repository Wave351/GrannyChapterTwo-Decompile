using System;
using UnityEngine;

[Serializable]
public partial class LastPlayerSighting : MonoBehaviour
{
	public Vector3 position;
	public Vector3 resetPosition;
	public float lightHighIntensity;
	public float lightLowIntensity;
	public float fadeSpeed;
	public float musicFadeSpeed;
	private Light mainLight;
	private AudioSource panicAudio;
	private AudioSource[] sirens;
}
