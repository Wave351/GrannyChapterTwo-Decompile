using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/keepHoldCenter.c (Granny: Chapter Two, IL2CPP x64).
namespace FIMSpace.GroundFitter
{
	public partial class keepHoldCenter
	{
		// Chapter Two: Start caches the NavMeshAgent; Update is the shared bare `ret` (empty).

		private void Start()
		{
			agent = GetComponent<NavMeshAgent>();
		}

		private void Update()
		{
		}
	}
}
