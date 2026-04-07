using System;
using System.Collections.Generic;
using SDG.Unturned;
using UnityEngine;

// Token: 0x0200001A RID: 26
public static class DaykZgFYUc6iiIYc7svVfIhkj
{
	// Token: 0x0600008A RID: 138 RVA: 0x0000C09C File Offset: 0x0000A29C
	public static float DQ58kGr1cpasjDuRv8Ey4ZEwF(string userText, float value, float min, float max, string end = "")
	{
		bool useLegacySliders = VisualOptions.useLegacySliders;
		float result;
		if (useLegacySliders)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.DjC7RrHVFnTLEKcRr4GJPYUqr(userText + value.ToString() + end);
			DfSnf1reQFNwsau1OeZRd0L7V.Db3u39XDVxtjTRVF1GWxyGxMh(-4);
			result = DfSnf1reQFNwsau1OeZRd0L7V.DtxPX6eK8GBye1QpcNMkO3YFn(value, min, max);
		}
		else
		{
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += 14;
			bool flag = !DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
			if (flag)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= 14;
				result = value;
			}
			else
			{
				string text = (Mathf.Round(value * 1000f) * 0.001f).ToString();
				text = ((text.Length > 5) ? text.Substring(0, 5) : text);
				string text2 = userText + text + end;
				int num = (int)GUI.skin.label.CalcSize(new GUIContent(userText + ((int)max).ToString() + ",000" + end)).x + 8;
				GUI.Label(new Rect((float)DfSnf1reQFNwsau1OeZRd0L7V.rectX, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - 14f, (float)num, 14f), text2);
				float num2 = GUI.HorizontalSlider(new Rect((float)(DfSnf1reQFNwsau1OeZRd0L7V.rectX + num), DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - 18f, (float)(DfSnf1reQFNwsau1OeZRd0L7V.width - DfSnf1reQFNwsau1OeZRd0L7V.padding - num), 14f), value, min, max);
				result = num2;
			}
		}
		return result;
	}

	// Token: 0x0600008B RID: 139 RVA: 0x0000C21C File Offset: 0x0000A41C
	public static int DTKpU17XwS1e56z8juEySCHlL(string userText, int value, int min, int max, string end = "")
	{
		bool useLegacySliders = VisualOptions.useLegacySliders;
		int result;
		if (useLegacySliders)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.DjC7RrHVFnTLEKcRr4GJPYUqr(userText + value.ToString() + end);
			DfSnf1reQFNwsau1OeZRd0L7V.Db3u39XDVxtjTRVF1GWxyGxMh(-4);
			result = (int)DfSnf1reQFNwsau1OeZRd0L7V.DtxPX6eK8GBye1QpcNMkO3YFn((float)value, (float)min, (float)max);
		}
		else
		{
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += 14;
			bool flag = !DfSnf1reQFNwsau1OeZRd0L7V.D8746nQE72EhDcV4vDPTu7EQ0();
			if (flag)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DnzcaBHppIMEIei4bGtiG2T80 -= 14;
				result = value;
			}
			else
			{
				string text = userText + value.ToString() + end;
				int num = (int)GUI.skin.label.CalcSize(new GUIContent(userText + max.ToString() + end)).x + 8;
				GUI.Label(new Rect((float)DfSnf1reQFNwsau1OeZRd0L7V.rectX, DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - 14f, (float)num, 14f), text);
				int num2 = (int)GUI.HorizontalSlider(new Rect((float)(DfSnf1reQFNwsau1OeZRd0L7V.rectX + num), DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.y + (float)DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset - 18f, (float)(DfSnf1reQFNwsau1OeZRd0L7V.width - DfSnf1reQFNwsau1OeZRd0L7V.padding - num), 14f), (float)value, (float)min, (float)max);
				result = num2;
			}
		}
		return result;
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00004218 File Offset: 0x00002418
	public static void DI60s4Fl4s7NjOdweSXX9p090<T>(this DLYCZLpMOJSHF7sxhzOh0RHVC<T> es, string selectiveName, string enumName = "") where T : struct
	{
		DaykZgFYUc6iiIYc7svVfIhkj.D6Kt96FszSY7yOElD2rGqDF6r<T>(selectiveName, es, -1, enumName);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x0000C370 File Offset: 0x0000A570
	public static T DwV7vJRTuMvTDQwbPnuO9NqwA<T>(this T src, string selectiveName, string enumName = "") where T : struct
	{
		DLeTlVlGGkjqNg9pzcEBS70Np dleTlVlGGkjqNg9pzcEBS70Np;
		bool flag = !DaykZgFYUc6iiIYc7svVfIhkj.DUZZXkIvQVFBHh8Jti5flQTQk.TryGetValue(src.GetType(), out dleTlVlGGkjqNg9pzcEBS70Np);
		if (flag)
		{
			dleTlVlGGkjqNg9pzcEBS70Np = new DLeTlVlGGkjqNg9pzcEBS70Np(src);
			DaykZgFYUc6iiIYc7svVfIhkj.DUZZXkIvQVFBHh8Jti5flQTQk.Add(src.GetType(), dleTlVlGGkjqNg9pzcEBS70Np);
		}
		DaykZgFYUc6iiIYc7svVfIhkj.DspsWZfRF6wWydPM3t6REwzNW(selectiveName, dleTlVlGGkjqNg9pzcEBS70Np, -1, enumName);
		return (T)((object)dleTlVlGGkjqNg9pzcEBS70Np.DaSZrBrUYHpwrlHmZafE1qLbQ);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x0000C3E0 File Offset: 0x0000A5E0
	public static void DAsmXoUd04WQKAVnS4SrhrQB6(Rect rect, Texture2D tex, Color32 c, bool appendAlpha = true, ScaleMode sm = 0)
	{
		if (appendAlpha)
		{
			c.a = (byte)(CheatUI.ProcessFadeAlpha() * 255f);
		}
		GUI.DrawTexture(rect, tex, sm, true, 0f, c, 0f, 0f);
	}

	// Token: 0x0600008F RID: 143 RVA: 0x0000C428 File Offset: 0x0000A628
	public static void Dpd9OCs6dBHhRQMS2B6yxX0B1(Rect rect, Color32 c, bool appendAlpha = true, ScaleMode sm = 0)
	{
		if (appendAlpha)
		{
			c.a = (byte)(CheatUI.ProcessFadeAlpha() * 255f);
		}
		GUI.DrawTexture(rect, AssetManager.D5lFVht2PaMSWaonGb9IBp3d2, sm, false, 0f, c, 0f, 0f);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00004224 File Offset: 0x00002424
	public static void DEy8qj0Ig7RQlNd2eREb4s020(Rect rect, Action action = null, int padding = 15)
	{
		DaykZgFYUc6iiIYc7svVfIhkj.DlvrGqn0i7OJCrHa8XyL1k0oZ(rect, new Color32(20, 20, 20, byte.MaxValue), new Color32(30, 30, 30, byte.MaxValue), new Color32(24, 24, 24, byte.MaxValue), action, padding);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x0000C474 File Offset: 0x0000A674
	public static void DlvrGqn0i7OJCrHa8XyL1k0oZ(Rect rect, Color32 background, Color32 outline, Color32 content, Action action = null, int padding = 15)
	{
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x - 1f, rect.y - 1f, rect.width + 2f, rect.height + 2f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y, rect.width, rect.height), content, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + 3f, 1f, 2f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 2f, 1f, 1f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 2f, rect.y + 1f, 1f, 1f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 3f, rect.y, 2f, 1f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x - 1f, rect.y - 1f, 6f, 1f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x - 1f, rect.y - 1f, 1f, 6f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y, 1f, 3f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y, 3f, 1f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 1f, 1f, 1f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 1f, rect.y + 3f, 1f, 2f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 2f, rect.y + 2f, 1f, 1f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 3f, rect.y + 1f, 1f, 1f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 5f, rect.y, 2f, 1f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 5f, rect.y - 1f, 6f, 1f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width, rect.y - 1f, 1f, 6f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 1f, rect.y, 1f, 3f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 3f, rect.y, 3f, 1f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 2f, rect.y + 1f, 1f, 1f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + rect.height - 5f, 1f, 2f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + rect.height - 3f, 1f, 1f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 2f, rect.y + rect.height - 2f, 1f, 1f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 3f, rect.y + rect.height - 1f, 2f, 1f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x - 1f, rect.y + rect.height, 6f, 1f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x - 1f, rect.y + rect.height - 5f, 1f, 5f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + rect.height - 1f, 3f, 1f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + rect.height - 3f, 1f, 3f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + rect.height - 2f, 1f, 1f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 1f, rect.y + rect.height - 5f, 1f, 2f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 2f, rect.y + rect.height - 3f, 1f, 1f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 3f, rect.y + rect.height - 2f, 1f, 1f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 5f, rect.y + rect.height - 1f, 2f, 1f), outline, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 5f, rect.y + rect.height, 6f, 1f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width, rect.y + rect.height - 5f, 1f, 6f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 3f, rect.y + rect.height - 1f, 3f, 1f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 1f, rect.y + rect.height - 3f, 1f, 3f), background, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 2f, rect.y + rect.height - 2f, 1f, 3f), background, true, 0);
		bool flag = action == null;
		if (!flag)
		{
			Rect rect2;
			rect2..ctor(rect.x + (float)padding, rect.y + (float)padding, rect.width - (float)(padding * 2), rect.height - (float)(padding * 2));
			DaykZgFYUc6iiIYc7svVfIhkj.Dj2Re0drMXlUk8fER0l38HFNO = rect2;
			GUILayout.BeginArea(rect2);
			try
			{
				action();
			}
			catch (Exception ex)
			{
				Logger.LogDHack("error while draw tab");
				Logger.LogDHack(ex.Message);
				Logger.LogDHack(ex.StackTrace);
			}
			GUILayout.EndArea();
		}
	}

	// Token: 0x06000092 RID: 146 RVA: 0x0000CD50 File Offset: 0x0000AF50
	public static float DU2tOW7wJR6tI2OjD0NmuPxvi(string name, float value, float min, float max, int width = -1)
	{
		Rect rect = GUILayoutUtility.GetRect((float)width, 20f);
		width = (int)rect.width;
		GUI.Label(rect, name);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 15f, rect.width - 2f, 1f), new Color32(26, 26, 26, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + 16f, rect.width, 3f), new Color32(28, 28, 28, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 19f, rect.width - 2f, 1f), new Color32(26, 26, 26, byte.MaxValue), true, 0);
		float num = (CheatUI.PendingAction != null) ? value : GUI.HorizontalSlider(rect, value, min, max);
		int num2 = Mathf.RoundToInt((num - min) / (max - min) * rect.width);
		rect.width = (float)num2;
		bool flag = rect.width > 0f;
		if (flag)
		{
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 15f, rect.width - 2f, 1f), new Color32(186, 102, 102, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + 16f, rect.width, 3f), new Color32(240, 128, 128, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 19f, rect.width - 2f, 1f), new Color32(186, 102, 102, byte.MaxValue), true, 0);
		}
		rect.width = (float)width;
		float num3 = Mathf.Round(value * 10f) * 0.1f;
		Rect rect2;
		rect2..ctor(rect.x + (float)width - 41f, rect.y, 40f, 12f);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(rect2, new Color32(28, 28, 28, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect2.x - 1f, rect.y, 1f, rect2.height), new Color32(28, 28, 28, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect2.x + rect2.width, rect2.y, 1f, rect2.height), new Color32(28, 28, 28, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect2.x, rect2.y - 1f, rect2.width, 1f), new Color32(28, 28, 28, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect2.x, rect2.y + rect2.height, rect2.width, 1f), new Color32(28, 28, 28, byte.MaxValue), true, 0);
		GUI.Label(new Rect(rect2.x + 3f, rect2.y, rect2.width - 3f, rect2.height), num3.ToString());
		GUILayout.Space(12f);
		return num;
	}

	// Token: 0x06000093 RID: 147 RVA: 0x0000D120 File Offset: 0x0000B320
	public static int Dd8LO0vQsbLHzOIjORGxTPXFq(string name, int value, int min, int max, int width = -1)
	{
		Rect rect = GUILayoutUtility.GetRect((float)width, 20f);
		width = (int)rect.width;
		GUI.Label(rect, name);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 15f, rect.width - 2f, 1f), new Color32(26, 26, 26, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + 16f, rect.width, 3f), new Color32(28, 28, 28, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 19f, rect.width - 2f, 1f), new Color32(26, 26, 26, byte.MaxValue), true, 0);
		int num = (CheatUI.PendingAction != null) ? value : ((int)GUI.HorizontalSlider(rect, (float)value, (float)min, (float)max));
		int num2 = Mathf.RoundToInt((float)(num - min) / (float)(max - min) * rect.width);
		rect.width = (float)num2;
		bool flag = rect.width > 0f;
		if (flag)
		{
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 15f, rect.width - 2f, 1f), new Color32(186, 102, 102, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + 16f, rect.width, 3f), new Color32(240, 128, 128, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 19f, rect.width - 2f, 1f), new Color32(186, 102, 102, byte.MaxValue), true, 0);
		}
		rect.width = (float)width;
		float num3 = Mathf.Round((float)value * 10f) * 0.1f;
		Rect rect2;
		rect2..ctor(rect.x + (float)width - 41f, rect.y, 40f, 12f);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(rect2, new Color32(28, 28, 28, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect2.x - 1f, rect.y, 1f, rect2.height), new Color32(28, 28, 28, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect2.x + rect2.width, rect2.y, 1f, rect2.height), new Color32(28, 28, 28, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect2.x, rect2.y - 1f, rect2.width, 1f), new Color32(28, 28, 28, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect2.x, rect2.y + rect2.height, rect2.width, 1f), new Color32(28, 28, 28, byte.MaxValue), true, 0);
		GUI.Label(new Rect(rect2.x + 3f, rect2.y, rect2.width - 3f, rect2.height), num3.ToString());
		return num;
	}

	// Token: 0x06000094 RID: 148 RVA: 0x0000D4EC File Offset: 0x0000B6EC
	public static float DsjqvZeWOjJfMui18A7TyPd9H(float value, float min, float max, int width = -1)
	{
		Rect rect = GUILayoutUtility.GetRect((float)width, 6f);
		width = (int)rect.width;
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 1f, rect.width - 2f, 1f), new Color32(26, 26, 26, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + 2f, rect.width, 3f), new Color32(28, 28, 28, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 5f, rect.width - 2f, 1f), new Color32(26, 26, 26, byte.MaxValue), true, 0);
		float num = (CheatUI.PendingAction != null) ? value : GUI.HorizontalSlider(rect, value, min, max);
		int num2 = Mathf.RoundToInt((num - min) / (max - min) * rect.width);
		rect.width = (float)num2;
		bool flag = rect.width > 0f;
		if (flag)
		{
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 1f, rect.width - 2f, 1f), new Color32(186, 102, 102, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + 2f, rect.width, 3f), new Color32(240, 128, 128, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 5f, rect.width - 2f, 1f), new Color32(186, 102, 102, byte.MaxValue), true, 0);
		}
		rect.width = (float)width;
		return num;
	}

	// Token: 0x06000095 RID: 149 RVA: 0x0000D71C File Offset: 0x0000B91C
	public static bool DeSjXgOmTcIVIUW4IEyHLRpMW(string label, int width = -1, bool checkEnum = true)
	{
		Rect rect = GUILayoutUtility.GetRect((float)width, 20f);
		float num;
		bool flag = !DaykZgFYUc6iiIYc7svVfIhkj.D4GQGWiMYm4Umahmo1NBgsNIf.TryGetValue(label, out num);
		if (flag)
		{
			num = 0f;
			DaykZgFYUc6iiIYc7svVfIhkj.D4GQGWiMYm4Umahmo1NBgsNIf.Add(label, 0f);
		}
		bool flag2 = Event.current.type != 7;
		if (!flag2)
		{
			byte b = (byte)(25f + 35f * num);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 1f, rect.width - 2f, rect.height - 2f), new Color32(b, b, b, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 2f, rect.y, rect.width - 4f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 2f, rect.y + 19f, rect.width - 4f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + 2f, 1f, rect.height - 4f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 1f, rect.y + 2f, 1f, rect.height - 4f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 1f, 1f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 2f, rect.y + 1f, 1f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + rect.height - 2f, 1f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 2f, rect.y + rect.height - 2f, 1f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			GUI.Label(new Rect(rect.x + 20f, rect.y, rect.width - 40f, rect.height), label, AssetManager.Dskx9Co0emife3ApgiERLfLNx);
			bool flag3 = rect.Contains(Event.current.mousePosition) && num <= 0.5f;
			if (flag3)
			{
				num += Mathf.Max(Mathf.Min(Time.deltaTime * 3.8f, 0.5f - (num + Time.deltaTime * 3.8f)), 0f);
			}
			else
			{
				num -= Time.deltaTime * 4.5f;
			}
			num = Mathf.Clamp(num, 0f, (num > 0.5f) ? 1f : 0.5f);
		}
		Vector2 vector = GUIUtility.GUIToScreenPoint(new Vector2(rect.x, rect.y));
		bool flag4 = rect.Contains(Event.current.mousePosition) && Input.GetMouseButtonDown(0) && Event.current.type == null && (!checkEnum || CheatUI.PendingAction == null || !CheatUI.SecondaryWindowRect.Contains(new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y)));
		bool flag5 = flag4 && CheatUI.MainCheatWindowRect.x + 140f < vector.x && CheatUI.MainCheatWindowRect.y + 80f < (float)Screen.height - vector.y;
		if (flag5)
		{
			CheatUI.TempObject = null;
			num = 1f;
		}
		DaykZgFYUc6iiIYc7svVfIhkj.D4GQGWiMYm4Umahmo1NBgsNIf[label] = num;
		return flag4;
	}

	// Token: 0x06000096 RID: 150 RVA: 0x0000DBCC File Offset: 0x0000BDCC
	public static bool DgVBr6DPWvmZc38c3S0EOugex(Rect rect, string label, int width = -1, bool checkEnum = true)
	{
		float num;
		bool flag = !DaykZgFYUc6iiIYc7svVfIhkj.D4GQGWiMYm4Umahmo1NBgsNIf.TryGetValue(label, out num);
		if (flag)
		{
			num = 0f;
			DaykZgFYUc6iiIYc7svVfIhkj.D4GQGWiMYm4Umahmo1NBgsNIf.Add(label, 0f);
		}
		bool flag2 = Event.current.type != 7;
		if (!flag2)
		{
			byte b = (byte)(25f + 35f * num);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 1f, rect.width - 2f, rect.height - 2f), new Color32(b, b, b, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 2f, rect.y, rect.width - 4f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 2f, rect.y + 19f, rect.width - 4f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + 2f, 1f, rect.height - 4f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 1f, rect.y + 2f, 1f, rect.height - 4f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 1f, 1f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 2f, rect.y + 1f, 1f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + rect.height - 2f, 1f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 2f, rect.y + rect.height - 2f, 1f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			GUI.Label(new Rect(rect.x + 20f, rect.y, rect.width - 40f, rect.height), label, AssetManager.Dskx9Co0emife3ApgiERLfLNx);
			bool flag3 = rect.Contains(Event.current.mousePosition) && num <= 0.5f;
			if (flag3)
			{
				num += Mathf.Max(Mathf.Min(Time.deltaTime * 3.8f, 0.5f - (num + Time.deltaTime * 3.8f)), 0f);
			}
			else
			{
				num -= Time.deltaTime * 4.5f;
			}
			num = Mathf.Clamp(num, 0f, (num > 0.5f) ? 1f : 0.5f);
		}
		Vector2 vector = GUIUtility.GUIToScreenPoint(new Vector2(rect.x, rect.y));
		bool flag4 = rect.Contains(Event.current.mousePosition) && Input.GetMouseButtonDown(0) && Event.current.type == null && (!checkEnum || CheatUI.PendingAction == null || !CheatUI.SecondaryWindowRect.Contains(new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y)));
		bool flag5 = flag4 && CheatUI.MainCheatWindowRect.x + 140f < vector.x && CheatUI.MainCheatWindowRect.y + 80f < (float)Screen.height - vector.y;
		if (flag5)
		{
			CheatUI.TempObject = null;
			num = 1f;
		}
		DaykZgFYUc6iiIYc7svVfIhkj.D4GQGWiMYm4Umahmo1NBgsNIf[label] = num;
		return flag4;
	}

	// Token: 0x06000097 RID: 151 RVA: 0x0000E06C File Offset: 0x0000C26C
	public static bool Duo7nWlPqZtk9Elgp6KrbmL2k(string label, Color32 color, int width = -1, bool checkEnum = true)
	{
		Rect rect = GUILayoutUtility.GetRect((float)width, 20f);
		float num;
		bool flag = !DaykZgFYUc6iiIYc7svVfIhkj.D4GQGWiMYm4Umahmo1NBgsNIf.TryGetValue(label, out num);
		if (flag)
		{
			num = 0f;
			DaykZgFYUc6iiIYc7svVfIhkj.D4GQGWiMYm4Umahmo1NBgsNIf.Add(label, 0f);
		}
		bool flag2 = Event.current.type != 7;
		if (!flag2)
		{
			byte b = (byte)(25f + 35f * num);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 1f, rect.width - 2f, rect.height - 2f), new Color32(b, b, b, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 2f, rect.y, rect.width - 4f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 2f, rect.y + 19f, rect.width - 4f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + 2f, 1f, rect.height - 4f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 1f, rect.y + 2f, 1f, rect.height - 4f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 1f, 1f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 2f, rect.y + 1f, 1f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + rect.height - 2f, 1f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 2f, rect.y + rect.height - 2f, 1f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
			GUI.Label(new Rect(rect.x + 20f, rect.y, rect.width - 40f, rect.height), label, AssetManager.Dskx9Co0emife3ApgiERLfLNx);
			bool flag3 = rect.Contains(Event.current.mousePosition) && num <= 0.5f;
			if (flag3)
			{
				num += Time.deltaTime * 3.8f;
			}
			else
			{
				num -= Time.deltaTime * 4.5f;
			}
			num = Mathf.Clamp(num, 0f, (num > 0.5f) ? 1f : 0.5f);
		}
		Vector2 vector = GUIUtility.GUIToScreenPoint(new Vector2(rect.x, rect.y));
		bool flag4 = rect.Contains(Event.current.mousePosition) && Input.GetMouseButtonDown(0) && Event.current.type == null && (!checkEnum || CheatUI.PendingAction == null || !CheatUI.SecondaryWindowRect.Contains(new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y)));
		bool flag5 = flag4 && CheatUI.MainCheatWindowRect.x + 140f < vector.x && CheatUI.MainCheatWindowRect.y + 80f < (float)Screen.height - vector.y;
		if (flag5)
		{
			CheatUI.TempObject = null;
			num = 1f;
		}
		DaykZgFYUc6iiIYc7svVfIhkj.D4GQGWiMYm4Umahmo1NBgsNIf[label] = num;
		Rect rect2;
		rect2..ctor(rect.x + rect.width - 25f, rect.y + 5f, 10f, 10f);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect2.x - 1f, rect2.y - 1f, rect2.width + 2f, rect2.height + 2f), new Color32(55, 55, 55, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(rect2, color, true, 0);
		return flag4;
	}

	// Token: 0x06000098 RID: 152 RVA: 0x0000E588 File Offset: 0x0000C788
	public static void D6Kt96FszSY7yOElD2rGqDF6r<T>(string name, DLYCZLpMOJSHF7sxhzOh0RHVC<T> storage, int width = -1, string valueFormat = "")
	{
		Rect rect = GUILayoutUtility.GetRect((float)width, 40f);
		width = ((width == -1) ? ((int)DaykZgFYUc6iiIYc7svVfIhkj.Dj2Re0drMXlUk8fER0l38HFNO.width) : width);
		GUI.Label(rect, name);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 15f, rect.width - 2f, 22f), new Color32((byte)(28f + 14f * storage.holdTime), (byte)(28f + 14f * storage.holdTime), (byte)(28f + 14f * storage.holdTime), byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 14f, rect.width - 2f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 37f, rect.width - 2f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + 15f, 1f, 22f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 1f, rect.y + 15f, 1f, 22f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
		GUI.Label(new Rect(rect.x + 20f, rect.y + 15f, rect.width - 20f, 22f), string.IsNullOrEmpty(valueFormat) ? storage._enum.ToString() : valueFormat, AssetManager.Dskx9Co0emife3ApgiERLfLNx);
		bool flag = Event.current.type == 7;
		if (flag)
		{
			bool flag2 = CheatUI.TempObject == storage;
			if (flag2)
			{
				storage.holdTime = 1f;
			}
			else
			{
				bool flag3 = rect.Contains(Event.current.mousePosition);
				if (flag3)
				{
					storage.holdTime += Time.deltaTime * 4f;
				}
				else
				{
					storage.holdTime -= Time.deltaTime * 5.2f;
				}
			}
			storage.holdTime = Mathf.Clamp01(storage.holdTime);
			Vector2 vector = GUIUtility.GUIToScreenPoint(new Vector2(rect.x, rect.y));
			bool flag4 = Input.GetMouseButtonDown(0) && rect.Contains(Event.current.mousePosition) && (CheatUI.PendingAction == null || !CheatUI.SecondaryWindowRect.Contains(new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y)));
			if (flag4)
			{
				bool flag5 = CheatUI.TempObject == storage;
				if (flag5)
				{
					CheatUI.TempObject = null;
					CheatUI.ResetPendingAction = true;
				}
				else
				{
					CheatUI.TempObject = storage;
				}
			}
		}
		bool flag6 = CheatUI.TempObject == storage;
		if (flag6)
		{
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 24f, rect.y + 27f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 23f, rect.y + 26f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 22f, rect.y + 25f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 21f, rect.y + 24f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 20f, rect.y + 23f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 19f, rect.y + 24f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 18f, rect.y + 25f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 17f, rect.y + 26f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 16f, rect.y + 27f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.DAaSVBHnHjX6u1wOOVIvdqcYr = storage.enumValues.Length * 20;
			bool flag7 = Event.current.type == 7;
			if (flag7)
			{
				CheatUI.SecondaryWindowRect = new Rect(GUIUtility.GUIToScreenPoint(new Vector2(rect.x, rect.y)).x, GUIUtility.GUIToScreenPoint(new Vector2(rect.x, rect.y)).y + 40f, (float)width, (float)DaykZgFYUc6iiIYc7svVfIhkj.DAaSVBHnHjX6u1wOOVIvdqcYr);
			}
			CheatUI.PendingAction = delegate()
			{
				DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.SecondaryWindowRect.x + 2f, CheatUI.SecondaryWindowRect.y + 2f, CheatUI.SecondaryWindowRect.width - 4f, CheatUI.SecondaryWindowRect.height - 4f), new Color32(28, 28, 28, byte.MaxValue), true, 0);
				int num = 0;
				foreach (object obj in storage.enumValues)
				{
					bool flag8 = DaykZgFYUc6iiIYc7svVfIhkj.DgVBr6DPWvmZc38c3S0EOugex(new Rect(CheatUI.SecondaryWindowRect.x + 2f, CheatUI.SecondaryWindowRect.y + 2f + (float)(num * 20), CheatUI.SecondaryWindowRect.width - 4f, 20f), obj.ToString(), -1, false);
					if (flag8)
					{
						storage._enum = (T)((object)obj);
					}
					num++;
				}
			};
		}
		else
		{
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 24f, rect.y + 23f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 23f, rect.y + 24f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 22f, rect.y + 25f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 21f, rect.y + 26f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 20f, rect.y + 27f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 19f, rect.y + 26f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 18f, rect.y + 25f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 17f, rect.y + 24f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 16f, rect.y + 23f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
		}
	}

	// Token: 0x06000099 RID: 153 RVA: 0x0000EEE8 File Offset: 0x0000D0E8
	public static void DspsWZfRF6wWydPM3t6REwzNW(string name, DLeTlVlGGkjqNg9pzcEBS70Np storage, int width = -1, string valueFormat = "")
	{
		Rect rect = GUILayoutUtility.GetRect((float)width, 40f);
		width = ((width == -1) ? ((int)DaykZgFYUc6iiIYc7svVfIhkj.Dj2Re0drMXlUk8fER0l38HFNO.width) : width);
		GUI.Label(rect, name);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 15f, rect.width - 2f, 22f), new Color32((byte)(28f + 14f * storage.D0NkRNl5VlYt5n5LpUfo1ZEAE), (byte)(28f + 14f * storage.D0NkRNl5VlYt5n5LpUfo1ZEAE), (byte)(28f + 14f * storage.D0NkRNl5VlYt5n5LpUfo1ZEAE), byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 14f, rect.width - 2f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 37f, rect.width - 2f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + 15f, 1f, 22f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 1f, rect.y + 15f, 1f, 22f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
		GUI.Label(new Rect(rect.x + 20f, rect.y + 15f, rect.width - 20f, 22f), string.IsNullOrEmpty(valueFormat) ? storage.DaSZrBrUYHpwrlHmZafE1qLbQ.ToString() : valueFormat, AssetManager.Dskx9Co0emife3ApgiERLfLNx);
		bool flag = Event.current.type == 7;
		if (flag)
		{
			bool flag2 = CheatUI.TempObject == storage;
			if (flag2)
			{
				storage.D0NkRNl5VlYt5n5LpUfo1ZEAE = 1f;
			}
			else
			{
				bool flag3 = rect.Contains(Event.current.mousePosition);
				if (flag3)
				{
					storage.D0NkRNl5VlYt5n5LpUfo1ZEAE += Time.deltaTime * 4f;
				}
				else
				{
					storage.D0NkRNl5VlYt5n5LpUfo1ZEAE -= Time.deltaTime * 5.2f;
				}
			}
			storage.D0NkRNl5VlYt5n5LpUfo1ZEAE = Mathf.Clamp01(storage.D0NkRNl5VlYt5n5LpUfo1ZEAE);
			Vector2 vector = GUIUtility.GUIToScreenPoint(new Vector2(rect.x, rect.y));
			bool flag4 = Input.GetMouseButtonDown(0) && rect.Contains(Event.current.mousePosition) && (CheatUI.PendingAction == null || !CheatUI.SecondaryWindowRect.Contains(new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y)));
			if (flag4)
			{
				bool flag5 = CheatUI.TempObject == storage;
				if (flag5)
				{
					CheatUI.TempObject = null;
					CheatUI.ResetPendingAction = true;
				}
				else
				{
					CheatUI.TempObject = storage;
				}
			}
		}
		bool flag6 = CheatUI.TempObject == storage;
		if (flag6)
		{
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 24f, rect.y + 27f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 23f, rect.y + 26f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 22f, rect.y + 25f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 21f, rect.y + 24f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 20f, rect.y + 23f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 19f, rect.y + 24f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 18f, rect.y + 25f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 17f, rect.y + 26f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 16f, rect.y + 27f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.DAaSVBHnHjX6u1wOOVIvdqcYr = storage.DpPCy294jLgWLN8TjYCq3euRh.Length * 20;
			bool flag7 = Event.current.type == 7;
			if (flag7)
			{
				CheatUI.SecondaryWindowRect = new Rect(GUIUtility.GUIToScreenPoint(new Vector2(rect.x, rect.y)).x, GUIUtility.GUIToScreenPoint(new Vector2(rect.x, rect.y)).y + 40f, (float)width, (float)DaykZgFYUc6iiIYc7svVfIhkj.DAaSVBHnHjX6u1wOOVIvdqcYr);
			}
			CheatUI.PendingAction = delegate()
			{
				DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.SecondaryWindowRect.x + 2f, CheatUI.SecondaryWindowRect.y + 2f, CheatUI.SecondaryWindowRect.width - 4f, CheatUI.SecondaryWindowRect.height - 4f), new Color32(28, 28, 28, byte.MaxValue), true, 0);
				int num = 0;
				foreach (object obj in storage.DpPCy294jLgWLN8TjYCq3euRh)
				{
					bool flag8 = DaykZgFYUc6iiIYc7svVfIhkj.DgVBr6DPWvmZc38c3S0EOugex(new Rect(CheatUI.SecondaryWindowRect.x + 2f, CheatUI.SecondaryWindowRect.y + 2f + (float)(num * 20), CheatUI.SecondaryWindowRect.width - 4f, 20f), obj.ToString(), -1, false);
					if (flag8)
					{
						storage.DaSZrBrUYHpwrlHmZafE1qLbQ = obj;
					}
					num++;
				}
			};
		}
		else
		{
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 24f, rect.y + 23f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 23f, rect.y + 24f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 22f, rect.y + 25f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 21f, rect.y + 26f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 20f, rect.y + 27f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 19f, rect.y + 26f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 18f, rect.y + 25f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 17f, rect.y + 24f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 16f, rect.y + 23f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
		}
	}

	// Token: 0x0600009A RID: 154 RVA: 0x0000F840 File Offset: 0x0000DA40
	public static void DhB02Vz5Dntsqt6LLG3Z5GLmC(string name, DnrMp5JmlCfX5CPUjp4psR8EY storage, int width = -1, string valueFormat = "")
	{
		Rect rect = GUILayoutUtility.GetRect((float)width, 40f);
		width = ((width == -1) ? ((int)DaykZgFYUc6iiIYc7svVfIhkj.Dj2Re0drMXlUk8fER0l38HFNO.width) : width);
		GUI.Label(rect, name);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 15f, rect.width - 2f, 22f), new Color32((byte)(28f + 14f * storage.D7QDb8pHKlix4x4OouRAjxTAn), (byte)(28f + 14f * storage.D7QDb8pHKlix4x4OouRAjxTAn), (byte)(28f + 14f * storage.D7QDb8pHKlix4x4OouRAjxTAn), byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 14f, rect.width - 2f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + 1f, rect.y + 37f, rect.width - 2f, 1f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x, rect.y + 15f, 1f, 22f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 1f, rect.y + 15f, 1f, 22f), new Color32(30, 30, 30, byte.MaxValue), true, 0);
		GUI.Label(new Rect(rect.x + 20f, rect.y + 15f, rect.width - 20f, 22f), string.IsNullOrEmpty(valueFormat) ? storage.ToString() : valueFormat, AssetManager.Dskx9Co0emife3ApgiERLfLNx);
		bool flag = Event.current.type == 7;
		if (flag)
		{
			bool flag2 = CheatUI.TempObject == storage;
			if (flag2)
			{
				storage.D7QDb8pHKlix4x4OouRAjxTAn = 1f;
			}
			else
			{
				bool flag3 = rect.Contains(Event.current.mousePosition);
				if (flag3)
				{
					storage.D7QDb8pHKlix4x4OouRAjxTAn += Time.deltaTime * 4f;
				}
				else
				{
					storage.D7QDb8pHKlix4x4OouRAjxTAn -= Time.deltaTime * 5.2f;
				}
			}
			storage.D7QDb8pHKlix4x4OouRAjxTAn = Mathf.Clamp01(storage.D7QDb8pHKlix4x4OouRAjxTAn);
			bool flag4 = Input.GetMouseButtonDown(0) && rect.Contains(Event.current.mousePosition) && (CheatUI.PendingAction == null || !CheatUI.SecondaryWindowRect.Contains(new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y)));
			if (flag4)
			{
				bool flag5 = CheatUI.TempObject == storage;
				if (flag5)
				{
					CheatUI.TempObject = null;
				}
				else
				{
					CheatUI.TempObject = storage;
				}
			}
		}
		bool flag6 = CheatUI.TempObject == storage;
		if (flag6)
		{
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 24f, rect.y + 27f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 23f, rect.y + 26f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 22f, rect.y + 25f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 21f, rect.y + 24f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 20f, rect.y + 23f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 19f, rect.y + 24f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 18f, rect.y + 25f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 17f, rect.y + 26f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 16f, rect.y + 27f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.DAaSVBHnHjX6u1wOOVIvdqcYr = storage.DBC80mQint9TTMWhmiuoz7Pcr.Length * 20;
			bool flag7 = Event.current.type == 7;
			if (flag7)
			{
				CheatUI.SecondaryWindowRect = new Rect(GUIUtility.GUIToScreenPoint(new Vector2(rect.x, rect.y)).x, GUIUtility.GUIToScreenPoint(new Vector2(rect.x, rect.y)).y + 40f, (float)width, (float)DaykZgFYUc6iiIYc7svVfIhkj.DAaSVBHnHjX6u1wOOVIvdqcYr);
			}
			CheatUI.PendingAction = delegate()
			{
				DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.SecondaryWindowRect.x + 2f, CheatUI.SecondaryWindowRect.y + 2f, CheatUI.SecondaryWindowRect.width - 4f, CheatUI.SecondaryWindowRect.height - 4f), new Color32(28, 28, 28, byte.MaxValue), true, 0);
				int num = 0;
				foreach (string text in storage.DBC80mQint9TTMWhmiuoz7Pcr)
				{
					bool flag8 = DaykZgFYUc6iiIYc7svVfIhkj.DgVBr6DPWvmZc38c3S0EOugex(new Rect(CheatUI.SecondaryWindowRect.x + 2f, CheatUI.SecondaryWindowRect.y + 2f + (float)(num * 20), CheatUI.SecondaryWindowRect.width - 4f, 20f), text.ToString(), -1, false);
					if (flag8)
					{
						storage.DIfmWLpgUpPHGJIK4TzUdKAaL = text;
					}
					num++;
				}
			};
		}
		else
		{
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 24f, rect.y + 23f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 23f, rect.y + 24f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 22f, rect.y + 25f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 21f, rect.y + 26f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 20f, rect.y + 27f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 19f, rect.y + 26f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 18f, rect.y + 25f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 17f, rect.y + 24f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(rect.x + rect.width - 16f, rect.y + 23f, 1f, 1f), new Color32(91, 91, 91, byte.MaxValue), true, 0);
		}
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00010170 File Offset: 0x0000E370
	public static float DPzTsdassF12YMRHbilTjviHK(float val)
	{
		bool flag = val % 1f != 0f;
		float result;
		try
		{
			result = float.Parse(GUILayout.TextField(val.ToString() + (flag ? "" : ",0"), Array.Empty<GUILayoutOption>()));
		}
		catch
		{
			result = 0f;
		}
		return result;
	}

	// Token: 0x0600009C RID: 156 RVA: 0x000101DC File Offset: 0x0000E3DC
	public static int DTREaj04rYhqLEciJcVs7hAPN(int val)
	{
		int result;
		try
		{
			result = int.Parse(GUILayout.TextField(val.ToString(), Array.Empty<GUILayoutOption>()));
		}
		catch
		{
			result = 0;
		}
		return result;
	}

	// Token: 0x0600009D RID: 157 RVA: 0x0001021C File Offset: 0x0000E41C
	public static void DlgqSsPEvfuYLm8x01tw03LWA(Rect rect, Color32 color, int radius)
	{
		Texture2D tex;
		Texture2D tex2;
		Texture2D tex3;
		Texture2D tex4;
		DFlU8T08BXs4ReOjCIX3Pr6xd.DlFChybuAYex8vvPraUwkBftp(out tex, out tex2, out tex3, out tex4, radius);
		Rect rect2;
		rect2..ctor(rect.x, rect.y, (float)radius, (float)radius);
		DaykZgFYUc6iiIYc7svVfIhkj.DAsmXoUd04WQKAVnS4SrhrQB6(rect2, tex, color, true, 0);
		rect2.x = rect.xMax - (float)radius;
		DaykZgFYUc6iiIYc7svVfIhkj.DAsmXoUd04WQKAVnS4SrhrQB6(rect2, tex2, color, true, 0);
		rect2.x = rect.x;
		rect2.y = rect.yMax - (float)radius;
		DaykZgFYUc6iiIYc7svVfIhkj.DAsmXoUd04WQKAVnS4SrhrQB6(rect2, tex3, color, true, 0);
		rect2.x = rect.xMax - (float)radius;
		DaykZgFYUc6iiIYc7svVfIhkj.DAsmXoUd04WQKAVnS4SrhrQB6(rect2, tex4, color, true, 0);
		GUI.DrawTexture(new Rect(rect.x + (float)radius, rect.y, rect.width - (float)(2 * radius), (float)radius), Texture2D.whiteTexture, 0, true, 1f, color, 0f, 0f);
		GUI.DrawTexture(new Rect(rect.x + (float)radius, rect.yMax - (float)radius, rect.width - (float)(2 * radius), (float)radius), Texture2D.whiteTexture, 0, true, 1f, color, 0f, 0f);
		GUI.DrawTexture(new Rect(rect.x, rect.y + (float)radius, (float)radius, rect.height - (float)(2 * radius)), Texture2D.whiteTexture, 0, true, 1f, color, 0f, 0f);
		GUI.DrawTexture(new Rect(rect.xMax - (float)radius, rect.y + (float)radius, (float)radius, rect.height - (float)(2 * radius)), Texture2D.whiteTexture, 0, true, 1f, color, 0f, 0f);
		GUI.DrawTexture(new Rect(rect.x + (float)radius, rect.y + (float)radius, rect.width - (float)(2 * radius), rect.height - (float)(2 * radius)), Texture2D.whiteTexture, 0, true, 1f, color, 0f, 0f);
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00010438 File Offset: 0x0000E638
	public static void DZqEau6X3ETmAyBQOKk9sKOK3(Rect rect, Color32 color, Color32 solidColor, int radius)
	{
		Texture2D tex;
		Texture2D tex2;
		Texture2D tex3;
		Texture2D tex4;
		DFlU8T08BXs4ReOjCIX3Pr6xd.DlFChybuAYex8vvPraUwkBftp(out tex, out tex2, out tex3, out tex4, radius);
		Rect rect2;
		rect2..ctor(rect.x, rect.y, (float)radius, (float)radius);
		DaykZgFYUc6iiIYc7svVfIhkj.DAsmXoUd04WQKAVnS4SrhrQB6(rect2, tex, color, true, 0);
		rect2.x = rect.xMax - (float)radius;
		DaykZgFYUc6iiIYc7svVfIhkj.DAsmXoUd04WQKAVnS4SrhrQB6(rect2, tex2, color, true, 0);
		rect2.x = rect.x;
		rect2.y = rect.yMax - (float)radius;
		DaykZgFYUc6iiIYc7svVfIhkj.DAsmXoUd04WQKAVnS4SrhrQB6(rect2, tex3, color, true, 0);
		rect2.x = rect.xMax - (float)radius;
		DaykZgFYUc6iiIYc7svVfIhkj.DAsmXoUd04WQKAVnS4SrhrQB6(rect2, tex4, color, true, 0);
		GUI.DrawTexture(new Rect(rect.x + (float)radius, rect.y, rect.width - (float)(2 * radius), (float)radius), Texture2D.whiteTexture, 0, true, 1f, color, 0f, 0f);
		GUI.DrawTexture(new Rect(rect.x + (float)radius, rect.yMax - (float)radius, rect.width - (float)(2 * radius), (float)radius), Texture2D.whiteTexture, 0, true, 1f, color, 0f, 0f);
		GUI.DrawTexture(new Rect(rect.x, rect.y + (float)radius, (float)radius, rect.height - (float)(2 * radius)), Texture2D.whiteTexture, 0, true, 1f, color, 0f, 0f);
		GUI.DrawTexture(new Rect(rect.xMax - (float)radius, rect.y + (float)radius, (float)radius, rect.height - (float)(2 * radius)), Texture2D.whiteTexture, 0, true, 1f, color, 0f, 0f);
		GUI.DrawTexture(new Rect(rect.x + (float)radius, rect.y + (float)radius, rect.width - (float)(2 * radius), rect.height - (float)(2 * radius)), Texture2D.whiteTexture, 0, true, 1f, solidColor, 0f, 0f);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00010654 File Offset: 0x0000E854
	[Binddable("Misc options", "ClearUIEffects")]
	public static void DW1M1JbVIAJB50PM9mr00lySi()
	{
		GameObjectPoolDictionary gameObjectPoolDictionary = DGniMVCrTEzsxwx1s0xbKwSDy.DK96iAe0g4JY1uadynxVkRLNM<GameObjectPoolDictionary>(typeof(EffectManager), "pool", null);
		EffectManager obj = DGniMVCrTEzsxwx1s0xbKwSDy.DK96iAe0g4JY1uadynxVkRLNM<EffectManager>(typeof(EffectManager), "manager", null);
		gameObjectPoolDictionary.DestroyAll();
		DGniMVCrTEzsxwx1s0xbKwSDy.D2aZ3esj9mFKhm0CtdBLFkGVg(typeof(EffectManager), "destroyAllDebris", obj, Array.Empty<object>());
		DGniMVCrTEzsxwx1s0xbKwSDy.D2aZ3esj9mFKhm0CtdBLFkGVg(typeof(EffectManager), "destroyAllUI", obj, Array.Empty<object>());
	}

	// Token: 0x04000048 RID: 72
	public static Rect Dj2Re0drMXlUk8fER0l38HFNO = Rect.zero;

	// Token: 0x04000049 RID: 73
	public static Dictionary<string, float> D4GQGWiMYm4Umahmo1NBgsNIf = new Dictionary<string, float>();

	// Token: 0x0400004A RID: 74
	public static Dictionary<Type, DLeTlVlGGkjqNg9pzcEBS70Np> DUZZXkIvQVFBHh8Jti5flQTQk = new Dictionary<Type, DLeTlVlGGkjqNg9pzcEBS70Np>();

	// Token: 0x0400004B RID: 75
	private static int DAaSVBHnHjX6u1wOOVIvdqcYr = 0;
}
