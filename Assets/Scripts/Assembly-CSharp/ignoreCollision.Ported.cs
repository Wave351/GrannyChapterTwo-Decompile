using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class ignoreCollision
{
	// Ported from Annotated-Pseudocode/ignoreCollision.c (Granny: Chapter Two, IL2CPP x64).
	private void Start()
	{
		player = GameObject.Find("Player");
		Physics.IgnoreCollision(player.GetComponent<Collider>(), GetComponent<Collider>());
	}
}
