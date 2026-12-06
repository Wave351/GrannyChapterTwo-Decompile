using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/spiderSoundEffects.c (Granny: Chapter Two, IL2CPP x64).
public partial class spiderSoundEffects
{
	// Chapter Two plays each clip at the spider's position (AudioSource.PlayClipAtPoint).
	public virtual void Start()
	{
	}

	public virtual void spiderSeePlayer()
	{
		AudioSource.PlayClipAtPoint(spiderSee, base.transform.position);
	}

	public virtual void spiderAttackPlayer()
	{
		AudioSource.PlayClipAtPoint(SpiderAttack, base.transform.position);
	}

	public virtual void spiderDie()
	{
		AudioSource.PlayClipAtPoint(SpiderDie, base.transform.position);
	}
}
