using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/spiderControl.c (Granny: Chapter Two, IL2CPP x64).
public partial class spiderControl
{
	// Chapter Two: a wandering spider. Walks forward at speed 3; three 0.2 m rays (forward/right/left) stop it at a wall,
	// where it idles for waitTime (2-7 s) and then turns to rotateDegrees * 90. After walkStop (2-14 s) of walking it
	// picks a new random heading. Stuck at a wall for 20 s, it jumps (up 5, forward 10). The player scares it into running.

	private void Start()
	{
		rb = GetComponent<Rigidbody>();
		spider2AnimHolder = spider2AnimHolder.gameObject.GetComponent<Animator>();
		spider2AnimHolder.Play("run");
		sound.SetActive(true);
		int heading = UnityEngine.Random.Range(5, 90);
		base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, heading, base.transform.eulerAngles.z);
		walkStop = UnityEngine.Random.Range(2, 15);
	}

	private void FixedUpdate()
	{
		base.transform.Translate(0f, 0f, Time.deltaTime * speed);
		if (seWall)
		{
			timer += Time.deltaTime;
			SeWalltimer += Time.deltaTime;
			if (SeWalltimer > 20f)
			{
				safeJump();
			}
		}
		if (timer > waitTime)
		{
			timer = 0f;
			seWall = false;
			base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, rotateDegrees * 90f, base.transform.eulerAngles.z);
			speed = 3f;
			if (!seWall)
			{
				spider2AnimHolder.Play("run");
				sound.SetActive(true);
				Walking = true;
			}
			else
			{
				spider2AnimHolder.Play("idle");
				sound.SetActive(false);
				Walking = false;
				Walktimer = 0f;
			}
		}
		RaycastHit hitInfo;
		if (Physics.Raycast(checkWallsForward.transform.position, checkWallsForward.transform.forward, out hitInfo, 0.2f) || Physics.Raycast(checkWallsRight.transform.position, checkWallsRight.transform.forward, out hitInfo, 0.2f) || Physics.Raycast(checkWallsLeft.transform.position, checkWallsLeft.transform.forward, out hitInfo, 0.2f))
		{
			if (hitInfo.collider != null)
			{
				seWall = true;
				speed = 0f;
				spider2AnimHolder.Play("idle");
				sound.SetActive(false);
				Walking = false;
				Walktimer = 0f;
				int heading = UnityEngine.Random.Range(5, 90);
				base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, heading, base.transform.eulerAngles.z);
				int wait = UnityEngine.Random.Range(2, 8);
				rotateDegrees = heading;
				waitTime = wait;
				walkStop = UnityEngine.Random.Range(2, 15);
			}
			else
			{
				seWall = false;
				speed = 3f;
				spider2AnimHolder.Play("run");
				sound.SetActive(true);
				Walking = true;
			}
		}
		if (!seWall)
		{
			spider2AnimHolder.Play("run");
			sound.SetActive(true);
			Walking = true;
		}
		else
		{
			spider2AnimHolder.Play("idle");
			sound.SetActive(false);
			Walking = false;
			Walktimer = 0f;
		}
		if (Walking)
		{
			Walktimer += Time.deltaTime;
			if (Walktimer > walkStop)
			{
				Walktimer = 0f;
				int heading = UnityEngine.Random.Range(5, 90);
				base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, heading, base.transform.eulerAngles.z);
				int wait = UnityEngine.Random.Range(2, 8);
				rotateDegrees = heading;
				waitTime = wait;
			}
		}
	}

	private void rotating()
	{
		int heading = UnityEngine.Random.Range(5, 90);
		base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, heading, base.transform.eulerAngles.z);
		int wait = UnityEngine.Random.Range(2, 8);
		rotateDegrees = heading;
		waitTime = wait;
		walkStop = UnityEngine.Random.Range(2, 15);
	}

	private void playerNear()
	{
		base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, rotateDegrees * 90f, base.transform.eulerAngles.z);
		speed = 3f;
		seWall = false;
		spider2AnimHolder.Play("run");
		sound.SetActive(true);
		Walktimer = 0f;
		Walking = true;
	}

	private void safeJump()
	{
		GetComponent<Rigidbody>().linearVelocity += Vector3.up * 5f;
		GetComponent<Rigidbody>().linearVelocity += Vector3.forward * 10f;
		SeWalltimer = 0f;
		base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, rotateDegrees * 90f, base.transform.eulerAngles.z);
		base.transform.eulerAngles = new Vector3(0f, base.transform.eulerAngles.y, 0f);
		speed = 3f;
		seWall = false;
		spider2AnimHolder.Play("run");
		sound.SetActive(true);
		Walktimer = 0f;
		Walking = true;
		sound2.SetActive(true);
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, rotateDegrees * 90f, base.transform.eulerAngles.z);
			speed = 3f;
			seWall = false;
			spider2AnimHolder.Play("run");
			sound.SetActive(true);
			Walktimer = 0f;
			Walking = true;
		}
		if (other.gameObject.tag == "golv" || other.gameObject.tag == "balkong")
		{
			base.transform.eulerAngles = new Vector3(0f, base.transform.eulerAngles.y, 0f);
		}
		if (other.gameObject.tag == "resetfloor" || other.gameObject.tag == "objectresetfloor")
		{
			base.transform.position = objectResetPos.position;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "golv" || other.gameObject.tag == "balkong" || other.gameObject.tag == "concrete")
		{
			base.transform.eulerAngles = new Vector3(0f, base.transform.eulerAngles.y, 0f);
		}
	}
}
