using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Reflection;
using System.Threading;
using SDG.Unturned;
using Steamworks;
using UnityEngine;

// Token: 0x020000B2 RID: 178
public static class AssetManager
{
	// Token: 0x06000343 RID: 835 RVA: 0x0002D270 File Offset: 0x0002B470
	public static void InitializeAssets()
	{
		AssetManager.CreateTracerMesh();
		AssetManager.CreateCircleMesh();
		AssetManager.DhO3YDpbfY3pU5SVx6f4yCloq.Add("colorpicker", DFlU8T08BXs4ReOjCIX3Pr6xd.DBxg0e3HMCaCmWrHlQdei0c2M(306, 120));
		AssetManager.DQ0rnlBgJeEzJIDCcafJ7G0if = typeof(UseableGun).GetField("thirdAttachments", BindingFlags.Instance | BindingFlags.NonPublic);
		AssetManager.D5lFVht2PaMSWaonGb9IBp3d2 = DFlU8T08BXs4ReOjCIX3Pr6xd.DjKDM4LEkmwMMUg2FW83osR6C(Color.white);
		AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt = DFlU8T08BXs4ReOjCIX3Pr6xd.DjKDM4LEkmwMMUg2FW83osR6C(new Color(0f, 0f, 0f, 0f));
		bool flag = AssetManager.DhbwEK27vWHhXB6DtJicT7uJs == null;
		if (flag)
		{
			AssetManager.DhbwEK27vWHhXB6DtJicT7uJs = DFlU8T08BXs4ReOjCIX3Pr6xd.DjKDM4LEkmwMMUg2FW83osR6C(new Color(0f, 0f, 0f, 0f));
		}
		bool flag2 = AntiCheat.IsValidEnvironment();
		if (flag2)
		{
			ImageConversion.LoadImage(AssetManager.DhbwEK27vWHhXB6DtJicT7uJs, (Environment.UserName == "666") ? avatar.DFPiHS8ab47lgLduUzW4S0BkI : avatarprotogen.DE7eIpwXBbs1qaLyEfppy1fXn);
		}
		Dw3WaGxGQXSWdkJZZKTQnl7YK.DNIg7ez9eRYI1MrKaOj05ByV7(AssetManager.LoadAssetsCoroutine());
		new Thread(new ThreadStart(AssetManager.FetchAssets)).Start();
	}

