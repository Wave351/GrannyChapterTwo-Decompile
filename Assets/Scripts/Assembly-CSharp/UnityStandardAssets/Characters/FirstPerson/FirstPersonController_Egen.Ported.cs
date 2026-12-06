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
using UnityStandardAssets.Utility;
using UnityStandardAssets.CrossPlatformInput;

// Ported from Annotated-Pseudocode/FirstPersonController_Egen.c (Granny: Chapter Two, IL2CPP x64).
namespace UnityStandardAssets.Characters.FirstPerson
{
	public partial class FirstPersonController_Egen
	{
		// Chapter Two player controller. Differs from 1.2: the look is re-initialised every frame (RotateView/Update lock
		// the body's pitch and roll to 0), C crouches only when NotStand is clear, F climbs a ladder, Escape is ignored
		// while escaping. FixedUpdate handles the temporary gravity, fall damage (timeInAir between fallHurtBad and
		// fallDead: hard landing with 3.51 s recovery; above fallDead: death ragdoll; between 0.1 s and fallHurtBad: soft
		// landing), and a ceiling SphereCast that sets NotStand while crouched under something lower than 2.95 m.
		// Footstep surface tags also switch the ambient sound holders.

		public FirstPersonController_Egen()
		{
			m_FovKick = new FOVKick();
			m_HeadBob = new CurveControlledBob();
			m_JumpBob = new LerpControlledBob();
			m_MoveDir = Vector3.zero;
			gravity = 20f;
		}

		private void Start()
		{
			layerMask = ~(int)layerMask;
			character = GetComponent<CharacterController>();
			m_OriginalCameraPosition = m_Camera.transform.localPosition;
			m_StepCycle = 0f;
			m_NextStep = 0f;
			m_Jumping = false;
			m_AudioSource = GetComponent<AudioSource>();
			m_MouseLook.Init(base.transform, m_Camera.transform);
			footstepScriptHolder = GameObject.Find("Main Camera");
			timeInAir = 0f;
		}

		private void Update()
		{
			if (!playerCaught && !playerLandHard && !menuEnabled)
			{
				base.transform.localEulerAngles = new Vector3(0f, base.transform.localEulerAngles.y, 0f);
				m_MouseLook.Init(base.transform, m_Camera.transform);
				m_MouseLook.LookRotation(base.transform, m_Camera.transform);
			}
			if (!m_PreviouslyGrounded && character.isGrounded)
			{
				StartCoroutine(m_JumpBob.DoBobCycle());
				m_Jumping = false;
			}
			m_PreviouslyGrounded = character.isGrounded;
			if (playerCaught)
			{
				return;
			}
			if (!menuEnabled)
			{
				if (Input.GetKeyDown(KeyCode.C) && !NotStand)
				{
					((playerCrawl)crouchButtonScript.GetComponent(typeof(playerCrawl))).crouching();
				}
				if (Input.GetKeyDown(KeyCode.F) && playerclimbing)
				{
					((PlayerclimbLadder)Player.GetComponent(typeof(PlayerclimbLadder))).climbButtonPressed();
				}
			}
			if (Input.GetKeyDown(KeyCode.Escape) && !playerEscape && !menuEnabled)
			{
				inGameOptionMenu.SetActive(true);
				Time.timeScale = 0f;
				Cursor.visible = true;
				Screen.lockCursor = false;
				menuEnabled = true;
			}
		}

		private void PlayLandingSound()
		{
			m_AudioSource.resource = m_LandSound;
			m_AudioSource.Play();
			m_NextStep = m_StepCycle + 0.5f;
		}

