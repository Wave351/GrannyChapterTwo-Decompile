using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using com.ootii.Actors.BoneControllers;

// Ported from Annotated-Pseudocode/EnemyAIGrandpa.c (Granny: Chapter Two, IL2CPP x64).
public partial class EnemyAIGrandpa
{
	// Chapter Two Grandpa. No Granny 1.2 counterpart: written from the IL2CPP pseudocode, following the shape of
	// EnemyAIGranny (same field names: "granny..." fields hold Grandpa's own state). On top of Granny's patrol/chase/door
	// logic he sleeps on the sofa at nav5 (Sleepingtime, alarm clock KlockSignal near the end), guards the security
	// cameras at nav3 (cameraController, Guardingtimer) and dances to the radio at nav2. Off in Granny-only mode
	// (grannygrampsboth == 1) and practice mode (DiffData 4). His hunt music runs in modes 0 and 2.

	public EnemyAIGrandpa()
	{
		haveSecurityKey = true;
		offScreenDot = 0.8f;
		waypointStart = true;
		timerOnOff = true;
	}

	private Animation Anim()
	{
		return animationHolder.GetComponent<Animation>();
	}

	private bool Moving()
	{
		return navComponent.velocity != Vector3.zero;
	}

	private LookAtMotor LookAt()
	{
		return boneController.gameObject.GetComponent<BoneController>().GetMotor<LookAtMotor>();
	}

	private bool HitByAnything()
	{
		return hitByGun || hitByIronLady || hitByArrow;
	}

	private bool NobodyElseCaughtPlayer()
	{
		return !grannyGetPlayer || !monsterGetPlayer;
	}

	// Hunt music holder for the current mode, or null in Granny-only mode.
	private fadeUpDownGrannyHunt HuntMusic()
	{
		int both = PlayerPrefs.GetInt("grannygrampsboth");
		if (both != 0 && both != 2)
		{
			return null;
		}
		GameObject holder = (PlayerPrefs.GetInt("NightMareOnOff") == 1) ? GrannyHuntMusicHolderNightmare : GrannyHuntMusicHolder;
		return holder.GetComponent<fadeUpDownGrannyHunt>();
	}

	private void HuntMusicOn()
	{
		fadeUpDownGrannyHunt music = HuntMusic();
		if (music != null)
		{
			music.grandpaHunting = true;
			music.startFade = true;
		}
	}

	private void HuntMusicOff()
	{
		fadeUpDownGrannyHunt music = HuntMusic();
		if (music != null)
		{
			music.grandpaHunting = false;
			if (!music.grannyHunting)
			{
				music.startFade = false;
			}
		}
	}

	private void ResumeAfterDoor()
	{
		if (!grannyIsFollow)
		{
			navComponent.speed = walkSpeed;
			Anim().CrossFade(Moving() ? "walk" : "idle");
			Anim()["walk"].speed = walkAnimSpeed;
		}
		else
		{
			navComponent.speed = grannysFollowSpeed;
			Anim().CrossFade(Moving() ? "walk" : "idle");
			Anim()["walk"].speed = grannysAnimFollowSpeed;
		}
	}

	private void PickNav(float n, bool find)
	{
		Transform[] navs = { nav1, nav2, nav3, nav4, nav5, nav6, nav7, nav8, nav9 };
		for (int i = 0; i < 9; i++)
		{
			if (n == (float)(i * 2 + 1) || n == (float)(i * 2 + 2))
			{
				target = find ? GameObject.Find("Nav" + (i + 1) + "Grandpa").transform : navs[i];
			}
		}
	}

	private void WakeUp()
	{
		granpaSleeping = false;
		Sleepingtimer = Sleepingtime;
		grannyHearObject = false;
		SleepingGranpa.SetActive(false);
		granpa.SetActive(true);
		KlockSignal.SetActive(true);
	}

	public virtual void Start()
	{
		LookAtMotor lookAt = LookAt();
		lookAt._TargetTransform = playerPos;
		lookAt.IsEnabled = false;
		Sleepingtimer = Sleepingtime;
		target = nav4;
		GrannyGonnaSmack = false;
		hitByGun = false;
		hitByArrow = false;
		granpaElectric = false;
		hitByIronLady = false;
		waypointStop = true;
		PickNav(number, true);
		navComponent = base.transform.GetComponent(typeof(NavMeshAgent)) as NavMeshAgent;
		playerSeePoint = GameObject.Find("PlayerSee").transform;
		playerPos = GameObject.Find("Main Camera").transform;
		nav1 = GameObject.Find("Nav1Grandpa").transform;
		nav2 = GameObject.Find("Nav2Grandpa").transform;
		nav3 = GameObject.Find("Nav3Grandpa").transform;
		nav4 = GameObject.Find("Nav4Grandpa").transform;
		nav5 = GameObject.Find("Nav5Grandpa").transform;
		nav6 = GameObject.Find("Nav6Grandpa").transform;
		nav7 = GameObject.Find("Nav7Grandpa").transform;
		nav8 = GameObject.Find("Nav8Grandpa").transform;
		nav9 = GameObject.Find("Nav9Grandpa").transform;
		navComponent.speed = walkSpeed;
		if (PlayerPrefs.GetInt("DiffData") == 0)
		{
			grannysFollowSpeed = 4.3f;
			grannysAnimFollowSpeed = 2f;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 1)
		{
			grannysFollowSpeed = 3f;
			grannysAnimFollowSpeed = 1.4f;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 2)
		{
			grannysFollowSpeed = 5f;
			grannysAnimFollowSpeed = 2.32f;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 3 || PlayerPrefs.GetInt("DiffData") == 5)
		{
			grannysFollowSpeed = 7f;
			grannysAnimFollowSpeed = 3.25f;
		}
		diffData = PlayerPrefs.GetInt("DiffData");
		grannyGrampsBoth = PlayerPrefs.GetInt("grannygrampsboth");
	}

