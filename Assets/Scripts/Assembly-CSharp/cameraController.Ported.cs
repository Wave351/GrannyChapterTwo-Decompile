using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/cameraController.c (Granny: Chapter Two, IL2CPP x64).
public partial class cameraController
{
	// Chapter Two: the security camera system. While AllCamsOn, it switches to the next of the five cameras every 10 s
	// (1 > 2 > 3 > 4 > 5 > 1) and keeps only the active one on; the cam button is untagged meanwhile. When Guardingtimer
	// (50 s at start, then 40 s) runs out everything turns off, the button is tagged "cambutton" again and the switch
	// animates down. Every lamp is set to black. The original inlines all of this; the helpers below are added.

	private void Start()
	{
		Guardingtimer = 50f;
		lampOff(lamp1);
		lampOff(lamp2);
		lampOff(lamp3);
		lampOff(lamp4);
		lampOff(lamp5);
	}

	private void Update()
	{
		if (!AllCamsOn)
		{
			return;
		}
		Guardingtimer -= Time.deltaTime;
		Camtimer += Time.deltaTime;
		camButton.gameObject.tag = "Untagged";
		camChangeButton.SetActive(true);
		if (Camtimer > 10f && (cam1Active || cam2Active || cam3Active || cam4Active || cam5Active))
		{
			if (cam1Active)
			{
				setActiveCam(2);
				switchCam(securityCam2, securityCam2Screen, securityCam1, securityCam1Screen, securityCamAnim1, securityCamAnim2);
				lampOff(lamp1);
			}
			else if (cam2Active)
			{
				setActiveCam(3);
				switchCam(securityCam3, securityCam3Screen, securityCam2, securityCam2Screen, securityCamAnim2, securityCamAnim3);
				lampOff(lamp2);
			}
			else if (cam3Active)
			{
				setActiveCam(4);
				switchCam(securityCam4, securityCam4Screen, securityCam3, securityCam3Screen, securityCamAnim3, securityCamAnim4);
				lampOff(lamp3);
			}
			else if (cam4Active)
			{
				setActiveCam(5);
				switchCam(securityCam5, securityCam5Screen, securityCam4, securityCam4Screen, securityCamAnim4, securityCamAnim5);
				lampOff(lamp4);
			}
			else
			{
				setActiveCam(1);
				switchCam(securityCam1, securityCam1Screen, securityCam5, securityCam5Screen, securityCamAnim5, securityCamAnim1);
				lampOff(lamp5);
			}
			Camtimer = 0f;
		}
		if (Guardingtimer <= 0f)
		{
			AllCamsOn = false;
			camChangeButton.SetActive(false);
			camButton.gameObject.tag = "cambutton";
			securityCam1.SetActive(false);
			securityCam1Screen.SetActive(false);
			securityCamAnim1.gameObject.GetComponent<Animation>().Stop("SecCamAnim");
			securityCam2.SetActive(false);
			securityCam2Screen.SetActive(false);
			securityCamAnim2.gameObject.GetComponent<Animation>().Stop("SecCamAnim");
			securityCam3.SetActive(false);
			securityCam3Screen.SetActive(false);
			securityCamAnim3.gameObject.GetComponent<Animation>().Stop("SecCamAnim");
			securityCam4.SetActive(false);
			securityCam4Screen.SetActive(false);
			securityCamAnim4.gameObject.GetComponent<Animation>().Stop("SecCamAnim");
			securityCam5.SetActive(false);
			securityCam5Screen.SetActive(false);
			securityCamAnim5.gameObject.GetComponent<Animation>().Stop("SecCamAnim");
			setActiveCam(0);
			camSwitchButton.gameObject.GetComponent<Animation>().Play("camSwitchDown");
			Guardingtimer = 40f;
			Camtimer = 0f;
		}
		if (cam1Active && Camtimer < 10f)
		{
			setActiveCam(1);
			showCam(securityCam1, securityCam1Screen, securityCamAnim1);
			hideCam(securityCam2, securityCam2Screen, securityCamAnim2, lamp2);
			hideCam(securityCam3, securityCam3Screen, securityCamAnim3, lamp3);
			hideCam(securityCam4, securityCam4Screen, securityCamAnim4, lamp4);
			hideCam(securityCam5, securityCam5Screen, securityCamAnim5, lamp5);
		}
		else if (cam2Active && Camtimer < 10f)
		{
			setActiveCam(2);
			showCam(securityCam2, securityCam2Screen, securityCamAnim2);
			hideCam(securityCam1, securityCam1Screen, securityCamAnim1, lamp1);
			hideCam(securityCam3, securityCam3Screen, securityCamAnim3, lamp3);
			hideCam(securityCam4, securityCam4Screen, securityCamAnim4, lamp4);
			hideCam(securityCam5, securityCam5Screen, securityCamAnim5, lamp5);
		}
		else if (cam3Active && Camtimer < 10f)
		{
			setActiveCam(3);
			showCam(securityCam3, securityCam3Screen, securityCamAnim3);
			hideCam(securityCam2, securityCam2Screen, securityCamAnim2, lamp2);
			hideCam(securityCam1, securityCam1Screen, securityCamAnim1, lamp1);
			hideCam(securityCam4, securityCam4Screen, securityCamAnim4, lamp4);
			hideCam(securityCam5, securityCam5Screen, securityCamAnim5, lamp5);
		}
		else if (cam4Active && Camtimer < 10f)
		{
			setActiveCam(4);
			showCam(securityCam4, securityCam4Screen, securityCamAnim4);
			hideCam(securityCam2, securityCam2Screen, securityCamAnim2, lamp2);
			hideCam(securityCam3, securityCam3Screen, securityCamAnim3, lamp3);
			hideCam(securityCam1, securityCam1Screen, securityCamAnim1, lamp1);
			hideCam(securityCam5, securityCam5Screen, securityCamAnim5, lamp5);
		}
		else if (cam5Active && Camtimer < 10f)
		{
			setActiveCam(5);
			showCam(securityCam5, securityCam5Screen, securityCamAnim5);
			hideCam(securityCam2, securityCam2Screen, securityCamAnim2, lamp2);
			hideCam(securityCam3, securityCam3Screen, securityCamAnim3, lamp3);
			hideCam(securityCam4, securityCam4Screen, securityCamAnim4, lamp4);
			hideCam(securityCam1, securityCam1Screen, securityCamAnim1, lamp1);
		}
		else
		{
			hideCam(securityCam1, securityCam1Screen, securityCamAnim1, lamp1);
			hideCam(securityCam2, securityCam2Screen, securityCamAnim2, lamp2);
			hideCam(securityCam3, securityCam3Screen, securityCamAnim3, lamp3);
			hideCam(securityCam4, securityCam4Screen, securityCamAnim4, lamp4);
			hideCam(securityCam5, securityCam5Screen, securityCamAnim5, lamp5);
		}
	}

