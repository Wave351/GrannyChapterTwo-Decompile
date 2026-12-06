using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class carBackSensor : MonoBehaviour
{
	public GameObject gameController;
	public GameObject forwardButton;
	public GameObject ReverseButton;
	public GameObject baklucka;
	public bool bakluckaLoss;
	public GameObject outOffCarButton;
	public GameObject headAnim;
	public GameObject carReverseSound1;
	public GameObject engineOnSound;
	public GameObject crashSound;
	public GameObject CarHitTriggers;
	public GameObject optionButton;
}
