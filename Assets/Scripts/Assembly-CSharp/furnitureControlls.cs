using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class furnitureControlls : MonoBehaviour
{
	public GameObject gameController;
	public GameObject TavlaTrappRoom;
	public Transform TavlaTrappRoomPos;
	public GameObject TavlaTrappa;
	public Transform TavlaTrappaPos;
	public GameObject LitetBordPianoRoom;
	public Transform LitetBordPianoRoomPos;
	public GameObject TavlaToa;
	public Transform TavlaToaPos;
	public GameObject TavlaTVroom;
	public Transform TavlaTVroomPos;
	public GameObject LampaTVroom;
	public Transform LampaTVroomPos;
	public GameObject Galge;
	public Transform GalgePos;
	public GameObject Galge2;
	public Transform Galge2Pos;
	public GameObject TavlaPL2;
	public Transform TavlaPL2Pos;
	public GameObject LampaMatsal;
	public Transform LampaMatsalPos;
	public GameObject LitetBordMatsal;
	public Transform LitetBordMatsalPos;
	public GameObject christmasTree;
	public Transform christmasTreePos;
	private float cleanUpTimer;
	private int diffData;
	private int grannyGrampsBoth;
}
