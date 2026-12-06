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

// Ported from Annotated-Pseudocode/EnemyAIGranny.c (Granny: Chapter Two, IL2CPP x64).
public partial class EnemyAIGranny
{
	// Chapter Two Granny (rewritten from Granny 1.2's EnemyAIGranny). Differences from 1.2: walk/follow speeds come from
	// walkSpeed/walkAnimSpeed and the difficulty-picked grannysFollowSpeed/grannysAnimFollowSpeed; Grandpa or the monster
	// catching the player freezes her; she plays the piano at nav7 and washes dishes at nav1; the house doors are
	// innerdoorClosed / innerdoorLocked / playerLockedDoor / gardedoorclosed / cabinRclose / cabinLclose; an ootii
	// LookAtMotor turns her head toward the player while she hunts; she skips everything in Grandpa-only mode
	// (grannygrampsboth == 2) and in practice mode (DiffData 4).
	// Note `!granpaGetPlayer || !monsterGetPlayer` is how the original tests "nobody else caught the player".

	public EnemyAIGranny()
	{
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
		return hitByArrow || hitByGun || hitByIronLady;
	}

	private bool NobodyElseCaughtPlayer()
	{
		return !granpaGetPlayer || !monsterGetPlayer;
	}

	// Hunt music holder for the current mode, or null in Grandpa-only mode.
	private fadeUpDownGrannyHunt HuntMusic()
	{
		int both = PlayerPrefs.GetInt("grannygrampsboth");
		if (both != 0 && both != 1)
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
			music.grannyHunting = true;
			music.startFade = true;
		}
	}

	private void HuntMusicOff()
	{
		fadeUpDownGrannyHunt music = HuntMusic();
		if (music != null)
		{
			music.grannyHunting = false;
			if (!music.grandpaHunting)
			{
				music.startFade = false;
			}
		}
	}

	// After a door opens: walk (or chase) on at the matching speed.
	private void ResumeAfterDoor()
	{
		if (!grannyIsFollow)
		{
			navComponent.speed = walkSpeed;
			Anim().CrossFade(Moving() ? "Walk" : "idle");
			Anim()["Walk"].speed = walkAnimSpeed;
		}
		else
		{
			navComponent.speed = grannysFollowSpeed;
			Anim().CrossFade(Moving() ? "Walk" : "idle");
			Anim()["Walk"].speed = grannysAnimFollowSpeed;
		}
	}

	private void PickNav(float n, bool find)
	{
		Transform[] navs = { nav1, nav2, nav3, nav4, nav5, nav6, nav7, nav8, nav9, nav10, nav11, nav12, nav13, nav14, nav15, nav16 };
		for (int i = 0; i < 16; i++)
		{
			if (n == (float)(i * 2 + 1) || n == (float)(i * 2 + 2))
			{
				target = find ? GameObject.Find("Nav" + (i + 1)).transform : navs[i];
			}
		}
	}

	public virtual void Start()
	{
		LookAtMotor lookAt = LookAt();
		lookAt._TargetTransform = playerPos;
		lookAt.IsEnabled = false;
		hitByArrow = false;
		hitByGun = false;
		hitByIronLady = false;
		grannyLock.SetActive(false);
		GrannyGonnaSmack = false;
		waypointStop = true;
		target = nav7;
		PickNav(number, true);
		navComponent = base.transform.GetComponent(typeof(NavMeshAgent)) as NavMeshAgent;
		player = GameObject.Find("Player").transform;
		playerPos = GameObject.Find("Main Camera").transform;
		nav1 = GameObject.Find("Nav1").transform;
		nav2 = GameObject.Find("Nav2").transform;
		nav3 = GameObject.Find("Nav3").transform;
		nav4 = GameObject.Find("Nav4").transform;
		nav5 = GameObject.Find("Nav5").transform;
		nav6 = GameObject.Find("Nav6").transform;
		nav7 = GameObject.Find("Nav7").transform;
		nav8 = GameObject.Find("Nav8").transform;
		nav9 = GameObject.Find("Nav9").transform;
		nav10 = GameObject.Find("Nav10").transform;
		nav11 = GameObject.Find("Nav11").transform;
		nav12 = GameObject.Find("Nav12").transform;
		nav13 = GameObject.Find("Nav13").transform;
		nav14 = GameObject.Find("Nav14").transform;
		nav15 = GameObject.Find("Nav15").transform;
		nav16 = GameObject.Find("Nav16").transform;
		navComponent.speed = walkSpeed;
		if (PlayerPrefs.GetInt("DiffData") == 0)
		{
			grannysFollowSpeed = 4.3f;
			grannysAnimFollowSpeed = 2f;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 1)
		{
			grannysFollowSpeed = 3f;
			grannysAnimFollowSpeed = 1.5f;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 2)
		{
			grannysFollowSpeed = 5f;
			grannysAnimFollowSpeed = 2.7f;
		}
		else if (PlayerPrefs.GetInt("DiffData") == 3 || PlayerPrefs.GetInt("DiffData") == 5)
		{
			grannysFollowSpeed = 7f;
			grannysAnimFollowSpeed = 3.3f;
		}
		diffData = PlayerPrefs.GetInt("DiffData");
		grannyGrampsBoth = PlayerPrefs.GetInt("grannygrampsboth");
	}

	public virtual void FixedUpdate()
	{
		if (diffData == 4 || grannyGrampsBoth == 2)
		{
			return;
		}
		RaycastHit hitInfo = default(RaycastHit);
		if (granpaGetPlayer || monsterGetPlayer)
		{
			navComponent.speed = 0f;
			Anim().CrossFade("idle");
			attackingPlayer = false;
			huntPlayer = false;
			grannyIsFollow = false;
		}
		if (PlayerPrefs.GetInt("DiffData") != 4 && PlayerPrefs.GetInt("grannygrampsboth") != 2)
		{
			if (!babyIsShot)
			{
				grannyEyeColor.gameObject.GetComponent<Renderer>().material.color = new Color(0.7f, 0.7f, 0.7f, 1f);
			}
			else
			{
				grannyEyeColor.gameObject.GetComponent<Renderer>().material.color = new Color(1f, 0f, 0f, 1f);
				grannyEyeColorTimerOn = true;
				grannyEyeColorTimer = 0f;
			}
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
			distance = Vector3.Distance(playerPos.position, grannyEye.transform.position);
		}
		if (playerGetCaught && NobodyElseCaughtPlayer() && playerFallDeath)
		{
			navComponent.speed = 0f;
			Anim().CrossFade("idle");
		}
		if (!playerGetCaught && NobodyElseCaughtPlayer())
		{
			if (!HitByAnything() && target == null)
			{
				target = nav1;
			}
			if (!grannyIsFollow && !grannyLookUnderBed && !playerGetCaught && !HitByAnything())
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
			if (!playerGetCaught)
			{
				if (hitByArrow)
				{
					babyShotHeartbeatSound.GetComponent<fadeUpDownTeddyMusic>().grannyChasing = false;
					HuntMusicOff();
					if (!ragdollSpawn)
					{
						ragdollSpawn = true;
						navComponent.speed = 0f;
						base.gameObject.tag = "Untagged";
						Anim().CrossFade("arrowHit");
						Anim()["arrowHit"].speed = 0.8f;
						pianoSound.SetActive(false);
						Anim().Stop("spelarPiano");
						StartCoroutine(grannyHitByArrow());
						huntPlayer = false;
						babyIsShot = false;
					}
				}
				else if (hitByGun)
				{
					babyShotHeartbeatSound.GetComponent<fadeUpDownTeddyMusic>().grannyChasing = false;
					HuntMusicOff();
					if (!ragdollSpawn)
					{
						ragdollSpawn = true;
						navComponent.speed = 0f;
						pianoSound.SetActive(false);
						Anim().Stop("spelarPiano");
						grannyHitByGun();
						huntPlayer = false;
						babyIsShot = false;
					}
				}
				else if (hitByIronLady)
				{
					babyShotHeartbeatSound.GetComponent<fadeUpDownTeddyMusic>().grannyChasing = false;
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
			if (Moving())
			{
				if (!grannyLookUnderBed && !playerGetCaught && NobodyElseCaughtPlayer() && !HitByAnything())
				{
					stopWalk = false;
					GrannyMoving = true;
					if (!startWalk)
					{
						if (!grannyIsFollow)
						{
							if (!grannySeeDoor && !grannySeeLockedDoor && !droppingBeartrap)
							{
								Anim().CrossFade("Walk");
								Anim()["Walk"].speed = walkAnimSpeed;
								navComponent.speed = walkSpeed;
							}
						}
						else if (seePlayer)
						{
							if (!granpaSeeSound)
							{
								granpaSeeSound = true;
							}
							Anim().CrossFade("Walk");
							Anim()["Walk"].speed = grannysAnimFollowSpeed;
							navComponent.stoppingDistance = 2f;
						}
					}
				}
				safeTimerStandStill = 0f;
			}
			else if (navComponent.velocity == Vector3.zero)
			{
				if (!HitByAnything() && !grannyLookUnderBed)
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
									Anim().CrossFade("Look");
								}
							}
							else if (grannyHearObject)
							{
								if (navComponent.velocity == Vector3.zero)
								{
									Anim().CrossFade("Look");
								}
							}
							else if (navComponent.velocity == Vector3.zero)
							{
								Anim().CrossFade("idle");
							}
						}
					}
				}
				if (PlayerPrefs.GetInt("DiffData") != 4 && PlayerPrefs.GetInt("grannygrampsboth") != 2 && !grannyDiskar && !grannyPlayPiano)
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
				navComponent.stoppingDistance = (target == nav1 || target == nav7) ? 0.2f : 2f;
				navComponent.destination = target.position;
				if (!grannyLookUnderBed && !HitByAnything())
				{
					navComponent.destination = target.position;
					if (!seePlayer && !grannyIsFollow && !GrannySearching && !navComponent.pathPending && navComponent.remainingDistance <= navComponent.stoppingDistance && (!navComponent.hasPath || navComponent.velocity.sqrMagnitude == 0f))
					{
						if (target == nav1)
						{
							if (PlayerPrefs.GetInt("DiffData") == 4 || PlayerPrefs.GetInt("grannygrampsboth") == 2)
							{
								grannyHearObject = false;
								number = UnityEngine.Random.Range(3, 33);
								if (!grannyHearPlayer || !grannyHearObject)
								{
									newNav();
								}
							}
							else
							{
								grannyDiskar = true;
								safeTimer = 0f;
								diskSteam.SetActive(true);
								Anim().CrossFade("diskar");
							}
						}
						else if (target == nav7)
						{
							if (PlayerPrefs.GetInt("DiffData") == 4 || PlayerPrefs.GetInt("grannygrampsboth") == 2)
							{
								grannyHearObject = false;
								number = UnityEngine.Random.Range(15, 33);
								if (!grannyHearPlayer || !grannyHearObject)
								{
									newNav();
								}
							}
							else
							{
								grannyPlayPiano = true;
								safeTimer = 0f;
								pianoSound.SetActive(true);
								Anim().CrossFade("spelarPiano");
							}
						}
						else if (waypointStart && !waypointStop)
						{
							navComponent.stoppingDistance = 2f;
							waypointStop = true;
							waypointStart = false;
							timer = 0f;
							if (target.name == "TempNavObjects(Clone)")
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
			if (grannyDiskar)
			{
				if (!babyIsShot)
				{
					if (!grannyHearObject || !grannyHearPlayer)
					{
						grannyDiskarTimer += Time.deltaTime;
						if (!tempRotate)
						{
							tempRotate = true;
							base.transform.eulerAngles = Vector3.zero;
						}
					}
					else
					{
						grannyDiskarTimer = 0f;
					}
				}
				else
				{
					grannyDiskar = false;
					grannyDiskarTimer = 0f;
					tempRotate = false;
					grannyHearObject = false;
				}
			}
			if (grannyDiskarTimer >= 30f)
			{
				grannyDiskar = false;
				grannyDiskarTimer = 0f;
				tempRotate = false;
				grannyHearObject = false;
				number = UnityEngine.Random.Range(3, 33);
				if (!grannyHearPlayer || !grannyHearObject)
				{
					newNav();
				}
			}
			if (grannyPlayPiano)
			{
				if (!babyIsShot)
				{
					if (!grannyHearObject || !grannyHearPlayer)
					{
						pianoTimer += Time.deltaTime;
					}
					if (!tempRotate)
					{
						tempRotate = true;
						base.transform.eulerAngles = new Vector3(0f, 180f, 0f);
						if (!pianoLuckaOpen)
						{
							pianoLuckaOpen = true;
							pianoLucka.GetComponent<Animation>().CrossFade("pianoOpen");
							pianoLucka.gameObject.tag = "Untagged";
						}
					}
				}
				else
				{
					grannyPlayPiano = false;
					pianoTimer = 0f;
					pianoSound.SetActive(false);
					tempRotate = false;
					grannyHearObject = false;
				}
			}
			if (pianoTimer >= 30f)
			{
				grannyPlayPiano = false;
				pianoTimer = 0f;
				pianoSound.SetActive(false);
				tempRotate = false;
				grannyHearObject = false;
				number = UnityEngine.Random.Range(15, 33);
				if (!grannyHearPlayer || !grannyHearObject)
				{
					newNav();
				}
			}
			if (waypointStop && !HitByAnything() && !startTimerSearch && (!grannyHearObject || !grannyHearPlayer))
			{
				timer += Time.deltaTime;
			}
			if (timer >= 10f && !grannyLookUnderBed && !HitByAnything())
			{
				waypointStop = false;
				waypointStart = true;
				timer = 0f;
				navComponent.stoppingDistance = 2f;
				if (!grannyIsFollow)
				{
					number = UnityEngine.Random.Range(1, 33);
					if (!grannyHearPlayer || !grannyHearObject)
					{
						newNav();
					}
				}
			}
			if (!seePlayer)
			{
				// Shooting the baby sends her after the player wherever they are.
				if (babyIsShot && PlayerPrefs.GetInt("DiffData") != 4 && PlayerPrefs.GetInt("grannygrampsboth") != 2 && !grannyLookUnderBed && !HitByAnything())
				{
					grannyHearPlayer = false;
					grannyHearObject = false;
					timerSee = 0f;
					safeTimer = 0f;
					if (!huntPlayer)
					{
						huntPlayer = true;
						babyShotHeartbeatSound.GetComponent<fadeUpDownTeddyMusic>().grannyChasing = true;
						HuntMusicOn();
						if (!grannyIsFollow)
						{
							grannyIsFollow = true;
							followPlayer();
						}
					}
				}
			}
			else if (!grannyLookUnderBed && !HitByAnything())
			{
				grannyHearPlayer = false;
				grannyHearObject = false;
				grannyDiskar = false;
				grannyDiskarTimer = 0f;
				grannyPlayPiano = false;
				pianoTimer = 0f;
				pianoSound.SetActive(false);
				tempRotate = false;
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
			if (grannyIsFollow && !HitByAnything())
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
			if (startTimerSearch && !playerGetCaught && NobodyElseCaughtPlayer() && !grannyLookUnderBed && !HitByAnything())
			{
				if (GrannySearching)
				{
					navComponent.speed = 0f;
					if (!GrannySearch && navComponent.velocity == Vector3.zero)
					{
						Anim().CrossFade("Look");
					}
				}
				timerSearch += Time.deltaTime;
				if (timerSearch >= 8f)
				{
					Anim().CrossFade(Moving() ? "Walk" : "idle");
					Anim()["Walk"].speed = walkAnimSpeed;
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
						number = UnityEngine.Random.Range(1, 33);
						if (!grannyHearPlayer || !grannyHearObject)
						{
							grannySounds.GetComponent<GrannySounds>().startGrannySound();
							newNav();
							if (PlayerPrefs.GetInt("DiffData") != 4 && PlayerPrefs.GetInt("grannygrampsboth") != 2)
							{
								StartCoroutine(dropBearTrap());
							}
							StartCoroutine(cleaning());
						}
					}
				}
			}
			if (PlayerPrefs.GetInt("DiffData") != 4 && PlayerPrefs.GetInt("grannygrampsboth") != 2 && !playerGetCaught && NobodyElseCaughtPlayer())
			{
				// Door ray: straight ahead, then ahead-right, then ahead-left.
				Vector3 direction = doorRay.transform.TransformDirection(Vector3.forward);
				Vector3 down = doorRay.transform.TransformDirection(Vector3.down);
				if (Physics.Raycast(doorRay.transform.position, direction, out hitInfo, 3f)
					|| Physics.Raycast(doorRay.transform.position, base.transform.forward + base.transform.right, out hitInfo, 3f)
					|| Physics.Raycast(doorRay.transform.position, base.transform.forward - base.transform.right, out hitInfo, 3f))
				{
					if (!hitByGun && !hitByIronLady && !hitByArrow)
					{
						DoorAhead(hitInfo);
					}
				}
			}
			Vector3 vector2 = new Vector3(0f, -1f, 0f);
			if (Physics.Raycast(checkGround.transform.position, vector2, out hitInfo, 5f))
			{
				if (hitInfo.collider.gameObject.name == "StairColliderC")
				{
					if (!seeStairs)
					{
						seeStairs = true;
						attackDistance = 4.5f;
					}
				}
				else if (hitInfo.collider.gameObject.name == "Golv" && seeStairs)
				{
					seeStairs = false;
					attackDistance = 4f;
					animationHolder.GetComponent<GrannyFootstep>().walkGrus = false;
				}
				if (hitInfo.collider.gameObject.tag == "grus")
				{
					animationHolder.GetComponent<GrannyFootstep>().walkGrus = true;
				}
				if (hitInfo.collider.gameObject.tag == "golv")
				{
					animationHolder.GetComponent<GrannyFootstep>().walkGrus = false;
				}
			}
		}
		if (distance < attackDistance && seePlayer && !grannyLookUnderBed && !HitByAnything() && !playerInHole)
		{
			if (!playerGetCaught && NobodyElseCaughtPlayer())
			{
				if (!babyBitePlayer)
				{
					playerGetCaught = true;
					granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = true;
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
		if (!playerGetCaught && NobodyElseCaughtPlayer() && !HitByAnything())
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
					granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer = true;
					granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = true;
					Anim().CrossFade("lookBed");
					grannyLookUnderBed = true;
					timerBed = 0f;
					allBedButtons.SetActive(false);
					if (hidingUnderBed1)
					{
						bedCam1.GetComponent<bedEyes>().lookAtGranny = true;
						if (!soundPlaying)
						{
							soundPlaying = true;
							soundHolder1.GetComponent<soundEffectsBeds>().playerCaught();
						}
					}
					if (hidingUnderBed2)
					{
						bedCam2.GetComponent<bedEyes2>().lookAtGranny = true;
						if (!soundPlaying)
						{
							soundPlaying = true;
							soundHolder2.GetComponent<soundEffectsBeds>().playerCaught();
						}
					}
					if (hidingUnderBed3)
					{
						bedCam3.GetComponent<bedEyes3>().lookAtGranny = true;
						if (!soundPlaying)
						{
							soundPlaying = true;
							soundHolder3.GetComponent<soundEffectsBeds>().playerCaught();
						}
					}
					if (hidingUnderBed4)
					{
						bedCam4.GetComponent<bedEyes4>().lookAtGranny = true;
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
				Anim()["Walk"].speed = grannysAnimFollowSpeed;
				grannyHearObject = false;
				droppingBeartrap = false;
			}
			if (grannyHearObject && !seePlayer && !grannyIsFollow)
			{
				if ((bool)GameObject.Find("TempNavObjects(Clone)Old"))
				{
					if ((bool)GameObject.Find("TempNavObjects(Clone)"))
					{
						target = GameObject.Find("TempNavObjects(Clone)").transform;
					}
					else
					{
						target = nav9;
					}
				}
				else if ((bool)GameObject.Find("TempNavObjects(Clone)"))
				{
					target = GameObject.Find("TempNavObjects(Clone)").transform;
				}
				if (!grannySeeDoor && !grannySeeLockedDoor)
				{
					navComponent.speed = grannysFollowSpeed;
				}
				Anim()["Walk"].speed = grannysAnimFollowSpeed;
				grannyHearPlayer = false;
				droppingBeartrap = false;
				grannyPlayPiano = false;
				grannyDiskar = false;
				pianoSound.SetActive(false);
				diskSteam.SetActive(false);
				stopSeeLockedDoor = false;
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
				droppingBeartrap = false;
			}
			GrannyDecisions();
		}
		if (playerNearGranny && !playerGetCaught && NobodyElseCaughtPlayer() && !playerHiding)
		{
			Vector3 vector3 = playerPos.position - base.transform.position;
			float maxRadiansDelta = speed * Time.deltaTime;
			Vector3 forward = Vector3.RotateTowards(base.transform.forward, vector3, maxRadiansDelta, 0f);
			base.transform.rotation = Quaternion.LookRotation(forward);
		}
	}

	// Door dispatch for FixedUpdate's door ray (part of FixedUpdate in the original).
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
			// A door the player locked: rattle it, then give up (after the baby is shot she keeps trying).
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
						Anim().CrossFade(Moving() ? "Walk" : "idle");
						if (!grannyIsFollow)
						{
							navComponent.speed = walkSpeed;
							if (Moving())
							{
								Anim().CrossFade("Walk");
								Anim()["Walk"].speed = walkAnimSpeed;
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
								Anim().CrossFade("Walk");
								Anim()["Walk"].speed = grannysAnimFollowSpeed;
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
				Anim().CrossFade(Moving() ? "Walk" : "idle");
				Anim()["Walk"].speed = walkAnimSpeed;
			}
			else
			{
				navComponent.speed = grannysFollowSpeed;
				Anim().CrossFade("Walk");
				Anim()["Walk"].speed = grannysAnimFollowSpeed;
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

	public virtual void grannyHitByPepper()
	{
		navComponent.speed = 0f;
		Anim().CrossFade("pepperHit");
	}

	public virtual void pepperAnimDone()
	{
		newNav();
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

	// "Granny is gone" text for the difficulty (3 and 5 share the extreme text).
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

	public virtual void grannyHitByIronLady()
	{
		if (!gameController.GetComponent<playerDead>().endSceneRunning)
		{
			UnityEngine.Object.Instantiate(grannyRagdoll, base.transform.position, base.transform.rotation);
			grannyDisaper.SetActive(false);
			ShowGoneText(grannyGoneNormalText1, grannyGoneEasyText1, grannyGoneHardText1, grannyGoneExtremeText1);
		}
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

	public virtual IEnumerator dropBearTrap()
	{
		yield return new WaitForSeconds(10f);
		if ((grannyIsFollow && grannySeeDoor && seePlayerTimer) || hitByArrow || hitByGun || hitByIronLady)
		{
			yield break;
		}
		navComponent.speed = 0f;
		droppingBeartrap = true;
		yield return new WaitForSeconds(1f);
		if (!playerHiding && !babyBitePlayer && !grannyIsWithBaby && !grannyHearObject)
		{
			GameObject trap = (PlayerPrefs.GetInt("NightMareOnOff") == 0) ? bearTrap : bearTrapNightmare;
			UnityEngine.Object.Instantiate(trap, bearTrapSP.position, bearTrapSP.rotation);
		}
		yield return new WaitForSeconds(1f);
		droppingBeartrap = false;
		navComponent.speed = walkSpeed;
		Anim().CrossFade(Moving() ? "Walk" : "idle");
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (!HitByAnything() && other.gameObject.tag == "Player" && !playerHiding)
		{
			target = player;
			playerNearGranny = true;
			GrannyGonnaSmack = true;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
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
		else if (distance > 6f && target != player && !GrannyGonnaSmack)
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
		if ((granpaGetPlayer && monsterGetPlayer) || hitByArrow || hitByGun || hitByIronLady || playerInHole)
		{
			yield break;
		}
		if (!playerHidingUnderBed)
		{
			if (!playerCaughtLastTime)
			{
				playerHukaKnapp.GetComponent<playerCrawl>().standUp();
				playerHukaKnappParent.SetActive(false);
				if (navComponent.velocity == Vector3.zero)
				{
					Anim().CrossFade("idle");
				}
				((playerCaught)player.GetComponent(typeof(playerCaught))).startFOV = true;
				((playerCaught)player.GetComponent(typeof(playerCaught))).grannyTakePlayer = true;
				GrannyGonnaSmack = false;
			}
			else
			{
				playerNearGranny = false;
				GrannyGonnaSmack = false;
				navComponent.speed = 0f;
				if (!dontHitPlayer)
				{
					LookAtMotor lLookAt = LookAt();
					lLookAt.IsEnabled = false;
					baby.GetComponent<EnemyAIBaby>().playerDead = true;
					granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer = true;
					playerHukaKnapp.GetComponent<playerCrawl>().standUp();
					playerHukaKnappParent.SetActive(false);
					Anim().CrossFade("Hit");
					((playerCaught)player.GetComponent(typeof(playerCaught))).startFOV = true;
					((playerCaught)player.GetComponent(typeof(playerCaught))).grannyTakePlayer = true;
					diskSteam.SetActive(false);
					pianoSound.SetActive(false);
					fadeUpDownGrannyHunt music = HuntMusic();
					if (music != null)
					{
						music.grannyHunting = false;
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
		}
		navComponent.speed = 0f;
	}

	public virtual void followPlayer()
	{
		if (HitByAnything())
		{
			return;
		}
		droppingBeartrap = false;
		if (!grannySeeDoor && !grannySeeLockedDoor)
		{
			navComponent.speed = grannysFollowSpeed;
		}
		navComponent.stoppingDistance = 2f;
		Anim().CrossFade(Moving() ? "Walk" : "idle");
		Anim()["Walk"].speed = grannysAnimFollowSpeed;
		target = player;
		GrannySearching = false;
		startTimerSearch = false;
		timerSearch = 0f;
	}

	public virtual void newNav()
	{
		if (HitByAnything())
		{
			return;
		}
		droppingBeartrap = false;
		if (!grannyHearPlayer)
		{
			UnityEngine.Object.Destroy(GameObject.Find("TempNav(Clone)"));
			UnityEngine.Object.Destroy(GameObject.Find("TempNav(Clone)Old"));
		}
		if (!grannyHearObject)
		{
			if (GameObject.FindGameObjectsWithTag("noiseobject") != null)
			{
				NPoints = GameObject.FindGameObjectsWithTag("noiseobject");
				for (int i = 0; i < NPoints.Length; i++)
				{
					UnityEngine.Object.Destroy(NPoints[i]);
				}
			}
			StartCoroutine(cleaning());
		}
		grannyPlayPiano = false;
		pianoTimer = 0f;
		pianoSound.SetActive(false);
		grannyDiskar = false;
		grannyDiskarTimer = 0f;
		tempRotate = false;
		grannyHearObject = false;
		StartCoroutine(resetLockedDoorSee());
		Anim()["Walk"].speed = walkAnimSpeed;
		navComponent.SetDestination(target.position);
		navComponent.speed = walkSpeed;
		waypointWaitTime = false;
		safeTimer = 0f;
		PickNav(number, false);
	}

	public virtual IEnumerator cleaning()
	{
		yield return new WaitForSeconds(4f);
		StartCoroutine(gameController.GetComponent<furnitureControlls>().cleanUp());
	}

	public virtual IEnumerator resetLockedDoorSee()
	{
		yield return new WaitForSeconds(0.5f);
		stopSeeLockedDoor = false;
	}
}
