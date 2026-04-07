using System;
using SDG.Unturned;
using UnityEngine;

// Token: 0x0200000C RID: 12
public static class DdauFwIKhaNzxbJ8jXbUGtHeL
{
	// Token: 0x06000045 RID: 69 RVA: 0x0000813C File Offset: 0x0000633C
	public static void DYwxTRfAKOBkYnFKaT9D4o2DG()
	{
		DdauFwIKhaNzxbJ8jXbUGtHeL.DtGBZ5KcA5PyamaLjR070v9bw = (MiscOptions.Dfop5zVMvNxyKExIhOmwPL0bb ? DcvmKOeszTLJaefiL9LQjBA3U.Dyv9JIGucfkgSAfMmssGN4PpK : ((MainCamera.instance != null) ? MainCamera.instance : Camera.current));
		bool flag = DdauFwIKhaNzxbJ8jXbUGtHeL.DtGBZ5KcA5PyamaLjR070v9bw != null;
		if (flag)
		{
			DdauFwIKhaNzxbJ8jXbUGtHeL.DdCqwpt13wXM6OPvWtwPdReHF = DdauFwIKhaNzxbJ8jXbUGtHeL.DtGBZ5KcA5PyamaLjR070v9bw.worldToCameraMatrix;
			DdauFwIKhaNzxbJ8jXbUGtHeL.D8bjH4TBAlpZPvtKmn2dYVN0J = DdauFwIKhaNzxbJ8jXbUGtHeL.DtGBZ5KcA5PyamaLjR070v9bw.projectionMatrix;
		}
	}

	// Token: 0x06000046 RID: 70 RVA: 0x00003FC4 File Offset: 0x000021C4
	public static bool D5tuW37lJs2i9k7DlAYef6br0(D9GvFjjLoOBB5Fw1bmxdO6sfl category, Vector3 pos)
	{
		return DdauFwIKhaNzxbJ8jXbUGtHeL.DCDY6JezgMh3HAx9m3YHJu530(category, pos) && pos.DJshatX8VfmZMgudoeEaqblTt();
	}

	// Token: 0x06000047 RID: 71 RVA: 0x00003FD8 File Offset: 0x000021D8
	public static bool DfTk5EMC764lz0uC1v7QvIxra(D9GvFjjLoOBB5Fw1bmxdO6sfl category, GameObject gameObject)
	{
		return DdauFwIKhaNzxbJ8jXbUGtHeL.DCDY6JezgMh3HAx9m3YHJu530(category, gameObject.transform.position) && gameObject.transform.position.DJshatX8VfmZMgudoeEaqblTt();
	}

	// Token: 0x06000048 RID: 72 RVA: 0x00004000 File Offset: 0x00002200
	public static bool DfJH9q77195Lt2MePpdVsUSko(D9GvFjjLoOBB5Fw1bmxdO6sfl category, GameObject gameObject)
	{
		return DdauFwIKhaNzxbJ8jXbUGtHeL.DCDY6JezgMh3HAx9m3YHJu530(category, gameObject.transform.position);
	}

	// Token: 0x06000049 RID: 73 RVA: 0x000081A8 File Offset: 0x000063A8
	public static bool DCDY6JezgMh3HAx9m3YHJu530(D9GvFjjLoOBB5Fw1bmxdO6sfl category, Vector3 position)
	{
		return !category.DvG8xDNGQcZXoiwBRSmX5JGcA || (Player.player.transform.position - position).sqrMagnitude <= (float)(category.DNUVxlEKDV9ukgUnKRGMEIn39 * category.DNUVxlEKDV9ukgUnKRGMEIn39);
	}

