using System;
using System.Collections.Generic;
using SDG.Unturned;
using UnityEngine;

// Token: 0x020000D4 RID: 212
public static class Di37GxLgrCnCOV0rroGpEgkH2
{
	// Token: 0x17000037 RID: 55
	// (get) Token: 0x0600044A RID: 1098 RVA: 0x00006170 File Offset: 0x00004370
	public static int deathPointTimeExpire
	{
		get
		{
			return (int)Di37GxLgrCnCOV0rroGpEgkH2.D9A7993THPcdNGPPT2zFkszyg.D1l0CzUeyUpMw4g82r5fdoNBf[2].D2HQr1FXH81xPI6d5w8HubrNu;
		}
	}

	// Token: 0x17000038 RID: 56
	// (get) Token: 0x0600044B RID: 1099 RVA: 0x00006188 File Offset: 0x00004388
	public static int mineDeathPointTimeExpire
	{
		get
		{
			return (int)Di37GxLgrCnCOV0rroGpEgkH2.D9A7993THPcdNGPPT2zFkszyg.D1l0CzUeyUpMw4g82r5fdoNBf[3].D2HQr1FXH81xPI6d5w8HubrNu;
		}
	}

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x0600044C RID: 1100 RVA: 0x000061A0 File Offset: 0x000043A0
	public static bool showOtherDeathPoints
	{
		get
		{
			return (bool)Di37GxLgrCnCOV0rroGpEgkH2.D9A7993THPcdNGPPT2zFkszyg.D1l0CzUeyUpMw4g82r5fdoNBf[0].D2HQr1FXH81xPI6d5w8HubrNu;
		}
	}

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x0600044D RID: 1101 RVA: 0x000061B8 File Offset: 0x000043B8
	public static bool showMineDeathPoints
	{
		get
		{
			return (bool)Di37GxLgrCnCOV0rroGpEgkH2.D9A7993THPcdNGPPT2zFkszyg.D1l0CzUeyUpMw4g82r5fdoNBf[1].D2HQr1FXH81xPI6d5w8HubrNu;
		}
	}

	// Token: 0x0600044E RID: 1102 RVA: 0x0003B7C4 File Offset: 0x000399C4
	[OnConnected]
	private static void DqTm3r0vvMkfDMtwQKTqpmuBN()
	{
		Provider.onClientDisconnected = (Provider.ClientDisconnected)Delegate.Combine(Provider.onClientDisconnected, new Provider.ClientDisconnected(delegate()
		{
			Di37GxLgrCnCOV0rroGpEgkH2.D9x0DkPWy2uwacqaqjLYDo5lb.Clear();
		}));
		PlayerLife.onPlayerLifeUpdated = (PlayerLifeUpdated)Delegate.Combine(PlayerLife.onPlayerLifeUpdated, new PlayerLifeUpdated(Di37GxLgrCnCOV0rroGpEgkH2.Dl5XmiaTOSZnWIsbsVMKw2Tz7));
	}

	// Token: 0x0600044F RID: 1103 RVA: 0x0003B828 File Offset: 0x00039A28
	public static void Dl5XmiaTOSZnWIsbsVMKw2Tz7(Player player)
	{
		bool flag = !player.life.isDead;
		if (!flag)
		{
			Di37GxLgrCnCOV0rroGpEgkH2.D9x0DkPWy2uwacqaqjLYDo5lb.Add(new Dgcaj11qHuwoODUqj70LBcOlV
			{
				DLB7NWqqsPIn9xIPutT7h93zt = 0f,
				DuEA6jHt0Jrv4dSP2WnmJ4I77 = player.transform.position,
				DekubZROGZyyV5XTA5OfPunJ3 = player.channel.owner.playerID.characterName,
				DhnMzdBxzlCvGDA0kWawnzqZb = player.channel.owner.playerID.nickName,
				D91d2JIpmeqqY0JntzpMpnq0Q = player.channel.owner.playerID.playerName,
				De9ynQquqSR2YcR0d6FFaWlET = player.channel.IsLocalPlayer
			});
		}
	}

