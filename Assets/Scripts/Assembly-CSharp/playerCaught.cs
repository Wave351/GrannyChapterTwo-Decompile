using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public partial class playerCaught : MonoBehaviour
{
	public bool grannyTakePlayer;
	public bool granpaTakePlayer;
	public bool monsterTakePlayer;
	public bool PlayerGetsElectric;
	public bool PlayerGetTortyr;
	public bool spiderBitePlayer;
	public bool explodingPlayer;
	public bool BabyBitePlayer;
	public bool playerIsBiten;
	public bool playerFallDead;
	public Transform granny;
	public Transform granpa;
	public Transform grannyEye;
	public Transform granpaEye;
	public Transform playerEye;
	public float speed;
	public GameObject duckaKnapp;
	public GameObject playerHukaKnapp;
	public GameObject footstepScriptHolder;
	public GameObject player;
	public GameObject dooropener;
	public GameObject seeHolder;
	public Image removeBar;
	public GameObject trapButton;
	public GameObject trapBar;
	public GameObject playerStop;
	public GameObject MainCam;
	public bool stopFOV;
	public bool startFOV;
	public bool startFOVGranpa;
	public bool stopFOVGranpa;
	public float timer;
	public GameObject soundHolder;
	public bool soundPlaying;
	public GameObject gameController;
	public GameObject bedButton1;
	public GameObject bedButton2;
	public GameObject bedButton3;
	public GameObject bedButton4;
	public GameObject helicopterButton;
	public GameObject blackScreenMonsterEat;
	public GameObject headAnim;
	public GameObject startBoatButton;
	public GameObject pianoSound;
	public GameObject diskSound;
	public GameObject snarkSound;
	public GameObject stegeController;
}
