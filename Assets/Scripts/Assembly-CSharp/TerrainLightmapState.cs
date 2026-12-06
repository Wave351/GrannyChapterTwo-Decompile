using System;
using UnityEngine;

[Serializable]
public struct TerrainLightmapState
{
	public Terrain terrain;

	public int lightmapIndex;

	public Vector4 lightmapScaleOffset;
}
