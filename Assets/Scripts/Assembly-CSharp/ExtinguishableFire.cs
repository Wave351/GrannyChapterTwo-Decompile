using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class ExtinguishableFire : MonoBehaviour
{
	public ParticleSystem fireParticleSystem;
	public ParticleSystem smokeParticleSystem;
	protected bool m_isExtinguished;
	private const float m_FireStartingTime = 2f;
}