	private void setActiveCam(int cam)
	{
		cam1Active = cam == 1;
		cam2Active = cam == 2;
		cam3Active = cam == 3;
		cam4Active = cam == 4;
		cam5Active = cam == 5;
	}

	private void switchCam(GameObject nextCam, GameObject nextScreen, GameObject prevCam, GameObject prevScreen, GameObject prevAnim, GameObject nextAnim)
	{
		nextCam.SetActive(true);
		nextScreen.SetActive(true);
		prevCam.SetActive(false);
		prevScreen.SetActive(false);
		prevAnim.gameObject.GetComponent<Animation>().Stop("SecCamAnim");
		nextAnim.gameObject.GetComponent<Animation>().Play("SecCamAnim");
		((SecurityCamSee)nextCam.GetComponent(typeof(SecurityCamSee))).camStart = false;
	}

	private void showCam(GameObject cam, GameObject screen, GameObject anim)
	{
		cam.SetActive(true);
		screen.SetActive(true);
		anim.gameObject.GetComponent<Animation>().Play("SecCamAnim");
		((SecurityCamSee)cam.GetComponent(typeof(SecurityCamSee))).camStart = false;
	}

	private void hideCam(GameObject cam, GameObject screen, GameObject anim, GameObject lamp)
	{
		cam.SetActive(false);
		screen.SetActive(false);
		anim.gameObject.GetComponent<Animation>().Stop("SecCamAnim");
		lampOff(lamp);
	}

	private void lampOff(GameObject lamp)
	{
		lamp.gameObject.GetComponent<Renderer>().material.color = new Color(0f, 0f, 0f, 1f);
	}
}
