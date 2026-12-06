using UnityEngine;
using UnityEngine.UI;

public partial class LightmapSwitcher : MonoBehaviour
{
	[Header("Lightmap Sets")]
	public LightmapSet normalLightmaps;
	public LightmapSet darkerLightmaps;
	[Header("PlayerPrefs")]
	[SerializeField]
	private string darkerPlayerPrefsKey;
	[Header("Darker Toggle")]
	[SerializeField]
	private Toggle darkerToggle;
	[Header("Bakery Volumes")]
	public GameObject normalBakeryVolume;
	public GameObject darkerBakeryVolume;
	private LightmapMode currentMode;
	private bool applyInitialLightmaps;
	private int lastDarkerPlayerPrefsValue;
}
