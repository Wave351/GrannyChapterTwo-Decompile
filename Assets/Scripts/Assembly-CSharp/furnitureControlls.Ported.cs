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

// Ported from Annotated-Pseudocode/furnitureControlls.c (Granny: Chapter Two, IL2CPP x64).
public partial class furnitureControlls
{
	// Chapter Two: in Practice (DiffData 4) or Grandpa-only (grannygrampsboth 2), every 120 s puts the knock-over
	// furniture back at its *Pos transform (boards made kinematic again). christmasTree/christmasTreePos are unused.

	public virtual void Start()
	{
		diffData = PlayerPrefs.GetInt("DiffData");
		grannyGrampsBoth = PlayerPrefs.GetInt("grannygrampsboth");
	}

	private void Update()
	{
		if (diffData != 4 && grannyGrampsBoth != 2)
		{
			cleanUpTimer = 0f;
			return;
		}
		cleanUpTimer += Time.deltaTime;
		if (cleanUpTimer >= 120f)
		{
			cleanUpTimer = 0f;
			StartCoroutine(cleanUp());
		}
	}

	public virtual IEnumerator cleanUp()
	{
		yield return new WaitForSeconds(0.1f);
		TavlaTrappRoom.GetComponent<Rigidbody>().isKinematic = true;
		putBack(TavlaTrappRoom, TavlaTrappRoomPos);
		TavlaTrappa.GetComponent<Rigidbody>().isKinematic = true;
		putBack(TavlaTrappa, TavlaTrappaPos);
		putBack(LitetBordPianoRoom, LitetBordPianoRoomPos);
		TavlaToa.GetComponent<Rigidbody>().isKinematic = true;
		putBack(TavlaToa, TavlaToaPos);
		TavlaTVroom.GetComponent<Rigidbody>().isKinematic = true;
		putBack(TavlaTVroom, TavlaTVroomPos);
		putBack(LampaTVroom, LampaTVroomPos);
		putBack(Galge, GalgePos);
		putBack(Galge2, Galge2Pos);
		TavlaPL2.GetComponent<Rigidbody>().isKinematic = true;
		putBack(TavlaPL2, TavlaPL2Pos);
		putBack(LampaMatsal, LampaMatsalPos);
		putBack(LitetBordMatsal, LitetBordMatsalPos);
	}

	// The original inlines this for each object.
	private static void putBack(GameObject obj, Transform pos)
	{
		obj.transform.position = pos.transform.position;
		obj.transform.rotation = pos.transform.rotation;
	}
}
