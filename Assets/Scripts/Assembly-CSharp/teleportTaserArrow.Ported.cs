using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/teleportTaserArrow.c (Granny: Chapter Two, IL2CPP x64).
public partial class teleportTaserArrow
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "taserarrow")
		{
			other.gameObject.transform.position = taserArrowTelePoint.position;
		}
	}
}
