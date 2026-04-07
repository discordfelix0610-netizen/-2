using System;
using System.Runtime.CompilerServices;
using HighlightingSystem;
using SDG.Unturned;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityStandardAssets.ImageEffects;

// Token: 0x02000013 RID: 19
public static class DhJgsQquZZVQBmcyqbWYET6ER
{
	// Token: 0x0600006E RID: 110 RVA: 0x0000ABEC File Offset: 0x00008DEC
	[Binddable("Misc options", "ClearCameraScripts")]
	public static void D4ZXLSiWMi46bnXMYQ0O7yaof()
	{
		bool flag = MainCamera.instance == null;
		if (!flag)
		{
			DhJgsQquZZVQBmcyqbWYET6ER.DLKY2gIY7VYWBYv9lX0mKba2Z(MainCamera.instance.GetComponent<DecalRenderer>());
			DhJgsQquZZVQBmcyqbWYET6ER.DLKY2gIY7VYWBYv9lX0mKba2Z(MainCamera.instance.GetComponent<PostProcessLayer>());
			DhJgsQquZZVQBmcyqbWYET6ER.DLKY2gIY7VYWBYv9lX0mKba2Z(MainCamera.instance.GetComponent<SunShaftsCs>());
			DhJgsQquZZVQBmcyqbWYET6ER.DLKY2gIY7VYWBYv9lX0mKba2Z(MainCamera.instance.GetComponent<HighlightingRenderer>());
		}
	}

	// Token: 0x0600006F RID: 111 RVA: 0x0000AC4C File Offset: 0x00008E4C
	[CompilerGenerated]
	internal static void DLKY2gIY7VYWBYv9lX0mKba2Z(MonoBehaviour mb)
	{
		bool flag = mb != null;
		if (flag)
		{
			Object.Destroy(mb);
		}
	}
}
