using System.IO;
using UnityEditor;
using UnityEngine;

// Rebuilds the Bakery volume Texture3D assets (lost in the rip) from raw RGBAHalf data dumped from the original game.
public static class CodexBakeryVolumes
{
	// <project>/../../extracted-bakery-volumes (the original work folder). Only needed to rebuild Assets/BakeryVolumes.
	static readonly string Source = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "..", "extracted-bakery-volumes"));
	const string Target = "Assets/BakeryVolumes";

	public static void Create()
	{
		if (!AssetDatabase.IsValidFolder(Target))
		{
			AssetDatabase.CreateFolder("Assets", "BakeryVolumes");
		}
		foreach (string line in File.ReadAllLines(Source + "/volumes.txt"))
		{
			string[] p = line.Split(' ');
			if (p.Length < 4) continue;
			int w = int.Parse(p[1]), h = int.Parse(p[2]), d = int.Parse(p[3]);
			byte[] data = File.ReadAllBytes(Source + "/" + p[0] + ".bytes");
			Texture3D tex = new Texture3D(w, h, d, TextureFormat.RGBAHalf, false);
			tex.name = p[0];
			tex.filterMode = FilterMode.Bilinear;
			tex.wrapMode = TextureWrapMode.Clamp;
			tex.SetPixelData(data, 0);
			tex.Apply(false, false);
			string path = Target + "/" + p[0] + ".asset";
			AssetDatabase.DeleteAsset(path);
			AssetDatabase.CreateAsset(tex, path);
			Debug.Log("CODEX volume " + path + " " + w + "x" + h + "x" + d);
		}
		AssetDatabase.SaveAssets();
		EditorApplication.Exit(0);
	}
}
