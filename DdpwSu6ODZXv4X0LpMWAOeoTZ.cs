using System;
using SDG.Unturned;
using Steamworks;
using UnityEngine;

// Token: 0x02000104 RID: 260
public class DdpwSu6ODZXv4X0LpMWAOeoTZ : MonoBehaviour
{
	// Token: 0x060004DD RID: 1245 RVA: 0x0003ED88 File Offset: 0x0003CF88
	[OnConnected]
	private static void D84xC065p6RfCbLYSKAcTMfgJ()
	{
		Provider.onClientConnected = (Provider.ClientConnected)Delegate.Combine(Provider.onClientConnected, new Provider.ClientConnected(DdpwSu6ODZXv4X0LpMWAOeoTZ.DwX0l4fGIJNC1tMXhi0pQTR8B));
		Provider.onServerConnected = (Provider.ServerConnected)Delegate.Combine(Provider.onServerConnected, new Provider.ServerConnected(delegate(CSteamID steamid)
		{
			DdpwSu6ODZXv4X0LpMWAOeoTZ.DwX0l4fGIJNC1tMXhi0pQTR8B();
		}));
		Provider.onClientDisconnected = (Provider.ClientDisconnected)Delegate.Combine(Provider.onClientDisconnected, new Provider.ClientDisconnected(DdpwSu6ODZXv4X0LpMWAOeoTZ.DLd80PlMQ09Z8wbpvCAAUFgWJ));
		bool flag = CheatMain.DE7ah0rRow6dcsB0lKT473UR0 && Provider.isConnected;
		if (flag)
		{
			DdpwSu6ODZXv4X0LpMWAOeoTZ.DwX0l4fGIJNC1tMXhi0pQTR8B();
		}
	}

	// Token: 0x060004DE RID: 1246 RVA: 0x000065D9 File Offset: 0x000047D9
	private static void DwX0l4fGIJNC1tMXhi0pQTR8B()
	{
		DdpwSu6ODZXv4X0LpMWAOeoTZ.D5ha1l5whg7IRX4hyrVx7Kp98 = CheatMain.DlP8uRZ0KvXVqDwE9uvJsE3KY.AddComponent<DdpwSu6ODZXv4X0LpMWAOeoTZ>();
	}

	// Token: 0x060004DF RID: 1247 RVA: 0x000065EA File Offset: 0x000047EA
	private static void DLd80PlMQ09Z8wbpvCAAUFgWJ()
	{
		Object.Destroy(DdpwSu6ODZXv4X0LpMWAOeoTZ.D5ha1l5whg7IRX4hyrVx7Kp98);
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x000065F7 File Offset: 0x000047F7
	private void Update()
	{
		DlighFp0zzArNZm0Dz4mngrMW.DQTMThhh6c0p4P7NCaJPRuy3Z();
	}

	// Token: 0x040004FB RID: 1275
	private static DdpwSu6ODZXv4X0LpMWAOeoTZ D5ha1l5whg7IRX4hyrVx7Kp98;
}