	private void OnEnable()
	{
		if (gameController.GetComponent<granpaRestart>().SecurityKeyGone)
		{
			haveSecurityKey = false;
		}
	}

	public virtual void FixedUpdate()
	{
		if (diffData == 4 || grannyGrampsBoth == 1)
		{
			return;
		}
		RaycastHit hitInfo = default(RaycastHit);
		if (!haveSecurityKey)
		{
			SecurityKey.SetActive(false);
		}
		if (grannyGetPlayer || monsterGetPlayer)
		{
			navComponent.speed = 0f;
			Anim().CrossFade("idle");
		}
		if (PlayerPrefs.GetInt("DiffData") != 4)
		{
			if (!babyIsShot)
			{
				if (grannyEyeColorTimerOn)
				{
					grannyEyeColorTimer += Time.deltaTime;
					if (grannyEyeColorTimer > 4f)
					{
						grannyEyeColorTimerOn = false;
						grannyEyeColorTimer = 0f;
						whiteEyes.SetActive(true);
						redEyes.SetActive(false);
					}
				}
			}
			else
			{
				whiteEyes.SetActive(false);
				redEyes.SetActive(true);
				grannyEyeColorTimerOn = true;
				grannyEyeColorTimer = 0f;
			}
		}
		if (playerGetCaught)
		{
			turnOffCamSystem();
			gameController.GetComponent<cameraController>().Guardingtimer = 0f;
		}
		if (!HitByAnything())
		{
			Quaternion rotation = base.transform.rotation;
			rotation.x = 0f;
			base.transform.rotation = rotation;
			if ((bool)target)
			{
				distanceWaypoint = Vector3.Distance(target.position, base.transform.position);
			}
			distance = Vector3.Distance(playerPos.position, granpaEye.transform.position);
		}
		if (!playerGetCaught && NobodyElseCaughtPlayer())
		{
			if (!HitByAnything())
			{
				if (!granpaSleeping)
				{
					if (target == null)
					{
						target = nav1;
					}
					if (!grannyIsFollow && !grannyLookUnderBed && !playerGetCaught)
					{
						safeTimer += Time.deltaTime;
						if (safeTimer >= (GrannyMoving ? 80f : 40f))
						{
							safeTimer = 0f;
							if (target.name != "Player")
							{
								grannyHearPlayer = false;
								grannyHearObject = false;
								navComponent.stoppingDistance = 2f;
								number = UnityEngine.Random.Range(1, 33);
								newNav();
							}
						}
					}
				}
			}
			else if (!hitByGun)
			{
				if (hitByArrow)
				{
					babyShotHeartbeatSound.GetComponent<fadeUpDownTeddyMusic>().grandpaChasing = false;
					if (!granpaElectric)
					{
						granpaElectric = true;
						if (granpaSleeping)
						{
							babyIsShot = false;
						}
						else
						{
							HuntMusicOff();
							if (!ragdollSpawn)
							{
								ragdollSpawn = true;
								navComponent.speed = 0f;
								base.gameObject.tag = "Untagged";
								Anim().CrossFade("arrowHit");
								Anim()["arrowHit"].speed = 0.8f;
								StartCoroutine(grannyHitByArrow());
								huntPlayer = false;
								babyIsShot = false;
							}
						}
					}
				}
				else
				{
					babyShotHeartbeatSound.GetComponent<fadeUpDownTeddyMusic>().grandpaChasing = false;
					HuntMusicOff();
					if (!ragdollSpawn)
					{
						ragdollSpawn = true;
						navComponent.speed = 0f;
						grannyHitByIronLady();
						huntPlayer = false;
						babyIsShot = false;
					}
				}
			}
			else
			{
				babyShotHeartbeatSound.GetComponent<fadeUpDownTeddyMusic>().grandpaChasing = false;
				if (!granpaSleeping)
				{
					HuntMusicOff();
					if (!ragdollSpawn)
					{
						ragdollSpawn = true;
						navComponent.speed = 0f;
						grannyHitByGun();
						huntPlayer = false;
						babyIsShot = false;
					}
				}
				else
				{
					babyIsShot = false;
				}
			}
			if (Moving())
			{
				if (!playerGetCaught && NobodyElseCaughtPlayer() && !HitByAnything())
				{
					stopWalk = false;
					GrannyMoving = true;
					if (!startWalk)
					{
						if (!grannyIsFollow)
						{
							if (!grannySeeDoor && !grannySeeLockedDoor)
							{
								Anim().CrossFade("walk");
								Anim()["walk"].speed = walkAnimSpeed;
								navComponent.speed = walkSpeed;
							}
						}
						else if (seePlayer)
						{
							if (!granpaSeeSound)
							{
								granpaSeeSound = true;
								grannySounds.GetComponent<GrannySounds>().grannySkrattar();
							}
							Anim().CrossFade("walk");
							Anim()["walk"].speed = grannysAnimFollowSpeed;
							navComponent.stoppingDistance = 2f;
						}
					}
				}
				safeTimerStandStill = 0f;
			}
			else if (navComponent.velocity == Vector3.zero)
			{
				if (!HitByAnything())
				{
					startWalk = false;
					GrannyMoving = false;
					if (!stopWalk)
					{
						stopWalk = true;
						if (!attackingPlayer && !GrannySearch && !huntPlayer)
						{
							if (grannyHearPlayer)
							{
								if (navComponent.velocity == Vector3.zero)
								{
									Anim().CrossFade("search");
								}
							}
							else if (grannyHearObject)
							{
								if (navComponent.velocity == Vector3.zero)
								{
									Anim().CrossFade("search");
								}
							}
							else if (navComponent.velocity == Vector3.zero)
							{
								Anim().CrossFade("idle");
							}
						}
					}
				}
				if (PlayerPrefs.GetInt("DiffData") != 4 && PlayerPrefs.GetInt("grannygrampsboth") != 1 && !granpaSleeping && !granpaGuarding)
				{
					safeTimerStandStill += Time.deltaTime;
					if (safeTimerStandStill > 40f)
					{
						safeTimerStandStill = 0f;
						number = UnityEngine.Random.Range(1, 33);
						newNav();
					}
				}
			}
			if ((bool)target)
			{
				navComponent.stoppingDistance = (target == nav5 || target == nav3) ? 0.2f : 2f;
				if (!playerGetCaught && !HitByAnything())
				{
					navComponent.destination = target.position;
					if (!seePlayer && !grannyIsFollow && !GrannySearching && !navComponent.pathPending && navComponent.remainingDistance <= navComponent.stoppingDistance && (!navComponent.hasPath || navComponent.velocity.sqrMagnitude == 0f))
					{
						if (target == nav5)
						{
							// The sofa: lie down and sleep.
							if (PlayerPrefs.GetInt("DiffData") == 4)
							{
								grannyHearObject = false;
								number = UnityEngine.Random.Range(1, 9);
								if (!grannyHearPlayer || !grannyHearObject)
								{
									newNav();
								}
							}
							else if (PlayerPrefs.GetInt("grannygrampsboth") != 1)
							{
								granpaSleeping = true;
								SleepingGranpa.SetActive(true);
								granpa.SetActive(false);
								SleepinggranpaEye.SetActive(false);
								safeTimer = 0f;
							}
							else
							{
								grannyHearObject = false;
								number = UnityEngine.Random.Range(1, 9);
								if (!grannyHearPlayer || !grannyHearObject)
								{
									newNav();
								}
							}
						}
						else if (target == nav3)
						{
							// The camera room: switch to camera 5 and watch.
							if (PlayerPrefs.GetInt("DiffData") == 4 || PlayerPrefs.GetInt("grannygrampsboth") == 1)
							{
								number = UnityEngine.Random.Range(7, 19);
								if (!grannyHearPlayer || !grannyHearObject)
								{
									newNav();
								}
							}
							else if (!granpaGuarding)
							{
								granpaGuarding = true;
								cameraController cams = gameController.GetComponent<cameraController>();
								cams.cam5Active = true;
								cams.AllCamsOn = true;
								cams.Guardingtimer = 50f;
								cams.Camtimer = 10f;
								cams.cam1Active = false;
								cams.cam2Active = false;
								cams.cam3Active = false;
								cams.cam4Active = false;
								safeTimer = 0f;
							}
						}
						else if (target == nav2)
						{
							// The radio: dance for a while (afterRadioOn).
							if (PlayerPrefs.GetInt("DiffData") == 4 || PlayerPrefs.GetInt("grannygrampsboth") == 1)
							{
								grannyHearObject = false;
								number = UnityEngine.Random.Range(5, 19);
								if (!grannyHearPlayer || !grannyHearObject)
								{
									newNav();
								}
							}
							else if (!GrandpaDancing)
							{
								GrandpaDancing = true;
								radioSound.SetActive(true);
								grannyHearObject = false;
								Anim().CrossFade("dancing");
								StartCoroutine(afterRadioOn());
							}
						}
						else if (waypointStart && !waypointStop)
						{
							navComponent.stoppingDistance = 2f;
							waypointStop = true;
							waypointStart = false;
							timer = 0f;
							Anim().CrossFade("idle");
							if (target.name == "TempNavObjectsGranpa(Clone)")
							{
								startTimerSearch = true;
								GrannySearching = true;
							}
							if (target.name == "TempNav(Clone)")
							{
								startTimerSearch = true;
								GrannySearching = true;
							}
						}
					}
				}
			}
		}
		if (granpaSleeping && (!grannyHearObject || !grannyHearPlayer))
		{
			if (!babyIsShot)
			{
				Sleepingtimer -= Time.deltaTime;
				if (hitByGun || hitByArrow)
				{
					Sleepingtimer = Sleepingtime;
				}
				if (playerGetCaught && (!hitByGun || !hitByArrow))
				{
					WakeUp();
				}
			}
			else
			{
				WakeUp();
				GrannyMoving = true;
			}
		}
		if (Sleepingtimer < 8f && Sleepingtimer > 7f && (!hitByGun || (!playerGetCaught && !hitByArrow)))
		{
			KlockSignal.SetActive(true);
		}
		if (Sleepingtimer <= 0f && (!hitByGun || (!playerGetCaught && !hitByArrow)))
		{
			granpaSleeping = false;
			Sleepingtimer = Sleepingtime;
			grannyHearObject = false;
			SleepingGranpa.SetActive(false);
			granpa.SetActive(true);
			SleepinggranpaEye.SetActive(true);
			number = UnityEngine.Random.Range(1, 9);
			if (!grannyHearPlayer || !grannyHearObject)
			{
				newNav();
			}
		}
		if (granpaGuarding)
		{
			if (!babyIsShot)
			{
				if (!grannyHearObject || !grannyHearPlayer)
				{
					Guardingtimer -= Time.deltaTime;
				}
				if (playerGetCaught)
				{
					Guardingtimer = 0f;
				}
			}
			else
			{
				GrannyMoving = true;
				granpaGuarding = false;
				Guardingtimer = 50f;
			}
		}
		if (Guardingtimer <= 0f)
		{
			granpaGuarding = false;
			Guardingtimer = 50f;
			number = UnityEngine.Random.Range(7, 19);
			if (!grannyHearPlayer || !grannyHearObject)
			{
				newNav();
			}
		}
		if (waypointStop && !HitByAnything() && !startTimerSearch && (!grannyHearObject || !grannyHearPlayer))
		{
			timer += Time.deltaTime;
		}
		if (timer >= 10f && !HitByAnything())
		{
			waypointStop = false;
			waypointStart = true;
			timer = 0f;
			navComponent.stoppingDistance = 2f;
			if (!grannyIsFollow)
			{
				number = UnityEngine.Random.Range(1, 19);
				if (!grannyHearPlayer || !grannyHearObject)
				{
					newNav();
				}
			}
		}
		if (!seePlayer)
		{
			if (babyIsShot && PlayerPrefs.GetInt("DiffData") != 4 && !grannyLookUnderBed && !HitByAnything())
			{
				grannyHearPlayer = false;
				grannyHearObject = false;
				timerSee = 0f;
				safeTimer = 0f;
				if (!huntPlayer)
				{
					huntPlayer = true;
					babyShotHeartbeatSound.GetComponent<fadeUpDownTeddyMusic>().grandpaChasing = true;
					HuntMusicOn();
					if (!grannyIsFollow)
					{
						grannyIsFollow = true;
						followPlayer();
					}
				}
			}
		}
		else if (!HitByAnything())
		{
			grannyHearPlayer = false;
			grannyHearObject = false;
			timerSee = 0f;
			safeTimer = 0f;
			if (!huntPlayer)
			{
				huntPlayer = true;
				HuntMusicOn();
				if (!grannyIsFollow)
				{
					grannyIsFollow = true;
					followPlayer();
				}
			}
		}
		if (grannyIsFollow)
		{
			if (!HitByAnything())
			{
				if (!seePlayer)
				{
					seePlayerTimer = true;
				}
				else
				{
					seePlayerTimer = false;
					timerSee = 0f;
					safeTimer = 0f;
					if (!playerGetCaught)
					{
						LookAt().IsEnabled = true;
					}
				}
			}
			GrandpaDancing = false;
		}
		if (seePlayerTimer && !HitByAnything())
		{
			timerSee += Time.deltaTime;
			if (timerSee >= 6f)
			{
				seePlayerTimer = false;
				huntPlayer = false;
				grannyIsFollow = false;
				HuntMusicOff();
				timerSee = 0f;
				safeTimer = 0f;
				startTimerSearch = true;
				GrannySearching = true;
				navComponent.stoppingDistance = 2f;
				LookAt().IsEnabled = false;
			}
		}
		if (startTimerSearch && !playerGetCaught && NobodyElseCaughtPlayer() && !granpaSleeping && !HitByAnything())
		{
			if (GrannySearching)
			{
				navComponent.speed = 0f;
				if (!GrannySearch && navComponent.velocity == Vector3.zero)
				{
					Anim().CrossFade("search");
				}
			}
			timerSearch += Time.deltaTime;
			if (timerSearch >= 8f)
			{
				Anim().CrossFade(Moving() ? "walk" : "idle");
				Anim()["walk"].speed = walkAnimSpeed;
				grannyHearPlayer = false;
				grannyHearObject = false;
				if (!grannyIsFollow)
				{
					startTimerSearch = false;
					GrannySearching = false;
					GrannySearch = false;
					timerSearch = 0f;
					if (!grannySeeDoor && !grannySeeLockedDoor)
					{
						navComponent.speed = walkSpeed;
					}
					number = UnityEngine.Random.Range(1, 19);
					if (!grannyHearPlayer || !grannyHearObject)
					{
						grannySounds.GetComponent<GrannySounds>().startGrannySound();
						newNav();
					}
				}
			}
		}
		if (PlayerPrefs.GetInt("DiffData") != 4 && PlayerPrefs.GetInt("grannygrampsboth") != 1 && !playerGetCaught && NobodyElseCaughtPlayer() && !granpaSleeping)
		{
			// Door ray: straight ahead, then ahead-right, then ahead-left.
			Vector3 direction = doorRay.transform.TransformDirection(Vector3.forward);
			Vector3 down = doorRay.transform.TransformDirection(Vector3.down);
			if (Physics.Raycast(doorRay.transform.position, direction, out hitInfo, 3f)
				|| Physics.Raycast(doorRay.transform.position, base.transform.forward + base.transform.right, out hitInfo, 3f)
				|| Physics.Raycast(doorRay.transform.position, base.transform.forward - base.transform.right, out hitInfo, 3f))
			{
				if (!HitByAnything())
				{
					DoorAhead(hitInfo);
				}
			}
		}
		// Ground ray kept from Granny's script; Grandpa only compares the names/tags (StairColliderC, Golv, grus, golv)
		// and does nothing with them.
		Physics.Raycast(checkGround.transform.position, new Vector3(0f, -1f, 0f), out hitInfo, 5f);
		if (distance < attackDistance && seePlayer && !grannyLookUnderBed && !HitByAnything())
		{
			if (playerGetCaught)
			{
				return;
			}
			if (NobodyElseCaughtPlayer() && !granpaSleeping)
			{
				if (!babyBitePlayer)
				{
					playerGetCaught = true;
					granny.GetComponent<EnemyAIGranny>().playerGetCaught = true;
					dontHitPlayer = false;
				}
				else
				{
					dontHitPlayer = true;
				}
				attackingPlayer = true;
				StartCoroutine(Playercaught());
				base.transform.LookAt(playerPos);
			}
		}
		if (playerGetCaught)
		{
			return;
		}
		if (NobodyElseCaughtPlayer() && !granpaSleeping && !HitByAnything())
		{
			if (distanceWaypoint < 4f && playerHidingUnderBed && grannyIsFollow)
			{
				if (!grannyLookUnderBed && Moving())
				{
					Anim().CrossFade("idle");
				}
				navComponent.speed = 0f;
				facePlayerBed();
				if (!grannyLookUnderBed)
				{
					timerBed += Time.deltaTime;
				}
				if (timerBed >= 3f && playerHidingUnderBed)
				{
					playerGetCaught = true;
					LookAt().IsEnabled = false;
					playerGetCaught = true;
					granny.GetComponent<EnemyAIGranny>().granpaGetPlayer = true;
					granny.GetComponent<EnemyAIGranny>().playerGetCaught = true;
					Anim().CrossFade("underbed");
					Anim()["underbed"].speed = 1.25f;
					grannyLookUnderBed = true;
					timerBed = 0f;
					safeTimer = 0f;
					allBedButtons.SetActive(false);
					if (hidingUnderBed1)
					{
						bedCam1.GetComponent<bedEyes>().lookAtGranpa = true;
						if (!soundPlaying)
						{
							soundPlaying = true;
							soundHolder1.GetComponent<soundEffectsBeds>().playerCaught();
						}
					}
					if (hidingUnderBed2)
					{
						bedCam2.GetComponent<bedEyes2>().lookAtGranpa = true;
						if (!soundPlaying)
						{
							soundPlaying = true;
							soundHolder2.GetComponent<soundEffectsBeds>().playerCaught();
						}
					}
					if (hidingUnderBed3)
					{
						bedCam3.GetComponent<bedEyes3>().lookAtGranpa = true;
						if (!soundPlaying)
						{
							soundPlaying = true;
							soundHolder3.GetComponent<soundEffectsBeds>().playerCaught();
						}
					}
					if (hidingUnderBed4)
					{
						bedCam4.GetComponent<bedEyes4>().lookAtGranpa = true;
						if (!soundPlaying)
						{
							soundPlaying = true;
							soundHolder4.GetComponent<soundEffectsBeds>().playerCaught();
						}
					}
					StartCoroutine(gameController.GetComponent<playerCaughtUnderBed>().EndDayUnderBed());
					soundPlaying = false;
				}
			}
			else if (!playerHidingUnderBed && grannyIsFollow)
			{
				followPlayer();
			}
			if (grannyHearPlayer && !seePlayer && !grannyIsFollow)
			{
				if ((bool)GameObject.Find("TempNav(Clone)Old"))
				{
					target = GameObject.Find("TempNav(Clone)").transform;
				}
				else
				{
					target = GameObject.Find("TempNav(Clone)").transform;
				}
				if (!grannySeeDoor && !grannySeeLockedDoor)
				{
					navComponent.speed = grannysFollowSpeed;
				}
				Anim()["walk"].speed = grannysAnimFollowSpeed;
				grannyHearObject = false;
			}
			if (grannyHearObject && !seePlayer && !grannyIsFollow)
			{
				if ((bool)GameObject.Find("TempNavObjectsGranpa(Clone)Old"))
				{
					if ((bool)GameObject.Find("TempNavObjectsGranpa(Clone)"))
					{
						target = GameObject.Find("TempNavObjectsGranpa(Clone)").transform;
					}
					else
					{
						target = nav9;
					}
				}
				else if ((bool)GameObject.Find("TempNavObjectsGranpa(Clone)"))
				{
					target = GameObject.Find("TempNavObjectsGranpa(Clone)").transform;
				}
				if (!grannySeeDoor && !grannySeeLockedDoor)
				{
					navComponent.speed = grannysFollowSpeed;
				}
				Anim()["walk"].speed = grannysAnimFollowSpeed;
				grannyHearPlayer = false;
				granpaGuarding = false;
				if (!resetSafeTimer)
				{
					resetSafeTimer = true;
					safeTimer = 0f;
				}
			}
			if (playerHidingUnderBed && seePlayer && grannyIsFollow)
			{
				if (hidingUnderBed1)
				{
					target = bedtargetTemp1;
				}
				if (hidingUnderBed2)
				{
					target = bedtargetTemp2;
				}
				if (hidingUnderBed3)
				{
					target = bedtargetTemp3;
				}
				if (hidingUnderBed4)
				{
					target = bedtargetTemp4;
				}
				seePlayer = false;
				navComponent.stoppingDistance = 2f;
			}
			GrannyDecisions();
		}
		if (playerNearGranny && !playerGetCaught && NobodyElseCaughtPlayer() && !granpaSleeping && !playerHiding)
		{
			Vector3 vector3 = playerPos.position - base.transform.position;
			float maxRadiansDelta = speed * Time.deltaTime;
			Vector3 forward = Vector3.RotateTowards(base.transform.forward, vector3, maxRadiansDelta, 0f);
			base.transform.rotation = Quaternion.LookRotation(forward);
		}
	}

