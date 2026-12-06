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

// Ported from Annotated-Pseudocode/tortyrtub.c (Granny: Chapter Two, IL2CPP x64).
public partial class tortyrtub
{
	public void shootSpak()
	{
		Hdoor.gameObject.GetComponent<Animation>().Play("HDclose");
		Vdoor.gameObject.GetComponent<Animation>().Play("VDclose");
		tortyrSpak.gameObject.GetComponent<Animation>().Play("Spak");
		tortyrSpakCollider.SetActive(false);
		StartCoroutine(resetTortyr());
	}

	public virtual IEnumerator resetTortyr()
	{
		yield return new WaitForSeconds(3f);
		tortyrSpakCollider.SetActive(true);
	}
}
