using UnityEngine;

public partial class LostItemResetManager : MonoBehaviour
{
	[Header("Reset Positions")]
	public Transform objectResetPosMonster;
	public Transform objectResetPosDinnerTable;
	[Header("Reset Texts")]
	public GameObject objectResetToMonsterText;
	public GameObject objectResetToDinnerTableText;
	[Header("Settings")]
	public int freeWellResets;
	[Range(0f, 100f)]
	public float spiderCellarStartChance;
	[Range(0f, 100f)]
	public float spiderCellarChanceIncrease;
	[Range(0f, 100f)]
	public float maxSpiderCellarChance;
	[Header("Runtime Info")]
	[SerializeField]
	private int resetCount;
}