	// Door dispatch for FixedUpdate's door ray (part of FixedUpdate in the original; same doors as Granny).
	private void DoorAhead(RaycastHit hitInfo)
	{
		GameObject door = hitInfo.collider.gameObject;
		string tag = door.tag;
		if (tag == "innerdoorClosed" || tag == "cabinRclose" || tag == "cabinLclose")
		{
			grannySeeDoor = true;
			grannyNOTSeeDoor = false;
			if (!seePlayer)
			{
				navComponent.speed = 0f;
			}
			seeClosedDoorTimer += Time.deltaTime;
			if (navComponent.velocity == Vector3.zero)
			{
				if (tag == "innerdoorClosed")
				{
					navComponent.speed = 0f;
				}
				Anim().CrossFade("idle");
			}
			if (seeClosedDoorTimer >= 2f)
			{
				door.GetComponent<Animation>().Play((tag == "innerdoorClosed") ? "HouseDoorOpen" : ((tag == "cabinRclose") ? "DCdoorRopen" : "DCdoorLopen"));
				ResumeAfterDoor();
				seeClosedDoorTimer = 0f;
			}
		}
		else if (tag == "innerdoorLocked")
		{
			if (stopSeeLockedDoor)
			{
				return;
			}
			grannyNOTSeeDoor = false;
			grannySeeLockedDoor = true;
			seeClosedDoorTimer += Time.deltaTime;
			if (!seePlayer)
			{
				navComponent.speed = 0f;
			}
			if (navComponent.velocity == Vector3.zero)
			{
				Anim().CrossFade("idle");
				navComponent.speed = 0f;
			}
			if (seeClosedDoorTimer <= 2f)
			{
				door.GetComponent<Animation>().Play("HouseDoorLocked");
			}
			if (seeClosedDoorTimer >= 4f)
			{
				door.GetComponent<Animation>().Play("HouseDoorOpen");
				ResumeAfterDoor();
				if (grannySeeLockedDoor && seeClosedDoorTimer >= 10f)
				{
					LockedDoorGiveUp(33);
				}
			}
		}
		else if (tag == "playerLockedDoor")
		{
			if (!babyIsShot && stopSeeLockedDoor)
			{
				return;
			}
			seeClosedDoorTimer += Time.deltaTime;
			grannyNOTSeeDoor = false;
			grannySeeLockedDoor = true;
			Anim().CrossFade("idle");
			navComponent.speed = 0f;
			if (navComponent.velocity == Vector3.zero)
			{
				Anim().CrossFade("idle");
				navComponent.speed = 0f;
			}
			if (seeClosedDoorTimer <= 2f)
			{
				door.GetComponent<Animation>().Play("HouseDoorLocked");
			}
			if (seeClosedDoorTimer > 5f && seeClosedDoorTimer < 7f)
			{
				door.GetComponent<Animation>().Play("HouseDoorLocked");
			}
			if (seeClosedDoorTimer > 12f)
			{
				if (!babyIsShot)
				{
					LockedDoorGiveUp(19);
				}
				else
				{
					grannySeeLockedDoor = false;
					stopSeeLockedDoor = false;
					seeClosedDoorTimer = 0f;
					grannyHearPlayer = false;
					grannyHearObject = false;
				}
			}
		}
		else if (tag == "gardedoorclosed")
		{
			grannySeeDoor = true;
			grannyNOTSeeDoor = false;
			if (!grannyIsFollow)
			{
				return;
			}
			if (!seePlayer)
			{
				if (playerHiding)
				{
					navComponent.speed = 0f;
					seeClosedDoorTimer += Time.deltaTime;
					if (navComponent.velocity == Vector3.zero)
					{
						Anim().CrossFade("idle");
					}
					if (seeClosedDoorTimer >= 2f)
					{
						door.GetComponent<Animation>().Play("GarderobOpen");
						Anim().CrossFade(Moving() ? "walk" : "idle");
						if (!grannyIsFollow)
						{
							navComponent.speed = walkSpeed;
							if (Moving())
							{
								Anim().CrossFade("walk");
								Anim()["walk"].speed = walkAnimSpeed;
							}
							else
							{
								Anim().CrossFade("idle");
							}
						}
						else
						{
							navComponent.speed = grannysFollowSpeed;
							if (Moving())
							{
								Anim().CrossFade("walk");
								Anim()["walk"].speed = grannysAnimFollowSpeed;
							}
							else
							{
								Anim().CrossFade("idle");
							}
						}
						seeClosedDoorTimer = 0f;
					}
				}
				seePlayerTimer = true;
			}
			else
			{
				seePlayerTimer = false;
				timerSee = 0f;
				safeTimer = 0f;
			}
		}
		else if (!grannyNOTSeeDoor)
		{
			grannySeeDoor = false;
			grannyNOTSeeDoor = true;
			grannySeeLockedDoor = false;
			stopSeeLockedDoor = false;
			if (!grannyIsFollow)
			{
				navComponent.speed = walkSpeed;
				Anim().CrossFade(Moving() ? "walk" : "idle");
				Anim()["walk"].speed = walkAnimSpeed;
			}
			else
			{
				navComponent.speed = grannysFollowSpeed;
				Anim().CrossFade("walk");
				Anim()["walk"].speed = grannysAnimFollowSpeed;
			}
		}
	}

