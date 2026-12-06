using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public partial class playerInBeartrap : MonoBehaviour
{
	public Image bloodScreen;
	public Image bloodScreenHit;
	public Image bloodScreenBiten;
	public GameObject bloodScreenTexture;
	public GameObject bloodScreenHitTexture;
	public GameObject bloodScreenBitenTexture;
	public bool bloodON;
	public bool bloodHitON;
	public bool bloodBitenON;
}
