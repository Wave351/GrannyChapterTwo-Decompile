using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Diagnostics;

// The restored build only runs when the original Granny: Chapter Two is installed through Steam.
public static class SteamInstallGate
{
	public const string AppId = "1205040";
	const string DefaultInstallDir = "Granny Chapter Two";
	const string GameExe = "Granny Chapter Two.exe";

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	static void Check()
	{
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
		if (IsInstalled())
			return;
		Debug.LogError("Granny: Chapter Two (Steam app " + AppId + ") is not installed. Crashing.");
		MessageBoxW(IntPtr.Zero,
			"Granny: Chapter Two must be installed on Steam to play this.\n\nInstall it from your Steam library, then try again.",
			"Granny: Chapter Two not found", 0x10);
		Utils.ForceCrash(ForcedCrashCategory.FatalError);
#endif
	}

	public static bool IsInstalled()
	{
		foreach (string library in SteamLibraries())
		{
			string steamapps = Path.Combine(library, "steamapps");
			string manifest = Path.Combine(steamapps, "appmanifest_" + AppId + ".acf");
			if (!File.Exists(manifest))
				continue;
			string installDir = DefaultInstallDir;
			Match m = Regex.Match(File.ReadAllText(manifest), "\"installdir\"\\s+\"([^\"]+)\"");
			if (m.Success)
				installDir = m.Groups[1].Value;
			string gameDir = Path.Combine(steamapps, "common", installDir);
			if (File.Exists(Path.Combine(gameDir, GameExe)) && File.Exists(Path.Combine(gameDir, "GameAssembly.dll")))
				return true;
		}
		return false;
	}

	static IEnumerable<string> SteamLibraries()
	{
		var roots = new List<string>();
		foreach (string root in new[]
		{
			ReadRegistry(HKEY_CURRENT_USER, @"Software\Valve\Steam", "SteamPath"),
			ReadRegistry(HKEY_LOCAL_MACHINE, @"SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath"),
			ReadRegistry(HKEY_LOCAL_MACHINE, @"SOFTWARE\Valve\Steam", "InstallPath"),
		})
		{
			if (!string.IsNullOrEmpty(root) && !roots.Contains(root))
				roots.Add(root);
		}

		var libraries = new List<string>(roots);
		foreach (string root in roots)
		{
			string vdf = Path.Combine(root, "steamapps", "libraryfolders.vdf");
			if (!File.Exists(vdf))
				continue;
			foreach (Match m in Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s+\"([^\"]+)\""))
			{
				string path = m.Groups[1].Value.Replace("\\\\", "\\");
				if (!libraries.Contains(path))
					libraries.Add(path);
			}
		}
		return libraries;
	}

	static readonly UIntPtr HKEY_CURRENT_USER = new UIntPtr(0x80000001u);
	static readonly UIntPtr HKEY_LOCAL_MACHINE = new UIntPtr(0x80000002u);
	const uint RRF_RT_REG_SZ = 0x2;

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	static extern int RegGetValueW(UIntPtr hkey, string subKey, string value, uint flags, IntPtr type, StringBuilder data, ref uint dataSize);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	static extern int MessageBoxW(IntPtr hWnd, string text, string caption, uint type);

	static string ReadRegistry(UIntPtr hive, string key, string value)
	{
		try
		{
			uint size = 1024;
			var sb = new StringBuilder((int)size / 2);
			return RegGetValueW(hive, key, value, RRF_RT_REG_SZ, IntPtr.Zero, sb, ref size) == 0 ? sb.ToString() : null;
		}
		catch (Exception)
		{
			return null;
		}
	}
}
