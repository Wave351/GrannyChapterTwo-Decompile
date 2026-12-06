using System;
using UnityEngine;
using UnityEngine.EventSystems;

[Serializable]
public partial class vevaBrunnsVev : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	public GameObject brunnsVevScriptHolder;
	public GameObject brunnsLjud;
	public bool isDown;
}
