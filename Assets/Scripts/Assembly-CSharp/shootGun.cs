using System;
using UnityEngine;

[Serializable]
public partial class shootGun : MonoBehaviour
{
	public GameObject gameController;
	public GameObject SeeRay1;
	public GameObject Granny;
	public GameObject Granpa;
	public GameObject Baby;
	public GameObject player;
	public GameObject playerShootAnim;
	public bool shooting;
	public GameObject shootButton;
	public int power;
	public GameObject ammoCheckHolder;
	public GameObject shotgunAnim;
	public GameObject soundHolder;
	public Transform grannyHearSound;
	public GameObject noiceDP;
	public Vector3 velocity;
	public float shootTimer;
	public bool readyToShoot;
	public bool readyToShootAgain;
	public bool shootingOnGascan;
	public GameObject GranpaSoffa;
	public Transform grannyForceRagdoll;
	public GameObject grannyGoneNormalText1;
	public GameObject grannyGoneEasyText1;
	public GameObject grannyGoneHardText1;
	public GameObject grannyGoneExtremeText1;
	public GameObject grannyGoneEasyShotText;
	public GameObject grannyGoneNormalShotText;
	public GameObject grannyGoneHardShotText;
	public GameObject grannyGoneExtremeShotText;
	public GameObject burVindOpen;
	public GameObject monsterSoundWater;
}