	private void LockedDoorGiveUp(int range)
	{
		grannySeeLockedDoor = false;
		stopSeeLockedDoor = true;
		seeClosedDoorTimer = 0f;
		grannyHearPlayer = false;
		grannyHearObject = false;
		number = UnityEngine.Random.Range(1, range);
		newNav();
	}

	public virtual IEnumerator afterRadioOn()
	{
		yield return new WaitForSeconds(8f);
		GrandpaDancing = false;
		if (!grannyIsFollow)
		{
			number = UnityEngine.Random.Range(5, 19);
			if (!grannyHearPlayer || !grannyHearObject)
			{
				newNav();
			}
		}
	}

	public virtual void turnOffCamSystem()
	{
		granpaGuarding = false;
		camButton.gameObject.tag = "cambutton";
		Guardingtimer = 50f;
	}

	public virtual IEnumerator grannyHitByArrow()
	{
		LookAt().IsEnabled = false;
		yield return new WaitForSeconds(3f);
		if (!gameController.GetComponent<playerDead>().endSceneRunning)
		{
			UnityEngine.Object.Instantiate(grannyRagdoll, base.transform.position, base.transform.rotation);
			grannyDisaper.SetActive(false);
			ShowGoneText(grannyGoneNormalText1, grannyGoneEasyText1, grannyGoneHardText1, grannyGoneExtremeText1);
		}
	}

