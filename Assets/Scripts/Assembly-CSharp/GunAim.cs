using UnityEngine;

public partial class GunAim : MonoBehaviour
{
	public int borderLeft;
	public int borderRight;
	public int borderTop;
	public int borderBottom;
	private Camera parentCamera;
	private bool isOutOfBounds;
}
