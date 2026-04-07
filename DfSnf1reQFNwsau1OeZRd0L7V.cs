using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SDG.Unturned;
using UnityEngine;

// Token: 0x02000028 RID: 40
public class DfSnf1reQFNwsau1OeZRd0L7V
{
	// Token: 0x17000004 RID: 4
	// (get) Token: 0x060000EA RID: 234 RVA: 0x00012648 File Offset: 0x00010848
	// (set) Token: 0x060000EB RID: 235 RVA: 0x0000444D File Offset: 0x0000264D
	public static DSLOWoZ2oyya70KtsC6jGiNLV currentArea
	{
		get
		{
			return DfSnf1reQFNwsau1OeZRd0L7V.DMR2Ksmpi22zbsXodW1ukugUj[DfSnf1reQFNwsau1OeZRd0L7V.DMR2Ksmpi22zbsXodW1ukugUj.Count - 1];
		}
		set
		{
			DfSnf1reQFNwsau1OeZRd0L7V.DMR2Ksmpi22zbsXodW1ukugUj[DfSnf1reQFNwsau1OeZRd0L7V.DMR2Ksmpi22zbsXodW1ukugUj.Count - 1] = value;
		}
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x060000EC RID: 236 RVA: 0x00012670 File Offset: 0x00010870
	// (set) Token: 0x060000ED RID: 237 RVA: 0x00004468 File Offset: 0x00002668
	public static DI2BUzxIvV3ZP6DiCLEwQfxOM currentScroll
	{
		get
		{
			return (DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Drllx3RwVGmMEOOrwUNt0IRQq.Count > 0) ? DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Drllx3RwVGmMEOOrwUNt0IRQq[DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Drllx3RwVGmMEOOrwUNt0IRQq.Count - 1] : null;
		}
		set
		{
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Drllx3RwVGmMEOOrwUNt0IRQq[DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Drllx3RwVGmMEOOrwUNt0IRQq.Count - 1] = value;
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x060000EE RID: 238 RVA: 0x000126B8 File Offset: 0x000108B8
	public static bool hasScroll
	{
		get
		{
			return DfSnf1reQFNwsau1OeZRd0L7V.currentScroll != null;
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x060000EF RID: 239 RVA: 0x000126D4 File Offset: 0x000108D4
	public static int width
	{
		get
		{
			return DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc ? ((int)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.width / DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSLo403VbboCJ2EVNisMnYdQW - 4) : ((int)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.width);
		}
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x060000F0 RID: 240 RVA: 0x00012724 File Offset: 0x00010924
	public static int padding
	{
		get
		{
			return (DfSnf1reQFNwsau1OeZRd0L7V.hasScroll && (!DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc || DfSnf1reQFNwsau1OeZRd0L7V.currentArea.D7vpNSVYVTcvmI680Em8Lp492 == DfSnf1reQFNwsau1OeZRd0L7V.currentArea.D7vpNSVYVTcvmI680Em8Lp492 + 1) && DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.Dil0egnUEVJYbTZvsqqD7Pkjm > DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.Do0sKlf9v20dsDAGGtp0EXYK2) ? 22 : 0;
		}
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x060000F1 RID: 241 RVA: 0x0001277C File Offset: 0x0001097C
	public static int rectX
	{
		get
		{
			return (DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc ? ((int)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.x + (int)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.width / DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSLo403VbboCJ2EVNisMnYdQW * DfSnf1reQFNwsau1OeZRd0L7V.currentArea.D7vpNSVYVTcvmI680Em8Lp492 + 2) : ((int)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.x)) + DfSnf1reQFNwsau1OeZRd0L7V.DGEfofyFJU7QGEjOsK6kMv2ys;
		}
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x0000448D File Offset: 0x0000268D
	public static void Dg4uk5Q0PF2k6IDLIRvsQLLzV(Rect rect)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.DMR2Ksmpi22zbsXodW1ukugUj.Add(new DSLOWoZ2oyya70KtsC6jGiNLV(rect));
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x000044A1 File Offset: 0x000026A1
	public static void DjyVS6vd5yyN7kGFM48QY45Gz()
	{
		DfSnf1reQFNwsau1OeZRd0L7V.DGEfofyFJU7QGEjOsK6kMv2ys = 0;
		DfSnf1reQFNwsau1OeZRd0L7V.DMR2Ksmpi22zbsXodW1ukugUj.RemoveAt(DfSnf1reQFNwsau1OeZRd0L7V.DMR2Ksmpi22zbsXodW1ukugUj.Count - 1);
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x000127EC File Offset: 0x000109EC
	public static void DqfgZjwLidBiMCt04KCcLFAHp(int elementsCount, int offset = 20)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += offset;
		bool flag = !DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
		if (flag)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= offset;
		}
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc = true;
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSLo403VbboCJ2EVNisMnYdQW = elementsCount;
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.D7vpNSVYVTcvmI680Em8Lp492 = -1;
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x000044C1 File Offset: 0x000026C1
	public static void DDi8L4ZpqMt0RiWHSS6bTpCuL()
	{
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc = false;
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x0001284C File Offset: 0x00010A4C
	public static void DjC7RrHVFnTLEKcRr4GJPYUqr(string text)
	{
		int num = Mathf.CeilToInt(GUI.skin.label.CalcSize(new GUIContent(text)).x / (float)DfSnf1reQFNwsau1OeZRd0L7V.width);
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += 18 * num;
		bool flag = DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
		if (flag)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Dh5CqEsffsdq19KpPFPWoSCUf = DM8CK1fBEY75ZXizDVscfA3jN.Text;
			GUI.Label(new Rect((float)(DfSnf1reQFNwsau1OeZRd0L7V.rectX + 2), DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - (float)(18 * num), (float)(DfSnf1reQFNwsau1OeZRd0L7V.width - 4), (float)(14 * num)), text);
		}
		else
		{
			bool flag2 = !DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc;
			if (flag2)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= 18 * num;
			}
		}
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00012918 File Offset: 0x00010B18
	public static void DWQqDm2OUiuJfakQz7xxUv6ZS(string text, string tooltip)
	{
		int num = Mathf.CeilToInt(GUI.skin.label.CalcSize(new GUIContent(text)).x / (float)DfSnf1reQFNwsau1OeZRd0L7V.width);
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += 18 * num;
		bool flag = DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
		if (flag)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Dh5CqEsffsdq19KpPFPWoSCUf = DM8CK1fBEY75ZXizDVscfA3jN.Text;
			Rect rect;
			rect..ctor((float)(DfSnf1reQFNwsau1OeZRd0L7V.rectX + 2), DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - (float)(18 * num), (float)(DfSnf1reQFNwsau1OeZRd0L7V.width - 4), (float)(14 * num));
			GUI.Label(rect, text);
			bool flag2 = rect.Contains(DfSnf1reQFNwsau1OeZRd0L7V.DkDp7OHeD63pWhWIgYmyf8Ehv);
			if (flag2)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.tooltips.Add(new ValueTuple<Rect, string>(new Rect(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y + 20f * GraphicsSettings.userInterfaceScale, 600f, 30f), tooltip));
			}
		}
		else
		{
			bool flag3 = !DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc;
			if (flag3)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= 18 * num;
			}
		}
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x00012A44 File Offset: 0x00010C44
	public static bool DkkAdSSbuRb9MN6rdIm2n00Fy(string text)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += (int)GUI.skin.button.fixedHeight + 4;
		bool flag = DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
		bool result;
		if (flag)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Dh5CqEsffsdq19KpPFPWoSCUf = DM8CK1fBEY75ZXizDVscfA3jN.Button;
			result = GUI.Button(new Rect((float)DfSnf1reQFNwsau1OeZRd0L7V.rectX, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - GUI.skin.button.fixedHeight - 4f, (float)(DfSnf1reQFNwsau1OeZRd0L7V.width - DfSnf1reQFNwsau1OeZRd0L7V.padding), GUI.skin.button.fixedHeight), text);
		}
		else
		{
			bool flag2 = !DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc;
			if (flag2)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= (int)GUI.skin.button.fixedHeight + 4;
			}
			result = false;
		}
		return result;
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00012B24 File Offset: 0x00010D24
	public static bool DTjppcpGDUT2B9FP9X3Myxj0F(string text, string tooltip)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += (int)GUI.skin.button.fixedHeight + 4;
		bool flag = DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
		bool result;
		if (flag)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Dh5CqEsffsdq19KpPFPWoSCUf = DM8CK1fBEY75ZXizDVscfA3jN.Button;
			Rect rect;
			rect..ctor((float)DfSnf1reQFNwsau1OeZRd0L7V.rectX, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - GUI.skin.button.fixedHeight - 4f, (float)(DfSnf1reQFNwsau1OeZRd0L7V.width - DfSnf1reQFNwsau1OeZRd0L7V.padding), GUI.skin.button.fixedHeight);
			bool flag2 = rect.Contains(DfSnf1reQFNwsau1OeZRd0L7V.DkDp7OHeD63pWhWIgYmyf8Ehv);
			if (flag2)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.tooltips.Add(new ValueTuple<Rect, string>(new Rect(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y + 20f * GraphicsSettings.userInterfaceScale, 600f, 30f), tooltip));
			}
			result = GUI.Button(rect, text);
		}
		else
		{
			bool flag3 = !DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc;
			if (flag3)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= (int)GUI.skin.button.fixedHeight + 4;
			}
			result = false;
		}
		return result;
	}

