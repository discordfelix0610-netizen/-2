using System;
using UnityEngine;

// Token: 0x0200002F RID: 47
public class BinderTab : TabBase
{
	// Token: 0x0600011F RID: 287 RVA: 0x000045D3 File Offset: 0x000027D3
	public override string GetName()
	{
		return "Binder";
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00004596 File Offset: 0x00002796
	public override TabCount GetTabCounts()
	{
		return TabCount.Three;
	}

	// Token: 0x06000121 RID: 289 RVA: 0x00014514 File Offset: 0x00012714
	public override void DoTab(TabCount tc)
	{
		bool flag = tc == TabCount.One;
		if (flag)
		{
			this.DbE32CoTO6w3N4En2Ls50RXRS[0] = GUILayout.BeginScrollView(this.DbE32CoTO6w3N4En2Ls50RXRS[0], Array.Empty<GUILayoutOption>());
			foreach (DknRM6hRQzgnbdQW0QjbA9GRV dknRM6hRQzgnbdQW0QjbA9GRV in CheatBinder.D7HQM76XNucF8TRtJ6tid2mDb)
			{
				bool flag2 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW(string.Concat(new string[]
				{
					"[",
					(dknRM6hRQzgnbdQW0QjbA9GRV.DA0rYMeu6h9sbwVvOztuO64lY == D4uMyuIGmU030VdhRN0u7Djpz.Keyboard) ? dknRM6hRQzgnbdQW0QjbA9GRV.DumB0nxsijactGnVpgz8BQtlx.ToString() : dknRM6hRQzgnbdQW0QjbA9GRV.DA0rYMeu6h9sbwVvOztuO64lY.ToString(),
					"] ",
					CheatBinder.DeorczdWmYktiW0P65AGtzMPR[dknRM6hRQzgnbdQW0QjbA9GRV.Dn37dIis6URVaoy1MbruUtJ5j].DwuOz4QlMEzoU2kx07vE2537r,
					" > ",
					dknRM6hRQzgnbdQW0QjbA9GRV.Dn37dIis6URVaoy1MbruUtJ5j
				}), -1, true) && !CheatBinder.D01O4l96pOf4PBzfYUYF5h4yy;
				if (flag2)
				{
					BinderTab.DdFIjq5l2x4uqaZ0uCnyaNtfI = false;
					BinderTab.D7QBOM1wJipHR8Id66e4XmmSK = dknRM6hRQzgnbdQW0QjbA9GRV;
				}
			}
			bool flag3 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Add key", -1, true);
			if (flag3)
			{
				BinderTab.DX1jYoDNNmO00XTU7WtHQbbK7 = false;
				BinderTab.DdFIjq5l2x4uqaZ0uCnyaNtfI = true;
			}
			GUILayout.EndScrollView();
		}
		else
		{
			bool flag4 = tc == TabCount.Two;
			if (flag4)
			{
				this.DbE32CoTO6w3N4En2Ls50RXRS[1] = GUILayout.BeginScrollView(this.DbE32CoTO6w3N4En2Ls50RXRS[1], Array.Empty<GUILayoutOption>());
				bool ddFIjq5l2x4uqaZ0uCnyaNtfI = BinderTab.DdFIjq5l2x4uqaZ0uCnyaNtfI;
				if (ddFIjq5l2x4uqaZ0uCnyaNtfI)
				{
					foreach (string text in CheatBinder.D9oYOR0rRzflith6Qe8H5Pz28)
					{
						bool flag5 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW(text, -1, true);
						if (flag5)
						{
							BinderTab.DvRe2YzC0fKNn4AWGC3W4i4Ha = text;
						}
					}
				}
				else
				{
					bool flag6 = BinderTab.D7QBOM1wJipHR8Id66e4XmmSK != null;
					if (flag6)
					{
						GUILayout.Label(string.Concat(new string[]
						{
							"[",
							(BinderTab.D7QBOM1wJipHR8Id66e4XmmSK.DA0rYMeu6h9sbwVvOztuO64lY == D4uMyuIGmU030VdhRN0u7Djpz.Keyboard) ? BinderTab.D7QBOM1wJipHR8Id66e4XmmSK.DumB0nxsijactGnVpgz8BQtlx.ToString() : BinderTab.D7QBOM1wJipHR8Id66e4XmmSK.DA0rYMeu6h9sbwVvOztuO64lY.ToString(),
							"] ",
							CheatBinder.DeorczdWmYktiW0P65AGtzMPR[BinderTab.D7QBOM1wJipHR8Id66e4XmmSK.Dn37dIis6URVaoy1MbruUtJ5j].DwuOz4QlMEzoU2kx07vE2537r,
							" > ",
							BinderTab.D7QBOM1wJipHR8Id66e4XmmSK.Dn37dIis6URVaoy1MbruUtJ5j
						}), Array.Empty<GUILayoutOption>());
						bool flag7 = CheatBinder.DeorczdWmYktiW0P65AGtzMPR[BinderTab.D7QBOM1wJipHR8Id66e4XmmSK.Dn37dIis6URVaoy1MbruUtJ5j].D4a9IHwOsMCyIX10Lpto2GlA8 != null;
						if (flag7)
						{
							GUILayout.Label("Operand: " + CheatBinder.DeorczdWmYktiW0P65AGtzMPR[BinderTab.D7QBOM1wJipHR8Id66e4XmmSK.Dn37dIis6URVaoy1MbruUtJ5j].D4a9IHwOsMCyIX10Lpto2GlA8.GetOperandValue(), Array.Empty<GUILayoutOption>());
							bool flag8 = CheatBinder.DeorczdWmYktiW0P65AGtzMPR[BinderTab.D7QBOM1wJipHR8Id66e4XmmSK.Dn37dIis6URVaoy1MbruUtJ5j].DoHW7CH3G8XNM4PcfoNLtIqp6 == null && DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Change operand", -1, true);
							if (flag8)
							{
								BinderTab.DX1jYoDNNmO00XTU7WtHQbbK7 = !BinderTab.DX1jYoDNNmO00XTU7WtHQbbK7;
							}
						}
						bool flag9 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Change bind", -1, true);
						if (flag9)
						{
							CheatBinder.DD5MiOeY6LjLjE6uDab4dR1O2(BinderTab.D7QBOM1wJipHR8Id66e4XmmSK.Dn37dIis6URVaoy1MbruUtJ5j);
						}
						BinderTab.D7QBOM1wJipHR8Id66e4XmmSK.DA0rYMeu6h9sbwVvOztuO64lY = BinderTab.D7QBOM1wJipHR8Id66e4XmmSK.DA0rYMeu6h9sbwVvOztuO64lY.DwV7vJRTuMvTDQwbPnuO9NqwA("Bind type:", "");
						bool flag10 = BinderTab.D7QBOM1wJipHR8Id66e4XmmSK.Dn37dIis6URVaoy1MbruUtJ5j == "Open menu";
						if (flag10)
						{
							GUILayout.Label("You cannot delete this bind", Array.Empty<GUILayoutOption>());
						}
						else
						{
							bool flag11 = !CheatBinder.D01O4l96pOf4PBzfYUYF5h4yy && DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Remove key", -1, true);
							if (flag11)
							{
								CheatBinder.DuOnP1m1l73tvh5p8O3AX6Mmj.Remove(BinderTab.D7QBOM1wJipHR8Id66e4XmmSK.Dn37dIis6URVaoy1MbruUtJ5j);
								CheatBinder.D7HQM76XNucF8TRtJ6tid2mDb.Remove(BinderTab.D7QBOM1wJipHR8Id66e4XmmSK);
							}
						}
					}
					else
					{
						GUILayout.Label("Select a bind", Array.Empty<GUILayoutOption>());
					}
				}
				GUILayout.EndScrollView();
			}
			else
			{
				this.DbE32CoTO6w3N4En2Ls50RXRS[2] = GUILayout.BeginScrollView(this.DbE32CoTO6w3N4En2Ls50RXRS[2], Array.Empty<GUILayoutOption>());
				bool d01O4l96pOf4PBzfYUYF5h4yy = CheatBinder.D01O4l96pOf4PBzfYUYF5h4yy;
				if (d01O4l96pOf4PBzfYUYF5h4yy)
				{
					GUILayout.Label("Press any key to bind it", Array.Empty<GUILayoutOption>());
				}
				else
				{
					bool ddFIjq5l2x4uqaZ0uCnyaNtfI2 = BinderTab.DdFIjq5l2x4uqaZ0uCnyaNtfI;
					if (ddFIjq5l2x4uqaZ0uCnyaNtfI2)
					{
						foreach (DrJQCNeasma2J3RBy6tRu0C8r drJQCNeasma2J3RBy6tRu0C8r in CheatBinder.DeorczdWmYktiW0P65AGtzMPR.Values)
						{
							bool flag12 = drJQCNeasma2J3RBy6tRu0C8r.DwuOz4QlMEzoU2kx07vE2537r == BinderTab.DvRe2YzC0fKNn4AWGC3W4i4Ha && !CheatBinder.DuOnP1m1l73tvh5p8O3AX6Mmj.Contains(drJQCNeasma2J3RBy6tRu0C8r.D8tYWNvrhBTBNCRGKOfuiWxBI) && DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW(drJQCNeasma2J3RBy6tRu0C8r.D8tYWNvrhBTBNCRGKOfuiWxBI, -1, true);
							if (flag12)
							{
								CheatBinder.DD5MiOeY6LjLjE6uDab4dR1O2(drJQCNeasma2J3RBy6tRu0C8r.D8tYWNvrhBTBNCRGKOfuiWxBI);
							}
						}
					}
					else
					{
						bool dx1jYoDNNmO00XTU7WtHQbbK = BinderTab.DX1jYoDNNmO00XTU7WtHQbbK7;
						if (dx1jYoDNNmO00XTU7WtHQbbK)
						{
							CheatBinder.DeorczdWmYktiW0P65AGtzMPR[BinderTab.D7QBOM1wJipHR8Id66e4XmmSK.Dn37dIis6URVaoy1MbruUtJ5j].D4a9IHwOsMCyIX10Lpto2GlA8.DrawConfigureTab();
						}
					}
				}
				GUILayout.EndScrollView();
			}
		}
	}

	// Token: 0x04000080 RID: 128
	public static bool DdFIjq5l2x4uqaZ0uCnyaNtfI = false;

	// Token: 0x04000081 RID: 129
	public static bool DX1jYoDNNmO00XTU7WtHQbbK7 = false;

	// Token: 0x04000082 RID: 130
	public static DknRM6hRQzgnbdQW0QjbA9GRV D7QBOM1wJipHR8Id66e4XmmSK;

	// Token: 0x04000083 RID: 131
	public static string DvRe2YzC0fKNn4AWGC3W4i4Ha = "";

	// Token: 0x04000084 RID: 132
	public Vector2[] DbE32CoTO6w3N4En2Ls50RXRS = new Vector2[3];
}
