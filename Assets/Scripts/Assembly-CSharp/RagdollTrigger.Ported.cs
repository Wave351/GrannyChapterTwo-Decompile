using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/RagdollTrigger.c (Granny: Chapter Two, IL2CPP x64).
public partial class RagdollTrigger
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "golv")
		{
			GetComponent<AudioSource>().PlayOneShot(bodyFall);
		}
		if (other.gameObject.tag == "grus")
		{
			GetComponent<AudioSource>().PlayOneShot(bodyFallGrus);
		}
		if (other.gameObject.tag == "water")
		{
			GetComponent<AudioSource>().PlayOneShot(waterSplash);
		}
		if (other.gameObject.tag == "Player")
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), true);
		}
	}
}
