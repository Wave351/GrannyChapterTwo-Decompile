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

// Ported from Annotated-Pseudocode/carBackSensor.c (Granny: Chapter Two, IL2CPP x64).
public partial class carBackSensor
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "car")
		{
			((checkTheCar)gameController.GetComponent(typeof(checkTheCar))).reverseOK = false;
			((checkTheCar)gameController.GetComponent(typeof(checkTheCar))).forwardOK = true;
			headAnim.GetComponent<Animation>().Play("HeadBackward");
			forwardButton.SetActive(true);
			ReverseButton.SetActive(false);
			outOffCarButton.SetActive(true);
			optionButton.SetActive(true);
			carReverseSound1.SetActive(false);
			engineOnSound.SetActive(true);
			crashSound.SetActive(true);
			CarHitTriggers.SetActive(false);
			if (!bakluckaLoss)
			{
				bakluckaLoss = true;
				baklucka.transform.parent = null;
				((Rigidbody)baklucka.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
				baklucka.gameObject.tag = "Untagged";
				yield return new WaitForSeconds(8f);
				UnityEngine.Object.Destroy(baklucka);
			}
		}
	}
}
