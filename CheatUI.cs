using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SDG.Unturned;
using UnityEngine;

// Token: 0x02000039 RID: 57
public class CheatUI : MonoBehaviour
{
	// Token: 0x1700000B RID: 11
	// (get) Token: 0x0600014A RID: 330 RVA: 0x00004769 File Offset: 0x00002969
	// (set) Token: 0x0600014B RID: 331 RVA: 0x000187DC File Offset: 0x000169DC
	[Binddable("Misc options", "Open menu")]
	public static bool menuOpened
	{
		get
		{
			return CheatUI.m_menuOpened;
		}
		set
		{
			if (CheatUI.m_menuOpened != value && value)
			{
				Cursor.lockState = 0;
				if (PlayerUI.window != null)
				{
					PlayerUI.window.showCursor = true;
				}
				ConfigManager.RefreshConfigList();
				ConfigManager1.RefreshConfigs();
				CheatUI.SetScrollSensitivity(true);
				if (!VisualOptions.smoothMenuOpen)
				{
					CheatUI.TimeAfterOpenMenuLasted = VisualOptions.smoothOpenTime;
				}
				if (VisualOptions.blurOnMenu)
				{
					OVPlayerUI.DH6My48DQeoM5EBERjRvOtTzJ(true);
				}
			}
			else if (CheatUI.m_menuOpened != value && !value)
			{
				CheatUI.SetScrollSensitivity(false);
				if (!VisualOptions.smoothMenuOpen)
				{
					CheatUI.TimeAfterOpenMenuLasted = 0f;
				}
				OVPlayerUI.DH6My48DQeoM5EBERjRvOtTzJ(false);
				CheatUI.TempObject = null;
			}
			CheatUI.m_menuOpened = value;
		}
	}

	// Token: 0x0600014C RID: 332 RVA: 0x00018884 File Offset: 0x00016A84
	[OnConnected]
	private static void InitializeTabs()
	{
		List<TabBase> list = new List<TabBase>();
		foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
		{
			if (type.BaseType == typeof(TabBase))
			{
				list.Add((TabBase)Activator.CreateInstance(type));
			}
		}
		CheatUI.Tabs = new TabBase[list.Count];
		int num = 0;
		foreach (TabBase tabBase in list)
		{
			if (tabBase.SortId() != -1)
			{
				CheatUI.Tabs[tabBase.SortId()] = tabBase;
				num++;
			}
		}
		foreach (TabBase tabBase2 in list)
		{
			if (tabBase2.SortId() == -1)
			{
				CheatUI.Tabs[num] = tabBase2;
				num++;
			}
		}
		CheatUI.OverlayTexture = DFlU8T08BXs4ReOjCIX3Pr6xd.DNXfdOQ2sA1qyPFEfanNhLE82();
	}

