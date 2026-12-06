using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class explodeTrigger : MonoBehaviour
{
	public GameObject Granny;
	public GameObject Granpa;
	public GameObject Baby;
	public GameObject Player;
	public GameObject gameController;
	public AudioClip Monsterscream;
	public bool grannyHit;
	public GameObject shotGunHolder;
	public GameObject soundTrigger;
}
