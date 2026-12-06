using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class carFrontSensor : MonoBehaviour
{
	public GameObject gameController;
	public GameObject forwardButton;
	public GameObject ReverseButton;
	public GameObject outOffCarButton;
	public bool garagedoorOpen;
	public float hitGaragedoorCounter;
	public GameObject brickWallStart;
	public GameObject brickWallBroken;
	public Texture2D brokenTextureMin;
	public Texture2D brokenTextureMax;
	public GameObject camInCar;
	public GameObject escapeCam;
	public GameObject escapeCamNoGranny;
	public GameObject granny;
	public GameObject dust1;
	public GameObject dust2;
	public GameObject headAnim;
	public GameObject carForwardSound;
	public GameObject engineOnSound;
	public GameObject crashSound;
	public GameObject crashSoundPort;
	public GameObject CarHitTriggers;
	public GameObject shouldOpenDoorFirstText;
	public GameObject optionButton;
	public bool textTimerOnOff;
	public float textTimer;
	public bool textShown;
}
