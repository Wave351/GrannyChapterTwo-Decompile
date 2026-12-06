using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/stopGranny.c (Granny: Chapter Two, IL2CPP x64).
public partial class stopGranny
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "granny")
		{
			if (GameObject.Find("PlankaVind") != null)
			{
				((Rigidbody)planka1.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
				planka1.GetComponent<Collider>().gameObject.tag = "plankawalk";
				GetComponent<AudioSource>().PlayOneShot(taBortPlanka);
			}
			if (GameObject.Find("PlankaVind2") != null)
			{
				((Rigidbody)planka2.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
				planka2.GetComponent<Collider>().gameObject.tag = "plankawalk";
				GetComponent<AudioSource>().PlayOneShot(taBortPlanka);
			}
			if (GameObject.Find("PlankaVind3") != null)
			{
				((Rigidbody)planka3.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
				planka3.GetComponent<Collider>().gameObject.tag = "plankawalk";
				GetComponent<AudioSource>().PlayOneShot(taBortPlanka);
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
