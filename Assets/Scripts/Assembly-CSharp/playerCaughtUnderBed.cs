using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public partial class playerCaughtUnderBed : MonoBehaviour
{
	public GameObject gameController;
	public Image blackScreenTexture;
	public float fadeBlackSpeed2;
	public GameObject daysCountHolder;
	public GameObject playerBedAnim;
	public GameObject playerInBedCam;
	public GameObject Granny;
	public GameObject Granpa;
	public GameObject baby;
	public GameObject babyAnim;
	public GameObject Player;
	public GameObject PlayerFlashlight;
	public Transform PlayerStartPos;
	public Transform GrannyStartPos;
	public Transform GranpaStartPos;
	public Transform playerCam;
	public Transform playerHead;
	public GameObject crouchButton;
	public GameObject mittPrick;
	public GameObject furnitureHolder;
	public GameObject[] beartraps;
	public GameObject allBedButtons;
	public GameObject bedCam1Holder;
	public GameObject bedCam2Holder;
	public GameObject bedCam3Holder;
	public GameObject bedCam4Holder;
	public GameObject bedCam1;
	public GameObject bedCam2;
	public GameObject bedCam3;
	public GameObject bedCam4;
	public GameObject bedButton1;
	public GameObject bedButton2;
	public GameObject bedButton3;
	public GameObject bedButton4;
	public GameObject DoorHolder;
	public GameObject PickUpHolder;
	public GameObject dropButtonHolder;
	public GameObject shootButtonHolder;
	public GameObject shootStunButtonHolder;
	public GameObject dropButton;
	public GameObject soundHolder2;
	public GameObject teddyMusicHolder;
	public GameObject grannyHuntMusicHolder;
	public GameObject grannyHuntMusicHolderNightmare;
	public GameObject monstertrigger;
	public GameObject monstertrigger2;
}
