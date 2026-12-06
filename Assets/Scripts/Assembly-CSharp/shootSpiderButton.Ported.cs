using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/shootSpiderButton.c (Granny: Chapter Two, IL2CPP x64).
public partial class shootSpiderButton
{
	// Chapter Two: an arrow while the spider is out closes the hatch too, moves the nest and start points
	// (local positions), sets huntPlayer and clears foodTime. closeSpiderlucka leaves leaveTrigger alone in that case.

	public virtual void Start()
	{
	}

	public virtual void closeSpiderlucka()
	{
		if (buttonShot)
		{
			return;
		}
		if (!((spiderControll)spider.GetComponent(typeof(spiderControll))).spiderInNest)
		{
			if (((spiderControll)spider.GetComponent(typeof(spiderControll))).SpiderBitePlayer)
			{
				return;
			}
			closeHatchWithSpiderOut();
			spiderTrigger1.SetActive(false);
			spiderTrigger2.SetActive(false);
		}
		else
		{
			closeHatchWithSpiderInside();
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (buttonShot || !(other.gameObject.tag == "arrow"))
		{
			return;
		}
		if (!((spiderControll)spider.GetComponent(typeof(spiderControll))).spiderInNest)
		{
			if (((spiderControll)spider.GetComponent(typeof(spiderControll))).SpiderBitePlayer)
			{
				return;
			}
			closeHatchWithSpiderOut();
			spiderTrigger1.SetActive(false);
			spiderTrigger2.SetActive(false);
			leaveTrigger.SetActive(false);
		}
		else
		{
			closeHatchWithSpiderInside();
		}
	}

	// Both methods inline these blocks in the original.
	private void closeHatchWithSpiderOut()
	{
		buttonShot = true;
		luckaAnim.GetComponent<Animation>().Play("SpiderLuckaClose");
		luckaAnim.GetComponent<AudioSource>().PlayOneShot(luckaFaller);
		spiderNestpos.transform.localPosition = new Vector3(20.28f, 91.04f, -17.06f);
		spiderStartpos.transform.localPosition = new Vector3(22.68f, 90.5774f, -9.64f);
		((spiderControll)spider.GetComponent(typeof(spiderControll))).huntPlayer = true;
		((spiderControll)spider.GetComponent(typeof(spiderControll))).foodTime = false;
	}

	private void closeHatchWithSpiderInside()
	{
		buttonShot = true;
		luckaAnim.GetComponent<Animation>().Play("SpiderLuckaClose");
		luckaAnim.GetComponent<AudioSource>().PlayOneShot(luckaFaller);
		spider.SetActive(false);
		spiderTrigger1.SetActive(false);
		spiderTrigger2.SetActive(false);
		leaveTrigger.SetActive(false);
		foodPos.SetActive(false);
		spiderNestpos.SetActive(false);
		shootbutton.SetActive(false);
	}
}
