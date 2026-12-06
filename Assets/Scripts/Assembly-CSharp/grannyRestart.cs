using System;
using UnityEngine;

[Serializable]
public partial class grannyRestart : MonoBehaviour
{
	public GameObject Granny;
	public GameObject GrannyBody;
	public GameObject GrannyEyeLock;
	public Transform GrannyStartPos1;
	public Transform GrannyStartPos2;
	public Transform GrannyStartPos3;
	public Transform GrannyStartPos4;
	public float timerCount;
	public bool startTimer;
	public bool startTimer2;
	public float RandomNR;
	public bool playerDead;
	public bool playerOnFirstFloor;
	public bool playerOnSecondFloor;
	public bool playerFallDead;
}
