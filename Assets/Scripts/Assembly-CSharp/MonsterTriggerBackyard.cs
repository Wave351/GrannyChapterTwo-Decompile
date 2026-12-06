using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class MonsterTriggerBackyard : MonoBehaviour
{
	public GameObject granny;
	public GameObject granpa;
	public GameObject Player;
	public GameObject PlayerHead;
	public GameObject playerCam;
	public GameObject PlayerPosition;
	public GameObject GrannyPosition;
	public GameObject GranpaPosition;
	public GameObject monster;
	public GameObject monsterAnim;
	public GameObject monsterSplashSound;
	public GameObject crouchButton;
	public GameObject crouchButtonParent;
	public GameObject playerLookMonster;
	public GameObject monsterSound;
	public GameObject soundEffects;
	public bool playerCaught;
	public bool playerEaten;
	public bool playerFaceMonster;
	public bool GrannyGranpaPass;
	public bool waterSplash;
}
