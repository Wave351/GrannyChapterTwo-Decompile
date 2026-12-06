using UnityEngine;
using UnityEngine.AI;

public partial class ratController : MonoBehaviour
{
	public float wanderRadius;
	public float wanderTimer;
	public float waitingTimer;
	public Animator ratAnim;
	private Transform target;
	private NavMeshAgent agent;
	public float timer;
	public float Waittimer;
	public bool wait;
	public float distanceWaypoint;
	public bool ratS;
	public bool ratR;
	public AudioClip ratNoise;
	public BoxCollider boxCol;
}
