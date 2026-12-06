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

// Ported from Annotated-Pseudocode/openCloseWindow.c (Granny: Chapter Two, IL2CPP x64).
public partial class openCloseWindow
{
	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (GetComponent<Animation>().IsPlaying("windowOpenClose"))
		{
			WindowMoving = true;
			StartCoroutine(timerDooropenClose());
		}
	}

	public virtual IEnumerator timerDooropenClose()
	{
		yield return new WaitForSeconds(1.7f);
		WindowMoving = false;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (!WindowMoving)
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), false);
		}
		else if (other.gameObject.tag == "Player")
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), true);
		}
	}
}
