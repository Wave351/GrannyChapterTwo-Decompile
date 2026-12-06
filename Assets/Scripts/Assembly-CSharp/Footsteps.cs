using System;
using UnityEngine;

[Serializable]
public partial class Footsteps : MonoBehaviour
{
	public AudioClip[] footstepConcreteSticky;
	public AudioClip[] footstepConcrete;
	public AudioClip[] footstepWater;
	public AudioClip[] footstepGrus;
	public AudioClip[] footstepMatta;
	public bool isWalking;
	public bool walkConcrete;
	public bool walkMatta;
	public bool walkWater;
	public GameObject headBob;
	public bool day3;
	public bool day4;
	public bool playerCrouching;
}
