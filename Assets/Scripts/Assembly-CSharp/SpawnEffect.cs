using UnityEngine;

public partial class SpawnEffect : MonoBehaviour
{
	public float spawnEffectTime;
	public float pause;
	public AnimationCurve fadeIn;
	private ParticleSystem ps;
	private float timer;
	private Renderer _renderer;
	private int shaderProperty;
}