		private void FixedUpdate()
		{
			if (playerRestart && !playerCaught)
			{
				playerRestart = false;
			}
			if (tempGravity)
			{
				velocity.y += gravity * Physics.gravity.y * Time.deltaTime;
				PlayerIsGrounded = false;
			}
			if (playerCaught)
			{
				return;
			}
			float speed;
			GetInput(out speed);
			Vector3 desiredMove = base.transform.forward * m_Input.y + base.transform.right * m_Input.x;
			RaycastHit hitInfo;
			Physics.SphereCast(base.transform.position, character.radius, Vector3.down, out hitInfo, character.height * 0.5f, -1, QueryTriggerInteraction.Ignore);
			desiredMove = Vector3.ProjectOnPlane(desiredMove, hitInfo.normal).normalized;
			m_MoveDir.x = desiredMove.x * speed;
			m_MoveDir.z = desiredMove.z * speed;
			if (PlayerPrefs.GetFloat("MouseSens") == 0f)
			{
				m_MouseLook.XSensitivity = 2f;
				m_MouseLook.YSensitivity = 2f;
			}
			else
			{
				m_MouseLook.XSensitivity = PlayerPrefs.GetFloat("MouseSens");
				m_MouseLook.YSensitivity = PlayerPrefs.GetFloat("MouseSens");
			}
			if (!PlayerIsGrounded)
			{
				m_MoveDir += Physics.gravity * m_GravityMultiplier * Time.fixedDeltaTime;
				PlayerIsGrounded = false;
			}
			if (!character.isGrounded)
			{
				PlayerIsGrounded = false;
				timeInAir += Time.deltaTime;
				if (timeInAir > 0.2f && !playerCaught)
				{
					((playerFallingSound)FallsoundHolder.GetComponent(typeof(playerFallingSound))).playerFalling();
				}
			}
			else if (!PlayerIsGrounded)
			{
				PlayerIsGrounded = true;
				PlayerIsFalling = false;
				velocity = Vector3.zero;
				m_MoveDir.y = -m_StickToGroundForce;
				if (timeInAir > fallHurtBad && timeInAir < fallDead)
				{
					timeInAir = 0f;
					fallTimerStarted = false;
					m_WalkSpeed = 0f;
					character.enabled = false;
					((playerCrawl)crouchButtonScript.GetComponent(typeof(playerCrawl))).standUp();
					playerLandAnim.GetComponent<Animation>().CrossFade("playerLandBad");
					playerLandHard = true;
					landHardSound.SetActive(true);
					landSoundPlayed = false;
					resetSwipeToZero = true;
					resetPlayerMovement();
					StartCoroutine(afterPlayerFallHurt());
					((playerFallingSound)FallsoundHolder.GetComponent(typeof(playerFallingSound))).playerFallingNot();
				}
				if (timeInAir > fallDead)
				{
					PlayerLandBad();
					((playerFallingSound)FallsoundHolder.GetComponent(typeof(playerFallingSound))).playerFallingNot();
				}
				if (timeInAir > 0.1f && timeInAir < fallHurtBad)
				{
					if (!playerCrouch)
					{
						footstepScriptHolder.GetComponent<Animation>().Stop("walk");
						footstepScriptHolder.GetComponent<Animation>().CrossFade("idle");
						m_WalkSpeed = 6f;
						((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).playerLandJumpSound();
						landSoundPlayed = false;
					}
					else
					{
						((playerCrawl)crouchButtonScript.GetComponent(typeof(playerCrawl))).standUp();
						footstepScriptHolder.GetComponent<Animation>().Stop("walk");
						footstepScriptHolder.GetComponent<Animation>().CrossFade("idle");
						m_WalkSpeed = 6f;
						landSoundPlayed = false;
						((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).playerLandJumpSound();
					}
					((playerFallingSound)FallsoundHolder.GetComponent(typeof(playerFallingSound))).playerFallingNot();
				}
				timeInAir = 0f;
				((playerFallingSound)FallsoundHolder.GetComponent(typeof(playerFallingSound))).playerFallingNot();
			}
			if (m_IsWalking)
			{
				// Ceiling check: radius height/5 straight up from the controller's centre.
				RaycastHit ceiling;
				if (Physics.SphereCast(base.transform.position + character.center, character.height / 5f, base.transform.TransformDirection(Vector3.up), out ceiling, float.PositiveInfinity, layerMask, QueryTriggerInteraction.UseGlobal))
				{
					if ((double)ceiling.distance < 2.95 && playerCrouch)
					{
						NotStand = true;
					}
					else if (!playerLandHard)
					{
						NotStand = false;
					}
				}
			}
			m_CollisionFlags = character.Move(m_MoveDir * Time.fixedDeltaTime);
			ProgressStepCycle(speed);
			UpdateCameraPosition(speed);
			m_MouseLook.UpdateCursorLock();
		}

		private void PlayJumpSound()
		{
			m_AudioSource.resource = m_JumpSound;
			m_AudioSource.Play();
		}

		private void ProgressStepCycle(float speed)
		{
			Footsteps footsteps;
			if (character.velocity.sqrMagnitude > 0f && (m_Input.x != 0f || m_Input.y != 0f))
			{
				m_StepCycle += (character.velocity.magnitude + speed * (m_IsWalking ? 1f : m_RunstepLenghten)) * Time.fixedDeltaTime;
				((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).isWalking = true;
				((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).walk();
				((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).playerCrouching = playerCrouch;
				m_IsWalking = true;
				if (PlayerIsGrounded)
				{
					timeInAir = 0f;
				}
			}
			else
			{
				((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).isWalking = false;
				((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).stopwalk();
				footstepScriptHolder.GetComponent<Animation>().Stop("walk");
				footstepScriptHolder.GetComponent<Animation>().CrossFade("idle");
				m_IsWalking = false;
			}
			if (!(m_StepCycle > m_NextStep))
			{
				return;
			}
			m_NextStep = m_StepCycle + m_StepInterval;
			RaycastHit hitInfo;
			if (!Physics.Raycast(checkGround.transform.position, new Vector3(0f, -1f, 0f), out hitInfo, 5f, layerMask, QueryTriggerInteraction.UseGlobal))
			{
				return;
			}
			if (hitInfo.collider.gameObject.tag == "concrete")
			{
				footsteps = (Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps));
				footsteps.walkConcrete = true;
				footsteps.walkMatta = false;
				footsteps.walkWater = false;
				Sound(backgroundSoundHolder).fadeDown = true;
				Sound(kloakSoundHolder).fadeUp = true;
				startButtonBoat.SetActive(false);
			}
			if (hitInfo.collider.gameObject.tag == "golv")
			{
				footsteps = (Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps));
				footsteps.walkConcrete = true;
				footsteps.walkMatta = false;
				footsteps.walkWater = false;
				Sound(outsideSoundHolder).fadeDown = true;
				Sound(outsideSoundHolder).fadeUp = false;
				Sound(backgroundSoundHolder).fadeUp = true;
				Sound(kloakSoundHolder).fadeDown = true;
				Sound(kloakSoundHolder).fadeUp = false;
				Sound(vindSoundHolder).fadeDown = true;
				Sound(vindSoundHolder).fadeUp = false;
				climbLadderSound.SetActive(false);
			}
			if (hitInfo.collider.gameObject.tag == "matta")
			{
				footsteps = (Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps));
				footsteps.walkMatta = true;
				footsteps.walkConcrete = false;
				footsteps.walkWater = false;
			}
			if (hitInfo.collider.gameObject.tag == "balkong")
			{
				Sound(backgroundSoundHolder).fadeDown = true;
				Sound(outsideSoundHolder).fadeUp = true;
				Sound(vindSoundHolder).fadeDown = true;
				Sound(vindSoundHolder).fadeUp = false;
				footsteps = (Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps));
				footsteps.walkWater = false;
				footsteps.walkConcrete = true;
				footsteps.walkMatta = false;
			}
			if (hitInfo.collider.gameObject.tag == "golvVind")
			{
				Sound(backgroundSoundHolder).fadeDown = true;
				Sound(vindSoundHolder).fadeUp = true;
				Sound(outsideTakSoundHolder).fadeDown = true;
				Sound(outsideTakSoundHolder).fadeUp = false;
				climbLadderSound.SetActive(false);
			}
			if (hitInfo.collider.gameObject.tag == "outsideTak")
			{
				Sound(backgroundSoundHolder).fadeDown = true;
				Sound(outsideTakSoundHolder).fadeUp = true;
				Sound(vindSoundHolder).fadeDown = true;
				Sound(vindSoundHolder).fadeUp = false;
				footsteps = (Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps));
				footsteps.walkWater = false;
				footsteps.walkConcrete = true;
				footsteps.walkMatta = false;
			}
			if (hitInfo.collider.gameObject.tag == "objectresetfloor")
			{
				footsteps = (Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps));
				footsteps.walkWater = true;
				footsteps.walkConcrete = false;
				footsteps.walkMatta = false;
			}
		}

		private static backgroundSound Sound(GameObject holder)
		{
			return (backgroundSound)holder.GetComponent(typeof(backgroundSound));
		}

		private void PlayFootStepAudio()
		{
			if (character.isGrounded)
			{
				int num = UnityEngine.Random.Range(1, m_FootstepSounds.Length);
				m_AudioSource.resource = m_FootstepSounds[num];
				m_AudioSource.PlayOneShot(m_AudioSource.clip);
				m_FootstepSounds[num] = m_FootstepSounds[0];
				m_FootstepSounds[0] = m_AudioSource.clip;
			}
		}

		private void UpdateCameraPosition(float speed)
		{
			if (!m_UseHeadBob)
			{
				return;
			}
			Vector3 localPosition;
			if (character.velocity.magnitude > 0f && character.isGrounded)
			{
				m_Camera.transform.localPosition = m_HeadBob.DoHeadBob(character.velocity.magnitude + speed * (m_IsWalking ? 1f : m_RunstepLenghten));
				localPosition = m_Camera.transform.localPosition;
				localPosition.y = m_Camera.transform.localPosition.y - m_JumpBob.Offset();
			}
			else
			{
				localPosition = m_Camera.transform.localPosition;
				localPosition.y = m_OriginalCameraPosition.y - m_JumpBob.Offset();
			}
			m_Camera.transform.localPosition = localPosition;
		}

		private void GetInput(out float speed)
		{
			float horizontal = CrossPlatformInputManager.GetAxis("Horizontal");
			float vertical = CrossPlatformInputManager.GetAxis("Vertical");
			bool wasWalking = m_IsWalking;
			m_IsWalking = !Input.GetKey(KeyCode.LeftShift);
			speed = m_WalkSpeed;
			m_Input = new Vector2(horizontal, vertical);
			if (m_Input.sqrMagnitude > 1f)
			{
				m_Input.Normalize();
			}
			if (m_IsWalking != wasWalking && m_UseFovKick && character.velocity.sqrMagnitude > 0f)
			{
				StopAllCoroutines();
				StartCoroutine((!m_IsWalking) ? m_FovKick.FOVKickUp() : m_FovKick.FOVKickDown());
			}
		}

		public void RotateView()
		{
			if (!playerCaught && !playerLandHard && !menuEnabled)
			{
				base.transform.localEulerAngles = new Vector3(0f, base.transform.localEulerAngles.y, 0f);
				m_MouseLook.Init(base.transform, m_Camera.transform);
				m_MouseLook.LookRotation(base.transform, m_Camera.transform);
			}
		}

		public virtual IEnumerator playerFalling()
		{
			if (!PlayerIsFalling)
			{
				PlayerIsFalling = true;
				yield return new WaitForSeconds(0.2f);
			}
		}

		public virtual IEnumerator afterPlayerFallHurt()
		{
			yield return new WaitForSeconds(3.51f);
			if (playerCaught)
			{
				yield break;
			}
			resetPlayerMovement();
			playerLandHard = false;
			resetSwipeToZero = false;
			character.enabled = true;
			m_WalkSpeed = 6f;
			landHardSound.SetActive(false);
			if (!fallTwoTimes)
			{
				day3 = true;
				((Footsteps)headBobAnimHolder.GetComponent(typeof(Footsteps))).day3 = true;
				fallTwoTimes = true;
			}
			else
			{
				day3 = false;
				day4 = true;
				((Footsteps)headBobAnimHolder.GetComponent(typeof(Footsteps))).day3 = false;
				((Footsteps)headBobAnimHolder.GetComponent(typeof(Footsteps))).day4 = true;
			}
		}

		public void PlayerLandBad()
		{
			playerCaught = true;
			SpawnRagdoll();
			// Both branches use GrannyHuntMusicHolder in the original (the Nightmare holder is not used here).
			fadeUpDownGrannyHunt hunt = (fadeUpDownGrannyHunt)GrannyHuntMusicHolder.GetComponent(typeof(fadeUpDownGrannyHunt));
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				hunt.grannySmackPlayer = true;
			}
			else
			{
				hunt.grannySmackPlayer = true;
			}
			((fadeUpDownGrannyHunt)GrannyHuntMusicHolder.GetComponent(typeof(fadeUpDownGrannyHunt))).playerCaught = true;
			footstepScriptHolder.SetActive(false);
			((global::playerCaught)Player.GetComponent(typeof(global::playerCaught))).playerFallDead = true;
		}

		public void PlayerGetsCaught()
		{
			playerCaught = true;
			SpawnRagdoll();
			footstepScriptHolder.SetActive(false);
		}

		private void SpawnRagdoll()
		{
			if (!ragdollIsHere)
			{
				playerFlashlight.SetActive(false);
				ragdollIsHere = true;
				UnityEngine.Object.Instantiate(playerRagdoll, playerRagdollSP.transform.position, playerRagdollSP.transform.rotation);
			}
		}

		public void resetPlayerMovement()
		{
			fallTimerStarted = false;
			timeInAir = 0f;
			velocity = Vector3.zero;
		}

		public void resetMouse()
		{
			m_MouseLook.Init(base.transform, m_Camera.transform);
		}

		// Folded with resetMouse in the original (same RVA).
		public void disableMouse()
		{
			m_MouseLook.Init(base.transform, m_Camera.transform);
		}

		public void enableMouse()
		{
			mainCam.transform.localEulerAngles = new Vector3(mainCam.transform.localEulerAngles.x, 0f, 0f);
		}
	}
}
