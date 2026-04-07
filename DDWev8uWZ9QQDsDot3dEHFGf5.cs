using System;
using System.Collections.Generic;
using SDG.Unturned;
using UnityEngine;

// Token: 0x020000B6 RID: 182
public class DDWev8uWZ9QQDsDot3dEHFGf5
{
	// Token: 0x06000361 RID: 865 RVA: 0x0002FC40 File Offset: 0x0002DE40
	[OnConnected]
	private static void DQl6aXAfsAuds1cDaz0Jsno4y()
	{
		for (int i = 0; i < DDWev8uWZ9QQDsDot3dEHFGf5.DSm31hJ4tjCKANQKT4xTu1AhK.Length; i++)
		{
			DDWev8uWZ9QQDsDot3dEHFGf5.DzzUhyGOj6SfW8ZGhMVQiS8Z8.Add(DDWev8uWZ9QQDsDot3dEHFGf5.DSm31hJ4tjCKANQKT4xTu1AhK[i].DozoNFPtFRuDKfgIBWnKasbYc, i);
		}
	}

	// Token: 0x06000362 RID: 866 RVA: 0x0002FC80 File Offset: 0x0002DE80
	public static void DMFUzl89GhtHM7JPKTytidgG1()
	{
		Camera camera = (MainCamera.instance != null) ? MainCamera.instance : Camera.main;
		DDWev8uWZ9QQDsDot3dEHFGf5.Dj80dHv10oTe2BjRfuyLNfgCX = Screen.width / 2;
		DDWev8uWZ9QQDsDot3dEHFGf5.DXjj09BgFR0qobq6henB4SyxL = Screen.height / 2;
		DfDuXGc8fEMdQoQdQrKTwgEH8.DUtuNXDHOAp3ERznwBUcD7wzp.SetPass(0);
		GL.Begin(1);
		foreach (DLRg3z6FYJbM2GDo0bgVvb1gt dlrg3z6FYJbM2GDo0bgVvb1gt in DDWev8uWZ9QQDsDot3dEHFGf5.DSm31hJ4tjCKANQKT4xTu1AhK)
		{
			bool flag = !dlrg3z6FYJbM2GDo0bgVvb1gt.DSAPcjVFw6wYTxu9KiLsGtCXl || (dlrg3z6FYJbM2GDo0bgVvb1gt.DcfGnWHzefao3QtWqgREiJqnS != null && !dlrg3z6FYJbM2GDo0bgVvb1gt.DcfGnWHzefao3QtWqgREiJqnS());
			if (!flag)
			{
				DDSkC4O7mhA7NaljJrQwqFpAI ddskC4O7mhA7NaljJrQwqFpAI = DWK9DMjzE0wRZcqckpmpdih9e.Dsj3KYBeCuhwyzAXC3qycY3d1(dlrg3z6FYJbM2GDo0bgVvb1gt.DGCLMIxspOQmOMjb6WmvURTXf);
				GL.Color(ddskC4O7mhA7NaljJrQwqFpAI.settedColor);
				float num;
				try
				{
					num = (dlrg3z6FYJbM2GDo0bgVvb1gt.D46oB5KyFkoyk27Az6x23GTEp ? ((float)(Math.Tan((double)dlrg3z6FYJbM2GDo0bgVvb1gt.DrR1qKtAzcSxzWyt0GyFNctPs * 0.017453292519943295 / 2.0) / Math.Tan((double)camera.fieldOfView * 0.017453292519943295 / 2.0) * (double)Screen.height)) : ((float)dlrg3z6FYJbM2GDo0bgVvb1gt.D5a24cHPJqpRbZFoBQoOOZseE));
				}
				catch
				{
					num = (dlrg3z6FYJbM2GDo0bgVvb1gt.D46oB5KyFkoyk27Az6x23GTEp ? ((float)(Math.Tan((double)dlrg3z6FYJbM2GDo0bgVvb1gt.DrR1qKtAzcSxzWyt0GyFNctPs * 0.017453292519943295 / 2.0) / Math.Tan(0.3490658503988659) * (double)Screen.height)) : ((float)dlrg3z6FYJbM2GDo0bgVvb1gt.D5a24cHPJqpRbZFoBQoOOZseE));
				}
				bool flag2 = dlrg3z6FYJbM2GDo0bgVvb1gt.DT4oUZyzJnXr4FaZjK5aGf0je && ddskC4O7mhA7NaljJrQwqFpAI.isGradient;
				if (flag2)
				{
					for (float num2 = 0f; num2 < 6.2831855f; num2 += 0.05f)
					{
						float num3 = num2 * 0.15915494f + ddskC4O7mhA7NaljJrQwqFpAI.DAR08mgitoV39ys0cuuDP3Eiz;
						bool flag3 = num3 > 1f;
						if (flag3)
						{
							num3 -= 1f;
						}
						GL.Color(DWK9DMjzE0wRZcqckpmpdih9e.DdOBEwgUQTxnOqAcDtmktk4kt(num3, ddskC4O7mhA7NaljJrQwqFpAI.settedColor.a));
						GL.Vertex(new Vector3(Mathf.Cos(num2) * num + (float)DDWev8uWZ9QQDsDot3dEHFGf5.Dj80dHv10oTe2BjRfuyLNfgCX, Mathf.Sin(num2) * num + (float)DDWev8uWZ9QQDsDot3dEHFGf5.DXjj09BgFR0qobq6henB4SyxL));
						GL.Vertex(new Vector3(Mathf.Cos(num2 + 0.05f) * num + (float)DDWev8uWZ9QQDsDot3dEHFGf5.Dj80dHv10oTe2BjRfuyLNfgCX, Mathf.Sin(num2 + 0.05f) * num + (float)DDWev8uWZ9QQDsDot3dEHFGf5.DXjj09BgFR0qobq6henB4SyxL));
					}
				}
				else
				{
					for (float num4 = 0f; num4 < 6.2831855f; num4 += 0.05f)
					{
						GL.Vertex(new Vector3(Mathf.Cos(num4) * num + (float)DDWev8uWZ9QQDsDot3dEHFGf5.Dj80dHv10oTe2BjRfuyLNfgCX, Mathf.Sin(num4) * num + (float)DDWev8uWZ9QQDsDot3dEHFGf5.DXjj09BgFR0qobq6henB4SyxL));
						GL.Vertex(new Vector3(Mathf.Cos(num4 + 0.05f) * num + (float)DDWev8uWZ9QQDsDot3dEHFGf5.Dj80dHv10oTe2BjRfuyLNfgCX, Mathf.Sin(num4 + 0.05f) * num + (float)DDWev8uWZ9QQDsDot3dEHFGf5.DXjj09BgFR0qobq6henB4SyxL));
					}
				}
			}
		}
		GL.End();
	}

