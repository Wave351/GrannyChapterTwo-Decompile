using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/WaterMovement.c (Granny: Chapter Two, IL2CPP x64).
public partial class WaterMovement
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Update()
	{
		float time = Time.time;
		float num = Mathf.PingPong(time * 0.2f, 1f) * 0.05f;
		waterSurface.material.mainTextureOffset = new Vector2(num, num);
		pipeWater.material.mainTextureOffset = new Vector2(time * 0.2f % 1f, time * 1.3f % 1f);
	}
}
