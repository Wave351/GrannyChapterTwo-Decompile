using UnityEngine;

public partial class spiderControl : MonoBehaviour
{
	public Animator spider2AnimHolder;
	public float speed;
	public GameObject checkWallsForward;
	public GameObject checkWallsRight;
	public GameObject checkWallsLeft;
	public GameObject checkWallsDown;
	public bool seWall;
	public bool Walking;
	public float SeWalltimer;
	public float Walktimer;
	public float timer;
	public float waitTime;
	public float rotateDegrees;
	public float walkStop;
	public GameObject sound;
	public GameObject sound2;
	public Transform objectResetPos;
	public Rigidbody rb;
}
