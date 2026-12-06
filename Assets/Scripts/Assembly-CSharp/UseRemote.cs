using UnityEngine;
using UnityEngine.UI;

public partial class UseRemote : MonoBehaviour
{
	public GameObject doorLock;
	public Renderer lamp;
	public GameObject doorLockCollider;
	public GameObject lockSound;
	public GameObject door;
	public GameObject doorLockOpen;
	public GameObject doorLockClosed;
	public GameObject soundHolder;
	public GameObject needToGetCloserText;
	public GameObject remoteTextHolder;
	public bool doorUnlocked;
	public Button btn1;
	public bool textTimerOnOff;
	public float textTimer;
}
