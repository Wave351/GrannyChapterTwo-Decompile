using System;
using UnityEngine;

[Serializable]
public struct RendererLightmapState
{
	public Renderer renderer;

	public int lightmapIndex;

	public Vector4 lightmapScaleOffset;
}
