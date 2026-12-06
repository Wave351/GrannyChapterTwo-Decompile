using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/PrefabLightmapData.c (Granny: Chapter Two, IL2CPP x64).
public partial class PrefabLightmapData
{
	// Same as Granny 1.2 (Granny12PC-Decompile); strings, floats and calls checked against the Chapter Two pseudocode.
	private void Awake()
	{
		if (m_RendererInfo != null && m_RendererInfo.Length != 0)
		{
			LightmapData[] lightmaps = LightmapSettings.lightmaps;
			LightmapData[] array = new LightmapData[lightmaps.Length + m_Lightmaps.Length];
			lightmaps.CopyTo(array, 0);
			for (int i = 0; i < m_Lightmaps.Length; i++)
			{
				array[i + lightmaps.Length] = new LightmapData();
				array[i + lightmaps.Length].lightmapColor = m_Lightmaps[i];
			}
			ApplyRendererInfo(m_RendererInfo, lightmaps.Length);
			LightmapSettings.lightmaps = array;
		}
	}

	private static void ApplyRendererInfo(RendererInfo[] infos, int lightmapOffsetIndex)
	{
		for (int i = 0; i < infos.Length; i++)
		{
			RendererInfo rendererInfo = infos[i];
			rendererInfo.renderer.lightmapIndex = rendererInfo.lightmapIndex + lightmapOffsetIndex;
			rendererInfo.renderer.lightmapScaleOffset = rendererInfo.lightmapOffsetScale;
		}
	}
}
