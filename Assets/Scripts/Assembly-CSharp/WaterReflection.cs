using UnityEngine;

public partial class WaterReflection : MonoBehaviour
{
	private Camera mainCamera;
	private Camera reflectionCamera;
	[Tooltip("The plane where the camera will be reflected, the water plane or any object with the same position and rotation")]
	public Transform reflectionPlane;
	[Tooltip("The texture used by the Water shader to display the reflection")]
	public RenderTexture outputTexture;
	public bool copyCameraParamerers;
	public float verticalOffset;
	private bool isReady;
	private Transform mainCamTransform;
	private Transform reflectionCamTransform;
}