	// Token: 0x060000FA RID: 250 RVA: 0x00012C64 File Offset: 0x00010E64
	public static bool DkXnn404kBIEA72bP8BbJDL4m(string text, GUIStyle style)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += (int)style.fixedHeight + 8;
		bool flag = DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
		bool result;
		if (flag)
		{
			result = GUI.Button(new Rect((float)DfSnf1reQFNwsau1OeZRd0L7V.rectX, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - GUI.skin.button.fixedHeight - 8f, (float)(DfSnf1reQFNwsau1OeZRd0L7V.width - DfSnf1reQFNwsau1OeZRd0L7V.padding), GUI.skin.button.fixedHeight), text, style);
		}
		else
		{
			bool flag2 = !DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc;
			if (flag2)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= (int)style.fixedHeight + 8;
			}
			result = false;
		}
		return result;
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00012D28 File Offset: 0x00010F28
	public static void Db3u39XDVxtjTRVF1GWxyGxMh(int space)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += space;
		bool flag = !DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
		if (flag)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= space;
		}
	}

	// Token: 0x060000FC RID: 252 RVA: 0x000044CF File Offset: 0x000026CF
	public static void Da662xCyJHcFgFmNX5hMXpnBj(int space)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.DGEfofyFJU7QGEjOsK6kMv2ys += space;
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00012D68 File Offset: 0x00010F68
	public static bool DWnLZLClk4N2xZeIiy0ybZfm1(bool variable, string text)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += (int)GUI.skin.toggle.fixedHeight + 4;
		bool flag = DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
		bool result;
		if (flag)
		{
			bool flag2 = DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Dh5CqEsffsdq19KpPFPWoSCUf == DM8CK1fBEY75ZXizDVscfA3jN.Button;
			if (flag2)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.Db3u39XDVxtjTRVF1GWxyGxMh(4);
			}
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Dh5CqEsffsdq19KpPFPWoSCUf = DM8CK1fBEY75ZXizDVscfA3jN.Toggle;
			Rect rect;
			rect..ctor((float)DfSnf1reQFNwsau1OeZRd0L7V.rectX, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - GUI.skin.toggle.fixedHeight - 4f, (float)(DfSnf1reQFNwsau1OeZRd0L7V.width - DfSnf1reQFNwsau1OeZRd0L7V.padding), GUI.skin.toggle.fixedHeight);
			result = GUI.Toggle(rect, variable, text);
		}
		else
		{
			bool flag3 = !DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc;
			if (flag3)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= (int)GUI.skin.toggle.fixedHeight + 4;
			}
			result = variable;
		}
		return result;
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00012E6C File Offset: 0x0001106C
	public static bool DTwEDOd1fABNBqGJ99o6cWQ2r(bool variable, string text, GUIStyle style)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += (int)GUI.skin.toggle.fixedHeight + 4;
		bool flag = DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
		bool result;
		if (flag)
		{
			bool flag2 = DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Dh5CqEsffsdq19KpPFPWoSCUf == DM8CK1fBEY75ZXizDVscfA3jN.Button;
			if (flag2)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.Db3u39XDVxtjTRVF1GWxyGxMh(4);
			}
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Dh5CqEsffsdq19KpPFPWoSCUf = DM8CK1fBEY75ZXizDVscfA3jN.Toggle;
			Rect rect;
			rect..ctor((float)DfSnf1reQFNwsau1OeZRd0L7V.rectX, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - GUI.skin.toggle.fixedHeight - 4f, (float)(DfSnf1reQFNwsau1OeZRd0L7V.width - DfSnf1reQFNwsau1OeZRd0L7V.padding), GUI.skin.toggle.fixedHeight);
			result = GUI.Toggle(rect, variable, text, style);
		}
		else
		{
			bool flag3 = !DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc;
			if (flag3)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= (int)GUI.skin.toggle.fixedHeight + 4;
			}
			result = variable;
		}
		return result;
	}

	// Token: 0x060000FF RID: 255 RVA: 0x00012F70 File Offset: 0x00011170
	public static bool DWC8oXz9MJAzSpE0PvO2rKPZ6(bool variable, string text, string tooltip)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += (int)GUI.skin.toggle.fixedHeight + 4;
		bool flag = DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
		bool result;
		if (flag)
		{
			bool flag2 = DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Dh5CqEsffsdq19KpPFPWoSCUf == DM8CK1fBEY75ZXizDVscfA3jN.Button;
			if (flag2)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.Db3u39XDVxtjTRVF1GWxyGxMh(4);
			}
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Dh5CqEsffsdq19KpPFPWoSCUf = DM8CK1fBEY75ZXizDVscfA3jN.Toggle;
			Rect rect;
			rect..ctor((float)DfSnf1reQFNwsau1OeZRd0L7V.rectX, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - GUI.skin.toggle.fixedHeight - 4f, (float)(DfSnf1reQFNwsau1OeZRd0L7V.width - DfSnf1reQFNwsau1OeZRd0L7V.padding), GUI.skin.toggle.fixedHeight);
			bool flag3 = rect.Contains(DfSnf1reQFNwsau1OeZRd0L7V.DkDp7OHeD63pWhWIgYmyf8Ehv);
			if (flag3)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.tooltips.Add(new ValueTuple<Rect, string>(new Rect(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y + 20f * GraphicsSettings.userInterfaceScale, 600f, 30f), tooltip));
			}
			result = GUI.Toggle(rect, variable, text);
		}
		else
		{
			bool flag4 = !DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc;
			if (flag4)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= (int)GUI.skin.toggle.fixedHeight + 4;
			}
			result = variable;
		}
		return result;
	}

	// Token: 0x06000100 RID: 256 RVA: 0x000130CC File Offset: 0x000112CC
	public static void D0BVsZC5n6wHVwe0oLn1cpW73(Texture2D texture, int width = -1, int height = 100)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += height + 4;
		bool flag = DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
		if (flag)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Dh5CqEsffsdq19KpPFPWoSCUf = DM8CK1fBEY75ZXizDVscfA3jN.Box;
			bool flag2 = texture != null;
			if (flag2)
			{
				GUI.DrawTexture(new Rect((float)DfSnf1reQFNwsau1OeZRd0L7V.rectX, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - (float)(height + 4), (float)((width == -1) ? DfSnf1reQFNwsau1OeZRd0L7V.width : width), (float)height), texture, 2);
			}
		}
		else
		{
			bool flag3 = !DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc;
			if (flag3)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= height + 4;
			}
		}
	}

	// Token: 0x06000101 RID: 257 RVA: 0x0001317C File Offset: 0x0001137C
	public static void DsNvAlKQcg7bvoBm3U7Tog9Qc(string text, int height = 14)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += height + 4;
		bool flag = DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
		if (flag)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Dh5CqEsffsdq19KpPFPWoSCUf = DM8CK1fBEY75ZXizDVscfA3jN.Box;
			GUI.Box(new Rect((float)DfSnf1reQFNwsau1OeZRd0L7V.rectX, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - (float)(height + 4), (float)DfSnf1reQFNwsau1OeZRd0L7V.width, (float)height), text, GUI.skin.customStyles[0]);
		}
		else
		{
			bool flag2 = !DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc;
			if (flag2)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= height + 4;
			}
		}
	}

	// Token: 0x06000102 RID: 258 RVA: 0x00013224 File Offset: 0x00011424
	public static float DtxPX6eK8GBye1QpcNMkO3YFn(float value, float minValue, float maxValue)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += (int)GUI.skin.horizontalSlider.fixedHeight + 4;
		bool flag = DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
		float result;
		if (flag)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Dh5CqEsffsdq19KpPFPWoSCUf = DM8CK1fBEY75ZXizDVscfA3jN.InputField;
			result = GUI.HorizontalSlider(new Rect((float)DfSnf1reQFNwsau1OeZRd0L7V.rectX, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - GUI.skin.horizontalSlider.fixedHeight - 4f, (float)(DfSnf1reQFNwsau1OeZRd0L7V.width - DfSnf1reQFNwsau1OeZRd0L7V.padding - DfSnf1reQFNwsau1OeZRd0L7V.DGEfofyFJU7QGEjOsK6kMv2ys), GUI.skin.horizontalSlider.fixedHeight), value, minValue, maxValue);
		}
		else
		{
			bool flag2 = !DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc;
			if (flag2)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= (int)GUI.skin.horizontalSlider.fixedHeight + 4;
			}
			result = value;
		}
		return result;
	}

	// Token: 0x06000103 RID: 259 RVA: 0x0001330C File Offset: 0x0001150C
	public static bool D8746nQE72EhDcV4vDPTu7EQ0()
	{
		return DfSnf1reQFNwsau1OeZRd0L7V.currentScroll == null || (DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.DMugGm6fP79PqDyr5FLkIcOzS <= DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.DwHweJAxnqdPsjHW4h03PRHCA + DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.Do0sKlf9v20dsDAGGtp0EXYK2 && DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.DwHweJAxnqdPsjHW4h03PRHCA < DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.DMugGm6fP79PqDyr5FLkIcOzS - DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.D5rdnR0bYPYKhV0CUMOAOcgx8 / 2 - 1);
	}

	// Token: 0x06000104 RID: 260 RVA: 0x00013374 File Offset: 0x00011574
	public static string DU36E0og0g8UV2SBcoFJK589u(string text)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += (int)GUI.skin.textField.fixedHeight + 4;
		bool flag = DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
		string result;
		if (flag)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Dh5CqEsffsdq19KpPFPWoSCUf = DM8CK1fBEY75ZXizDVscfA3jN.InputField;
			result = GUI.TextField(new Rect((float)DfSnf1reQFNwsau1OeZRd0L7V.rectX, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - GUI.skin.textField.fixedHeight - 4f, (float)(DfSnf1reQFNwsau1OeZRd0L7V.width - DfSnf1reQFNwsau1OeZRd0L7V.padding), GUI.skin.textField.fixedHeight), text);
		}
		else
		{
			bool flag2 = !DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DfJ6Rak14rfLcE8Hh23PfDeqc;
			if (flag2)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= (int)GUI.skin.textField.fixedHeight + 4;
			}
			result = text;
		}
		return result;
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00013454 File Offset: 0x00011654
	public static float DNvsu1DaPitPrsvCs93LGQo56(float val)
	{
		bool flag = val % 1f != 0f;
		return float.Parse(DfSnf1reQFNwsau1OeZRd0L7V.DU36E0og0g8UV2SBcoFJK589u(val.ToString() + (flag ? "" : ",0")));
	}

	// Token: 0x06000106 RID: 262 RVA: 0x000044DD File Offset: 0x000026DD
	public static int DgH0C7uRyoY0mLlzCtmuRX9ZL(int val)
	{
		return int.Parse(DfSnf1reQFNwsau1OeZRd0L7V.DU36E0og0g8UV2SBcoFJK589u(val.ToString()));
	}

	// Token: 0x06000107 RID: 263 RVA: 0x000044F0 File Offset: 0x000026F0
	public static int DuVXJcgvxINGvrmz0jsys9OIL(Rect rect, int value, int minValue, int maxValue)
	{
		return DfSnf1reQFNwsau1OeZRd0L7V.DCK2JRqvl2la8rtOuOiBxxdyZ(rect, rect, value, minValue, maxValue);
	}

	// Token: 0x06000108 RID: 264 RVA: 0x000134A0 File Offset: 0x000116A0
	public static int DCK2JRqvl2la8rtOuOiBxxdyZ(Rect rect, Rect scrollViewport, int value, int minValue, int maxValue)
	{
		int num = value;
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(rect, new Color32(50, 50, 52, byte.MaxValue), true, 0);
		int num2 = (int)((float)num * ((rect.height - 44f) / (float)(maxValue - minValue)));
		Rect rect2;
		rect2..ctor(rect.x + 2f, rect.y + 2f + (float)num2, rect.width - 4f, 40f);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(rect2, DWK9DMjzE0wRZcqckpmpdih9e.DfFkPz3sJxYUGNwkPBA6cOEFl("Menu lines color"), true, 0);
		bool flag = !Input.GetMouseButton(0) || Input.GetMouseButtonUp(0);
		if (flag)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.D30aF0CB0hipTzXlpbMJJZg2S = false;
		}
		bool flag2 = Input.GetMouseButtonDown(0) && rect2.Contains(DfSnf1reQFNwsau1OeZRd0L7V.DkDp7OHeD63pWhWIgYmyf8Ehv);
		if (flag2)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.D30aF0CB0hipTzXlpbMJJZg2S = true;
			DfSnf1reQFNwsau1OeZRd0L7V.DiFUEvwBsjba1OVdk122HFxp6 = rect;
		}
		bool flag3 = DfSnf1reQFNwsau1OeZRd0L7V.D30aF0CB0hipTzXlpbMJJZg2S && rect == DfSnf1reQFNwsau1OeZRd0L7V.DiFUEvwBsjba1OVdk122HFxp6;
		if (flag3)
		{
			float num3 = DfSnf1reQFNwsau1OeZRd0L7V.DkDp7OHeD63pWhWIgYmyf8Ehv.y - ((float)Screen.height - Input.mousePosition.y);
			float num4 = rect.height - rect2.height - 4f;
			float num5 = (float)(maxValue - minValue);
			float num6 = num3 / num4;
			float num7 = num6 * num5;
			num -= Mathf.RoundToInt(num7);
		}
		bool flag4 = Input.mouseScrollDelta.y != 0f && scrollViewport.Contains(DfSnf1reQFNwsau1OeZRd0L7V.DkDp7OHeD63pWhWIgYmyf8Ehv);
		if (flag4)
		{
			num -= (int)(Input.mouseScrollDelta.y * 8f);
		}
		return Mathf.Clamp(num, minValue, maxValue);
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00013634 File Offset: 0x00011834
	public static void D51mir0dK9ZG5OB2WaoNonywA(Vector2 scrollPosition)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Drllx3RwVGmMEOOrwUNt0IRQq.Add(new DI2BUzxIvV3ZP6DiCLEwQfxOM((int)scrollPosition.y, (int)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.height - DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset, (int)scrollPosition.x));
	}

	// Token: 0x0600010A RID: 266 RVA: 0x0001368C File Offset: 0x0001188C
	public static Vector2 DfVhIPstCeu7wyJDzM0zzLl5n()
	{
		int num = (DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.DMugGm6fP79PqDyr5FLkIcOzS > DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.Do0sKlf9v20dsDAGGtp0EXYK2) ? DfSnf1reQFNwsau1OeZRd0L7V.DCK2JRqvl2la8rtOuOiBxxdyZ(new Rect((float)DfSnf1reQFNwsau1OeZRd0L7V.rectX + DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.width - 16f, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.DG1IHZpJ9eu4D6F0Qv9PYzCTz, 16f, (float)DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.Do0sKlf9v20dsDAGGtp0EXYK2), new Rect((float)DfSnf1reQFNwsau1OeZRd0L7V.rectX, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.DG1IHZpJ9eu4D6F0Qv9PYzCTz, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.width, (float)DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.Do0sKlf9v20dsDAGGtp0EXYK2), DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.DwHweJAxnqdPsjHW4h03PRHCA, 0, DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.DMugGm6fP79PqDyr5FLkIcOzS - DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.Do0sKlf9v20dsDAGGtp0EXYK2) : 0;
		int dmugGm6fP79PqDyr5FLkIcOzS = DfSnf1reQFNwsau1OeZRd0L7V.currentScroll.DMugGm6fP79PqDyr5FLkIcOzS;
		DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Drllx3RwVGmMEOOrwUNt0IRQq.RemoveAt(DfSnf1reQFNwsau1OeZRd0L7V.currentArea.Drllx3RwVGmMEOOrwUNt0IRQq.Count - 1);
		return new Vector2((float)dmugGm6fP79PqDyr5FLkIcOzS, (float)num);
	}

	// Token: 0x0600010B RID: 267 RVA: 0x000137A4 File Offset: 0x000119A4
	public static void Update()
	{
		foreach (ValueTuple<Rect, string> valueTuple in DfSnf1reQFNwsau1OeZRd0L7V.tooltips)
		{
			GUI.Label(valueTuple.Item1, valueTuple.Item2);
		}
		DfSnf1reQFNwsau1OeZRd0L7V.tooltips.Clear();
		DfSnf1reQFNwsau1OeZRd0L7V.DkDp7OHeD63pWhWIgYmyf8Ehv = new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y);
	}

	// Token: 0x04000061 RID: 97
	public static List<DSLOWoZ2oyya70KtsC6jGiNLV> DMR2Ksmpi22zbsXodW1ukugUj = new List<DSLOWoZ2oyya70KtsC6jGiNLV>();

	// Token: 0x04000062 RID: 98
	[TupleElementNames(new string[]
	{
		"rect",
		"tooltip"
	})]
	public static List<ValueTuple<Rect, string>> tooltips = new List<ValueTuple<Rect, string>>();

	// Token: 0x04000063 RID: 99
	public static bool D30aF0CB0hipTzXlpbMJJZg2S = false;

	// Token: 0x04000064 RID: 100
	public static Rect DiFUEvwBsjba1OVdk122HFxp6;

	// Token: 0x04000065 RID: 101
	public static Vector2 DkDp7OHeD63pWhWIgYmyf8Ehv;

	// Token: 0x04000066 RID: 102
	public static int DGEfofyFJU7QGEjOsK6kMv2ys = 0;
}
