using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/playerVevar.c (Granny: Chapter Two, IL2CPP x64).
public partial class playerVevar
{
	// Granny 1.2 with Chapter Two\'s changed constants (checked against the pseudocode).
	public playerVevar()
	{
		layerMask = 256;
	}

	public virtual void Start()
	{
		layerMask = ~layerMask;
	}

	public virtual void Update()
	{
		RaycastHit hitInfo = default(RaycastHit);
		if (!vevInPlace || noMoreVev)
		{
			return;
		}
		Vector3 direction = doorRay.transform.TransformDirection(Vector3.forward);
		if (!playerTaken)
		{
			if (Physics.Raycast(doorRay.transform.position, direction, out hitInfo, 4f, layerMask))
			{
				if (hitInfo.collider.gameObject.tag == "brunnsvev")
				{
					brunnsVevButton.SetActive(true);
					if (playerHoldButton)
					{
						hitInfo.collider.gameObject.transform.Rotate(0f, 0f, Time.deltaTime * 100f);
						winch.gameObject.transform.Rotate(0f, 0f, Time.deltaTime * 100f);
						rope.transform.Translate(-Vector3.forward * Time.deltaTime * 0.5f, Space.Self);
						((vevarBrunnLjud)brunnsLjud.GetComponent(typeof(vevarBrunnLjud))).PlayerVevar = true;
					}
				}
				else if (hitInfo.collider.gameObject.tag == "grus")
				{
					brunnsVevButton.SetActive(false);
					playerHoldButton = false;
					((vevarBrunnLjud)brunnsLjud.GetComponent(typeof(vevarBrunnLjud))).PlayerVevar = false;
				}
				else if (hitInfo.collider.gameObject.tag == "Untagged")
				{
					brunnsVevButton.SetActive(false);
					playerHoldButton = false;
					((vevarBrunnLjud)brunnsLjud.GetComponent(typeof(vevarBrunnLjud))).PlayerVevar = false;
				}
			}
			else
			{
				brunnsVevButton.SetActive(false);
				playerHoldButton = false;
				((vevarBrunnLjud)brunnsLjud.GetComponent(typeof(vevarBrunnLjud))).PlayerVevar = false;
			}
		}
		else
		{
			brunnsVevButton.SetActive(false);
			playerHoldButton = false;
			((vevarBrunnLjud)brunnsLjud.GetComponent(typeof(vevarBrunnLjud))).PlayerVevar = false;
		}
	}
}
