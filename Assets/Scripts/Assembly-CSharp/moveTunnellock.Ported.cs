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

// Ported from Annotated-Pseudocode/moveTunnellock.c (Granny: Chapter Two, IL2CPP x64).
public partial class moveTunnellock
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !LockMoved)
		{
			LockMoved = true;
			base.gameObject.GetComponent<Animation>().Play("TunnelLock");
			GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), true);
			yield return new WaitForSeconds(20f);
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
