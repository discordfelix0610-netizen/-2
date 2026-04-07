using System;
using System.Collections.Generic;
using SDG.Unturned;
using UnityEngine;

// Token: 0x020000F6 RID: 246
public class DASF1b1b1iwwNJWl5ltVAOfkT : MonoBehaviour
{
	// Token: 0x06000495 RID: 1173 RVA: 0x000062F1 File Offset: 0x000044F1
	private void Awake()
	{
		this.DevaziFv5tq50upnRBepUcU5I = DASF1b1b1iwwNJWl5ltVAOfkT.D0P0bbCmvxyMsEQpAuhbie0Ig;
		DASF1b1b1iwwNJWl5ltVAOfkT.D0P0bbCmvxyMsEQpAuhbie0Ig += 1;
		DASF1b1b1iwwNJWl5ltVAOfkT.D0EzyWOZJ9koMCg4RFH1crlZd.Add(this);
	}

	// Token: 0x06000496 RID: 1174 RVA: 0x0003D690 File Offset: 0x0003B890
	private void OnDestroy()
	{
		bool flag = base.GetComponent<Carepackage>() != null;
		if (flag)
		{
			new GameObject("airhook")
			{
				transform = 
				{
					position = base.transform.position
				}
			}.AddComponent<DYTuxhS8Hbnrpq6Jehrd7wCYd>();
		}
		DASF1b1b1iwwNJWl5ltVAOfkT.D0EzyWOZJ9koMCg4RFH1crlZd.Remove(this);
	}

	// Token: 0x040004C5 RID: 1221
	public static List<DASF1b1b1iwwNJWl5ltVAOfkT> D0EzyWOZJ9koMCg4RFH1crlZd = new List<DASF1b1b1iwwNJWl5ltVAOfkT>();

	// Token: 0x040004C6 RID: 1222
	private static ushort D0P0bbCmvxyMsEQpAuhbie0Ig = 0;

	// Token: 0x040004C7 RID: 1223
	public ushort DevaziFv5tq50upnRBepUcU5I = 0;
}
