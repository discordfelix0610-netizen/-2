using System;
using SDG.Unturned;
using UnityEngine;

// Token: 0x020000F9 RID: 249
public class DhVQ0CT04YFlZZDrxTRQFWCrt : MonoBehaviour
{
	// Token: 0x060004AA RID: 1194 RVA: 0x000063CE File Offset: 0x000045CE
	[OnConnected]
	private static void DDKZTeteNiR7glHe7ZHzi6qwY()
	{
		Provider.onClientDisconnected = (Provider.ClientDisconnected)Delegate.Combine(Provider.onClientDisconnected, new Provider.ClientDisconnected(delegate()
		{
			DhVQ0CT04YFlZZDrxTRQFWCrt.DX053NiShmbN39mxXiZ0PcAW3 = 0;
		}));
	}

	// Token: 0x060004AB RID: 1195 RVA: 0x0003E2D8 File Offset: 0x0003C4D8
	private void Update()
	{
		this.DgrCwylcnickW6ipMbxQhficZ += Time.deltaTime;
		this.DAdsdOcV9ED9w7bfjWNQs1QcH += 1;
		bool flag = this.DgrCwylcnickW6ipMbxQhficZ > 1f;
		if (flag)
		{
			DhVQ0CT04YFlZZDrxTRQFWCrt.D20CojqDVsc8f3OyEeBQNPnWD = this.DAdsdOcV9ED9w7bfjWNQs1QcH;
			this.DAdsdOcV9ED9w7bfjWNQs1QcH = 0;
			this.DgrCwylcnickW6ipMbxQhficZ -= 1f;
			bool flag2 = Provider.isConnected && Player.player != null;
			if (flag2)
			{
				DhVQ0CT04YFlZZDrxTRQFWCrt.DX053NiShmbN39mxXiZ0PcAW3 += 1;
			}
		}
	}

	// Token: 0x040004D0 RID: 1232
	public static short D20CojqDVsc8f3OyEeBQNPnWD;

	// Token: 0x040004D1 RID: 1233
	public static ushort DX053NiShmbN39mxXiZ0PcAW3;

	// Token: 0x040004D2 RID: 1234
	private short DAdsdOcV9ED9w7bfjWNQs1QcH = 0;

	// Token: 0x040004D3 RID: 1235
	private float DgrCwylcnickW6ipMbxQhficZ = 0f;
}
