using System;
using SDG.Unturned;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x0200000B RID: 11
	public class CrosshairComponent : global::UnityEngine.MonoBehaviour
	{
		// Token: 0x06000056 RID: 86 RVA: 0x000058A0 File Offset: 0x00003AA0
		private void OnGUI()
		{
			if (global::Unturned_IMW.AntiSpy.IsSpying || global::Unturned_IMW.Menu.Config.misc.antiSpyPanicMode)
			{
				return;
			}
			if (!global::Unturned_IMW.Menu.Config.weapon.showCrosshair || global::SDG.Unturned.Player.LocalPlayer == null)
			{
				return;
			}
			float num = (float)global::UnityEngine.Screen.width / 2f;
			float num2 = (float)global::UnityEngine.Screen.height / 2f;
			float crosshairSize = global::Unturned_IMW.Menu.Config.weapon.crosshairSize;
			float crosshairThickness = global::Unturned_IMW.Menu.Config.weapon.crosshairThickness;
			global::UnityEngine.Color crosshairColor = global::Unturned_IMW.Menu.Config.weapon.crosshairColor;
			global::Unturned_IMW.Drawing.DrawRect(new global::UnityEngine.Rect(num - crosshairSize / 2f, num2 - crosshairThickness / 2f, crosshairSize, crosshairThickness), crosshairColor, null);
			global::Unturned_IMW.Drawing.DrawRect(new global::UnityEngine.Rect(num - crosshairThickness / 2f, num2 - crosshairSize / 2f, crosshairThickness, crosshairSize), crosshairColor, null);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000596D File Offset: 0x00003B6D
		public CrosshairComponent()
		{
		}
	}
}
