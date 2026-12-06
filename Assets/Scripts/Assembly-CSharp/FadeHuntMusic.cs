using System;
using UnityEngine;

[Serializable]
public partial class FadeHuntMusic : MonoBehaviour
{
	public AudioClip huntingMusic;
	public AudioClip fightSlendrinaMusic;
	public AudioClip headHuntMusic;
	public AudioClip bookMusic;
	public float volume;
	public bool fading;
	public bool playMusic;
	public bool musicOn;
	public bool momHunt;
	public bool stopFade;
	public GameObject musicHolder;
}
