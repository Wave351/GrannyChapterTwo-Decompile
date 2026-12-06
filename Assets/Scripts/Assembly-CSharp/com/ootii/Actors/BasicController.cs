using UnityEngine;

namespace com.ootii.Actors
{
	public class BasicController : MonoBehaviour
	{
		public Transform Camera;

		public bool UseGamepad;

		public bool MovementRelative;

		public float MovementSpeed;

		public bool RotationEnabled;

		public bool RotateToInput;

		public float RotationSpeed;

		protected Transform mTransform;

		public void Awake()
		{
		}

		public void Update()
		{
		}
	}
}
