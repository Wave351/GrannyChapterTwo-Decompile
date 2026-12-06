using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class SecurityCamSee : MonoBehaviour
{
	public GameObject Granpa;
	public GameObject gameController;
	public Transform myTransform;
	public Camera cam;
	public Transform target;
	public float seeRange;
	public Renderer lamp;
	public bool seePlayer;
	public bool camStart;
	public GameObject camAnim;
	public GameObject noiceObject;
	public GameObject camScreen;
	public GameObject camController;
	public AudioClip pipLjud;
	public AudioClip varningLjud;
}