	// Token: 0x06000450 RID: 1104 RVA: 0x0003B8DC File Offset: 0x00039ADC
	public static void Update(D9GvFjjLoOBB5Fw1bmxdO6sfl category)
	{
		Di37GxLgrCnCOV0rroGpEgkH2.D9A7993THPcdNGPPT2zFkszyg = category;
		for (int i = Di37GxLgrCnCOV0rroGpEgkH2.D9x0DkPWy2uwacqaqjLYDo5lb.Count - 1; i >= 0; i--)
		{
			Dgcaj11qHuwoODUqj70LBcOlV dgcaj11qHuwoODUqj70LBcOlV = Di37GxLgrCnCOV0rroGpEgkH2.D9x0DkPWy2uwacqaqjLYDo5lb[i];
			bool flag = dgcaj11qHuwoODUqj70LBcOlV != null;
			if (flag)
			{
				dgcaj11qHuwoODUqj70LBcOlV.DLB7NWqqsPIn9xIPutT7h93zt += Time.deltaTime;
				bool flag2 = dgcaj11qHuwoODUqj70LBcOlV.De9ynQquqSR2YcR0d6FFaWlET && dgcaj11qHuwoODUqj70LBcOlV.DLB7NWqqsPIn9xIPutT7h93zt > (float)Di37GxLgrCnCOV0rroGpEgkH2.mineDeathPointTimeExpire;
				if (flag2)
				{
					Di37GxLgrCnCOV0rroGpEgkH2.D9x0DkPWy2uwacqaqjLYDo5lb.RemoveAt(i);
				}
				else
				{
					bool flag3 = dgcaj11qHuwoODUqj70LBcOlV.DLB7NWqqsPIn9xIPutT7h93zt > (float)Di37GxLgrCnCOV0rroGpEgkH2.deathPointTimeExpire;
					if (flag3)
					{
						Di37GxLgrCnCOV0rroGpEgkH2.D9x0DkPWy2uwacqaqjLYDo5lb.RemoveAt(i);
					}
				}
			}
		}
	}