	// Token: 0x06000363 RID: 867 RVA: 0x0002FF94 File Offset: 0x0002E194
	public static bool DGg090EVL3bkdz0iZApDPzcCM(string fovName, Vector2 point, int distance = -1)
	{
		DLRg3z6FYJbM2GDo0bgVvb1gt fov = DDWev8uWZ9QQDsDot3dEHFGf5.DSm31hJ4tjCKANQKT4xTu1AhK[DDWev8uWZ9QQDsDot3dEHFGf5.DzzUhyGOj6SfW8ZGhMVQiS8Z8[fovName]];
		bool flag = distance == -1;
		if (flag)
		{
			distance = (int)Vector2.Distance(new Vector2((float)DDWev8uWZ9QQDsDot3dEHFGf5.Dj80dHv10oTe2BjRfuyLNfgCX, (float)DDWev8uWZ9QQDsDot3dEHFGf5.DXjj09BgFR0qobq6henB4SyxL), point);
		}
		return distance < DDWev8uWZ9QQDsDot3dEHFGf5.Dwcx1t5Y6y0OfHeII4KMjv0L8(fov);
	}

	// Token: 0x06000364 RID: 868 RVA: 0x00005B8B File Offset: 0x00003D8B
	public static int DvpPGeWoMgpYxkCChck1EiKGF(string fovName)
	{
		return DDWev8uWZ9QQDsDot3dEHFGf5.Dwcx1t5Y6y0OfHeII4KMjv0L8(DDWev8uWZ9QQDsDot3dEHFGf5.DSm31hJ4tjCKANQKT4xTu1AhK[DDWev8uWZ9QQDsDot3dEHFGf5.DzzUhyGOj6SfW8ZGhMVQiS8Z8[fovName]]);
	}

	// Token: 0x06000365 RID: 869 RVA: 0x0002FFE8 File Offset: 0x0002E1E8
	public static int Dwcx1t5Y6y0OfHeII4KMjv0L8(DLRg3z6FYJbM2GDo0bgVvb1gt fov)
	{
		return fov.D46oB5KyFkoyk27Az6x23GTEp ? ((int)(Math.Tan((double)fov.DrR1qKtAzcSxzWyt0GyFNctPs * 0.017453292519943295 / 2.0) / Math.Tan((double)((MainCamera.instance != null) ? MainCamera.instance : Camera.main).fieldOfView * 0.017453292519943295 / 2.0) * (double)Screen.height)) : fov.D5a24cHPJqpRbZFoBQoOOZseE;
	}

	// Token: 0x0400038F RID: 911
	public static DLRg3z6FYJbM2GDo0bgVvb1gt[] DSm31hJ4tjCKANQKT4xTu1AhK = new DLRg3z6FYJbM2GDo0bgVvb1gt[]
	{
		new DLRg3z6FYJbM2GDo0bgVvb1gt("Aimbot FOV", "Aimbot FOV color", null),
		new DLRg3z6FYJbM2GDo0bgVvb1gt("Grab items through walls FOV", "Grab items through walls FOV color", null),
		new DLRg3z6FYJbM2GDo0bgVvb1gt("Independent player info targeting FOV", "Independent player info targeting color", null)
	};

	// Token: 0x04000390 RID: 912
	public static Dictionary<string, int> DzzUhyGOj6SfW8ZGhMVQiS8Z8 = new Dictionary<string, int>();

	// Token: 0x04000391 RID: 913
	private static int Dj80dHv10oTe2BjRfuyLNfgCX = 0;

	// Token: 0x04000392 RID: 914
	private static int DXjj09BgFR0qobq6henB4SyxL = 0;
}
