using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class ratBite
{
	// Ported from Annotated-Pseudocode/ratBite.c (Granny: Chapter Two, IL2CPP x64).
	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			playerAnim.gameObject.GetComponent<Animation>().Play("playerHurt");
			((playerInBeartrap)gameController.GetComponent(typeof(playerInBeartrap))).playerStuck();
			UnityEngine.Object.Instantiate(noiseobject, noiseDropPoint.position, noiseDropPoint.rotation);
			((ratController)ratController.GetComponent(typeof(ratController))).Waittimer = 100f;
			GetComponent<AudioSource>().PlayOneShot(ratNoise);
		}
		else if (other.gameObject.tag == "arrow" || other.gameObject.tag == "granny")
		{
			((ratController)ratController.GetComponent(typeof(ratController))).Waittimer = 100f;
			GetComponent<AudioSource>().PlayOneShot(ratNoise2);
		}
	}
}
