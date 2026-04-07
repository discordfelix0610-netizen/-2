using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000019 RID: 25
public static class DFlU8T08BXs4ReOjCIX3Pr6xd
{
	// Token: 0x06000083 RID: 131 RVA: 0x0000B950 File Offset: 0x00009B50
	public static Texture2D DmHZnUQoHL8frEq4T060Tdif3(int width, int height, Color color)
	{
		Texture2D texture2D = new Texture2D(width, height);
		texture2D.anisoLevel = 0;
		texture2D.filterMode = 0;
		texture2D.wrapMode = 0;
		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < height; j++)
			{
				texture2D.SetPixel(i, j, color);
			}
		}
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x06000084 RID: 132 RVA: 0x0000B9BC File Offset: 0x00009BBC
	public static void DGKytNvKEHCuqgV9E2vW1diz7(Rect rect, Color color, ref Texture2D texture)
	{
		int num = 0;
		while ((float)num < rect.width)
		{
			int num2 = 0;
			while ((float)num2 < rect.height)
			{
				texture.SetPixel((int)(rect.x + (float)num), texture.height - (int)(rect.y + (float)num2), color);
				num2++;
			}
			num++;
		}
		texture.Apply();
	}

	// Token: 0x06000085 RID: 133 RVA: 0x0000BA2C File Offset: 0x00009C2C
	public static Texture2D DjKDM4LEkmwMMUg2FW83osR6C(Color color)
	{
		Texture2D texture2D = new Texture2D(1, 1);
		texture2D.anisoLevel = 0;
		texture2D.filterMode = 0;
		texture2D.wrapMode = 0;
		texture2D.SetPixel(0, 0, color);
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x06000086 RID: 134 RVA: 0x0000BA70 File Offset: 0x00009C70
	public static Texture2D DNXfdOQ2sA1qyPFEfanNhLE82()
	{
		Texture2D texture2D = new Texture2D(Screen.width, Screen.height);
		texture2D.filterMode = 0;
		texture2D.wrapMode = 0;
		texture2D.anisoLevel = 16;
		int num = 150;
		int num2 = 40;
		float num3 = 200f;
		for (int i = 0; i < Screen.width; i++)
		{
			for (int j = 0; j < Screen.height; j++)
			{
				int num4 = i;
				int num5 = j;
				bool flag = (float)Screen.width - num3 < (float)i;
				if (flag)
				{
					num4 = Screen.width - i;
				}
				bool flag2 = (float)Screen.height - num3 < (float)j;
				if (flag2)
				{
					num5 = Screen.height - j;
				}
				float num6 = Mathf.Clamp(num3 - (float)Mathf.Min(num4, num5), 0f, num3);
				float num7 = (num6 == 0f) ? ((float)num2) : ((float)num2 + (float)(num - num2) * (num6 / num3));
				texture2D.SetPixel(i, j, new Color(0f, 0f, 0f, num7 / 255f));
			}
		}
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x06000087 RID: 135 RVA: 0x0000BBA8 File Offset: 0x00009DA8
	public static Texture2D DBxg0e3HMCaCmWrHlQdei0c2M(int width, int height)
	{
		Texture2D texture2D = new Texture2D(width, height, 4, false);
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				float num = (float)j / (float)(width - 1);
				float num2 = (float)i / (float)(height - 1);
				Color color = Color.HSVToRGB(num, 1f, 1f);
				bool flag = num2 > 0.75f;
				if (flag)
				{
					float num3 = (num2 - 0.75f) / 0.25f;
					color = Color.Lerp(color, Color.white, num3);
				}
				else
				{
					bool flag2 = num2 < 0.25f;
					if (flag2)
					{
						float num4 = Mathf.Abs(num2 - 0.25f) / 0.25f;
						color = Color.Lerp(color, Color.black, num4);
					}
				}
				texture2D.SetPixel(j, i, color);
			}
		}
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x06000088 RID: 136 RVA: 0x0000BC98 File Offset: 0x00009E98
	public static void DlFChybuAYex8vvPraUwkBftp(out Texture2D leftTopCorner, out Texture2D rightTopCorner, out Texture2D leftDownCorner, out Texture2D rightDownCorner, int radius)
	{
		bool flag = DFlU8T08BXs4ReOjCIX3Pr6xd.D0esrMUdzCNKn888rHY3XXqhH.Contains(radius);
		if (flag)
		{
			leftTopCorner = DFlU8T08BXs4ReOjCIX3Pr6xd.DRT0CQDVGudboyKcoJmoLvt0N[radius];
			leftDownCorner = DFlU8T08BXs4ReOjCIX3Pr6xd.Dt9n5TWzSDwWo9oc3GfkdP4Zy[radius];
			rightTopCorner = DFlU8T08BXs4ReOjCIX3Pr6xd.DGC8KkwkMo4cvMSGHUXoLox5b[radius];
			rightDownCorner = DFlU8T08BXs4ReOjCIX3Pr6xd.D3UP6ahunXpUdionvwBhQKm8Q[radius];
		}
		else
		{
			DFlU8T08BXs4ReOjCIX3Pr6xd.D0esrMUdzCNKn888rHY3XXqhH.Add(radius);
			leftTopCorner = new Texture2D(radius + 1, radius + 1);
			for (int i = 0; i < leftTopCorner.width; i++)
			{
				for (int j = 0; j < leftTopCorner.height + 1; j++)
				{
					Vector2Int vector2Int;
					vector2Int..ctor(i, leftTopCorner.height - j);
					bool flag2 = Vector2Int.Distance(new Vector2Int(leftTopCorner.width, leftTopCorner.height), new Vector2Int(i, j)) > (float)radius;
					if (flag2)
					{
						leftTopCorner.SetPixel(vector2Int.x, vector2Int.y, new Color32(0, 0, 0, 0));
					}
					else
					{
						leftTopCorner.SetPixel(vector2Int.x, vector2Int.y, Color.white);
					}
				}
			}
			leftTopCorner.Apply();
			DFlU8T08BXs4ReOjCIX3Pr6xd.DRT0CQDVGudboyKcoJmoLvt0N.Add(radius, leftTopCorner);
			rightTopCorner = new Texture2D(radius + 1, radius + 1);
			for (int k = 0; k < rightTopCorner.width; k++)
			{
				for (int l = 0; l < rightTopCorner.height + 1; l++)
				{
					Vector2Int vector2Int2;
					vector2Int2..ctor(k, rightTopCorner.height - l);
					bool flag3 = Vector2Int.Distance(new Vector2Int(0, rightTopCorner.height), new Vector2Int(k, l)) > (float)radius;
					if (flag3)
					{
						rightTopCorner.SetPixel(vector2Int2.x, vector2Int2.y, new Color32(0, 0, 0, 0));
					}
					else
					{
						rightTopCorner.SetPixel(vector2Int2.x, vector2Int2.y, Color.white);
					}
				}
			}
			rightTopCorner.Apply();
			DFlU8T08BXs4ReOjCIX3Pr6xd.DGC8KkwkMo4cvMSGHUXoLox5b.Add(radius, rightTopCorner);
			leftDownCorner = new Texture2D(radius + 1, radius + 1);
			for (int m = 0; m < leftDownCorner.width; m++)
			{
				for (int n = 0; n < leftDownCorner.height + 1; n++)
				{
					Vector2Int vector2Int3;
					vector2Int3..ctor(m, leftDownCorner.height - n);
					bool flag4 = Vector2Int.Distance(new Vector2Int(leftDownCorner.width, 0), new Vector2Int(m, n)) > (float)radius;
					if (flag4)
					{
						leftDownCorner.SetPixel(vector2Int3.x, vector2Int3.y, new Color32(0, 0, 0, 0));
					}
					else
					{
						leftDownCorner.SetPixel(vector2Int3.x, vector2Int3.y, Color.white);
					}
				}
			}
			leftDownCorner.Apply();
			DFlU8T08BXs4ReOjCIX3Pr6xd.Dt9n5TWzSDwWo9oc3GfkdP4Zy.Add(radius, leftDownCorner);
			rightDownCorner = new Texture2D(radius + 1, radius + 1);
			for (int num = 0; num < rightDownCorner.width; num++)
			{
				for (int num2 = 0; num2 < rightDownCorner.height + 1; num2++)
				{
					Vector2Int vector2Int4;
					vector2Int4..ctor(num, rightDownCorner.height - num2);
					bool flag5 = Vector2Int.Distance(new Vector2Int(0, 0), new Vector2Int(num, num2)) > (float)radius;
					if (flag5)
					{
						rightDownCorner.SetPixel(vector2Int4.x, vector2Int4.y, new Color32(0, 0, 0, 0));
					}
					else
					{
						rightDownCorner.SetPixel(vector2Int4.x, vector2Int4.y, Color.white);
					}
				}
			}
			rightDownCorner.Apply();
			DFlU8T08BXs4ReOjCIX3Pr6xd.D3UP6ahunXpUdionvwBhQKm8Q.Add(radius, rightDownCorner);
		}
	}

	// Token: 0x04000043 RID: 67
	public static List<int> D0esrMUdzCNKn888rHY3XXqhH = new List<int>();

	// Token: 0x04000044 RID: 68
	public static Dictionary<int, Texture2D> DRT0CQDVGudboyKcoJmoLvt0N = new Dictionary<int, Texture2D>();

	// Token: 0x04000045 RID: 69
	public static Dictionary<int, Texture2D> Dt9n5TWzSDwWo9oc3GfkdP4Zy = new Dictionary<int, Texture2D>();

	// Token: 0x04000046 RID: 70
	public static Dictionary<int, Texture2D> DGC8KkwkMo4cvMSGHUXoLox5b = new Dictionary<int, Texture2D>();

	// Token: 0x04000047 RID: 71
	public static Dictionary<int, Texture2D> D3UP6ahunXpUdionvwBhQKm8Q = new Dictionary<int, Texture2D>();
}
