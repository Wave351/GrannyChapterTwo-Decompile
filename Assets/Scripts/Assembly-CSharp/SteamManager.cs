using System.Text;
using Steamworks;
using UnityEngine;

[DisallowMultipleComponent]
public partial class SteamManager : MonoBehaviour
{
	protected static SteamManager s_instance;
	protected static bool s_EverInitialized;
	protected bool m_bInitialized;
	protected SteamAPIWarningMessageHook_t m_SteamAPIWarningMessageHook;
}
