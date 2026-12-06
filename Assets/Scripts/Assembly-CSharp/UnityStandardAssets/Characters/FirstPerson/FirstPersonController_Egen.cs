using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityStandardAssets.Utility;

namespace UnityStandardAssets.Characters.FirstPerson
{
	[RequireComponent(typeof(CharacterController))]
	[RequireComponent(typeof(AudioSource))]
	public partial class FirstPersonController_Egen : MonoBehaviour
	{
		public LayerMask layerMask;
		[SerializeField]
		private bool m_IsWalking;
		[SerializeField]
		public float m_WalkSpeed;
		[SerializeField]
		private float m_RunSpeed;
		[SerializeField]
		[Range(0f, 1f)]
		private float m_RunstepLenghten;
		[SerializeField]
		private float m_JumpSpeed;
		[SerializeField]
		private float m_StickToGroundForce;
		[SerializeField]
		private float m_GravityMultiplier;
		[SerializeField]
		private MouseLook m_MouseLook;
		[SerializeField]
		private bool m_UseFovKick;
		[SerializeField]
		private FOVKick m_FovKick;
		[SerializeField]
		private bool m_UseHeadBob;
		[SerializeField]
		private CurveControlledBob m_HeadBob;
		[SerializeField]
		private LerpControlledBob m_JumpBob;
		[SerializeField]
		private float m_StepInterval;
		[SerializeField]
		private AudioClip[] m_FootstepSounds;
		[SerializeField]
		private AudioClip m_JumpSound;
		[SerializeField]
		private AudioClip m_LandSound;
		public Transform m_Camera;
		private bool m_Jump;
		private float m_YRotation;
		private Vector2 m_Input;
		private Vector3 m_MoveDir;
		private CharacterController character;
		private CollisionFlags m_CollisionFlags;
		private bool m_PreviouslyGrounded;
		private Vector3 m_OriginalCameraPosition;
		private float m_StepCycle;
		private float m_NextStep;
		private bool m_Jumping;
		private AudioSource m_AudioSource;
		public float gravity;
		public GameObject checkGround;
		public GameObject CheckNoStand;
		public GameObject footstepScriptHolder;
		public bool day3;
		public bool day4;
		public bool playerCrouch;
		public bool playerInBeartrap;
		public GameObject headBobAnimHolder;
		public GameObject crouchButtonScript;
		public bool playerCaught;
		public bool playerEscape;
		public GameObject doorScriptHolder;
		public bool fallTimerStarted;
		public float timeInAir;
		public GameObject soundHolder;
		public GameObject granny;
		public GameObject Player;
		public bool PlayerIsGrounded;
		public GameObject FallsoundHolder;
		private Vector3 velocity;
		public GameObject inGameOptionMenu;
		public bool menuEnabled;
		public float mouseSens;
		public int startingPitch;
		public object audio;
		public bool playerclimbing;
		public float climbingSpeed;
		public GameObject climbtrigger;
		public GameObject eyeToLadder;
		public bool movingForward;
		public bool seeLadder;
		public GameObject outsideSoundHolder;
		public GameObject outsideTakSoundHolder;
		public GameObject backgroundSoundHolder;
		public GameObject kloakSoundHolder;
		public GameObject vindSoundHolder;
		public GameObject climbLadderSound;
		public bool PlayerIsFalling;
		public bool playerRestart;
		public bool tempGravity;
		public bool NotStand;
		public float fallHurtBad;
		public float fallDead;
		public GameObject playerLandAnim;
		public bool playerLandHard;
		public GameObject landHardSound;
		public bool landSoundPlayed;
		public bool resetSwipeToZero;
		public bool fallTwoTimes;
		public bool ragdollIsHere;
		public Transform playerRagdoll;
		public GameObject playerRagdollSP;
		public GameObject GrannyHuntMusicHolderNightmare;
		public GameObject GrannyHuntMusicHolder;
		public GameObject mainCam;
		public GameObject startButtonBoat;
		public GameObject playerFlashlight;
}
}