	// Token: 0x0600014D RID: 333 RVA: 0x000189AC File Offset: 0x00016BAC
	public static void SetScrollSensitivity(bool activity)
	{
		if (!activity)
		{
			foreach (object obj in CheatUI.ScrollRectObjects)
			{
				if (obj != null && obj.GetType() == DGniMVCrTEzsxwx1s0xbKwSDy.DaO2R8Ihelmed7lPWx1mkXl6Z("ScrollRectEx"))
				{
					obj.GetType().GetProperty("scrollSensitivity").SetValue(obj, 40);
				}
			}
			CheatUI.ScrollRectObjects = new object[0];
			return;
		}
		CheatUI.ScrollRectObjects = (from scroll in Object.FindObjectsOfType(DGniMVCrTEzsxwx1s0xbKwSDy.DaO2R8Ihelmed7lPWx1mkXl6Z("ScrollRectEx"))
		select scroll).ToArray<object>();
		foreach (object obj2 in CheatUI.ScrollRectObjects)
		{
			obj2.GetType().GetProperty("scrollSensitivity").SetValue(obj2, 0);
		}
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00004770 File Offset: 0x00002970
	public static Color ProcessFade()
	{
		return new Color(1f, 1f, 1f, (CheatUI.TimeAfterOpenMenuLasted == 0f) ? 0f : (CheatUI.TimeAfterOpenMenuLasted / VisualOptions.smoothOpenTime));
	}

	// Token: 0x0600014F RID: 335 RVA: 0x00018A90 File Offset: 0x00016C90
	public static Color ProcessReverseFade()
	{
		Color result;
		if (!VisualOptions.hideGameElementsOnMenu)
		{
			result..ctor(1f, 1f, 1f, 1f);
		}
		else
		{
			result..ctor(1f, 1f, 1f, (CheatUI.TimeAfterOpenMenuLasted == 0f) ? 1f : (1f - CheatUI.TimeAfterOpenMenuLasted / VisualOptions.smoothOpenTime));
		}
		return result;
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00018B00 File Offset: 0x00016D00
	public static float ProcessReverseFadeAlpha()
	{
		float result;
		if (!VisualOptions.hideGameElementsOnMenu)
		{
			result = 1f;
		}
		else
		{
			result = ((CheatUI.TimeAfterOpenMenuLasted == 0f) ? 1f : (1f - CheatUI.TimeAfterOpenMenuLasted / VisualOptions.smoothOpenTime));
		}
		return result;
	}

	// Token: 0x06000151 RID: 337 RVA: 0x000047A4 File Offset: 0x000029A4
	public static float ProcessFadeAlpha()
	{
		if (CheatUI.TimeAfterOpenMenuLasted != 0f)
		{
			return CheatUI.TimeAfterOpenMenuLasted / VisualOptions.smoothOpenTime;
		}
		return 0f;
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00018B48 File Offset: 0x00016D48
	public void Update()
	{
		if (CheatUI.menuOpened && CheatUI.TimeAfterOpenMenuLasted < VisualOptions.smoothOpenTime)
		{
			CheatUI.TimeAfterOpenMenuLasted += Time.unscaledDeltaTime;
			if (CheatUI.TimeAfterOpenMenuLasted > VisualOptions.smoothOpenTime)
			{
				CheatUI.TimeAfterOpenMenuLasted = VisualOptions.smoothOpenTime;
			}
		}
		else if (!CheatUI.menuOpened && CheatUI.TimeAfterOpenMenuLasted != 0f)
		{
			CheatUI.TimeAfterOpenMenuLasted -= Time.unscaledDeltaTime;
			if (CheatUI.TimeAfterOpenMenuLasted < 0f)
			{
				CheatUI.TimeAfterOpenMenuLasted = 0f;
			}
		}
		if (CheatUI.ResetPendingAction)
		{
			CheatUI.PendingAction = null;
			CheatUI.ResetPendingAction = false;
		}
		if (CheatUI.NextTab != null)
		{
			CheatUI.SelectedTab = CheatUI.NextTab;
			CheatUI.NextTab = null;
		}
	}

	// Token: 0x06000153 RID: 339 RVA: 0x00018C08 File Offset: 0x00016E08
	public static void DrawGUI()
	{
		GUI.color = CheatUI.ProcessFade();
		if (GUI.color.a != 0f)
		{
			if (PlayerUI.window != null)
			{
				PlayerUI.window.showCursor = true;
			}
			if (VisualOptions.drawBackgroundBlackout)
			{
				GUI.DrawTexture(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), CheatUI.OverlayTexture);
			}
			Rect mainCheatWindowRect;
			mainCheatWindowRect..ctor(CheatUI.MainCheatWindowRect.x, CheatUI.MainCheatWindowRect.y, CheatUI.MainCheatWindowRect.width, 15f);
			D0AimpAhH8Euq79S2SFycOnur.DUgCw1VFPiTsqIBtF1uYCruKL(ref mainCheatWindowRect);
			mainCheatWindowRect.height = CheatUI.MainCheatWindowRect.height;
			CheatUI.MainCheatWindowRect = mainCheatWindowRect;
			Rect rect;
			rect..ctor(CheatUI.MainCheatWindowRect.x + CheatUI.MainCheatWindowRect.width - 15f, CheatUI.MainCheatWindowRect.y + CheatUI.MainCheatWindowRect.height - 15f, 15f, 15f);
			D0AimpAhH8Euq79S2SFycOnur.DUgCw1VFPiTsqIBtF1uYCruKL(ref rect);
			CheatUI.MainCheatWindowRect.width = CheatUI.MainCheatWindowRect.width - (CheatUI.MainCheatWindowRect.x + CheatUI.MainCheatWindowRect.width - 15f - rect.x);
			CheatUI.MainCheatWindowRect.height = CheatUI.MainCheatWindowRect.height - (CheatUI.MainCheatWindowRect.y + CheatUI.MainCheatWindowRect.height - 15f - rect.y);
			CheatUI.MainCheatWindowRect.width = Mathf.Max(CheatUI.MainCheatWindowRect.width, 630f);
			CheatUI.MainCheatWindowRect.height = Mathf.Max(CheatUI.MainCheatWindowRect.height, 470f);
			CheatUI.DrawTabWindow();
		}
	}

	// Token: 0x06000154 RID: 340 RVA: 0x00018DC0 File Offset: 0x00016FC0
	private static void DrawTabWindow()
	{
		Color color = DWK9DMjzE0wRZcqckpmpdih9e.DfFkPz3sJxYUGNwkPBA6cOEFl("Menu background color");
		Color32 color2 = DWK9DMjzE0wRZcqckpmpdih9e.DfFkPz3sJxYUGNwkPBA6cOEFl("Menu line color");
		Color32 c;
		c..ctor((byte)Mathf.Min(0, (int)(color2.r - 4)), (byte)Mathf.Min(0, (int)(color2.g - 4)), (byte)Mathf.Min(0, (int)(color2.b - 4)), color2.a);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.MainCheatWindowRect.x, CheatUI.MainCheatWindowRect.y + 5f, CheatUI.MainCheatWindowRect.width, CheatUI.MainCheatWindowRect.height - 10f), color, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.MainCheatWindowRect.x + 1f, CheatUI.MainCheatWindowRect.y + CheatUI.MainCheatWindowRect.height - 5f, CheatUI.MainCheatWindowRect.width - 2f, 2f), color, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.MainCheatWindowRect.x + 2f, CheatUI.MainCheatWindowRect.y + CheatUI.MainCheatWindowRect.height - 3f, CheatUI.MainCheatWindowRect.width - 4f, 1f), color, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.MainCheatWindowRect.x + 3f, CheatUI.MainCheatWindowRect.y + CheatUI.MainCheatWindowRect.height - 2f, CheatUI.MainCheatWindowRect.width - 6f, 1f), color, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.MainCheatWindowRect.x + 5f, CheatUI.MainCheatWindowRect.y + CheatUI.MainCheatWindowRect.height - 1f, CheatUI.MainCheatWindowRect.width - 10f, 1f), color, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.MainCheatWindowRect.x + 0f, CheatUI.MainCheatWindowRect.y + 5f, CheatUI.MainCheatWindowRect.width, 75f), new Color32(24, 24, 24, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.MainCheatWindowRect.x + 0f, CheatUI.MainCheatWindowRect.y + 80f, CheatUI.MainCheatWindowRect.width, 2f), new Color32(22, 22, 22, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.MainCheatWindowRect.x + 139f, CheatUI.MainCheatWindowRect.y + 80f, 1f, CheatUI.MainCheatWindowRect.height - 80f), c, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.MainCheatWindowRect.x + 140f, CheatUI.MainCheatWindowRect.y + 80f, 1f, CheatUI.MainCheatWindowRect.height - 80f), color2, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.MainCheatWindowRect.x + 141f, CheatUI.MainCheatWindowRect.y + 80f, 1f, CheatUI.MainCheatWindowRect.height - 80f), c, true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.MainCheatWindowRect.x + 1f, CheatUI.MainCheatWindowRect.y + 3f, CheatUI.MainCheatWindowRect.width - 2f, 2f), new Color32(24, 24, 24, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.MainCheatWindowRect.x + 2f, CheatUI.MainCheatWindowRect.y + 2f, CheatUI.MainCheatWindowRect.width - 4f, 1f), new Color32(24, 24, 24, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.MainCheatWindowRect.x + 3f, CheatUI.MainCheatWindowRect.y + 1f, CheatUI.MainCheatWindowRect.width - 6f, 1f), new Color32(24, 24, 24, byte.MaxValue), true, 0);
		DaykZgFYUc6iiIYc7svVfIhkj.Dpd9OCs6dBHhRQMS2B6yxX0B1(new Rect(CheatUI.MainCheatWindowRect.x + 5f, CheatUI.MainCheatWindowRect.y, CheatUI.MainCheatWindowRect.width - 10f, 1f), new Color32(24, 24, 24, byte.MaxValue), true, 0);
		new Rect(CheatUI.MainCheatWindowRect.x + 10f, CheatUI.MainCheatWindowRect.y + 80f, 120f, CheatUI.MainCheatWindowRect.height);
		int num = 0;
		foreach (TabBase tabBase in CheatUI.Tabs)
		{
			try
			{
				tabBase.DeD0p0pRhuOjdJXeuYy7JR9nF(num);
			}
			catch
			{
			}
			num++;
		}
		Rect rect;
		rect..ctor(CheatUI.MainCheatWindowRect.x + 140f, CheatUI.MainCheatWindowRect.y + 80f, CheatUI.MainCheatWindowRect.width - 140f, CheatUI.MainCheatWindowRect.height - 80f);
		if (CheatUI.SelectedTab != null)
		{
			switch (CheatUI.SelectedTab.GetTabCounts())
			{
			case TabCount.One:
				try
				{
					DaykZgFYUc6iiIYc7svVfIhkj.DEy8qj0Ig7RQlNd2eREb4s020(new Rect(rect.x + 15f, rect.y + 15f, rect.width - 30f, rect.height - 30f), delegate
					{
						CheatUI.SelectedTab.DoTab(TabCount.One);
					}, 15);
				}
				catch
				{
				}
				GUILayout.BeginArea(new Rect(0f, 0f, 0f, 0f));
				GUILayout.EndArea();
				GUILayout.BeginArea(new Rect(0f, 0f, 0f, 0f));
				GUILayout.EndArea();
				goto IL_8F4;
			case TabCount.Two:
				try
				{
					DaykZgFYUc6iiIYc7svVfIhkj.DEy8qj0Ig7RQlNd2eREb4s020(new Rect(rect.x + 15f, rect.y + 15f, rect.width / 2f - 45f, rect.height - 30f), delegate
					{
						CheatUI.SelectedTab.DoTab(TabCount.One);
					}, 15);
				}
				catch
				{
				}
				try
				{
					DaykZgFYUc6iiIYc7svVfIhkj.DEy8qj0Ig7RQlNd2eREb4s020(new Rect(rect.x + rect.width / 2f - 13f, rect.y + 15f, rect.width / 2f - 15f, rect.height - 30f), delegate
					{
						CheatUI.SelectedTab.DoTab(TabCount.Two);
					}, 15);
				}
				catch
				{
				}
				GUILayout.BeginArea(new Rect(0f, 0f, 0f, 0f));
				GUILayout.EndArea();
				goto IL_8F4;
			case TabCount.Three:
				try
				{
					DaykZgFYUc6iiIYc7svVfIhkj.DEy8qj0Ig7RQlNd2eREb4s020(new Rect(rect.x + 15f, rect.y + 15f, rect.width / 2f - 45f, rect.height - 30f), delegate
					{
						CheatUI.SelectedTab.DoTab(TabCount.One);
					}, 15);
				}
				catch
				{
				}
				try
				{
					DaykZgFYUc6iiIYc7svVfIhkj.DEy8qj0Ig7RQlNd2eREb4s020(new Rect(rect.x + rect.width / 2f - 13f, rect.y + 15f, rect.width / 2f - 15f, rect.height / 2f - 30f), delegate
					{
						CheatUI.SelectedTab.DoTab(TabCount.Two);
					}, 15);
				}
				catch
				{
				}
				try
				{
					DaykZgFYUc6iiIYc7svVfIhkj.DEy8qj0Ig7RQlNd2eREb4s020(new Rect(rect.x + rect.width / 2f - 13f, rect.y + rect.height / 2f, rect.width / 2f - 15f, rect.height / 2f - 15f), delegate
					{
						CheatUI.SelectedTab.DoTab(TabCount.Three);
					}, 15);
					goto IL_8F4;
				}
				catch
				{
					goto IL_8F4;
				}
				break;
			default:
				goto IL_8F4;
			}
		}
		GUILayout.BeginArea(new Rect(0f, 0f, 0f, 0f));
		GUILayout.EndArea();
		GUILayout.BeginArea(new Rect(0f, 0f, 0f, 0f));
		GUILayout.EndArea();
		GUILayout.BeginArea(new Rect(0f, 0f, 0f, 0f));
		GUILayout.EndArea();
		IL_8F4:
		try
		{
			if (CheatUI.PendingAction != null)
			{
				try
				{
					CheatUI.PendingAction();
				}
				catch
				{
				}
				CheatUI.PendingAction = null;
			}
		}
		catch
		{
		}
		try
		{
			DaykZgFYUc6iiIYc7svVfIhkj.DlvrGqn0i7OJCrHa8XyL1k0oZ(new Rect(new Rect(CheatUI.MainCheatWindowRect.x + CheatUI.MainCheatWindowRect.width - 190f, CheatUI.MainCheatWindowRect.y + 10f, 170f, 60f)), new Color32(24, 24, 24, byte.MaxValue), new Color32(30, 30, 30, byte.MaxValue), new Color32(20, 20, 20, byte.MaxValue), delegate
			{
				GUI.DrawTexture(new Rect(10f, 10f, 40f, 40f), AssetManager.DhbwEK27vWHhXB6DtJicT7uJs);
				GUI.Label(new Rect(60f, 10f, 110f, 15f), AntiCheat.DbCybd78r10PcpyAQqxXJx7If, AssetManager.D6ehsH7jIFnkRjB9OhGLkQrXZ);
				GUI.Label(new Rect(60f, 30f, 110f, 15f), AntiCheat.IsValidEnvironment() ? "Creator" : ("Expires: " + ((AntiCheat.DmeTmjBHMcyN1fzo95HBr3xW0 >= 10000) ? "Never" : (AntiCheat.DmeTmjBHMcyN1fzo95HBr3xW0.ToString() + " days"))), AssetManager.Dskx9Co0emife3ApgiERLfLNx);
			}, 0);
			DaykZgFYUc6iiIYc7svVfIhkj.Dj2Re0drMXlUk8fER0l38HFNO = new Rect(CheatUI.MainCheatWindowRect.x + CheatUI.MainCheatWindowRect.width - 500f, CheatUI.MainCheatWindowRect.y + 10f, 300f, 60f);
			GUILayout.BeginArea(DaykZgFYUc6iiIYc7svVfIhkj.Dj2Re0drMXlUk8fER0l38HFNO);
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Space(5f);
			if (DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Load config", -1, true))
			{
				ConfigManager.LoadConfig(ConfigManager.ConfigSelector.DIfmWLpgUpPHGJIK4TzUdKAaL + ".conf");
			}
			GUILayout.Space(10f);
			if (DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Save config", -1, true))
			{
				ConfigManager.SaveConfig(ConfigManager.ConfigSelector.DIfmWLpgUpPHGJIK4TzUdKAaL);
			}
			GUILayout.Space(5f);
			GUILayout.EndHorizontal();
			DaykZgFYUc6iiIYc7svVfIhkj.DhB02Vz5Dntsqt6LLG3Z5GLmC("Selected config: ", ConfigManager.ConfigSelector, 300, "");
			GUILayout.EndArea();
		}
		catch
		{
		}
		GUI.Label(new Rect(CheatUI.MainCheatWindowRect.x + 16f, CheatUI.MainCheatWindowRect.y + 5f, 100f, 60f), "Xnor", AssetManager.DjtBJdV5Df6oocvVlDMEANnvr);
		GUI.Label(new Rect(CheatUI.MainCheatWindowRect.x + 15f, CheatUI.MainCheatWindowRect.y + 6f, 100f, 60f), "Xnor", AssetManager.DjtBJdV5Df6oocvVlDMEANnvr);
		GUI.Label(new Rect(CheatUI.MainCheatWindowRect.x + 15f, CheatUI.MainCheatWindowRect.y + 5f, 100f, 60f), "Xnor", AssetManager.DQqA684zteF1d0wR0iuYOumqn);
		GUI.DrawTexture(new Rect(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y, 20f * GraphicsSettings.userInterfaceScale, 20f * GraphicsSettings.userInterfaceScale), AssetManager.D4PBhGhNM6qR8lvzNvKKm5Skf);
	}

	// Token: 0x0400009A RID: 154
	public static float TimeAfterOpenMenuLasted = 0f;

	// Token: 0x0400009B RID: 155
	public static bool m_menuOpened = false;

	// Token: 0x0400009C RID: 156
	public static object[] ScrollRectObjects = new object[0];

	// Token: 0x0400009D RID: 157
	private static TabBase[] Tabs;

	// Token: 0x0400009E RID: 158
	public static TabBase SelectedTab;

	// Token: 0x0400009F RID: 159
	public static object TempObject;

	// Token: 0x040000A0 RID: 160
	public static Rect SecondaryWindowRect;

	// Token: 0x040000A1 RID: 161
	public static Action PendingAction;

	// Token: 0x040000A2 RID: 162
	public static Rect MainCheatWindowRect = new Rect((float)(Screen.width / 2 - 320), (float)(Screen.height / 2 - 240), 840f, 570f);

	// Token: 0x040000A3 RID: 163
	public static Texture2D OverlayTexture;

	// Token: 0x040000A4 RID: 164
	public static bool ResetPendingAction = false;

	// Token: 0x040000A5 RID: 165
	public static TabBase NextTab;
}