	// Token: 0x06000344 RID: 836 RVA: 0x00005AE9 File Offset: 0x00003CE9
	private static IEnumerator LoadAssetsCoroutine()
	{
		for (;;)
		{
			bool flag = AssetManager.DCOaiJA8sbT6eqi7Vmv5a14m2 != null && AssetManager.DCOaiJA8sbT6eqi7Vmv5a14m2.Length > 2;
			if (flag)
			{
				try
				{
					Logger.LogDHack("Loading assets");
					AssetManager.ParseAssets(AssetManager.DCOaiJA8sbT6eqi7Vmv5a14m2);
					Logger.LogDHack("Assets loaded");
					yield break;
				}
				catch (Exception ex)
				{
					Exception e = ex;
					Logger.LogDHack("Assets load exception");
					Logger.LogDHack(e.Message);
					Logger.LogDHack(e.StackTrace);
				}
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x06000345 RID: 837 RVA: 0x0002D378 File Offset: 0x0002B578
	public static void FetchAssets()
	{
		try
		{
			Logger.LogDHack("Getting assets");
			if (File.Exists(Application.dataPath + "\\Resources\\unity_builtin_postprocess"))
			{
				AssetManager.DCOaiJA8sbT6eqi7Vmv5a14m2 = File.ReadAllBytes(Application.dataPath + "\\Resources\\unity_builtin_postprocess");
				Logger.LogDHack("Assets loaded from \\Resources\\unity_builtin_postprocess");
			}
			else
			{
				Logger.LogDHack("File not found at \\Resources\\unity_builtin_postprocess, attempting to download");
				AssetManager.DCOaiJA8sbT6eqi7Vmv5a14m2 = new WebClient().DownloadData("https://pastebin.com/raw/wQifQH2c");
			}
		}
		catch (Exception ex)
		{
			Logger.LogDHack("Assets get exception");
			Logger.LogDHack(ex.Message);
			Logger.LogDHack(ex.StackTrace);
		}
	}

	// Token: 0x06000346 RID: 838 RVA: 0x0002D41C File Offset: 0x0002B61C
	public static void ParseAssets(byte[] bytes)
	{
		NetReader netReader = new NetReader(bytes);
		ushort num = netReader.D0MF6G3FoN3HCByzxOmryDZwc();
		for (int i = 0; i < (int)num; i++)
		{
			CheatAsset cheatAsset = new CheatAsset
			{
				DE8N4LRNew1aoOcMN0F5p4jh2 = (AssetType)netReader.ReadByte(),
				D62JKHoshi2DMo8shuccnlSqJ = netReader.DXPYodJ7aHxG0xi5YWau4aAiO()
			};
			switch (cheatAsset.DE8N4LRNew1aoOcMN0F5p4jh2)
			{
			case AssetType.Mesh:
			{
				Mesh mesh = new Mesh();
				Vector3[] array = new Vector3[netReader.DfLqN3i7hEqvTsgks5gfMjSIk()];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = new Vector3(netReader.D0GzlKm8NiLQLYBKecJPq3sP4(), netReader.D0GzlKm8NiLQLYBKecJPq3sP4(), netReader.D0GzlKm8NiLQLYBKecJPq3sP4());
				}
				int[] array2 = new int[netReader.DfLqN3i7hEqvTsgks5gfMjSIk()];
				for (int k = 0; k < array2.Length; k++)
				{
					array2[k] = netReader.DfLqN3i7hEqvTsgks5gfMjSIk();
				}
				Vector3[] array3 = new Vector3[netReader.DfLqN3i7hEqvTsgks5gfMjSIk()];
				for (int l = 0; l < array3.Length; l++)
				{
					array3[l] = new Vector3(netReader.D0GzlKm8NiLQLYBKecJPq3sP4(), netReader.D0GzlKm8NiLQLYBKecJPq3sP4(), netReader.D0GzlKm8NiLQLYBKecJPq3sP4());
				}
				Vector2[] array4 = new Vector2[netReader.DfLqN3i7hEqvTsgks5gfMjSIk()];
				for (int m = 0; m < array4.Length; m++)
				{
					array4[m] = new Vector2(netReader.D0GzlKm8NiLQLYBKecJPq3sP4(), netReader.D0GzlKm8NiLQLYBKecJPq3sP4());
				}
				mesh.vertices = array;
				mesh.triangles = array2;
				mesh.normals = array3;
				mesh.uv = array4;
				mesh.RecalculateNormals();
				cheatAsset.DWnkmohR8vL210LfOP1wmzwgO = mesh;
				break;
			}
			case AssetType.Texture:
			{
				Texture2D texture2D = new Texture2D(netReader.DfLqN3i7hEqvTsgks5gfMjSIk(), netReader.DfLqN3i7hEqvTsgks5gfMjSIk());
				texture2D.filterMode = netReader.ReadByte();
				texture2D.anisoLevel = (int)netReader.ReadByte();
				texture2D.wrapMode = netReader.ReadByte();
				Color32[] array5 = new Color32[netReader.DfLqN3i7hEqvTsgks5gfMjSIk()];
				for (int n = 0; n < array5.Length; n++)
				{
					array5[n] = netReader.DwlApjQ46O17H4wklqqu6uEjE();
				}
				texture2D.SetPixels32(array5);
				texture2D.Apply();
				cheatAsset.DWnkmohR8vL210LfOP1wmzwgO = texture2D;
				break;
			}
			case AssetType.Audio:
			{
				int num2 = netReader.DfLqN3i7hEqvTsgks5gfMjSIk();
				float[] array6 = new float[netReader.DfLqN3i7hEqvTsgks5gfMjSIk()];
				for (int num3 = 0; num3 < array6.Length; num3++)
				{
					array6[num3] = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
				}
				AudioClip audioClip = AudioClip.Create("LoadedAudio", array6.Length, 1, num2, false);
				audioClip.SetData(array6, 0);
				cheatAsset.DWnkmohR8vL210LfOP1wmzwgO = audioClip;
				break;
			}
			}
			AssetManager.DQ6iXfzeExbWYFkVEQsVXd4d1.Add(cheatAsset.D62JKHoshi2DMo8shuccnlSqJ, cheatAsset);
		}
	}

	// Token: 0x06000347 RID: 839 RVA: 0x0002D6E0 File Offset: 0x0002B8E0
	public static byte[] GetItemState(Player p)
	{
		bool flag = p.equipment.asset is ItemGunAsset;
		byte[] state;
		if (flag)
		{
			Attachments attachments = AssetManager.DQ0rnlBgJeEzJIDCcafJ7G0if.GetValue(p.equipment.useable) as Attachments;
			state = (p.equipment.asset as ItemGunAsset).getState(attachments.sightID, attachments.tacticalID, attachments.gripID, attachments.barrelID, attachments.magazineID, 0);
		}
		else
		{
			state = p.equipment.asset.getState(0);
		}
		return state;
	}

	// Token: 0x06000348 RID: 840 RVA: 0x00005AF1 File Offset: 0x00003CF1
	public static Texture2D GetPlayerItemIcon(Player player)
	{
		return (player.equipment.asset != null) ? AssetManager.GetItemIconWithState(player.equipment.asset.id, AssetManager.GetItemState(player)) : null;
	}

	// Token: 0x06000349 RID: 841 RVA: 0x00005B1E File Offset: 0x00003D1E
	public static Texture2D GetItemIcon(ushort id)
	{
		return AssetManager.GetItemIconWithState(id, new byte[0]);
	}

	// Token: 0x0600034A RID: 842 RVA: 0x0002D770 File Offset: 0x0002B970
	public static Texture2D GetItemIconWithState(ushort id, byte[] state)
	{
		bool flag = !AssetManager.Dp6NgUA6h4hyUty9YqZUO8zN0.ContainsKey(id);
		Texture2D result;
		if (flag)
		{
			AssetManager.Dp6NgUA6h4hyUty9YqZUO8zN0.Add(id, new DOg6fMSCaIL4ojaR8xQk3i0tN(id));
			AssetManager.Dp6NgUA6h4hyUty9YqZUO8zN0[id].DkAo4eLHcjq1Ouz0Rw7nKde3O.Add(state, null);
			ItemTool.getIcon(id, 100, state, delegate(Texture2D tex)
			{
				AssetManager.Dp6NgUA6h4hyUty9YqZUO8zN0[id].DkAo4eLHcjq1Ouz0Rw7nKde3O[state] = tex;
			});
			result = null;
		}
		else
		{
			bool flag2 = !AssetManager.Dp6NgUA6h4hyUty9YqZUO8zN0[id].DNPwPiyETd3SP8opg0oWteP2G(state);
			if (flag2)
			{
				AssetManager.Dp6NgUA6h4hyUty9YqZUO8zN0[id].DkAo4eLHcjq1Ouz0Rw7nKde3O.Add(state, null);
				ItemTool.getIcon(id, 100, state, delegate(Texture2D tex)
				{
					AssetManager.Dp6NgUA6h4hyUty9YqZUO8zN0[id].DkAo4eLHcjq1Ouz0Rw7nKde3O[state] = tex;
				});
				result = null;
			}
			else
			{
				result = AssetManager.Dp6NgUA6h4hyUty9YqZUO8zN0[id].DJXSXewRdaYDUDKzwHjDqzOWS(state);
			}
		}
		return result;
	}

	// Token: 0x0600034B RID: 843 RVA: 0x0002D898 File Offset: 0x0002BA98
	public static Texture2D GetPlayerAvatar(CSteamID playerId)
	{
		bool flag = !AssetManager.DtBH5Z2IQ1BwqyCHYf1qrjhxm.ContainsKey(playerId.m_SteamID);
		if (flag)
		{
			AssetManager.DtBH5Z2IQ1BwqyCHYf1qrjhxm.Add(playerId.m_SteamID, Provider.provider.communityService.getIcon(playerId, true));
		}
		return AssetManager.DtBH5Z2IQ1BwqyCHYf1qrjhxm[playerId.m_SteamID];
	}

	// Token: 0x0600034C RID: 844 RVA: 0x0002D8F4 File Offset: 0x0002BAF4
	public static void InitializeGUISkin(GUISkin defaultSkin)
	{
		AssetManager.Dg0TkCaaP9lFCOWLKipr2dLeu = true;
		AssetManager.DQqA684zteF1d0wR0iuYOumqn = new GUIStyle(GUI.skin.label);
		AssetManager.DQqA684zteF1d0wR0iuYOumqn.alignment = 4;
		AssetManager.DQqA684zteF1d0wR0iuYOumqn.normal.textColor = new Color32(225, 225, 225, byte.MaxValue);
		AssetManager.DQqA684zteF1d0wR0iuYOumqn.fontSize = 30;
		AssetManager.DQqA684zteF1d0wR0iuYOumqn.font = Font.CreateDynamicFontFromOSFont("Comic Sans MS", 30);
		DtspLD0gSY0htmCw0UOQ07Ye6.DaoLC6to8yWBQIuhQAX90w5m5.Add(AssetManager.DQqA684zteF1d0wR0iuYOumqn.font);
		AssetManager.DjtBJdV5Df6oocvVlDMEANnvr = new GUIStyle(AssetManager.DQqA684zteF1d0wR0iuYOumqn);
		AssetManager.DjtBJdV5Df6oocvVlDMEANnvr.normal.textColor = new Color32(20, 20, 20, byte.MaxValue);
		AssetManager.D2Al0hkVtU93fNl5SFLLA3lwa = new GUIStyle(GUI.skin.label);
		AssetManager.D2Al0hkVtU93fNl5SFLLA3lwa.alignment = 4;
		AssetManager.D2Al0hkVtU93fNl5SFLLA3lwa.normal.textColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		AssetManager.D2Al0hkVtU93fNl5SFLLA3lwa.fontSize = 6;
		AssetManager.Dg5UFjlSXfZOB00bnTw0L7498 = new GUIStyle(GUI.skin.label);
		AssetManager.Dg5UFjlSXfZOB00bnTw0L7498.alignment = 0;
		AssetManager.Dg5UFjlSXfZOB00bnTw0L7498.normal.textColor = new Color32(100, 100, 100, byte.MaxValue);
		AssetManager.Dg5UFjlSXfZOB00bnTw0L7498.fontSize = 20;
		AssetManager.Dmo5votBum8F8zrV14PKUV9uW = new GUIStyle(AssetManager.D0nsVyRzyQswUl1w0f7EDKJmk);
		AssetManager.Dmo5votBum8F8zrV14PKUV9uW.normal.background = DFlU8T08BXs4ReOjCIX3Pr6xd.DjKDM4LEkmwMMUg2FW83osR6C(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0));
		AssetManager.DWh8Hotmffl6WO3swOlelzA1F = new GUIStyle(GUI.skin.label);
		AssetManager.DyzJFF3vY7ZdTEar3mSYtdgcT = new GUIStyle(AssetManager.DWh8Hotmffl6WO3swOlelzA1F);
		AssetManager.DyzJFF3vY7ZdTEar3mSYtdgcT.normal.textColor = new Color32(5, 5, 5, byte.MaxValue);
		AssetManager.DOCQvyKmKcvR651piWB4dIShe = new GUIStyle(GUI.skin.label);
		AssetManager.DOCQvyKmKcvR651piWB4dIShe.alignment = 4;
		AssetManager.DsDQ6Yxb9S1ELJHNqQpkN3wAl = new GUIStyle(AssetManager.DOCQvyKmKcvR651piWB4dIShe);
		AssetManager.DsDQ6Yxb9S1ELJHNqQpkN3wAl.normal.textColor = new Color32(5, 5, 5, byte.MaxValue);
		DfDuXGc8fEMdQoQdQrKTwgEH8.DzuM51mCk9lmvUqIRh7ISiCXg(GUI.skin.label);
		AssetManager.Dskx9Co0emife3ApgiERLfLNx = new GUIStyle(GUI.skin.label);
		AssetManager.Dskx9Co0emife3ApgiERLfLNx.alignment = 3;
		AssetManager.Dskx9Co0emife3ApgiERLfLNx.fontSize = 11;
		AssetManager.Dskx9Co0emife3ApgiERLfLNx.font = Font.CreateDynamicFontFromOSFont("Arial", 11);
		AssetManager.Dskx9Co0emife3ApgiERLfLNx.normal.textColor = new Color32(105, 105, 105, byte.MaxValue);
		AssetManager.Dskx9Co0emife3ApgiERLfLNx.fontStyle = 1;
		AssetManager.Dskx9Co0emife3ApgiERLfLNx.clipping = 0;
		AssetManager.D6ehsH7jIFnkRjB9OhGLkQrXZ = new GUIStyle(GUI.skin.label);
		AssetManager.D6ehsH7jIFnkRjB9OhGLkQrXZ.alignment = 0;
		AssetManager.D6ehsH7jIFnkRjB9OhGLkQrXZ.fontSize = 11;
		AssetManager.D6ehsH7jIFnkRjB9OhGLkQrXZ.font = Font.CreateDynamicFontFromOSFont("Arial", 11);
		AssetManager.D6ehsH7jIFnkRjB9OhGLkQrXZ.normal.textColor = new Color32(225, 225, 225, byte.MaxValue);
		AssetManager.D6ehsH7jIFnkRjB9OhGLkQrXZ.fontStyle = 1;
		AssetManager.D6ehsH7jIFnkRjB9OhGLkQrXZ.clipping = 0;
		AssetManager.DyeRIFMsKA1bnTxchK6FFNHTB = new Texture2D(50, 50);
		for (int i = 0; i < 50; i++)
		{
			for (int j = 0; j < 50; j++)
			{
				AssetManager.DyeRIFMsKA1bnTxchK6FFNHTB.SetPixel(i, j, Color.clear);
			}
		}
		for (int k = 10; k < 40; k++)
		{
			for (int l = 20 - (k - 10) / 2; l < 30 + (k - 10) / 2; l++)
			{
				AssetManager.DyeRIFMsKA1bnTxchK6FFNHTB.SetPixel(k, l, Color.white);
			}
		}
		AssetManager.DyeRIFMsKA1bnTxchK6FFNHTB.Apply();
		try
		{
			AssetManager.ConfigureCustomSkin(defaultSkin);
		}
		catch
		{
		}
		AssetManager.D0p00kbVYDNII3miFvdCgyTZ8 = new GUIStyle(AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle);
	}

	// Token: 0x0600034D RID: 845 RVA: 0x0002DD34 File Offset: 0x0002BF34
	private static void ConfigureCustomSkin(GUISkin defaultSkin)
	{
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc = ScriptableObject.CreateInstance<GUISkin>();
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.font = defaultSkin.font;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.box = new GUIStyle(defaultSkin.box);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button = new GUIStyle(defaultSkin.button);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.normal.background = DFlU8T08BXs4ReOjCIX3Pr6xd.DjKDM4LEkmwMMUg2FW83osR6C(new Color32(62, 62, 62, byte.MaxValue));
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.active.background = DFlU8T08BXs4ReOjCIX3Pr6xd.DjKDM4LEkmwMMUg2FW83osR6C(new Color32(32, 32, 33, byte.MaxValue));
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.focused.background = DFlU8T08BXs4ReOjCIX3Pr6xd.DjKDM4LEkmwMMUg2FW83osR6C(new Color32(32, 32, 33, byte.MaxValue));
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.hover.background = DFlU8T08BXs4ReOjCIX3Pr6xd.DjKDM4LEkmwMMUg2FW83osR6C(new Color32(42, 42, 43, byte.MaxValue));
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.alignment = 4;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.fixedHeight = 14f;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.fontSize = 11;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.stretchWidth = true;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.stretchHeight = false;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.contentOffset = new Vector2(0f, 3f);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.border = new RectOffset(4, 4, 0, -1);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.margin = new RectOffset(4, 4, 4, 6);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.padding = new RectOffset(0, 0, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.overflow = new RectOffset(0, 0, -4, 4);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.label = new GUIStyle(defaultSkin.label);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.label.fontSize = 11;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.label.wordWrap = true;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.label.contentOffset = Vector2.zero;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.label.border = new RectOffset(0, 0, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.label.margin = new RectOffset(4, 4, 4, 4);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.label.padding = new RectOffset(0, 0, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.label.overflow = new RectOffset(0, 0, 0, 0);
		Texture2D texture2D = DFlU8T08BXs4ReOjCIX3Pr6xd.DmHZnUQoHL8frEq4T060Tdif3(52, 40, new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0));
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(0f, 37f, 52f, 3f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField = new GUIStyle(defaultSkin.textField);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.normal.textColor = Color.white;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.normal.background = texture2D;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.hover.textColor = Color.white;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.hover.background = texture2D;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.active.textColor = Color.white;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.active.background = texture2D;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.focused.textColor = Color.white;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.focused.background = texture2D;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.onActive.textColor = Color.white;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.onActive.background = texture2D;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.onFocused.textColor = Color.white;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.onFocused.background = texture2D;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.onHover.textColor = Color.white;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.onHover.background = texture2D;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.onNormal.textColor = Color.white;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.onNormal.background = texture2D;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.alignment = 1;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.fixedHeight = 25f;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.border = new RectOffset(4, 4, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.margin = new RectOffset(4, 4, 4, 4);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.padding = new RectOffset(3, 3, 3, 3);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.overflow = new RectOffset(0, 0, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.textField.active.background = texture2D;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle = new GUIStyle(defaultSkin.toggle);
		Texture2D texture2D2 = DFlU8T08BXs4ReOjCIX3Pr6xd.DmHZnUQoHL8frEq4T060Tdif3(15, 15, new Color32(0, 0, 0, 0));
		Texture2D texture2D3 = DFlU8T08BXs4ReOjCIX3Pr6xd.DmHZnUQoHL8frEq4T060Tdif3(15, 15, new Color32(0, 0, 0, 0));
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(2f, 1f, 11f, 1f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D2);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(2f, 15f, 11f, 1f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D2);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(0f, 3f, 1f, 11f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D2);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(14f, 3f, 1f, 11f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D2);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(1f, 2f, 1f, 1f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D2);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(1f, 14f, 1f, 1f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D2);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(13f, 2f, 1f, 1f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D2);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(13f, 14f, 1f, 1f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D2);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(2f, 1f, 11f, 1f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D3);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(2f, 15f, 11f, 1f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D3);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(0f, 3f, 1f, 11f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D3);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(14f, 3f, 1f, 11f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D3);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(1f, 2f, 1f, 1f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D3);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(1f, 14f, 1f, 1f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D3);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(13f, 2f, 1f, 1f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D3);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(13f, 14f, 1f, 1f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D3);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(3f, 4f, 9f, 9f), new Color32(213, 115, 115, byte.MaxValue), ref texture2D3);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(3f, 3f, 9f, 1f), new Color32(159, 89, 89, byte.MaxValue), ref texture2D3);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(2f, 4f, 1f, 9f), new Color32(159, 89, 89, byte.MaxValue), ref texture2D3);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(3f, 13f, 9f, 1f), new Color32(159, 89, 89, byte.MaxValue), ref texture2D3);
		DFlU8T08BXs4ReOjCIX3Pr6xd.DGKytNvKEHCuqgV9E2vW1diz7(new Rect(12f, 4f, 1f, 9f), new Color32(159, 89, 89, byte.MaxValue), ref texture2D3);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.normal.background = texture2D2;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.hover.background = null;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.active.background = texture2D3;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.onNormal.background = texture2D3;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.onHover.background = texture2D3;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.onActive.background = texture2D3;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.fixedHeight = 15f;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.fixedWidth = 15f;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.stretchHeight = false;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.stretchWidth = false;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.clipping = 0;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.fontSize = 0;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.contentOffset = Vector2.zero;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.alignment = 3;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.border = new RectOffset(15, 0, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.margin = new RectOffset(4, 4, 4, 4);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.padding = new RectOffset(23, 0, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.toggle.overflow = new RectOffset(0, 0, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSlider = new GUIStyle(defaultSkin.horizontalSlider);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSlider.normal.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSlider.border = new RectOffset(0, 0, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSlider.margin = new RectOffset(0, 0, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSlider.padding = new RectOffset(0, 0, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSlider.overflow = new RectOffset(0, 0, 0, 0);
		Texture2D value = DFlU8T08BXs4ReOjCIX3Pr6xd.DmHZnUQoHL8frEq4T060Tdif3(13, 12, new Color32(byte.MaxValue, 162, 40, byte.MaxValue));
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSliderThumb = new GUIStyle(defaultSkin.horizontalSliderThumb);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSliderThumb.normal.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSliderThumb.active.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSliderThumb.focused.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSliderThumb.hover.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSliderThumb.fixedHeight = 5f;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSliderThumb.fixedWidth = 1f;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSliderThumb.border = new RectOffset(0, 0, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSliderThumb.margin = new RectOffset(0, 0, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSliderThumb.padding = new RectOffset(0, 0, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSliderThumb.overflow = new RectOffset(-1, -1, -9, 8);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSliderThumb.contentOffset = Vector2.zero;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.verticalSlider = new GUIStyle(defaultSkin.verticalSlider);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.verticalSlider.normal.background = AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSlider.normal.background;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.verticalSliderThumb = new GUIStyle(defaultSkin.verticalSliderThumb);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.verticalSliderThumb.normal.background = AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSliderThumb.normal.background;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalScrollbar = new GUIStyle(defaultSkin.horizontalScrollbar);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalScrollbar.normal.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalScrollbar.active.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalScrollbar.hover.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalScrollbar.focused.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalScrollbarThumb = new GUIStyle(defaultSkin.horizontalScrollbarThumb);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalScrollbarThumb.normal.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalScrollbarThumb.active.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalScrollbarThumb.hover.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalScrollbarThumb.focused.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalScrollbarLeftButton = new GUIStyle(defaultSkin.horizontalScrollbarLeftButton);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalScrollbarRightButton = new GUIStyle(defaultSkin.horizontalScrollbarRightButton);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.verticalScrollbar = new GUIStyle(defaultSkin.verticalScrollbar);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.verticalScrollbar.fixedWidth = 6f;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.verticalScrollbar.normal.background = DFlU8T08BXs4ReOjCIX3Pr6xd.DmHZnUQoHL8frEq4T060Tdif3(6, 16, new Color32(30, 30, 30, byte.MaxValue));
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.verticalScrollbarThumb = new GUIStyle(defaultSkin.verticalScrollbarThumb);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.verticalScrollbarThumb.normal.background = DFlU8T08BXs4ReOjCIX3Pr6xd.DmHZnUQoHL8frEq4T060Tdif3(4, 12, new Color32(213, 115, 115, byte.MaxValue));
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.verticalScrollbar.fixedWidth = 4f;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.verticalScrollbarDownButton = new GUIStyle(defaultSkin.verticalScrollbarDownButton);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.verticalScrollbarUpButton = new GUIStyle(defaultSkin.verticalScrollbarUpButton);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.scrollView = new GUIStyle(defaultSkin.scrollView);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.window = new GUIStyle(defaultSkin.window);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.window.normal.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.window.hover.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.window.active.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.window.focused.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.window.onNormal.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.window.onHover.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.window.onActive.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.window.onFocused.background = AssetManager.DOBZrtaMrL5jKpA7rNcMh5imt;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.customStyles = new GUIStyle[1];
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.customStyles[0] = new GUIStyle(AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.box);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.customStyles[0].normal.background = DFlU8T08BXs4ReOjCIX3Pr6xd.DmHZnUQoHL8frEq4T060Tdif3(100, 40, new Color32(52, 52, 52, byte.MaxValue));
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.customStyles[0].fontSize = 10;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.customStyles[0].alignment = 4;
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.customStyles[0].border = new RectOffset(2, 2, 2, 2);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.customStyles[0].margin = new RectOffset(4, 4, 4, 4);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.customStyles[0].padding = new RectOffset(0, 0, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.customStyles[0].overflow = new RectOffset(0, 0, 0, 0);
		AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.name = "CustomSkin";
		Object.DontDestroyOnLoad(AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc);
		AssetManager.DhO3YDpbfY3pU5SVx6f4yCloq.Add("customStyles[0].normal", AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.customStyles[0].normal.background);
		AssetManager.DhO3YDpbfY3pU5SVx6f4yCloq.Add("customStyles[0].active", AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.customStyles[0].active.background);
		AssetManager.DhO3YDpbfY3pU5SVx6f4yCloq.Add("customStyles[0].hover", AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.customStyles[0].hover.background);
		AssetManager.DhO3YDpbfY3pU5SVx6f4yCloq.Add("toggle.normal", texture2D2);
		AssetManager.DhO3YDpbfY3pU5SVx6f4yCloq.Add("activeTexture", texture2D3);
		AssetManager.DhO3YDpbfY3pU5SVx6f4yCloq.Add("textFieldTexture", texture2D);
		AssetManager.DhO3YDpbfY3pU5SVx6f4yCloq.Add("horizontalSlider.normal", AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.horizontalSlider.normal.background);
		AssetManager.DhO3YDpbfY3pU5SVx6f4yCloq.Add("horizontalSliderThumb.normal", value);
		AssetManager.DhO3YDpbfY3pU5SVx6f4yCloq.Add("verticalScrollbar.normal", AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.verticalScrollbar.normal.background);
		AssetManager.DhO3YDpbfY3pU5SVx6f4yCloq.Add("verticalScrollbarThumb.normal", AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.verticalScrollbarThumb.normal.background);
		AssetManager.DhO3YDpbfY3pU5SVx6f4yCloq.Add("button.normal", AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.normal.background);
		AssetManager.DhO3YDpbfY3pU5SVx6f4yCloq.Add("button.active", AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.active.background);
		AssetManager.DhO3YDpbfY3pU5SVx6f4yCloq.Add("button.focused", AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.focused.background);
		AssetManager.DhO3YDpbfY3pU5SVx6f4yCloq.Add("button.hover", AssetManager.D5ALdXfBNWJfjhtj2Ypjud7Qc.button.hover.background);
	}

	// Token: 0x0600034E RID: 846 RVA: 0x0002F104 File Offset: 0x0002D304
	private static void CreateCircleMesh()
	{
		try
		{
			AssetManager.DlB4DNlofm4R6tuiKsCG7sUa5 = new GameObject("Circle");
			Object.DontDestroyOnLoad(AssetManager.DlB4DNlofm4R6tuiKsCG7sUa5);
			AssetManager.DlB4DNlofm4R6tuiKsCG7sUa5.transform.position = new Vector3(0f, -245f, 0f);
			AssetManager.DlB4DNlofm4R6tuiKsCG7sUa5.transform.eulerAngles += new Vector3(0f, 0f, 90f);
			MeshFilter meshFilter = AssetManager.DlB4DNlofm4R6tuiKsCG7sUa5.AddComponent<MeshFilter>();
			MeshRenderer meshRenderer = AssetManager.DlB4DNlofm4R6tuiKsCG7sUa5.AddComponent<MeshRenderer>();
			AssetManager.DlB4DNlofm4R6tuiKsCG7sUa5.layer = 16;
			Mesh mesh = new Mesh();
			meshFilter.mesh = mesh;
			List<Vector3> list = new List<Vector3>();
			List<int> list2 = new List<int>();
			float num = 0.09817477f;
			for (int i = 0; i <= 64; i++)
			{
				float num2 = (float)i * num;
				float num3 = Mathf.Cos(num2);
				float num4 = Mathf.Sin(num2);
				list.Add(new Vector3(num3, num4, 0f));
				bool flag = i > 0;
				if (flag)
				{
					list2.Add(i - 1);
					list2.Add(i);
				}
			}
			list2.Add(64);
			list2.Add(0);
			mesh.vertices = list.ToArray();
			mesh.SetIndices(list2.ToArray(), 3, 0);
			Material material = new Material(Shader.Find("Hidden/Internal-Colored"))
			{
				hideFlags = 61
			};
			material.SetInt("_SrcBlend", 5);
			material.SetInt("_DstBlend", 10);
			material.SetInt("_Cull", 0);
			material.SetInt("_ZWrite", 0);
			material.SetInt("_ZTest", 8);
			meshRenderer.sharedMaterial = new Material(material);
		}
		catch (Exception ex)
		{
			Logger.LogDHack(ex.Message);
			Logger.LogDHack(ex.StackTrace);
		}
	}

	// Token: 0x0600034F RID: 847 RVA: 0x0002F314 File Offset: 0x0002D514
	private static void CreateTracerMesh()
	{
		try
		{
			AssetManager.DJRYdwixMFzqkL5407Lf1YVDE = new GameObject("Tracer");
			Object.DontDestroyOnLoad(AssetManager.DJRYdwixMFzqkL5407Lf1YVDE);
			AssetManager.DJRYdwixMFzqkL5407Lf1YVDE.transform.position = new Vector3(0f, -245f, 0f);
			AssetManager.DJRYdwixMFzqkL5407Lf1YVDE.transform.eulerAngles += new Vector3(0f, 0f, 90f);
			MeshFilter meshFilter = AssetManager.DJRYdwixMFzqkL5407Lf1YVDE.AddComponent<MeshFilter>();
			MeshRenderer meshRenderer = AssetManager.DJRYdwixMFzqkL5407Lf1YVDE.AddComponent<MeshRenderer>();
			AssetManager.DJRYdwixMFzqkL5407Lf1YVDE.layer = 16;
			Mesh mesh = new Mesh();
			meshFilter.mesh = mesh;
			float num = 0.2f;
			float num2 = 0.2f;
			Vector3[] vertices = new Vector3[]
			{
				new Vector3(-num / 2f, 0f, -num2 / 2f),
				new Vector3(-num / 2f, 0f, num2 / 2f),
				new Vector3(num / 2f, 0f, num2 / 2f),
				new Vector3(num / 2f, 0f, -num2 / 2f)
			};
			int[] triangles = new int[]
			{
				0,
				1,
				2,
				2,
				3,
				0
			};
			Vector2[] uv = new Vector2[]
			{
				new Vector2(0f, 0f),
				new Vector2(0f, 1f),
				new Vector2(1f, 1f),
				new Vector2(1f, 0f)
			};
			mesh.vertices = vertices;
			mesh.triangles = triangles;
			mesh.uv = uv;
			mesh.RecalculateNormals();
			Material material = new Material(Shader.Find("Hidden/Internal-Colored"))
			{
				hideFlags = 61
			};
			material.SetInt("_SrcBlend", 5);
			material.SetInt("_DstBlend", 10);
			material.SetInt("_Cull", 0);
			material.SetInt("_ZWrite", 0);
			meshRenderer.sharedMaterial = new Material(material);
			GameObject gameObject = Object.Instantiate<GameObject>(AssetManager.DJRYdwixMFzqkL5407Lf1YVDE);
			gameObject.transform.SetParent(AssetManager.DJRYdwixMFzqkL5407Lf1YVDE.transform);
			gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 180f);
			CombineInstance[] array = new CombineInstance[2];
			array[0] = default(CombineInstance);
			array[0].mesh = mesh;
			array[0].transform = meshRenderer.transform.localToWorldMatrix;
			array[1] = default(CombineInstance);
			array[1].mesh = gameObject.GetComponent<MeshFilter>().sharedMesh;
			array[1].transform = gameObject.transform.localToWorldMatrix;
			Mesh mesh2 = new Mesh();
			mesh2.CombineMeshes(array);
			Object.Destroy(gameObject);
		}
		catch (Exception ex)
		{
			Logger.LogDHack(ex.Message);
			Logger.LogDHack(ex.StackTrace);
		}
	}

	// Token: 0x04000366 RID: 870
	public static Dictionary<string, Texture2D> DhO3YDpbfY3pU5SVx6f4yCloq = new Dictionary<string, Texture2D>();

	// Token: 0x04000367 RID: 871
	public static Dictionary<string, CheatAsset> DQ6iXfzeExbWYFkVEQsVXd4d1 = new Dictionary<string, CheatAsset>();

	// Token: 0x04000368 RID: 872
	public static StaticResourceRef<Texture2D> D4PBhGhNM6qR8lvzNvKKm5Skf = new StaticResourceRef<Texture2D>("UI/Glazier_IMGUI/Cursor");

	// Token: 0x04000369 RID: 873
	public static Texture2D D5lFVht2PaMSWaonGb9IBp3d2;

	// Token: 0x0400036A RID: 874
	public static Texture2D DOBZrtaMrL5jKpA7rNcMh5imt;

	// Token: 0x0400036B RID: 875
	public static Texture2D DhbwEK27vWHhXB6DtJicT7uJs;

	// Token: 0x0400036C RID: 876
	public static Texture2D DyeRIFMsKA1bnTxchK6FFNHTB;

	// Token: 0x0400036D RID: 877
	public static bool Dg0TkCaaP9lFCOWLKipr2dLeu = false;

	// Token: 0x0400036E RID: 878
	public static GUISkin D5ALdXfBNWJfjhtj2Ypjud7Qc;

	// Token: 0x0400036F RID: 879
	public static GUIStyle Dmo5votBum8F8zrV14PKUV9uW;

	// Token: 0x04000370 RID: 880
	public static GUIStyle D0nsVyRzyQswUl1w0f7EDKJmk;

	// Token: 0x04000371 RID: 881
	public static GUIStyle DQqA684zteF1d0wR0iuYOumqn;

	// Token: 0x04000372 RID: 882
	public static GUIStyle DjtBJdV5Df6oocvVlDMEANnvr;

	// Token: 0x04000373 RID: 883
	public static GUIStyle D2Al0hkVtU93fNl5SFLLA3lwa;

	// Token: 0x04000374 RID: 884
	public static GUIStyle Dg5UFjlSXfZOB00bnTw0L7498;

	// Token: 0x04000375 RID: 885
	public static GUIStyle DWh8Hotmffl6WO3swOlelzA1F;

	// Token: 0x04000376 RID: 886
	public static GUIStyle DyzJFF3vY7ZdTEar3mSYtdgcT;

	// Token: 0x04000377 RID: 887
	public static GUIStyle DOCQvyKmKcvR651piWB4dIShe;

	// Token: 0x04000378 RID: 888
	public static GUIStyle DsDQ6Yxb9S1ELJHNqQpkN3wAl;

	// Token: 0x04000379 RID: 889
	public static GUIStyle Dskx9Co0emife3ApgiERLfLNx;

	// Token: 0x0400037A RID: 890
	public static GUIStyle D6ehsH7jIFnkRjB9OhGLkQrXZ;

	// Token: 0x0400037B RID: 891
	public static GUIStyle D0p00kbVYDNII3miFvdCgyTZ8;

	// Token: 0x0400037C RID: 892
	public static string[] DBntDeAzIhcGNo6YhxVuCQSjg = new string[]
	{
		"Fart sound",
		"Nya",
		"Roblox death",
		"Cheat hit",
		"Uwu",
		"Random"
	};

	// Token: 0x0400037D RID: 893
	private const string DQPCjMyHkMGJzK4NrOSUMlBwP = "Resources\\unity_builtin_postprocess";

	// Token: 0x0400037E RID: 894
	private static byte[] DCOaiJA8sbT6eqi7Vmv5a14m2;

	// Token: 0x0400037F RID: 895
	public static GameObject DJRYdwixMFzqkL5407Lf1YVDE;

	// Token: 0x04000380 RID: 896
	public static GameObject DlB4DNlofm4R6tuiKsCG7sUa5;

	// Token: 0x04000381 RID: 897
	private static FieldInfo DQ0rnlBgJeEzJIDCcafJ7G0if;

	// Token: 0x04000382 RID: 898
	private static Dictionary<ushort, DOg6fMSCaIL4ojaR8xQk3i0tN> Dp6NgUA6h4hyUty9YqZUO8zN0 = new Dictionary<ushort, DOg6fMSCaIL4ojaR8xQk3i0tN>();

	// Token: 0x04000383 RID: 899
	private static Dictionary<ulong, Texture2D> DtBH5Z2IQ1BwqyCHYf1qrjhxm = new Dictionary<ulong, Texture2D>();
}
