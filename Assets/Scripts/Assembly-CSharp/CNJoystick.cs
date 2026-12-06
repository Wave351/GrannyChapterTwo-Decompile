using UnityEngine;

[ExecuteInEditMode]
public partial class CNJoystick : CNAbstractController
{
	[SerializeField]
	[HideInInspector]
	private float _dragRadius;
	[SerializeField]
	[HideInInspector]
	private bool _snapsToFinger;
	[SerializeField]
	[HideInInspector]
	private bool _isHiddenIfNotTweaking;
	private Transform _stickTransform;
	private Transform _baseTransform;
	private GameObject _stickGameObject;
	private GameObject _baseGameObject;
}
