using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/checkShotgun.c (Granny: Chapter Two, IL2CPP x64).
public partial class checkShotgun
{
	private void Update()
	{
		if (HowMuchAmmo == 2f)
		{
			AmmoPicture.sprite = TwoAmmo;
		}
		if (HowMuchAmmo == 1f)
		{
			AmmoPicture.sprite = OneAmmo;
		}
	}
}
