using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public partial class playerDead : MonoBehaviour
{
	public Image blackScreenTexture;
	public GameObject blackScreenTextureEnd;
	public float fadeBlackSpeed;
	public GameObject player;
	public GameObject granny;
	public GameObject granpa;
	public GameObject baby;
	public GameObject gameController;
	public GameObject babyAnimEndScene;
	public GameObject gameOverText;
	public GameObject GameOverScene1;
	public GameObject GameOverScene2;
	public GameObject GameOverScene3;
	public GameObject GameOverScene4;
	public GameObject musicHolder;
	public GameObject NightmareMusicHolder;
	public GameObject babyHeartbeatHolder;
	public GameObject BGnoiceHolder;
	public GameObject grannyLaughSound;
	public GameObject grannyLaughSound2;
	public GameObject grandpaSound;
	public GameObject playerInBed;
	public GameObject pianoSound;
	public GameObject diskSound;
	public GameObject snarkSound;
	public GameObject monster;
	public Transform monsterPos;
	public GameObject monsterAnim;
	public GameObject monsterAttackSound;
	public GameObject monsterSplashSound;
	public GameObject granpaLaugh;
	public GameObject babyEatSound;
	public GameObject meatOnGround;
	public GameObject babyScreamSound;
	public bool endSceneRunning;
	public GameObject backgroundSoundHolder;
	public GameObject kloakSoundHolder;
	public GameObject OutsideSoundHolder;
	public GameObject Electric;
	public GameObject HitTakLjud;
	public GameObject smoke;
	public GameObject burlockNere;
	public GameObject burlockUppe;
	public GameObject helicopterSymbol;
}
