using UnityEngine;

public partial class SwipeScript : MonoBehaviour
{
	private float fingerStartTime;
	private Vector2 fingerStartPos;
	private bool isSwipe;
	private float minSwipeDist;
	private float maxSwipeTime;
	public GameObject animationHolder;
}
