using System;
using UnityEngine;

// Token: 0x02000030 RID: 48
public class ConsoleTab : TabBase
{
	// Token: 0x06000124 RID: 292 RVA: 0x00004607 File Offset: 0x00002807
	public override string GetName()
	{
		return "Console";
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00004596 File Offset: 0x00002796
	public override TabCount GetTabCounts()
	{
		return TabCount.Three;
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00014A20 File Offset: 0x00012C20
	public override void DoTab(TabCount tc)
	{
		bool flag = tc == TabCount.One;
		if (flag)
		{
			base.DASl4VN3xc6lVBv0v4I15gyat("Unity logs");
			this.DaTuzbQbiZSmn83OHl73ZEA9O[0] = GUILayout.BeginScrollView(this.DaTuzbQbiZSmn83OHl73ZEA9O[0], Array.Empty<GUILayoutOption>());
			foreach (string text in Logger.UnityLogs)
			{
				GUILayout.Label(text, Array.Empty<GUILayoutOption>());
			}
			GUILayout.EndScrollView();
		}
		else
		{
			bool flag2 = tc == TabCount.Two;
			if (flag2)
			{
				base.DASl4VN3xc6lVBv0v4I15gyat("Unturned logs");
				this.DaTuzbQbiZSmn83OHl73ZEA9O[1] = GUILayout.BeginScrollView(this.DaTuzbQbiZSmn83OHl73ZEA9O[1], Array.Empty<GUILayoutOption>());
				foreach (string text2 in Logger.UnturnedLogs)
				{
					GUILayout.Label(text2, Array.Empty<GUILayoutOption>());
				}
				GUILayout.EndScrollView();
			}
			else
			{
				base.DASl4VN3xc6lVBv0v4I15gyat("DHack logs");
				this.DaTuzbQbiZSmn83OHl73ZEA9O[2] = GUILayout.BeginScrollView(this.DaTuzbQbiZSmn83OHl73ZEA9O[2], Array.Empty<GUILayoutOption>());
				foreach (string text3 in Logger.DHackLogs)
				{
					GUILayout.Label(text3, Array.Empty<GUILayoutOption>());
				}
				GUILayout.EndScrollView();
			}
		}
	}

	// Token: 0x04000085 RID: 133
	public Vector2[] DaTuzbQbiZSmn83OHl73ZEA9O = new Vector2[3];
}
