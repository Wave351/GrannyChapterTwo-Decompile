using System;
using UnityEngine;

[Serializable]
public partial class fadeUpDownTeddyMusic : MonoBehaviour
{
	public bool playerCaught;
	[Header("Enemies chasing player")]
	public bool grannyChasing;
	public bool grandpaChasing;
	[Header("Volume settings")]
	public float maximumVolume;
	public float fadeUpSpeed;
	public float fadeDownSpeed;
	public float playerCaughtFadeSpeed;
	private AudioSource audioSource;
}
