using UnityEngine;
using UnityEngine.EventSystems;

public partial class OnMouseOver : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private RectTransform rectTransform;
	public float Bheight;
	public float Bwidth;
	public float height;
	public float width;
}
