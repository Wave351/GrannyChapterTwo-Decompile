using UnityEngine;

public partial class GunShoot : MonoBehaviour
{
	public float fireRate;
	public float weaponRange;
	public Transform gunEnd;
	public ParticleSystem muzzleFlash;
	public ParticleSystem cartridgeEjection;
	public GameObject metalHitEffect;
	public GameObject sandHitEffect;
	public GameObject stoneHitEffect;
	public GameObject waterLeakEffect;
	public GameObject waterLeakExtinguishEffect;
	public GameObject[] fleshHitEffects;
	public GameObject woodHitEffect;
	private float nextFire;
	private Animator anim;
	private GunAim gunAim;
}
