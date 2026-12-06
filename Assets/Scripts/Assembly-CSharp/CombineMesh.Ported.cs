using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/CombineMesh.c (Granny: Chapter Two, IL2CPP x64).
public partial class CombineMesh
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	public virtual void Start()
	{
		MeshFilter[] componentsInChildren = GetComponentsInChildren<MeshFilter>();
		CombineInstance[] array = new CombineInstance[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			array[i].mesh = componentsInChildren[i].sharedMesh;
			array[i].transform = componentsInChildren[i].transform.localToWorldMatrix;
			componentsInChildren[i].gameObject.SetActive(false);
		}
		((MeshFilter)base.transform.GetComponent(typeof(MeshFilter))).mesh = new Mesh();
		((MeshFilter)base.transform.GetComponent(typeof(MeshFilter))).mesh.CombineMeshes(array);
		base.transform.localPosition = new Vector3(0f, 0f, 0f);
		base.gameObject.AddComponent(typeof(MeshCollider));
		base.transform.gameObject.SetActive(true);
	}
}
