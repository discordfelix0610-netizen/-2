using System;
using SDG.Unturned;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x02000015 RID: 21
	[global::System.Serializable]
	public class AimbotConfig
	{
		// Token: 0x0600009C RID: 156 RVA: 0x00007DC8 File Offset: 0x00005FC8
		public AimbotConfig()
		{
		}

		// Token: 0x04000090 RID: 144
		[global::UnityEngine.Header("Основные настройки")]
		public bool enabled;

		// Token: 0x04000091 RID: 145
		public bool smooth = true;

		// Token: 0x04000092 RID: 146
		public bool onKey = true;

		// Token: 0x04000093 RID: 147
		public global::UnityEngine.KeyCode key = 0x144;

		// Token: 0x04000094 RID: 148
		public float aimSpeed = 5f;

		// Token: 0x04000095 RID: 149
		public float distance = 150f;

		// Token: 0x04000096 RID: 150
		public float fov = 15f;

		// Token: 0x04000097 RID: 151
		[global::UnityEngine.Header("Визуальные настройки")]
		public bool showFOV;

		// Token: 0x04000098 RID: 152
		public bool showLine = true;

		// Token: 0x04000099 RID: 153
		public global::UnityEngine.Color fovColor = global::UnityEngine.Color.white;

		// Token: 0x0400009A RID: 154
		public global::UnityEngine.Color lineColor = global::UnityEngine.Color.red;

		// Token: 0x0400009B RID: 155
		[global::UnityEngine.Header("Цели")]
		public bool targetPlayers = true;

		// Token: 0x0400009C RID: 156
		public bool targetZombies;

		// Token: 0x0400009D RID: 157
		public global::SDG.Unturned.ELimb targetLimb = 0xD;

		// Token: 0x0400009E RID: 158
		public int targetMode = 1;

		// Token: 0x0400009F RID: 159
		[global::UnityEngine.Header("Режим работы")]
		public int mode;

		// Token: 0x040000A0 RID: 160
		[global::UnityEngine.Header("Умные настройки")]
		public bool visibleOnly = true;

		// Token: 0x040000A1 RID: 161
		public bool prioritizeClosest = true;

		// Token: 0x040000A2 RID: 162
		public bool lockTarget = true;

		// Token: 0x040000A3 RID: 163
		public float lockDuration = 2f;
	}
}
