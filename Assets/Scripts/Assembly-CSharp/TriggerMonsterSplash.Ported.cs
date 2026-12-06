using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/TriggerMonsterSplash.c (Granny: Chapter Two, IL2CPP x64).
public partial class TriggerMonsterSplash
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !monsterSplash)
		{
			monster.transform.position = new Vector3(MonsterPosition.transform.position.x, MonsterPosition.transform.position.y, MonsterPosition.transform.position.z);
			monsterSplash = true;
			monster.SetActive(true);
			monsterAnim.GetComponent<Animation>().Play("idle");
			monsterSplashSound.SetActive(true);
		}
	}
}