	// "Grandpa is gone" text for the difficulty (3 and 5 share the extreme text).
	private void ShowGoneText(GameObject normal, GameObject easy, GameObject hard, GameObject extreme)
	{
		GameObject text;
		if (PlayerPrefs.GetInt("DiffData") == 0)
		{
			text = normal;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 1)
		{
			text = easy;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 2)
		{
			text = hard;
		}
		else
		{
			if (PlayerPrefs.GetInt("DiffData") != 3 && PlayerPrefs.GetInt("DiffData") != 5)
			{
				return;
			}
			text = extreme;
		}
		text.GetComponent<GrannyGoneText>().textOnOff = true;
	}

	// Shot with an arrow while asleep on the sofa: only the text (the sleeping model handles the rest).
	public virtual void granpaSoffaHitByArrow()
	{
		ShowGoneText(grannyGoneNormalText1, grannyGoneEasyText1, grannyGoneHardText1, grannyGoneExtremeText1);
	}

	public virtual void grannyHitByGun()
	{
		if (!gameController.GetComponent<playerDead>().endSceneRunning)
		{
			UnityEngine.Object.Instantiate(grannyForceRagdoll, base.transform.position, base.transform.rotation);
			grannyDisaper.SetActive(false);
			ShowGoneText(grannyGoneNormalShotText, grannyGoneEasyShotText, grannyGoneHardShotText, grannyGoneExtremeShotText);
		}
	}

