using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/Footsteps.c (Granny: Chapter Two, IL2CPP x64).
public partial class Footsteps
{
	// Chapter Two: concrete (sticky clips in nightmare mode), mat and water footsteps; head bob picks
	// HeadBobAnimation2 on day 3 and HeadBobAnimation3 on day 4, but only when limping is on (limpingOnOff 0).
	// No playerDie field any more; only "playerHurt" blocks the bob.

	public Footsteps()
	{
		isWalking = true;
	}

	public virtual void step()
	{
		if (!isWalking)
		{
			return;
		}
		AudioClip[] clips;
		if ((!walkMatta && !walkWater) || walkConcrete)
		{
			clips = (PlayerPrefs.GetInt("NightMareOnOff") == 1) ? footstepConcreteSticky : footstepConcrete;
		}
		else if (walkMatta)
		{
			clips = footstepMatta;
		}
		else if (walkWater)
		{
			clips = footstepWater;
		}
		else
		{
			return;
		}
		int num = UnityEngine.Random.Range(0, clips.Length);
		GetComponent<AudioSource>().PlayOneShot(clips[num]);
	}

	public virtual void walk()
	{
		Animation anim = headBob.GetComponent<Animation>();
		if (anim.IsPlaying("playerHurt"))
		{
			return;
		}
		string clip;
		if (!isWalking)
		{
			clip = day3 ? "HeadBobAnimation2" : (day4 ? "HeadBobAnimation3" : "HeadBobAnimation");
			headBob.GetComponent<Animation>().Stop(clip);
		}
		else
		{
			if (day3 && PlayerPrefs.GetInt("limpingOnOff") == 0)
			{
				clip = "HeadBobAnimation2";
			}
			else if (day4 && PlayerPrefs.GetInt("limpingOnOff") == 0)
			{
				clip = "HeadBobAnimation3";
			}
			else
			{
				clip = "HeadBobAnimation";
			}
			headBob.GetComponent<Animation>().Play(clip);
		}
		headBob.GetComponent<Animation>()[clip].speed = playerCrouching ? 0.6f : 1f;
	}

	public virtual void stopwalk()
	{
		GetComponent<AudioSource>().Stop();
		if (day3)
		{
			headBob.GetComponent<Animation>().Stop("HeadBobAnimation2");
		}
		else if (day4)
		{
			headBob.GetComponent<Animation>().Stop("HeadBobAnimation3");
		}
		else
		{
			headBob.GetComponent<Animation>().Stop("HeadBobAnimation");
		}
	}
}
