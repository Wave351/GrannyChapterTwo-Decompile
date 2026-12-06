using System;
using UnityEngine;

[Serializable]
public partial class fadeUpDownGrannyHunt : MonoBehaviour
{
	public bool grannyHunting;
	public bool grandpaHunting;
	public bool playerCaught;
	public bool grannySmackPlayer;
	public bool grannyDead;
	public bool startFade;
	public bool musicOn;
	public bool startMusic;
	public bool stopMusic;
	public float volume;
	public GameObject musicHolder;
	public GameObject musicHolderNM;
}