	// Token: 0x0600004A RID: 74 RVA: 0x000081F0 File Offset: 0x000063F0
	public static void D8wMCHH8w4HeD0UlsehCjOkIn(Vector3 worldPoint, string text, Color cl, int fontSize = 12)
	{
		text = string.Format(text, (int)DKS8lX5hD0Nf750aznLlgR91m.D2LWVqUUlUjX6wvQJGaunaNBp(Player.player.transform.position, worldPoint));
		Vector3 vector = worldPoint.DkfLYA4i2eyS2KSMZE1w2hgMa();
		Rect rect;
		rect..ctor(vector.x - 160f, vector.y - 40f, 320f, 80f);
		AssetManager.DOCQvyKmKcvR651piWB4dIShe.fontSize = fontSize;
		AssetManager.DOCQvyKmKcvR651piWB4dIShe.normal.textColor = cl;
		GUI.Label(rect, text, AssetManager.DOCQvyKmKcvR651piWB4dIShe);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00008280 File Offset: 0x00006480
	public static void D7MeLzpXBcqQgmh3ZAT1CLVyq(D9GvFjjLoOBB5Fw1bmxdO6sfl category, Vector3 worldPoint, DGUqABGDCHSd1ok7n7K0iStC6 ftd, Color c, Color oc)
	{
		foreach (DKwHx0Bo0ms0niJyNKQlDGRly dkwHx0Bo0ms0niJyNKQlDGRly in category.DAdUnEDD1xygBeoQ5U2nqwq5p)
		{
			bool flag = !dkwHx0Bo0ms0niJyNKQlDGRly.DvM5jEyrw95yf1vKut8jL0vAl;
			if (!flag)
			{
				string text = dkwHx0Bo0ms0niJyNKQlDGRly.Dahac5uUphe8bFCN3w3H4cC2S;
				bool flag2 = ftd != null;
				if (flag2)
				{
					try
					{
						ftd(ref text);
					}
					catch
					{
					}
				}
				int num = (int)DKS8lX5hD0Nf750aznLlgR91m.D2LWVqUUlUjX6wvQJGaunaNBp(Player.player.transform.position, worldPoint);
				text = string.Format(text, num);
				bool deyb3E4Qkay0mXg90iZWIRAT = dkwHx0Bo0ms0niJyNKQlDGRly.DEYb3E4Qkay0mXg90iZWIRAT8;
				if (deyb3E4Qkay0mXg90iZWIRAT)
				{
					text = text.Replace("\\n", Environment.NewLine);
				}
				bool flag3 = dkwHx0Bo0ms0niJyNKQlDGRly.DAnoSIhH9VynrZ0Uqsm9NkRhJ == DePaBRdin8seoNRxer5k6mm66.UpperCase;
				if (flag3)
				{
					text = text.ToUpper();
				}
				else
				{
					bool flag4 = dkwHx0Bo0ms0niJyNKQlDGRly.DAnoSIhH9VynrZ0Uqsm9NkRhJ == DePaBRdin8seoNRxer5k6mm66.LowerCase;
					if (flag4)
					{
						text = text.ToLower();
					}
				}
				worldPoint += dkwHx0Bo0ms0niJyNKQlDGRly.DgK0zGQzAiV2kQf7m0AVLVwb3;
				Vector3 vector = worldPoint.DkfLYA4i2eyS2KSMZE1w2hgMa();
				worldPoint -= dkwHx0Bo0ms0niJyNKQlDGRly.DgK0zGQzAiV2kQf7m0AVLVwb3;
				bool flag5 = !dkwHx0Bo0ms0niJyNKQlDGRly.DKsBv16BkT776zF0chYdvdNQb;
				if (flag5)
				{
					category.D7wu0lUlD50UQOQfEo0KXyPgc.fontSize = dkwHx0Bo0ms0niJyNKQlDGRly.DKtJbb1u44Oyv79IjoFrhXe0x;
				}
				else
				{
					category.D7wu0lUlD50UQOQfEo0KXyPgc.fontSize = dkwHx0Bo0ms0niJyNKQlDGRly.DyDgwl8zfocu9Y5n6yqknENM6 - (int)((float)(dkwHx0Bo0ms0niJyNKQlDGRly.DyDgwl8zfocu9Y5n6yqknENM6 - dkwHx0Bo0ms0niJyNKQlDGRly.DXWKBsbD7RgYgzxS9k6Ig0SDe) * Mathf.Clamp((float)(num - dkwHx0Bo0ms0niJyNKQlDGRly.DgEQFvO5lz0F18G7VxNEPwusG) / (float)dkwHx0Bo0ms0niJyNKQlDGRly.D2vSUA8EX7ZSZAfJlH06xEovU, 0f, 1f));
				}
				category.DpRdlqKPqKAf19Mg8HvkrGtuo.fontSize = category.D7wu0lUlD50UQOQfEo0KXyPgc.fontSize;
				category.DpRdlqKPqKAf19Mg8HvkrGtuo.normal.textColor = oc;
				category.D7wu0lUlD50UQOQfEo0KXyPgc.normal.textColor = (dkwHx0Bo0ms0niJyNKQlDGRly.D6UFcd2sshq1n5c1K4afAzwFh ? c : dkwHx0Bo0ms0niJyNKQlDGRly.DQnjmNxVKHKg508PXW1pAQ2dP.D2DHy54YkWoE7T5uh7kiBnUuj);
				Rect rect;
				rect..ctor(vector.x - 160f, vector.y - 40f, 320f, 80f);
				rect.x += dkwHx0Bo0ms0niJyNKQlDGRly.DVR6m3Aw5MKzBAN6oeBWGHImk.x;
				rect.y -= dkwHx0Bo0ms0niJyNKQlDGRly.DVR6m3Aw5MKzBAN6oeBWGHImk.y;
				AssetManager.DsDQ6Yxb9S1ELJHNqQpkN3wAl.fontSize = dkwHx0Bo0ms0niJyNKQlDGRly.DKtJbb1u44Oyv79IjoFrhXe0x;
				bool flag6 = dkwHx0Bo0ms0niJyNKQlDGRly.DB0BSfCgo5oHAEhNo3c3XUoG4 > D0AV781xWWtYY2qCFm7HkKkVd.None;
				if (flag6)
				{
					DdauFwIKhaNzxbJ8jXbUGtHeL.DqCPKr2ev0XsXq6FK52nKAbU5(rect, text, dkwHx0Bo0ms0niJyNKQlDGRly.DB0BSfCgo5oHAEhNo3c3XUoG4, category.DpRdlqKPqKAf19Mg8HvkrGtuo, dkwHx0Bo0ms0niJyNKQlDGRly.DSCBUw2j6h0u2D3h8H5oXFZx5);
				}
				GUI.Label(rect, text, category.D7wu0lUlD50UQOQfEo0KXyPgc);
			}
		}
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00008544 File Offset: 0x00006744
	public static void Dj680s9rWFhrkxsZkDn299NXn(D9GvFjjLoOBB5Fw1bmxdO6sfl category, DKwHx0Bo0ms0niJyNKQlDGRly txto, string formattedText, Vector3 worldPoint, Color c, Color oc)
	{
		bool flag = !txto.DvM5jEyrw95yf1vKut8jL0vAl;
		if (!flag)
		{
			int num = (int)DKS8lX5hD0Nf750aznLlgR91m.D2LWVqUUlUjX6wvQJGaunaNBp(Player.player.transform.position, worldPoint);
			string text = string.Format(formattedText, num);
			bool deyb3E4Qkay0mXg90iZWIRAT = txto.DEYb3E4Qkay0mXg90iZWIRAT8;
			if (deyb3E4Qkay0mXg90iZWIRAT)
			{
				text = text.Replace("\\n", Environment.NewLine);
			}
			bool flag2 = txto.DAnoSIhH9VynrZ0Uqsm9NkRhJ == DePaBRdin8seoNRxer5k6mm66.UpperCase;
			if (flag2)
			{
				text = text.ToUpper();
			}
			else
			{
				bool flag3 = txto.DAnoSIhH9VynrZ0Uqsm9NkRhJ == DePaBRdin8seoNRxer5k6mm66.LowerCase;
				if (flag3)
				{
					text = text.ToLower();
				}
			}
			worldPoint += txto.DgK0zGQzAiV2kQf7m0AVLVwb3;
			Vector3 vector = worldPoint.DkfLYA4i2eyS2KSMZE1w2hgMa();
			worldPoint -= txto.DgK0zGQzAiV2kQf7m0AVLVwb3;
			bool flag4 = !txto.DKsBv16BkT776zF0chYdvdNQb;
			if (flag4)
			{
				category.D7wu0lUlD50UQOQfEo0KXyPgc.fontSize = txto.DKtJbb1u44Oyv79IjoFrhXe0x;
			}
			else
			{
				category.D7wu0lUlD50UQOQfEo0KXyPgc.fontSize = txto.DyDgwl8zfocu9Y5n6yqknENM6 - (int)((float)(txto.DyDgwl8zfocu9Y5n6yqknENM6 - txto.DXWKBsbD7RgYgzxS9k6Ig0SDe) * Mathf.Clamp((float)(num - txto.DgEQFvO5lz0F18G7VxNEPwusG) / (float)txto.D2vSUA8EX7ZSZAfJlH06xEovU, 0f, 1f));
			}
			category.DpRdlqKPqKAf19Mg8HvkrGtuo.fontSize = category.D7wu0lUlD50UQOQfEo0KXyPgc.fontSize;
			category.DpRdlqKPqKAf19Mg8HvkrGtuo.normal.textColor = oc;
			category.D7wu0lUlD50UQOQfEo0KXyPgc.normal.textColor = (txto.D6UFcd2sshq1n5c1K4afAzwFh ? c : txto.DQnjmNxVKHKg508PXW1pAQ2dP.D2DHy54YkWoE7T5uh7kiBnUuj);
			Rect rect;
			rect..ctor(vector.x - 160f, vector.y - 40f, 320f, 80f);
			rect.x += txto.DVR6m3Aw5MKzBAN6oeBWGHImk.x;
			rect.y -= txto.DVR6m3Aw5MKzBAN6oeBWGHImk.y;
			AssetManager.DsDQ6Yxb9S1ELJHNqQpkN3wAl.fontSize = txto.DKtJbb1u44Oyv79IjoFrhXe0x;
			bool flag5 = txto.DB0BSfCgo5oHAEhNo3c3XUoG4 > D0AV781xWWtYY2qCFm7HkKkVd.None;
			if (flag5)
			{
				DdauFwIKhaNzxbJ8jXbUGtHeL.DqCPKr2ev0XsXq6FK52nKAbU5(rect, text, txto.DB0BSfCgo5oHAEhNo3c3XUoG4, category.DpRdlqKPqKAf19Mg8HvkrGtuo, txto.DSCBUw2j6h0u2D3h8H5oXFZx5);
			}
			GUI.Label(rect, text, category.D7wu0lUlD50UQOQfEo0KXyPgc);
		}
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00008778 File Offset: 0x00006978
	public static void DyeJGq8RZ7BqCE7nh3sfanCu0(Vector2 pointA, Vector2 pointB, Color color, float width = 1f)
	{
		DdauFwIKhaNzxbJ8jXbUGtHeL.DE54l4KazO16Ez0pqF0DB6Yfu = GUI.matrix;
		DdauFwIKhaNzxbJ8jXbUGtHeL.D13M68cqT9opeyD4JgxeDcBiS = Vector3.Angle(pointB - pointA, Vector2.right);
		bool flag = pointA.y > pointB.y;
		if (flag)
		{
			DdauFwIKhaNzxbJ8jXbUGtHeL.D13M68cqT9opeyD4JgxeDcBiS = -DdauFwIKhaNzxbJ8jXbUGtHeL.D13M68cqT9opeyD4JgxeDcBiS;
		}
		GUIUtility.ScaleAroundPivot(new Vector2((pointB - pointA).magnitude, width), new Vector2(pointA.x, pointA.y + 0.5f));
		GUIUtility.RotateAroundPivot(DdauFwIKhaNzxbJ8jXbUGtHeL.D13M68cqT9opeyD4JgxeDcBiS, pointA);
		GUI.DrawTexture(new Rect(pointA.x, pointA.y, 1f, 1f), AssetManager.D5lFVht2PaMSWaonGb9IBp3d2, 0, false, 0f, color, 0f, 0f);
		GUI.matrix = DdauFwIKhaNzxbJ8jXbUGtHeL.DE54l4KazO16Ez0pqF0DB6Yfu;
	}

	// Token: 0x0600004E RID: 78 RVA: 0x00008850 File Offset: 0x00006A50
	public static void DQznKZP346EKfSEb9M30LFg0z(D9GvFjjLoOBB5Fw1bmxdO6sfl category, Bounds bounds, Color32 color, Color32 outlineColor, Color32 fillBoxColor)
	{
		bool dzveacby5XpptfZdupAKrHAJ = category.DZveacby5XpptfZdupAKrHAJ4;
		if (dzveacby5XpptfZdupAKrHAJ)
		{
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[0] = new Vector3(bounds.center.x + bounds.extents.x, bounds.center.y + bounds.extents.y, bounds.center.z + bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[1] = new Vector3(bounds.center.x + bounds.extents.x, bounds.center.y + bounds.extents.y, bounds.center.z - bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[2] = new Vector3(bounds.center.x + bounds.extents.x, bounds.center.y - bounds.extents.y, bounds.center.z + bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[3] = new Vector3(bounds.center.x + bounds.extents.x, bounds.center.y - bounds.extents.y, bounds.center.z - bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[4] = new Vector3(bounds.center.x - bounds.extents.x, bounds.center.y + bounds.extents.y, bounds.center.z + bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[5] = new Vector3(bounds.center.x - bounds.extents.x, bounds.center.y + bounds.extents.y, bounds.center.z - bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[6] = new Vector3(bounds.center.x - bounds.extents.x, bounds.center.y - bounds.extents.y, bounds.center.z + bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[7] = new Vector3(bounds.center.x - bounds.extents.x, bounds.center.y - bounds.extents.y, bounds.center.z - bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.Dkd0opoaFvouGWt8crmFDdItR = DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[0];
			DdauFwIKhaNzxbJ8jXbUGtHeL.DcSft9Sa1Wyqy6LUEX9GkSf5w = DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[0];
			for (int i = 1; i < DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg.Length; i++)
			{
				DdauFwIKhaNzxbJ8jXbUGtHeL.Dkd0opoaFvouGWt8crmFDdItR = Vector3.Min(DdauFwIKhaNzxbJ8jXbUGtHeL.Dkd0opoaFvouGWt8crmFDdItR, DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[i]);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DcSft9Sa1Wyqy6LUEX9GkSf5w = Vector3.Max(DdauFwIKhaNzxbJ8jXbUGtHeL.DcSft9Sa1Wyqy6LUEX9GkSf5w, DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[i]);
			}
			DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI = new Vector2(DdauFwIKhaNzxbJ8jXbUGtHeL.Dkd0opoaFvouGWt8crmFDdItR.x, DdauFwIKhaNzxbJ8jXbUGtHeL.Dkd0opoaFvouGWt8crmFDdItR.y);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI = new Vector2(DdauFwIKhaNzxbJ8jXbUGtHeL.DcSft9Sa1Wyqy6LUEX9GkSf5w.x, DdauFwIKhaNzxbJ8jXbUGtHeL.DcSft9Sa1Wyqy6LUEX9GkSf5w.y);
			DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5 = new Vector2(DdauFwIKhaNzxbJ8jXbUGtHeL.Dkd0opoaFvouGWt8crmFDdItR.x, DdauFwIKhaNzxbJ8jXbUGtHeL.DcSft9Sa1Wyqy6LUEX9GkSf5w.y);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k = new Vector2(DdauFwIKhaNzxbJ8jXbUGtHeL.DcSft9Sa1Wyqy6LUEX9GkSf5w.x, DdauFwIKhaNzxbJ8jXbUGtHeL.Dkd0opoaFvouGWt8crmFDdItR.y);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI, DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5, color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k, DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI, color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI, DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k, color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5, DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI, color, 1f);
			bool duw3490iGxa0GAutX0Wx9v9sY = category.DUw3490iGxa0GAutX0Wx9v9sY;
			if (duw3490iGxa0GAutX0Wx9v9sY)
			{
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.x = DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.x + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.y = DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.y - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.x + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.y + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI, DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5, outlineColor, 1f);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k, DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI, outlineColor, 1f);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI, DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k, outlineColor, 1f);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5, DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI, outlineColor, 1f);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.x = DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.y = DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.y + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.y - 1f;
			}
			bool dgcVQewpzEvBqParu3nJEo04l = category.DGcVQewpzEvBqParu3nJEo04l;
			if (dgcVQewpzEvBqParu3nJEo04l)
			{
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y - 1f;
				GUI.DrawTexture(new Rect(DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x, DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y, Mathf.Abs(DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x - DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x), Mathf.Abs(DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y - DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y)), AssetManager.D5lFVht2PaMSWaonGb9IBp3d2, 0, true, 0f, fillBoxColor, 0f, 0f);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y + 1f;
			}
			bool dniHmwwp23pmc0wf4eYKxHN7r = category.DNiHmwwp23pmc0wf4eYKxHN7r;
			if (dniHmwwp23pmc0wf4eYKxHN7r)
			{
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.x = DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.y = DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.y + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.x + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.y - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI, DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5, outlineColor, 1f);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k, DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI, outlineColor, 1f);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI, DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k, outlineColor, 1f);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5, DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI, outlineColor, 1f);
			}
		}
		bool d0a8JTIoKJ7lPCc6c17JLYMrh = category.D0a8JTIoKJ7lPCc6c17JLYMrh;
		if (d0a8JTIoKJ7lPCc6c17JLYMrh)
		{
			bool flag = Vector2.Distance(new Vector3(bounds.center.x + bounds.extents.x, bounds.center.y, bounds.center.z).DkfLYA4i2eyS2KSMZE1w2hgMa(), new Vector3(bounds.center.x - bounds.extents.x, bounds.center.y, bounds.center.z).DkfLYA4i2eyS2KSMZE1w2hgMa()) > Vector2.Distance(new Vector3(bounds.center.x, bounds.center.y, bounds.center.z - bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa(), new Vector3(bounds.center.x, bounds.center.y, bounds.center.z + bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa());
			if (flag)
			{
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI = new Vector3(bounds.center.x + bounds.extents.x, bounds.center.y + bounds.extents.y, bounds.center.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI = new Vector3(bounds.center.x - bounds.extents.x, bounds.center.y - bounds.extents.y, bounds.center.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
				DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5 = new Vector3(bounds.center.x + bounds.extents.x, bounds.center.y - bounds.extents.y, bounds.center.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
				DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k = new Vector3(bounds.center.x - bounds.extents.x, bounds.center.y + bounds.extents.y, bounds.center.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			}
			else
			{
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI = new Vector3(bounds.center.x, bounds.center.y + bounds.extents.y, bounds.center.z + bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI = new Vector3(bounds.center.x, bounds.center.y - bounds.extents.y, bounds.center.z - bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
				DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5 = new Vector3(bounds.center.x, bounds.center.y - bounds.extents.y, bounds.center.z + bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
				DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k = new Vector3(bounds.center.x, bounds.center.y + bounds.extents.y, bounds.center.z - bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			}
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI, DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5, color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k, DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI, color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI, DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k, color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5, DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI, color, 1f);
			bool dzp2VefcfuxE7nK8c3HoYJ20v = category.DZP2VefcfuxE7nK8c3HoYJ20v;
			if (dzp2VefcfuxE7nK8c3HoYJ20v)
			{
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.x = DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.x + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.y = DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.y - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.x + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.y + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI, DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5, outlineColor, 1f);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k, DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI, outlineColor, 1f);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI, DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k, outlineColor, 1f);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5, DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI, outlineColor, 1f);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.x = DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.y = DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.y + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.y - 1f;
			}
			bool dji9Oirz8AVJBYpI2Cj3e3GL = category.DJi9Oirz8AVJBYpI2Cj3e3GL3;
			if (dji9Oirz8AVJBYpI2Cj3e3GL)
			{
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI.y - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.x = DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.y = DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5.y + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI.y + 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.x - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.y = DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k.y - 1f;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI, DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5, outlineColor, 1f);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k, DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI, outlineColor, 1f);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DlaWEBy6ivY5koSKhhuxp5IvI, DdauFwIKhaNzxbJ8jXbUGtHeL.DrdNHsMT1IqSKT4Rvr1rREr1k, outlineColor, 1f);
				DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.D2NW8o7AV2fUwtplkgE2uxYT5, DdauFwIKhaNzxbJ8jXbUGtHeL.DEMWDbr4L5tgKP5bdXloZs9aI, outlineColor, 1f);
			}
		}
		bool dmUOjk8o6ylkuFtF6ouaHvyj = category.DmUOjk8o6ylkuFtF6ouaHvyj0;
		if (dmUOjk8o6ylkuFtF6ouaHvyj)
		{
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[0] = new Vector3(bounds.center.x + bounds.extents.x, bounds.center.y + bounds.extents.y, bounds.center.z + bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[1] = new Vector3(bounds.center.x - bounds.extents.x, bounds.center.y - bounds.extents.y, bounds.center.z + bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[2] = new Vector3(bounds.center.x + bounds.extents.x, bounds.center.y + bounds.extents.y, bounds.center.z - bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[3] = new Vector3(bounds.center.x - bounds.extents.x, bounds.center.y - bounds.extents.y, bounds.center.z - bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[4] = new Vector3(bounds.center.x + bounds.extents.x, bounds.center.y - bounds.extents.y, bounds.center.z + bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[5] = new Vector3(bounds.center.x - bounds.extents.x, bounds.center.y + bounds.extents.y, bounds.center.z + bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[6] = new Vector3(bounds.center.x + bounds.extents.x, bounds.center.y - bounds.extents.y, bounds.center.z - bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[7] = new Vector3(bounds.center.x - bounds.extents.x, bounds.center.y + bounds.extents.y, bounds.center.z - bounds.extents.z).DkfLYA4i2eyS2KSMZE1w2hgMa();
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[0], DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[4], color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[1], DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[5], color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[0], DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[5], color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[4], DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[1], color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[2], DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[6], color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[3], DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[7], color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[2], DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[7], color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[6], DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[3], color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[0], DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[2], color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[1], DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[3], color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[4], DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[6], color, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[5], DdauFwIKhaNzxbJ8jXbUGtHeL.DJjjwRSCDvvALwnRM2QrTFMKg[7], color, 1f);
		}
	}

	// Token: 0x0600004F RID: 79 RVA: 0x00009CFC File Offset: 0x00007EFC
	public static void DdytlBMKR0i5Bcc2YgPO0PSzT(Vector2 center, Vector3 position, Color32 lineColor, Color32 outlineColor, bool outline)
	{
		DdauFwIKhaNzxbJ8jXbUGtHeL.DzbySAXHreUHq7SPFKeK6Zfs6 = position.DkfLYA4i2eyS2KSMZE1w2hgMa();
		DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(center, DdauFwIKhaNzxbJ8jXbUGtHeL.DzbySAXHreUHq7SPFKeK6Zfs6, lineColor, 1f);
		if (outline)
		{
			DdauFwIKhaNzxbJ8jXbUGtHeL.DzbySAXHreUHq7SPFKeK6Zfs6.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DzbySAXHreUHq7SPFKeK6Zfs6.x + 1f;
			center.x += 1f;
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(center, DdauFwIKhaNzxbJ8jXbUGtHeL.DzbySAXHreUHq7SPFKeK6Zfs6, outlineColor, 1f);
			DdauFwIKhaNzxbJ8jXbUGtHeL.DzbySAXHreUHq7SPFKeK6Zfs6.x = DdauFwIKhaNzxbJ8jXbUGtHeL.DzbySAXHreUHq7SPFKeK6Zfs6.x - 2f;
			center.x -= 2f;
			DdauFwIKhaNzxbJ8jXbUGtHeL.DyeJGq8RZ7BqCE7nh3sfanCu0(center, DdauFwIKhaNzxbJ8jXbUGtHeL.DzbySAXHreUHq7SPFKeK6Zfs6, outlineColor, 1f);
		}
	}

	// Token: 0x06000050 RID: 80 RVA: 0x00009DA8 File Offset: 0x00007FA8
	public static void DqCPKr2ev0XsXq6FK52nKAbU5(Rect rect, string text, D0AV781xWWtYY2qCFm7HkKkVd outline, GUIStyle outlineText, int thickness)
	{
		switch (outline)
		{
		case D0AV781xWWtYY2qCFm7HkKkVd.RightDownSided:
			for (int i = 0; i < thickness; i++)
			{
				GUI.Label(new Rect(rect.x + (float)i, rect.y, rect.width, rect.height), text, outlineText);
				GUI.Label(new Rect(rect.x, rect.y + (float)i, rect.width, rect.height), text, outlineText);
			}
			break;
		case D0AV781xWWtYY2qCFm7HkKkVd.RightTopSided:
			for (int j = 0; j < thickness; j++)
			{
				GUI.Label(new Rect(rect.x + (float)j, rect.y, rect.width, rect.height), text, outlineText);
				GUI.Label(new Rect(rect.x, rect.y - (float)j, rect.width, rect.height), text, outlineText);
			}
			break;
		case D0AV781xWWtYY2qCFm7HkKkVd.LeftTopSided:
			for (int k = 0; k < thickness; k++)
			{
				GUI.Label(new Rect(rect.x - (float)k, rect.y, rect.width, rect.height), text, outlineText);
				GUI.Label(new Rect(rect.x, rect.y - (float)k, rect.width, rect.height), text, outlineText);
			}
			break;
		case D0AV781xWWtYY2qCFm7HkKkVd.LeftDownSided:
			for (int l = 0; l < thickness; l++)
			{
				GUI.Label(new Rect(rect.x - (float)l, rect.y, rect.width, rect.height), text, outlineText);
				GUI.Label(new Rect(rect.x, rect.y + (float)l, rect.width, rect.height), text, outlineText);
			}
			break;
		case D0AV781xWWtYY2qCFm7HkKkVd.FourSided:
			for (int m = 0; m < thickness; m++)
			{
				GUI.Label(new Rect(rect.x + (float)m, rect.y, rect.width, rect.height), text, outlineText);
				GUI.Label(new Rect(rect.x, rect.y - (float)m, rect.width, rect.height), text, outlineText);
				GUI.Label(new Rect(rect.x - (float)m, rect.y, rect.width, rect.height), text, outlineText);
				GUI.Label(new Rect(rect.x, rect.y + (float)m, rect.width, rect.height), text, outlineText);
			}
			break;
		}
	}

	// Token: 0x04000024 RID: 36
	public static Matrix4x4 DdCqwpt13wXM6OPvWtwPdReHF;

	// Token: 0x04000025 RID: 37
	public static Matrix4x4 D8bjH4TBAlpZPvtKmn2dYVN0J;

	// Token: 0x04000026 RID: 38
	public static Vector3[] DJjjwRSCDvvALwnRM2QrTFMKg = new Vector3[8];

	// Token: 0x04000027 RID: 39
	private static Vector2 DlaWEBy6ivY5koSKhhuxp5IvI;

	// Token: 0x04000028 RID: 40
	private static Vector2 DEMWDbr4L5tgKP5bdXloZs9aI;

	// Token: 0x04000029 RID: 41
	private static Vector2 D2NW8o7AV2fUwtplkgE2uxYT5;

	// Token: 0x0400002A RID: 42
	private static Vector2 DrdNHsMT1IqSKT4Rvr1rREr1k;

	// Token: 0x0400002B RID: 43
	private static Vector2 DzbySAXHreUHq7SPFKeK6Zfs6;

	// Token: 0x0400002C RID: 44
	private static Vector3 Dkd0opoaFvouGWt8crmFDdItR;

	// Token: 0x0400002D RID: 45
	private static Vector3 DcSft9Sa1Wyqy6LUEX9GkSf5w;

	// Token: 0x0400002E RID: 46
	private static float D13M68cqT9opeyD4JgxeDcBiS;

	// Token: 0x0400002F RID: 47
	private static Matrix4x4 DE54l4KazO16Ez0pqF0DB6Yfu;

	// Token: 0x04000030 RID: 48
	public static Camera DtGBZ5KcA5PyamaLjR070v9bw;
}
