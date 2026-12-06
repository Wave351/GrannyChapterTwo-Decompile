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

// Ported from Annotated-Pseudocode/manikinMove.c (Granny: Chapter Two, IL2CPP x64).
public partial class manikinMove
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public manikinMove()
	{
		damping = 2;
	}

	public virtual void Start()
	{
		player = GameObject.Find("Player").transform;
		soundHolder = GameObject.Find("SoundEffects");
		gameController = GameObject.Find("GameController");
	}

	public virtual void Update()
	{
		if (startStopMoving)
		{
			Vector3 forward = player.position - base.transform.position;
			forward.y = 0f;
			Quaternion b = Quaternion.LookRotation(forward);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, b, Time.deltaTime * (float)damping);
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			startStopMoving = true;
			if (!soundPlayed)
			{
				soundPlayed = true;
				((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).manakinLook();
			}
			StartCoroutine(Timer());
		}
	}

	public virtual IEnumerator Timer()
	{
		yield return new WaitForSeconds(5f);
		startStopMoving = false;
		yield return new WaitForSeconds(30f);
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