	public virtual void grannyHitByIronLady()
	{
		if (!gameController.GetComponent<playerDead>().endSceneRunning)
		{
			UnityEngine.Object.Instantiate(grannyRagdoll, base.transform.position, base.transform.rotation);
			grannyDisaper.SetActive(false);
			ShowGoneText(grannyGoneNormalText1, grannyGoneEasyText1, grannyGoneHardText1, grannyGoneExtremeText1);
		}
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (!HitByAnything() && !granpaSleeping && other.gameObject.tag == "Player" && !playerHiding)
		{
			target = playerSeePoint;
			playerNearGranny = true;
			GrannyGonnaSmack = true;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (!granpaSleeping && other.gameObject.tag == "Player")
		{
			GrannyGonnaSmack = false;
		}
	}

	public virtual void GrannyDecisions()
	{
		if (HitByAnything())
		{
			return;
		}
		if (grannyIsFollow)
		{
			if (distance < 4f)
			{
				facePlayer();
			}
			else if (distance > 6f)
			{
				playerNearGranny = false;
			}
		}
		else if (distance > 6f && target != playerSeePoint && !GrannyGonnaSmack)
		{
			playerNearGranny = false;
		}
	}

	public virtual void facePlayer()
	{
		if (!HitByAnything() && seePlayer)
		{
			Vector3 vector = target.position - base.transform.position;
			float maxRadiansDelta = speed * Time.deltaTime;
			Vector3 forward = Vector3.RotateTowards(base.transform.forward, vector, maxRadiansDelta, 0f);
			base.transform.rotation = Quaternion.LookRotation(forward);
		}
	}

	public virtual void facePlayerBed()
	{
		float maxRadiansDelta = speed * Time.deltaTime;
		if (hidingUnderBed1)
		{
			FaceBed(bedtargetTemp1, maxRadiansDelta);
		}
		if (hidingUnderBed2)
		{
			FaceBed(bedtargetTemp2, maxRadiansDelta);
		}
		if (hidingUnderBed3)
		{
			FaceBed(bedtargetTemp3, maxRadiansDelta);
		}
		if (hidingUnderBed4)
		{
			FaceBed(bedtargetTemp4, maxRadiansDelta);
		}
	}

	private void FaceBed(Transform bed, float maxRadiansDelta)
	{
		Vector3 vector = bed.position - base.transform.position;
		base.transform.LookAt(bed);
		Vector3 forward = Vector3.RotateTowards(base.transform.forward, vector, maxRadiansDelta, 0f);
		base.transform.rotation = Quaternion.LookRotation(forward);
		LookAt().IsEnabled = false;
	}

	public virtual IEnumerator Playercaught()
	{
		if ((grannyGetPlayer && monsterGetPlayer) || hitByGun || hitByIronLady || hitByArrow || playerInHole)
		{
			yield break;
		}
		if (!playerHidingUnderBed)
		{
			playerNearGranny = false;
			GrannyGonnaSmack = false;
			navComponent.speed = 0f;
			if (!dontHitPlayer)
			{
				LookAtMotor lLookAt = LookAt();
				lLookAt.IsEnabled = false;
				baby.GetComponent<EnemyAIBaby>().playerDead = true;
				granny.GetComponent<EnemyAIGranny>().granpaGetPlayer = true;
				playerHukaKnapp.GetComponent<playerCrawl>().standUp();
				playerHukaKnappParent.SetActive(false);
				Anim().CrossFade("attack");
				Player.GetComponent<playerCaught>().startFOVGranpa = true;
				Player.GetComponent<playerCaught>().granpaTakePlayer = true;
				fadeUpDownGrannyHunt music = HuntMusic();
				if (music != null)
				{
					music.grandpaHunting = false;
					music.grannySmackPlayer = true;
					music.playerCaught = true;
				}
				yield return new WaitForSeconds(0.6f);
				playerSounds.GetComponent<soundEffects>().playerGetHit();
				yield return new WaitForSeconds(0.3f);
				lLookAt.IsEnabled = true;
				gameController.GetComponent<playerInBeartrap>().playerHit();
				number = UnityEngine.Random.Range(1, 19);
				newNav();
				grannyIsFollow = false;
			}
			else
			{
				Anim().CrossFade("idle");
			}
		}
		navComponent.speed = 0f;
	}

	public virtual void followPlayer()
	{
		if (HitByAnything())
		{
			return;
		}
		if (!grannySeeDoor && !grannySeeLockedDoor)
		{
			navComponent.speed = grannysFollowSpeed;
		}
		navComponent.stoppingDistance = 2f;
		Anim().CrossFade(Moving() ? "walk" : "idle");
		Anim()["walk"].speed = grannysAnimFollowSpeed;
		target = playerSeePoint;
		startTimerSearch = false;
		GrannySearching = false;
		timerSearch = 0f;
	}

	public virtual void newNav()
	{
		if (HitByAnything() || granpaSleeping)
		{
			return;
		}
		if (!grannyHearPlayer)
		{
			UnityEngine.Object.Destroy(GameObject.Find("TempNav(Clone)"));
			UnityEngine.Object.Destroy(GameObject.Find("TempNav(Clone)Old"));
		}
		if (!grannyHearObject && GameObject.FindGameObjectsWithTag("noiseobjectgranpa") != null)
		{
			NPoints = GameObject.FindGameObjectsWithTag("noiseobjectgranpa");
			for (int i = 0; i < NPoints.Length; i++)
			{
				UnityEngine.Object.Destroy(NPoints[i]);
			}
		}
		Anim()["walk"].speed = walkAnimSpeed;
		navComponent.SetDestination(target.position);
		navComponent.speed = walkSpeed;
		StartCoroutine(resetLockedDoorSee());
		granpaGuardingSeePlayer = false;
		SleepinggranpaEye.SetActive(true);
		grannyHearObject = false;
		granpaGuarding = false;
		Guardingtimer = 50f;
		safeTimer = 0f;
		waypointWaitTime = false;
		granpaSeeSound = false;
		PickNav(number, false);
	}

	public virtual IEnumerator resetLockedDoorSee()
	{
		yield return new WaitForSeconds(0.5f);
		stopSeeLockedDoor = false;
	}
}
