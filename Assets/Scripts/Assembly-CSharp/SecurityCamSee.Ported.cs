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

// Ported from Annotated-Pseudocode/SecurityCamSee.c (Granny: Chapter Two, IL2CPP x64).
public partial class SecurityCamSee
{
	// Chapter Two: a security camera. The lamp blinks red/black with a pip until the camera sees the player (in view,
	// unobstructed, squared distance < seeRange = 160). Seeing the player alerts the camera system (camController), sends
	// Grandpa off guard duty and shows the noise object; 4 s later everything resets and the camera turns itself off.
	// If the camera system already saw the player, the camera just turns off after 4 s.

	private void Start()
	{
		cam = GetComponent<Camera>();
		seeRange = 160f;
	}

	private void OnEnable()
	{
		StartCoroutine(LamStartBlink());
	}

	public virtual void FixedUpdate()
	{
		Vector3 viewPos = cam.WorldToViewportPoint(target.position);
		float sqrDistance = (target.position - myTransform.position).sqrMagnitude;
		RaycastHit hitInfo = default(RaycastHit);
		if (!Physics.Linecast(myTransform.position, target.position, out hitInfo) || seePlayer)
		{
			return;
		}
		if (!(hitInfo.collider.gameObject.name == target.name) || !(sqrDistance < seeRange) || !(viewPos.z > 0f) || !(viewPos.x > 0f) || !(viewPos.x < 1f) || !(viewPos.y > 0f) || !(viewPos.y < 1f))
		{
			return;
		}
		if (((global::camController)camController.GetComponent(typeof(global::camController))).CameraSeePlayer)
		{
			StartCoroutine(turnOffCamera());
			return;
		}
		seePlayer = true;
		((global::camController)camController.GetComponent(typeof(global::camController))).CameraSeePlayer = true;
		((global::camController)camController.GetComponent(typeof(global::camController))).switchButtonDown();
		noiceObject.SetActive(true);
		((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).turnOffCamSystem();
		((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).granpaGuarding = false;
		((cameraController)gameController.GetComponent(typeof(cameraController))).Guardingtimer = 0f;
		((cameraController)gameController.GetComponent(typeof(cameraController))).AllCamsOn = false;
		camAnim.gameObject.GetComponent<Animation>().Stop("SecCamAnim");
		StartCoroutine(LamStartLightRed());
	}

	public virtual IEnumerator LamStartBlink()
	{
		lamp.gameObject.GetComponent<Renderer>().material.color = new Color(1f, 0f, 0f, 1f);
		yield return new WaitForSeconds(0.5f);
		lamp.gameObject.GetComponent<Renderer>().material.color = new Color(0f, 0f, 0f, 1f);
		GetComponent<AudioSource>().PlayOneShot(pipLjud);
		yield return new WaitForSeconds(0.5f);
		if (!seePlayer)
		{
			StartCoroutine(LamStartBlink());
		}
	}

	public virtual IEnumerator LamStartLightRed()
	{
		lamp.gameObject.GetComponent<Renderer>().material.color = new Color(1f, 0f, 0f, 1f);
		GetComponent<AudioSource>().PlayOneShot(varningLjud);
		camAnim.gameObject.GetComponent<Animation>().Stop("SecCamAnim");
		yield return new WaitForSeconds(4f);
		((global::camController)camController.GetComponent(typeof(global::camController))).CameraSeePlayer = false;
		noiceObject.SetActive(false);
		lamp.gameObject.GetComponent<Renderer>().material.color = new Color(0f, 0f, 0f, 1f);
		((EnemyAIGrandpa)Granpa.GetComponent(typeof(EnemyAIGrandpa))).turnOffCamSystem();
		((cameraController)gameController.GetComponent(typeof(cameraController))).Guardingtimer = 0f;
		camScreen.SetActive(false);
		seePlayer = false;
		base.gameObject.SetActive(false);
	}

	public virtual IEnumerator turnOffCamera()
	{
		seePlayer = true;
		yield return new WaitForSeconds(4f);
		seePlayer = false;
		base.gameObject.SetActive(false);
	}
}
