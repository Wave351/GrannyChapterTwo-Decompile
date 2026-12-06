using System;
using UnityEngine;

[Serializable]
public partial class bedEyes : MonoBehaviour
{
	public bool lookAtGranny;
	public bool lookAtGranpa;
	public Transform granny;
	public Transform granpa;
	public float speed;
	public MonoBehaviour playerStopscript;
	public GameObject playerStop;
}
