using UnityEngine;
using UnityEngine.AI;

public partial class CreatureMovementNM : MonoBehaviour
{
	public Transform[] targets;
	public LayerMask groundLayer;
	private Transform target;
	public NavMeshAgent agent;
	private Quaternion smoothTilt;
}
