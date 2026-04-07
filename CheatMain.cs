using System;
using SDG.Unturned;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000007 RID: 7
public class CheatMain : MonoBehaviour
{
	// Token: 0x0600002F RID: 47 RVA: 0x000072E4 File Offset: 0x000054E4
	private void Awake()
	{
		bool flag = !CheatMain.DE7ah0rRow6dcsB0lKT473UR0;
		if (flag)
		{
			this.Update();
		}
	}

	// Token: 0x06000030 RID: 48 RVA: 0x00007308 File Offset: 0x00005508
	private void Update()
	{
		switch (this.D4pBRcc8MEl083wB3tLbkEk6Y)
		{
		case 1:
			try
			{
				AntiCheat.MonitorAssemblies();
			}
			catch (Exception ex)
			{
				Logger.LogDHack("pinit error");
				Logger.LogDHack(ex.Message);
				Logger.LogDHack(ex.StackTrace);
			}
			Logger.LogDHack("pinit()");
			break;
		case 3:
			Object.DontDestroyOnLoad(base.gameObject);
			CheatMain.DlP8uRZ0KvXVqDwE9uvJsE3KY = base.gameObject;
			Logger.LogDHack("Flags setted");
			break;
		case 4:
			Dw3WaGxGQXSWdkJZZKTQnl7YK.DcUIxiZwF4XR1GLmdhZjHf34U();
			Logger.LogDHack("CoroutineManager initialized");
			break;
		case 5:
			try
			{
				AttributeManager.Dc9RTO5USFN0weUY6ffKeQXvJ();
				Logger.LogDHack("AttributeManager initialized");
			}
			catch (Exception ex2)
			{
				Logger.LogDHack("AttributeManager initialize error");
				Logger.LogDHack(ex2.Message);
				Logger.LogDHack(ex2.StackTrace);
			}
			try
			{
				AssetManager.InitializeAssets();
				Logger.LogDHack("AssetManager initialized");
			}
			catch (Exception ex3)
			{
				Logger.LogDHack("AssetManager initialize error");
				Logger.LogDHack(ex3.Message);
				Logger.LogDHack(ex3.StackTrace);
			}
			try
			{
				OverrideManager.DgC1LDTHUObG06IvvI3SfsJkE();
				Logger.LogDHack("OverrideManager initialized");
			}
			catch (Exception ex4)
			{
				Logger.LogDHack("OverrideManager initialize error");
				Logger.LogDHack(ex4.Message);
				Logger.LogDHack(ex4.StackTrace);
			}
			break;
		case 8:
			try
			{
				ConfigManager.InitializeConfigSystem();
				ConfigManager1.Initialize();
				Logger.LogDHack("Configs initialized");
			}
			catch (Exception ex5)
			{
				Logger.LogDHack("Configs initialize error");
				Logger.LogDHack(ex5.Message);
				Logger.LogDHack(ex5.StackTrace);
			}
			break;
		case 9:
			try
			{
				CheatBinder.DecFg4Sbw8y2dITUreMEA2ieI();
				Logger.LogDHack("BindsManager initialized");
			}
			catch (Exception ex6)
			{
				Logger.LogDHack("BindsManager initialize error");
				Logger.LogDHack(ex6.Message);
				Logger.LogDHack(ex6.StackTrace);
			}
			break;
		case 10:
			CheatMain.DlP8uRZ0KvXVqDwE9uvJsE3KY.AddComponent<DhVQ0CT04YFlZZDrxTRQFWCrt>();
			CheatMain.DlP8uRZ0KvXVqDwE9uvJsE3KY.AddComponent<DU5e6w3Omv2DZ9Tl5u0Czfi6p>();
			CheatMain.DlP8uRZ0KvXVqDwE9uvJsE3KY.AddComponent<PostProcessDebug>();
			CheatMain.DlP8uRZ0KvXVqDwE9uvJsE3KY.AddComponent<CheatUI>();
			Logger.LogDHack("Components added");
			break;
		case 11:
			Object.Destroy(this);
			Logger.LogDHack("Main script deleted");
			return;
		}
		this.D4pBRcc8MEl083wB3tLbkEk6Y += 1;
		bool flag = !CheatMain.DE7ah0rRow6dcsB0lKT473UR0;
		if (flag)
		{
			this.Update();
		}
	}

	// Token: 0x06000031 RID: 49 RVA: 0x000075EC File Offset: 0x000057EC
	[Binddable("Misc options", "UnhookCheat")]
	public static void DJgLrhYvpSK2Li0ESSVJpbHEs()
	{
		CheatMain.Du3TiAiaFohnwSV822YDxSexo = true;
		MiscOptions.imitNightvision = false;
		MiscOptions.modifyPlayerPerspective = false;
		bool menuOpened = CheatUI.m_menuOpened;
		if (menuOpened)
		{
			CheatUI.SetScrollSensitivity(false);
		}
		bool flag = MiscOptions.modifyMoveBehaviour && MiscOptions.showMoveModifying;
		if (flag)
		{
			DGniMVCrTEzsxwx1s0xbKwSDy.DK96iAe0g4JY1uadynxVkRLNM<CharacterAnimator>(typeof(PlayerAnimator), "thirdAnimator", Player.player.animator).transform.localEulerAngles = new Vector3(90f, 0f, 0f);
		}
		OverrideManager.DIFZCqYM0ftb9BQK4ie6FKWQb();
		Object.Destroy(CheatMain.DlP8uRZ0KvXVqDwE9uvJsE3KY.gameObject);
	}

	// Token: 0x04000015 RID: 21
	public static GameObject DlP8uRZ0KvXVqDwE9uvJsE3KY;

	// Token: 0x04000016 RID: 22
	public static bool DE7ah0rRow6dcsB0lKT473UR0;

	// Token: 0x04000017 RID: 23
	public static bool Du3TiAiaFohnwSV822YDxSexo;

	// Token: 0x04000018 RID: 24
	private byte D4pBRcc8MEl083wB3tLbkEk6Y = 0;
}
