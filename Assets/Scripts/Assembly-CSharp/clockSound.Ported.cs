using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/clockSound.c (Granny: Chapter Two, IL2CPP x64).
public partial class clockSound
{
	public virtual void tik()
	{
		GetComponent<AudioSource>().PlayOneShot(clockLjud1);
	}

	public virtual void tak()
	{
		GetComponent<AudioSource>().PlayOneShot(clockLjud2);
	}
}
