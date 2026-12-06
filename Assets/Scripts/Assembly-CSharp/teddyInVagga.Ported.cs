using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/teddyInVagga.c (Granny: Chapter Two, IL2CPP x64).
public partial class teddyInVagga
{
	// Chapter Two: "Mobile/Transparent/Vertex Color" shader, no glow, and Granny is only moved back to her start
	// position if she is not down from an arrow.

	public virtual void Start()
	{
		shader1 = Shader.Find("Mobile/Transparent/Vertex Color");
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerGetCaught || !(other.gameObject.tag == "teddy"))
		{
			return;
		}
		other.gameObject.tag = "Untagged";
		fadeDown = true;
		if (!((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).hitByArrow)
		{
			granny.SetActive(false);
			granny.transform.position = GrannyStartPos.position;
			granny.SetActive(true);
		}
		((startNewDay)gameController.GetComponent(typeof(startNewDay))).slendrinaAppeard = true;
	}

	public virtual void Update()
	{
		if (fadeDown && !((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerGetCaught)
		{
			rend = GameObject.Find("Teddy(Clone)").GetComponent<Renderer>();
			teddyTexture = GameObject.Find("Teddy(Clone)");
			rend.GetComponent<Renderer>().material.shader = shader1;
			float a = teddyTexture.GetComponent<Renderer>().material.color.a - 0.3f * Time.deltaTime;
			Color color = teddyTexture.GetComponent<Renderer>().material.color;
			color.a = a;
			teddyTexture.GetComponent<Renderer>().material.color = color;
			if (teddyTexture.GetComponent<Renderer>().material.color.a <= 0f)
			{
				fadeDown = false;
				slendrina.SetActive(true);
				UnityEngine.Object.Destroy(teddyTexture);
				PlayerPrefs.SetInt("teddyInPlace", 1);
			}
		}
	}
}
