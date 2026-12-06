using System;
using UnityEngine;

[Serializable]
public struct LightmapSet
{
	[Header("Bakery Lightmaps")]
	public Texture2D[] lightmapColors;

	public Texture2D[] lightmapDirections;

	public Texture2D[] shadowMasks;

	[Header("Object Lightmap Data")]
	public RendererLightmapState[] rendererStates;

	public TerrainLightmapState[] terrainStates;
}
