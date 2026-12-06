using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/teddyFalls.c (Granny: Chapter Two, IL2CPP x64).
public partial class teddyFalls
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		objectResetPos = GameObject.Find("ObjectResetPoint").transform;
		if ((bool)GameObject.Find("Player"))
		{
			player = GameObject.Find("Player").transform;
			Physics.IgnoreCollision(ParentObject.GetComponent<Collider>(), player.GetComponent<CharacterController>(), true);
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			Physics.IgnoreCollision(ParentObject.GetComponent<Collider>(), other.GetComponent<CharacterController>(), true);
		}
		else if (other.gameObject.tag == "resetfloor")
		{
			ParentObject.transform.position = objectResetPos.position;
		}
	}
}
