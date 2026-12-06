using System;
using UnityEngine;

[Serializable]
public partial class ShootArrow : MonoBehaviour
{
	public GameObject player;
	public GameObject SeeRay;
	public Rigidbody arrow;
	public Transform bulletSpawn;
	public bool shooting;
	public GameObject laddad;
	public GameObject shootButton;
	public GameObject pickUpHolder;
	public GameObject Arrow;
	public GameObject soundHolder;
	public Vector3 velocity;
}
