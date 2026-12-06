using System;
using UnityEngine;

[Serializable]
public partial class BearTrap : MonoBehaviour
{
	public bool beartrapOn;
	public bool beartrapShot;
	public GameObject Granny;
	public Transform spawnObject;
	public AudioClip ObjectLjud;
	public AudioClip BeartrapOnFloor;
	public GameObject footstepScriptHolder;
	public GameObject player;
	public GameObject crawlButton;
	public GameObject allBedButtons;
	public float timer;
	public bool timerStart;
	public bool playerStuck;
	public GameObject gameController;
}
