using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public partial class slendrinaAppear : MonoBehaviour
{
	public bool SlendrinaAppear;
	public bool fadeUpDown;
	public float fadeSpeed;
	public Renderer NosTexture;
	private Color alphaColor;
	public GameObject eyeLock;
	private Shader shader1;
	private Shader shader2;
}
