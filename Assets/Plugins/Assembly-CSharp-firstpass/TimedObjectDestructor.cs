using System;
using UnityEngine;

// Old Standard Assets (JavaScript-era) destructor, global namespace. Read from the Chapter Two disassembly:
// Awake 0x259410, DestroyNow 0x259530, ctor 0x2595b0 (timeOut = 1).
[Serializable]
public class TimedObjectDestructor : MonoBehaviour
{
	public float timeOut = 1f;

	public bool detachChildren;

	public virtual void Awake()
	{
		Invoke("DestroyNow", timeOut);
	}

	public virtual void DestroyNow()
	{
		if (detachChildren)
		{
			base.transform.DetachChildren();
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
