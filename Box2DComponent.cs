using System;
using System.Collections.Generic;
using SDG.Unturned;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x0200000C RID: 12
	public static class Box2DComponent
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00005978 File Offset: 0x00003B78
		public static bool Draw2DBoxForPlayer(global::SDG.Unturned.Player player, global::UnityEngine.Camera activeCamera, global::UnityEngine.Color boxColor, global::UnityEngine.Color outlineColor, float transparency, out float boxTopY, out float boxBottomY, out float boxLeftX)
		{
			boxTopY = 0f;
			boxBottomY = 0f;
			boxLeftX = 0f;
			return !(player == null) && !(player.transform == null) && !(activeCamera == null) && !global::Unturned_IMW.AntiSpy.IsSpying && !global::Unturned_IMW.Menu.Config.misc.antiSpyPanicMode && global::Unturned_IMW.Box2DComponent.Draw2DBoxForObject(player.transform, activeCamera, boxColor, outlineColor, transparency, out boxTopY, out boxBottomY, out boxLeftX);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000059F0 File Offset: 0x00003BF0
		public static bool Draw2DBoxForZombie(global::SDG.Unturned.Zombie zombie, global::UnityEngine.Camera activeCamera, global::UnityEngine.Color boxColor, global::UnityEngine.Color outlineColor, float transparency, out float boxTopY, out float boxBottomY, out float boxLeftX)
		{
			boxTopY = 0f;
			boxBottomY = 0f;
			boxLeftX = 0f;
			return !(zombie == null) && !(zombie.transform == null) && !(activeCamera == null) && !global::Unturned_IMW.AntiSpy.IsSpying && !global::Unturned_IMW.Menu.Config.misc.antiSpyPanicMode && global::Unturned_IMW.Box2DComponent.Draw2DBoxForObject(zombie.transform, activeCamera, boxColor, outlineColor, transparency, out boxTopY, out boxBottomY, out boxLeftX);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00005A68 File Offset: 0x00003C68
		private static bool Draw2DBoxForObject(global::UnityEngine.Transform targetTransform, global::UnityEngine.Camera activeCamera, global::UnityEngine.Color boxColor, global::UnityEngine.Color outlineColor, float transparency, out float boxTopY, out float boxBottomY, out float boxLeftX)
		{
			boxTopY = 0f;
			boxBottomY = 0f;
			boxLeftX = 0f;
			if (targetTransform == null || activeCamera == null)
			{
				return false;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> objectPoints = global::Unturned_IMW.Box2DComponent.GetObjectPoints(targetTransform);
			if (objectPoints.Count == 0)
			{
				return false;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Vector2> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector2>();
			foreach (global::UnityEngine.Vector3 vector in objectPoints)
			{
				global::UnityEngine.Vector3 vector2 = activeCamera.WorldToScreenPoint(vector);
				if (vector2.z > 0f)
				{
					vector2.y = (float)global::UnityEngine.Screen.height - vector2.y;
					list.Add(new global::UnityEngine.Vector2(vector2.x, vector2.y));
				}
			}
			if (list.Count == 0)
			{
				return false;
			}
			float num = float.MaxValue;
			float num2 = float.MinValue;
			float num3 = float.MaxValue;
			float num4 = float.MinValue;
			foreach (global::UnityEngine.Vector2 vector3 in list)
			{
				if (vector3.x < num)
				{
					num = vector3.x;
				}
				if (vector3.x > num2)
				{
					num2 = vector3.x;
				}
				if (vector3.y < num3)
				{
					num3 = vector3.y;
				}
				if (vector3.y > num4)
				{
					num4 = vector3.y;
				}
			}
			boxTopY = num4;
			boxBottomY = num3;
			boxLeftX = num;
			if (num < 0f || num2 > (float)global::UnityEngine.Screen.width || num3 < 0f || num4 > (float)global::UnityEngine.Screen.height)
			{
				num = global::UnityEngine.Mathf.Max(0f, num);
				num2 = global::UnityEngine.Mathf.Min((float)global::UnityEngine.Screen.width, num2);
				num3 = global::UnityEngine.Mathf.Max(0f, num3);
				num4 = global::UnityEngine.Mathf.Min((float)global::UnityEngine.Screen.height, num4);
			}
			if (num2 <= num || num4 <= num3)
			{
				return false;
			}
			global::UnityEngine.Rect rect;
			rect..ctor(num, num3, num2 - num, num4 - num3);
			global::UnityEngine.Color color;
			color..ctor(boxColor.r, boxColor.g, boxColor.b, transparency);
			global::UnityEngine.Texture2D textureForColor = global::Unturned_IMW.Box2DComponent.GetTextureForColor(color);
			if (textureForColor != null)
			{
				global::UnityEngine.Color color2 = global::UnityEngine.GUI.color;
				global::UnityEngine.GUI.color = color;
				global::UnityEngine.GUI.DrawTexture(rect, textureForColor);
				global::UnityEngine.GUI.color = color2;
			}
			global::Unturned_IMW.Box2DComponent.DrawOutline(rect, outlineColor);
			return true;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00005CBC File Offset: 0x00003EBC
		private static void DrawOutline(global::UnityEngine.Rect rect, global::UnityEngine.Color outlineColor)
		{
			global::Unturned_IMW.Drawing.DrawRect(new global::UnityEngine.Rect(rect.x, rect.y, rect.width, 1f), outlineColor, null);
			global::Unturned_IMW.Drawing.DrawRect(new global::UnityEngine.Rect(rect.x, rect.y + rect.height - 1f, rect.width, 1f), outlineColor, null);
			global::Unturned_IMW.Drawing.DrawRect(new global::UnityEngine.Rect(rect.x, rect.y, 1f, rect.height), outlineColor, null);
			global::Unturned_IMW.Drawing.DrawRect(new global::UnityEngine.Rect(rect.x + rect.width - 1f, rect.y, 1f, rect.height), outlineColor, null);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00005D80 File Offset: 0x00003F80
		private static global::UnityEngine.Texture2D GetTextureForColor(global::UnityEngine.Color color)
		{
			global::UnityEngine.Color key;
			key..ctor(color.r, color.g, color.b, global::UnityEngine.Mathf.Round(color.a * 100f) / 100f);
			if (!global::Unturned_IMW.Box2DComponent.textureCache.ContainsKey(key))
			{
				global::Unturned_IMW.Box2DComponent.textureCache[key] = global::Unturned_IMW.Box2DComponent.MakeTex(1, 1, color);
			}
			return global::Unturned_IMW.Box2DComponent.textureCache[key];
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00005DE8 File Offset: 0x00003FE8
		public static global::System.Collections.Generic.List<global::UnityEngine.Vector3> GetObjectPoints(global::UnityEngine.Transform targetTransform)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			if (targetTransform == null)
			{
				return list;
			}
			global::UnityEngine.Collider[] componentsInChildren = targetTransform.GetComponentsInChildren<global::UnityEngine.Collider>();
			if (componentsInChildren != null && componentsInChildren.Length != 0)
			{
				foreach (global::UnityEngine.Collider collider in componentsInChildren)
				{
					if (!(collider == null))
					{
						global::UnityEngine.Bounds bounds = collider.bounds;
						global::UnityEngine.Vector3 center = bounds.center;
						global::UnityEngine.Vector3 extents = bounds.extents;
						list.Add(center + new global::UnityEngine.Vector3(-extents.x, extents.y, extents.z));
						list.Add(center + new global::UnityEngine.Vector3(extents.x, extents.y, extents.z));
						list.Add(center + new global::UnityEngine.Vector3(-extents.x, extents.y, -extents.z));
						list.Add(center + new global::UnityEngine.Vector3(extents.x, extents.y, -extents.z));
						list.Add(center + new global::UnityEngine.Vector3(-extents.x, -extents.y, extents.z));
						list.Add(center + new global::UnityEngine.Vector3(extents.x, -extents.y, extents.z));
						list.Add(center + new global::UnityEngine.Vector3(-extents.x, -extents.y, -extents.z));
						list.Add(center + new global::UnityEngine.Vector3(extents.x, -extents.y, -extents.z));
						list.Add(center + new global::UnityEngine.Vector3(0f, extents.y, extents.z));
						list.Add(center + new global::UnityEngine.Vector3(0f, extents.y, -extents.z));
						list.Add(center + new global::UnityEngine.Vector3(-extents.x, extents.y, 0f));
						list.Add(center + new global::UnityEngine.Vector3(extents.x, extents.y, 0f));
						list.Add(center + new global::UnityEngine.Vector3(0f, -extents.y, extents.z));
						list.Add(center + new global::UnityEngine.Vector3(0f, -extents.y, -extents.z));
						list.Add(center + new global::UnityEngine.Vector3(-extents.x, -extents.y, 0f));
						list.Add(center + new global::UnityEngine.Vector3(extents.x, -extents.y, 0f));
						list.Add(center + new global::UnityEngine.Vector3(-extents.x, 0f, extents.z));
						list.Add(center + new global::UnityEngine.Vector3(extents.x, 0f, extents.z));
						list.Add(center + new global::UnityEngine.Vector3(-extents.x, 0f, -extents.z));
						list.Add(center + new global::UnityEngine.Vector3(extents.x, 0f, -extents.z));
					}
				}
			}
			else
			{
				global::UnityEngine.Transform transform = targetTransform.Find("Character/Skeleton");
				if (transform == null)
				{
					transform = targetTransform.Find("Skeleton");
				}
				if (transform != null)
				{
					foreach (global::UnityEngine.Transform transform2 in transform.GetComponentsInChildren<global::UnityEngine.Transform>())
					{
						if (transform2 != null && transform2 != transform)
						{
							list.Add(transform2.position);
						}
					}
				}
				else
				{
					global::UnityEngine.Vector3 position = targetTransform.position;
					float num = 2f;
					float num2 = 0.5f;
					list.Add(position + new global::UnityEngine.Vector3(-num2, num, 0f));
					list.Add(position + new global::UnityEngine.Vector3(num2, num, 0f));
					list.Add(position + new global::UnityEngine.Vector3(-num2, 0f, 0f));
					list.Add(position + new global::UnityEngine.Vector3(num2, 0f, 0f));
					list.Add(position + new global::UnityEngine.Vector3(-num2, -num, 0f));
					list.Add(position + new global::UnityEngine.Vector3(num2, -num, 0f));
				}
			}
			return list;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000062A5 File Offset: 0x000044A5
		public static void DrawHealthbarForPlayer(global::SDG.Unturned.Player player, global::UnityEngine.Camera activeCamera, float boxLeftX, float boxTopY, float boxBottomY, global::UnityEngine.Color healthbarColor, global::UnityEngine.Color backgroundColor, byte health, byte maxHealth)
		{
			if (player == null || player.transform == null || activeCamera == null)
			{
				return;
			}
			if (global::Unturned_IMW.AntiSpy.IsSpying)
			{
				return;
			}
			global::Unturned_IMW.Box2DComponent.DrawHealthbar(boxLeftX, boxTopY, boxBottomY, healthbarColor, backgroundColor, health, maxHealth);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000062E4 File Offset: 0x000044E4
		public static void DrawHealthbarForZombie(global::SDG.Unturned.Zombie zombie, global::UnityEngine.Camera activeCamera, float boxLeftX, float boxTopY, float boxBottomY, global::UnityEngine.Color healthbarColor, global::UnityEngine.Color backgroundColor, ushort health, ushort maxHealth)
		{
			if (zombie == null || zombie.transform == null || activeCamera == null)
			{
				return;
			}
			if (global::Unturned_IMW.AntiSpy.IsSpying)
			{
				return;
			}
			global::Unturned_IMW.Box2DComponent.DrawHealthbar(boxLeftX, boxTopY, boxBottomY, healthbarColor, backgroundColor, (byte)global::UnityEngine.Mathf.Clamp((int)health, 0, 0xFF), (byte)global::UnityEngine.Mathf.Clamp((int)maxHealth, 0, 0xFF));
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00006344 File Offset: 0x00004544
		private static void DrawHealthbar(float boxLeftX, float boxTopY, float boxBottomY, global::UnityEngine.Color healthbarColor, global::UnityEngine.Color backgroundColor, byte health, byte maxHealth)
		{
			if (maxHealth == 0)
			{
				return;
			}
			if (boxTopY <= 0f || boxBottomY <= 0f || boxLeftX <= 0f)
			{
				return;
			}
			float num = 4f;
			float num2 = boxBottomY - boxTopY;
			if (num2 <= 0f)
			{
				return;
			}
			float num3 = global::UnityEngine.Mathf.Clamp01((float)health / (float)maxHealth);
			float num4 = boxLeftX - num - 2f;
			if (num4 < 0f || num4 > (float)global::UnityEngine.Screen.width || boxTopY < 0f || boxTopY > (float)global::UnityEngine.Screen.height)
			{
				return;
			}
			global::Unturned_IMW.Drawing.DrawRect(new global::UnityEngine.Rect(num4, boxTopY, num, num2), backgroundColor, null);
			float num5 = num2 * num3;
			if (num5 > 0f)
			{
				global::Unturned_IMW.Drawing.DrawRect(new global::UnityEngine.Rect(num4, boxTopY + (num2 - num5), num, num5), healthbarColor, null);
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000063F8 File Offset: 0x000045F8
		private static global::UnityEngine.Texture2D MakeTex(int width, int height, global::UnityEngine.Color col)
		{
			global::UnityEngine.Color[] array = new global::UnityEngine.Color[width * height];
			global::UnityEngine.Color color;
			color..ctor(col.r, col.g, col.b, 1f);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = color;
			}
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(width, height, 4, false);
			texture2D.SetPixels(array);
			texture2D.Apply();
			return texture2D;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00006458 File Offset: 0x00004658
		// Note: this type is marked as 'beforefieldinit'.
		static Box2DComponent()
		{
		}

		// Token: 0x0400005A RID: 90
		private static global::System.Collections.Generic.Dictionary<global::UnityEngine.Color, global::UnityEngine.Texture2D> textureCache = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Color, global::UnityEngine.Texture2D>();

		// Token: 0x0400005B RID: 91
		private const float OUTLINE_THICKNESS = 1f;
	}
}
