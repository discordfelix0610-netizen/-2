using System;
using SDG.Unturned;
using UnityEngine;

// Token: 0x0200003F RID: 63
public class AlternateTab : TabBase
{
	// Token: 0x06000179 RID: 377 RVA: 0x00004884 File Offset: 0x00002A84
	public override string GetName()
	{
		return "Alternate";
	}

	// Token: 0x0600017A RID: 378 RVA: 0x00004596 File Offset: 0x00002796
	public override TabCount GetTabCounts()
	{
		return TabCount.Three;
	}

	// Token: 0x0600017B RID: 379 RVA: 0x0001B5E0 File Offset: 0x000197E0
	public override void DoTab(TabCount tc)
	{
		bool flag = tc == TabCount.One;
		if (flag)
		{
			base.DASl4VN3xc6lVBv0v4I15gyat("FOV's");
			for (int i = 0; i < DDWev8uWZ9QQDsDot3dEHFGf5.DSm31hJ4tjCKANQKT4xTu1AhK.Length; i++)
			{
				bool flag2 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW(DDWev8uWZ9QQDsDot3dEHFGf5.DSm31hJ4tjCKANQKT4xTu1AhK[i].DozoNFPtFRuDKfgIBWnKasbYc, -1, true);
				if (flag2)
				{
					this.D38ioKVtaa08qt5cgOV7w1z7B = i;
				}
			}
		}
		else
		{
			bool flag3 = tc == TabCount.Two;
			if (flag3)
			{
				bool flag4 = DDWev8uWZ9QQDsDot3dEHFGf5.DSm31hJ4tjCKANQKT4xTu1AhK.Length < this.D38ioKVtaa08qt5cgOV7w1z7B;
				if (flag4)
				{
					base.DASl4VN3xc6lVBv0v4I15gyat("FOV option");
				}
				else
				{
					DLRg3z6FYJbM2GDo0bgVvb1gt dlrg3z6FYJbM2GDo0bgVvb1gt = DDWev8uWZ9QQDsDot3dEHFGf5.DSm31hJ4tjCKANQKT4xTu1AhK[this.D38ioKVtaa08qt5cgOV7w1z7B];
					base.DASl4VN3xc6lVBv0v4I15gyat(dlrg3z6FYJbM2GDo0bgVvb1gt.DozoNFPtFRuDKfgIBWnKasbYc);
					dlrg3z6FYJbM2GDo0bgVvb1gt.DSAPcjVFw6wYTxu9KiLsGtCXl = GUILayout.Toggle(dlrg3z6FYJbM2GDo0bgVvb1gt.DSAPcjVFw6wYTxu9KiLsGtCXl, "Draw FOV", Array.Empty<GUILayoutOption>());
					dlrg3z6FYJbM2GDo0bgVvb1gt.DT4oUZyzJnXr4FaZjK5aGf0je = GUILayout.Toggle(dlrg3z6FYJbM2GDo0bgVvb1gt.DT4oUZyzJnXr4FaZjK5aGf0je, "Rainbow fading", Array.Empty<GUILayoutOption>());
					try
					{
						dlrg3z6FYJbM2GDo0bgVvb1gt.D46oB5KyFkoyk27Az6x23GTEp = GUILayout.Toggle(dlrg3z6FYJbM2GDo0bgVvb1gt.D46oB5KyFkoyk27Az6x23GTEp, "Use FOV scaled system", Array.Empty<GUILayoutOption>());
						bool d46oB5KyFkoyk27Az6x23GTEp = dlrg3z6FYJbM2GDo0bgVvb1gt.D46oB5KyFkoyk27Az6x23GTEp;
						if (d46oB5KyFkoyk27Az6x23GTEp)
						{
							dlrg3z6FYJbM2GDo0bgVvb1gt.DrR1qKtAzcSxzWyt0GyFNctPs = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("FOV scale: ", dlrg3z6FYJbM2GDo0bgVvb1gt.DrR1qKtAzcSxzWyt0GyFNctPs, 5, ((MainCamera.instance != null) ? ((int)MainCamera.instance.fieldOfView) : ((int)Camera.current.fieldOfView)) + 40, -1);
						}
						else
						{
							dlrg3z6FYJbM2GDo0bgVvb1gt.D5a24cHPJqpRbZFoBQoOOZseE = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("FOV pixels: ", dlrg3z6FYJbM2GDo0bgVvb1gt.D5a24cHPJqpRbZFoBQoOOZseE, 5, 400, -1);
						}
					}
					catch
					{
					}
					DDWev8uWZ9QQDsDot3dEHFGf5.DSm31hJ4tjCKANQKT4xTu1AhK[this.D38ioKVtaa08qt5cgOV7w1z7B] = dlrg3z6FYJbM2GDo0bgVvb1gt;
				}
			}
			else
			{
				base.DASl4VN3xc6lVBv0v4I15gyat("Game config loader");
				bool flag5 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Save config", -1, true);
				if (flag5)
				{
					ConfigManager1.SaveConfig(ConfigManager1.DWtgMOX5K431uyMoXRQ9YG8rI);
					ConfigManager1.RefreshConfigs();
				}
				ConfigManager1.DWtgMOX5K431uyMoXRQ9YG8rI = GUILayout.TextField(ConfigManager1.DWtgMOX5K431uyMoXRQ9YG8rI, Array.Empty<GUILayoutOption>());
				this.DdDVKtE4FhjBuqsKR9Wq7d343 = GUILayout.BeginScrollView(this.DdDVKtE4FhjBuqsKR9Wq7d343, Array.Empty<GUILayoutOption>());
				foreach (string text in ConfigManager1.DCWFzWppRHTiIdAYsvxB4pa21)
				{
					bool flag6 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW(text, -1, true);
					if (flag6)
					{
						ConfigManager1.LoadConfig(text);
					}
				}
				GUILayout.EndScrollView();
			}
		}
	}

	// Token: 0x040000B6 RID: 182
	public Vector2 DdDVKtE4FhjBuqsKR9Wq7d343 = Vector2.zero;

	// Token: 0x040000B7 RID: 183
	public int D38ioKVtaa08qt5cgOV7w1z7B = 0;
}
