using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class checkTheCar : MonoBehaviour
{
	public GameObject granny;
	public bool batteryOK;
	public bool topplockOK;
	public bool sparkplugOK;
	public bool fuelOK;
	public bool playerHaveCarKey;
	public float topplocksskruvar;
	public GameObject startButton;
	public GameObject forwardButton;
	public GameObject reverseButton;
	public bool forwardOK;
	public bool reverseOK;
	public bool engineOn;
	public GameObject engineStartSound;
	public GameObject engineOnSound;
	public GameObject outOffCarButton;
	public GameObject canNotStartCarText;
	public GameObject needCarKeyText;
	public bool textTimerOnOff;
	public float textTimer;
	public bool carMoving;
}
