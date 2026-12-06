using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class GranpaRagdollShotFade : MonoBehaviour
{
	public GameObject gameController;
	public bool ragdollFade;
	public Shader shader1;
	public Shader shader2;
	public Renderer rend;
	public GameObject ragdollTexture;
	public GameObject Bat;
	public GameObject ChristmasHat;
	public float fadeStartTime;
	public float timerCount;
	public bool checkFadeEarly;
	public GameObject SecurityKey;
}
