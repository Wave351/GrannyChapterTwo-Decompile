using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class RagdollShotFade : MonoBehaviour
{
	public GameObject gameController;
	public GameObject baby;
	public bool ragdollFade;
	public Shader shader1;
	public Shader shader2;
	public Renderer rend;
	public GameObject ragdollTexture;
	public GameObject leg1Texture;
	public GameObject leg2Texture;
	public GameObject Hair;
	public GameObject Eyes;
	public GameObject Tand;
	public GameObject Bat;
	public GameObject ChristmasHat;
	public float fadeStartTime;
	public float timerCount;
	public bool checkFadeEarly;
}
