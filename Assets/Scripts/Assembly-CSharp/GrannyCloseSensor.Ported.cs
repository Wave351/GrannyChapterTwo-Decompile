using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/GrannyCloseSensor.c (Granny: Chapter Two, IL2CPP x64).
public partial class GrannyCloseSensor
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			granny.gameObject.GetComponent<Collider>().enabled = true;
			((EnemyEye)grannyEye.GetComponent(typeof(EnemyEye))).enabled = true;
			base.gameObject.SetActive(false);
		}
	}
}
