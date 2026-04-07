using System;
using System.Collections.Generic;
using SDG.Unturned;
using Steamworks;

// Token: 0x02000041 RID: 65
public class BEBypassOptions
{
	// Token: 0x040000E8 RID: 232
	public static List<string> beLogs = new List<string>();

	// Token: 0x040000E9 RID: 233
	[Binddable("BE Bypass", "Is use packet bypass")]
	[Save]
	public static bool isUsePacketBypass = false;

	// Token: 0x040000EA RID: 234
	[Binddable("BE Bypass", "Display rejected BE packets")]
	[Save]
	public static bool displayRejectedBEPackets = false;

	// Token: 0x040000EB RID: 235
	[Binddable("BE Bypass", "BE packet send type")]
	[Save]
	public static DyN7er5oMpjJCrgtt8X5hNZi8 packetSendType = DyN7er5oMpjJCrgtt8X5hNZi8.PingPackets;

	// Token: 0x040000EC RID: 236
	[Binddable("BE Bypass", "Auto reconnect")]
	[Save]
	public static bool autoReconnect = false;

	// Token: 0x040000ED RID: 237
	[Binddable("BE Bypass", "Fast reconnect")]
	[Save]
	public static bool fastReconnect = false;

	// Token: 0x040000EE RID: 238
	[Binddable("BE Bypass", "Hide IP")]
	[Save]
	public static bool hideIP;

	// Token: 0x040000EF RID: 239
	[Binddable("BE Bypass", "Maximum packets")]
	[Save]
	public static int maximumPackets = 84;

	// Token: 0x040000F0 RID: 240
	[Binddable("BE Bypass", "Save BE packets")]
	[Save]
	public static bool saveBEPackets = false;

	// Token: 0x040000F1 RID: 241
	public static int currentRejectedPacketsCount = 0;

	// Token: 0x040000F2 RID: 242
	public static bool isRejoin = false;

	// Token: 0x040000F3 RID: 243
	public static ServerConnectParameters parameters;

	// Token: 0x040000F4 RID: 244
	public static SteamServerAdvertisement advertisement;

	// Token: 0x040000F5 RID: 245
	public static List<PublishedFileId_t> expectedWorkshopItems;
}
