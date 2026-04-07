using System;
using System.Collections.Generic;
using imColorPicker;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x02000008 RID: 8
	public static class ColorPicker
	{
		// Token: 0x06000041 RID: 65 RVA: 0x00004A38 File Offset: 0x00002C38
		public static void DrawColorPicker(string label, ref global::UnityEngine.Color color, bool compact, global::UnityEngine.GUIStyle labelStyle, global::UnityEngine.Color textColor, int colorPickerID)
		{
			if (!global::Unturned_IMW.ColorPicker.openStates.ContainsKey(colorPickerID))
			{
				global::Unturned_IMW.ColorPicker.openStates[colorPickerID] = false;
			}
			if (!global::Unturned_IMW.ColorPicker.openStates[colorPickerID])
			{
				return;
			}
			if (!global::Unturned_IMW.ColorPicker.pickers.ContainsKey(colorPickerID))
			{
				global::Unturned_IMW.ColorPicker.pickers[colorPickerID] = new global::imColorPicker.IMColorPicker(color);
			}
			else
			{
				global::Unturned_IMW.ColorPicker.pickers[colorPickerID].color = color;
			}
			global::UnityEngine.GUILayout.BeginVertical(global::UnityEngine.GUI.skin.box, global::System.Array.Empty<global::UnityEngine.GUILayoutOption>());
			global::UnityEngine.GUILayout.Label(label, labelStyle, global::System.Array.Empty<global::UnityEngine.GUILayoutOption>());
			global::Unturned_IMW.ColorPicker.pickers[colorPickerID].DrawColorPicker();
			color = global::Unturned_IMW.ColorPicker.pickers[colorPickerID].color;
			global::UnityEngine.GUILayout.EndVertical();
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00004AFC File Offset: 0x00002CFC
		public static void DrawColorPickerButton(string label, ref global::UnityEngine.Color color, int colorPickerID, global::UnityEngine.GUIStyle labelStyle, global::UnityEngine.Color textColor, global::UnityEngine.Color accentColor, global::UnityEngine.Rect menuWindowRect)
		{
			global::UnityEngine.GUILayout.BeginHorizontal(global::System.Array.Empty<global::UnityEngine.GUILayoutOption>());
			global::UnityEngine.GUILayout.Label(label, new global::UnityEngine.GUIStyle(labelStyle)
			{
				fontSize = 0xE,
				normal = 
				{
					textColor = textColor
				}
			}, new global::UnityEngine.GUILayoutOption[]
			{
				global::UnityEngine.GUILayout.Width(100f)
			});
			global::UnityEngine.Rect rect = global::UnityEngine.GUILayoutUtility.GetRect(80f, 30f);
			global::Unturned_IMW.Drawing.DrawRect(rect, color, null);
			if (global::UnityEngine.Event.current.type == null && rect.Contains(global::UnityEngine.Event.current.mousePosition))
			{
				if (!global::Unturned_IMW.ColorPicker.openStates.ContainsKey(colorPickerID))
				{
					global::Unturned_IMW.ColorPicker.openStates[colorPickerID] = false;
				}
				global::Unturned_IMW.ColorPicker.openStates[colorPickerID] = !global::Unturned_IMW.ColorPicker.openStates[colorPickerID];
				global::UnityEngine.Event.current.Use();
			}
			global::Unturned_IMW.Drawing.DrawRect(new global::UnityEngine.Rect(rect.x, rect.y, rect.width, 1f), global::UnityEngine.Color.white, null);
			global::Unturned_IMW.Drawing.DrawRect(new global::UnityEngine.Rect(rect.x, rect.y + rect.height - 1f, rect.width, 1f), global::UnityEngine.Color.white, null);
			global::Unturned_IMW.Drawing.DrawRect(new global::UnityEngine.Rect(rect.x, rect.y, 1f, rect.height), global::UnityEngine.Color.white, null);
			global::Unturned_IMW.Drawing.DrawRect(new global::UnityEngine.Rect(rect.x + rect.width - 1f, rect.y, 1f, rect.height), global::UnityEngine.Color.white, null);
			global::UnityEngine.GUILayout.EndHorizontal();
			global::UnityEngine.GUILayout.Space(5f);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00004C94 File Offset: 0x00002E94
		// Note: this type is marked as 'beforefieldinit'.
		static ColorPicker()
		{
		}

		// Token: 0x0400004E RID: 78
		private static global::System.Collections.Generic.Dictionary<int, bool> openStates = new global::System.Collections.Generic.Dictionary<int, bool>();

		// Token: 0x0400004F RID: 79
		private static global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rect> buttonRects = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rect>();

		// Token: 0x04000050 RID: 80
		private static global::System.Collections.Generic.Dictionary<int, global::Unturned_IMW.ColorRef> colorRefs = new global::System.Collections.Generic.Dictionary<int, global::Unturned_IMW.ColorRef>();

		// Token: 0x04000051 RID: 81
		private static global::System.Collections.Generic.Dictionary<int, global::imColorPicker.IMColorPicker> pickers = new global::System.Collections.Generic.Dictionary<int, global::imColorPicker.IMColorPicker>();
	}
}
