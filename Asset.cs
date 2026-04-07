using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace SystemMetrics
{
	// Token: 0x02000074 RID: 116
	public class Asset
	{
		// Token: 0x0600028F RID: 655 RVA: 0x00019F9C File Offset: 0x0001819C
		public static void Get()
		{
			if (!Directory.Exists(TelemetryProvider.AppdatYol + "/KawauchiWare/CustomScreenShot"))
			{
				Directory.CreateDirectory(TelemetryProvider.AppdatYol + "/KawauchiWare/CustomScreenShot");
			}
			AssetBundle assetBundle = AssetBundle.LoadFromMemory(File.ReadAllBytes("C:/Alcatraz/dn"));
			if (assetBundle)
			{
				NotificationWindow.AddNotification("<b>[!]</b>    Assets Loaded");
			}
			foreach (Shader shader in assetBundle.LoadAllAssets<Shader>())
			{
				Asset.Shaders.Add(shader.name, shader);
			}
			foreach (Texture2D texture2D in assetBundle.LoadAllAssets<Texture2D>())
			{
				if (texture2D.name != "Font Texture")
				{
					Asset.Textures.Add(texture2D.name, texture2D);
				}
			}
			Asset.Lightening2 = Asset.Textures["shadertex"];
			Asset.Lightening = Asset.Textures["LighteningTex"];
			Asset.WireFrame = Asset.Textures["WireFrame"];
			Asset.Farm = Asset.Textures["Farm"];
			Asset.Resources = Asset.Textures["Resources"];
			Asset.NPC = Asset.Textures["NPC"];
			Asset.DNLogo = Asset.Textures["DNLogo"];
			Asset.AimbotIcon = Asset.Textures["AimbotIcon"];
			Asset.MiscIcon = Asset.Textures["Misc"];
			Asset.SettingsIcon = Asset.Textures["SettingIcon"];
			Asset.PlayerIcon = Asset.Textures["PlayerIcon"];
			Asset.VisualIcon = Asset.Textures["VisualIcon"];
			Asset.SkinIcon = Asset.Textures["SkinIcon"];
			Asset.KeyboardIcon = Asset.Textures["Keyboard"];
			Asset.DNLogo = Asset.Textures["DNLogo"];
			Asset.Battleye = Asset.Textures["Battleye"];
			Asset.Player = Asset.Textures["NormalPlayer"];
			Asset.ChamsPlayer = Asset.Textures["ChamsPlayer"];
			Asset.Zombie = Asset.Textures["Zombie"];
			Asset.Sentry = Asset.Textures["Sentry"];
			Asset.Yatak = Asset.Textures["Yatak"];
			Asset.Vehicle = Asset.Textures["Vehicle"];
			Asset.ClaimFlag = Asset.Textures["ClaimFlag"];
			Asset.Locker = Asset.Textures["Locker"];
			Asset.Item = Asset.Textures["Item"];
			Asset.Airdrop = Asset.Textures["Airdrop"];
			Asset.XrayPlayer = Asset.Textures["XrayPlayer"];
			Asset.Skin = assetBundle.LoadAllAssets<GUISkin>().First<GUISkin>();
		}

		// Token: 0x04000305 RID: 773
		public static Dictionary<string, Shader> Shaders = new Dictionary<string, Shader>();

		// Token: 0x04000306 RID: 774
		public static GUISkin Skin;

		// Token: 0x04000307 RID: 775
		public static Dictionary<string, Texture2D> Textures = new Dictionary<string, Texture2D>();

		// Token: 0x04000308 RID: 776
		public static Texture2D Lightening2;

		// Token: 0x04000309 RID: 777
		public static Texture2D Lightening;

		// Token: 0x0400030A RID: 778
		public static Texture2D WireFrame;

		// Token: 0x0400030B RID: 779
		public static Texture2D Farm;

		// Token: 0x0400030C RID: 780
		public static Texture2D Resources;

		// Token: 0x0400030D RID: 781
		public static Texture2D NPC;

		// Token: 0x0400030E RID: 782
		public static Texture2D AimbotIcon;

		// Token: 0x0400030F RID: 783
		public static Texture2D VisualIcon;

		// Token: 0x04000310 RID: 784
		public static Texture2D MiscIcon;

		// Token: 0x04000311 RID: 785
		public static Texture2D SettingsIcon;

		// Token: 0x04000312 RID: 786
		public static Texture2D SkinIcon;

		// Token: 0x04000313 RID: 787
		public static Texture2D KeyboardIcon;

		// Token: 0x04000314 RID: 788
		public static Texture2D DNLogo;

		// Token: 0x04000315 RID: 789
		public static Texture2D Battleye;

		// Token: 0x04000316 RID: 790
		public static Texture2D Player;

		// Token: 0x04000317 RID: 791
		public static Texture2D ChamsPlayer;

		// Token: 0x04000318 RID: 792
		public static Texture2D XrayPlayer;

		// Token: 0x04000319 RID: 793
		public static Texture2D Zombie;

		// Token: 0x0400031A RID: 794
		public static Texture2D Sentry;

		// Token: 0x0400031B RID: 795
		public static Texture2D Locker;

		// Token: 0x0400031C RID: 796
		public static Texture2D Yatak;

		// Token: 0x0400031D RID: 797
		public static Texture2D Item;

		// Token: 0x0400031E RID: 798
		public static Texture2D Airdrop;

		// Token: 0x0400031F RID: 799
		public static Texture2D Vehicle;

		// Token: 0x04000320 RID: 800
		public static Texture2D ClaimFlag;

		// Token: 0x04000321 RID: 801
		public static Texture2D PlayerIcon;
	}
}
