using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class spiderControll : MonoBehaviour
{
	public GameObject gameController;
	public bool playerCaught;
	public bool spiderDead;
	public GameObject spiderParent;
	public Transform spiderStartPosition;
	public Transform spiderPlayerPosition;
	public bool huntPlayer;
	public bool foodTime;
	public float spiderDeadTimer;
	public float spiderEatTimer;
	public float beforeBackToNestTimer;
	public bool spiderStartEat;
	public bool SpiderBitePlayer;
	public Transform PlayerPos;
	public GameObject Player;
	public GameObject Granny;
	public Transform FoodPlate;
	public float spiderSpeed;
	public Animator spider2AnimHolder;
	public GameObject foodCollider;
	public GameObject playerCollider;
	public float damping;
	public bool soundSeePlayed;
	public bool soundAttackPlayed;
	public bool spiderResetNow;
	public bool spiderRunToNest;
	public bool spiderBackoff;
	public bool spiderInNest;
	public GameObject soundEffectHolder;
	public GameObject playerHukaKnapp;
	public GameObject playerHukaKnappParent;
	public GameObject inactivateSpider;
	public GameObject inactivateSpiderTrigger;
	public GameObject spiderTrigger2;
	public GameObject meatOnPlate;
	public GameObject leavetrigger;
	public Transform spiderNestPosition;
	public Transform spiderNotHuntPosition;
}
