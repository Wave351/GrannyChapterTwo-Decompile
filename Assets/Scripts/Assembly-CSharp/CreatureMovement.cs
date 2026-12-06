using UnityEngine;

public partial class CreatureMovement : MonoBehaviour
{
	public Transform target;
	public int moveSpeed;
	public int rotationSpeed;
	public int attackSpeed;
	public int maxDistance;
	public int aggroDistance;
	private Transform myTransform;
	public Rigidbody rb;
	private Vector3 dir;
}
