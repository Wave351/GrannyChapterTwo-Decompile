using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class CrowControl : MonoBehaviour
{
	public GameObject CrowBur;
	public GameObject CrowFlyAnim;
	public GameObject CrowFlyEat;
	public GameObject CrowFlyBack;
	public GameObject CrowEat;
	public GameObject BurDoor;
	public GameObject Seed;
	public GameObject seedPlate;
	public GameObject crowGone;
	public bool burdoorIsOpen;
	public Animator CrowAnimHolder;
	public bool CrowStartEat;
	public bool isFlying;
	public bool isAttacking;
	public bool playerSteal;
	public bool shootInBur;
	public bool crowGetShoot;
	public bool crowNotShotAgain;
	public GameObject GrannyHear;
	public Transform GrannyHearSP;
	public AudioClip crowShootLjud;
}