	// Token: 0x06000451 RID: 1105 RVA: 0x0003B988 File Offset: 0x00039B88
	public static void DUQ5B7a2dYp4Ssdn0K0ahRG0R(D9GvFjjLoOBB5Fw1bmxdO6sfl category)
	{
		Di37GxLgrCnCOV0rroGpEgkH2.D9A7993THPcdNGPPT2zFkszyg = category;
		foreach (Dgcaj11qHuwoODUqj70LBcOlV dgcaj11qHuwoODUqj70LBcOlV in Di37GxLgrCnCOV0rroGpEgkH2.D9x0DkPWy2uwacqaqjLYDo5lb)
		{
			bool flag = dgcaj11qHuwoODUqj70LBcOlV == null || (dgcaj11qHuwoODUqj70LBcOlV.De9ynQquqSR2YcR0d6FFaWlET && !Di37GxLgrCnCOV0rroGpEgkH2.showMineDeathPoints) || (!dgcaj11qHuwoODUqj70LBcOlV.De9ynQquqSR2YcR0d6FFaWlET && !Di37GxLgrCnCOV0rroGpEgkH2.showOtherDeathPoints) || !DdauFwIKhaNzxbJ8jXbUGtHeL.D5tuW37lJs2i9k7DlAYef6br0(category, dgcaj11qHuwoODUqj70LBcOlV.DuEA6jHt0Jrv4dSP2WnmJ4I77);
			if (!flag)
			{
				Di37GxLgrCnCOV0rroGpEgkH2.DIlLJKLqTUJJZnyZ8ug0oY9bw.center = dgcaj11qHuwoODUqj70LBcOlV.DuEA6jHt0Jrv4dSP2WnmJ4I77 + Vector3.up;
				DdauFwIKhaNzxbJ8jXbUGtHeL.DQznKZP346EKfSEb9M30LFg0z(category, Di37GxLgrCnCOV0rroGpEgkH2.DIlLJKLqTUJJZnyZ8ug0oY9bw, category.DE93z3Ws7yae2CBBNvY8vXyYj[0].D2DHy54YkWoE7T5uh7kiBnUuj, category.DE93z3Ws7yae2CBBNvY8vXyYj[3].D2DHy54YkWoE7T5uh7kiBnUuj, category.DE93z3Ws7yae2CBBNvY8vXyYj[1].D2DHy54YkWoE7T5uh7kiBnUuj);
				bool dpe143xKmPi4lmfFl2ps3Qm2q = category.Dpe143xKmPi4lmfFl2ps3Qm2q;
				if (dpe143xKmPi4lmfFl2ps3Qm2q)
				{
					DdauFwIKhaNzxbJ8jXbUGtHeL.DdytlBMKR0i5Bcc2YgPO0PSzT(category.D0gCteu6Yr9ZAdHclaBVH4wvx, dgcaj11qHuwoODUqj70LBcOlV.DuEA6jHt0Jrv4dSP2WnmJ4I77, category.DE93z3Ws7yae2CBBNvY8vXyYj[2].D2DHy54YkWoE7T5uh7kiBnUuj, category.DE93z3Ws7yae2CBBNvY8vXyYj[3].D2DHy54YkWoE7T5uh7kiBnUuj, category.Dcl3yt0AQic3GDMaAr01SxiLL);
				}
				bool dkAQpnCh9XTSBw1Dj2ZSJH1KH = category.DkAQpnCh9XTSBw1Dj2ZSJH1KH;
				if (dkAQpnCh9XTSBw1Dj2ZSJH1KH)
				{
					foreach (DKwHx0Bo0ms0niJyNKQlDGRly dkwHx0Bo0ms0niJyNKQlDGRly in category.DAdUnEDD1xygBeoQ5U2nqwq5p)
					{
						try
						{
							DdauFwIKhaNzxbJ8jXbUGtHeL.Dj680s9rWFhrkxsZkDn299NXn(category, dkwHx0Bo0ms0niJyNKQlDGRly, string.Format(dkwHx0Bo0ms0niJyNKQlDGRly.Dahac5uUphe8bFCN3w3H4cC2S, new object[]
							{
								"{0}",
								dgcaj11qHuwoODUqj70LBcOlV.DekubZROGZyyV5XTA5OfPunJ3,
								dgcaj11qHuwoODUqj70LBcOlV.DhnMzdBxzlCvGDA0kWawnzqZb,
								dgcaj11qHuwoODUqj70LBcOlV.D91d2JIpmeqqY0JntzpMpnq0Q
							}), dgcaj11qHuwoODUqj70LBcOlV.DuEA6jHt0Jrv4dSP2WnmJ4I77, category.DE93z3Ws7yae2CBBNvY8vXyYj[4].D2DHy54YkWoE7T5uh7kiBnUuj, category.DE93z3Ws7yae2CBBNvY8vXyYj[5].D2DHy54YkWoE7T5uh7kiBnUuj);
						}
						catch
						{
						}
					}
				}
			}
		}
	}

	// Token: 0x04000439 RID: 1081
	private static List<Dgcaj11qHuwoODUqj70LBcOlV> D9x0DkPWy2uwacqaqjLYDo5lb = new List<Dgcaj11qHuwoODUqj70LBcOlV>();

	// Token: 0x0400043A RID: 1082
	public static D9GvFjjLoOBB5Fw1bmxdO6sfl D9A7993THPcdNGPPT2zFkszyg;

	// Token: 0x0400043B RID: 1083
	private static Bounds DIlLJKLqTUJJZnyZ8ug0oY9bw = new Bounds(Vector3.zero, new Vector3(1f, 1f, 1f));
}
