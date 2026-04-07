using System;
using Steamworks;

// Token: 0x0200005C RID: 92
public class DCF0ClHFPFB1F6ZA7A8h0CxEC
{
	// Token: 0x060001E7 RID: 487 RVA: 0x0001EE20 File Offset: 0x0001D020
	public DCF0ClHFPFB1F6ZA7A8h0CxEC(uint serverIP, ushort serverPort, ushort connectionPort, int index, Action<string, float, int> onPlayersRefreshed)
	{
		DCF0ClHFPFB1F6ZA7A8h0CxEC <>4__this = this;
		this.DsNFEkKBCjLT4O6N6uUCXKToQ = serverIP;
		this.D9ohC55FK03CkgnihWYQCq9ay = serverPort;
		this.Dp6QKhnkZeoY58jNuKWNF0YpF = connectionPort;
		this.D3zFvZAi09cBSxWAvTM1b0siq = onPlayersRefreshed;
		this.DALodMKeS9axpvOsEho1VfKTR = index;
		this.DPDJcKyOSg962jmz0040EIhkk = HServerQuery.Invalid;
		this.DD0nmEpaEgzC1wtFsr4SY601n = "";
		this.Dp1MR05v0fvo0sC2qX63Uk8jF = 0f;
		this.D8Zy9DnOf0ezOEi8ieC9c7REN = new ISteamMatchmakingPlayersResponse(delegate(string playerName, int score, float playTime)
		{
			bool flag = playerName.ToLower().Contains(DU5e6w3Omv2DZ9Tl5u0Czfi6p.D65GmDQbFAsqjVDUVQKkXxs8G.ToLower());
			if (flag)
			{
				<>4__this.DD0nmEpaEgzC1wtFsr4SY601n = playerName;
				<>4__this.Dp1MR05v0fvo0sC2qX63Uk8jF = playTime;
			}
		}, delegate()
		{
			<>4__this.DnyO5bROCiMkb54qUmFSa8bFW();
		}, delegate()
		{
			<>4__this.DPDJcKyOSg962jmz0040EIhkk = HServerQuery.Invalid;
			onPlayersRefreshed(<>4__this.DD0nmEpaEgzC1wtFsr4SY601n, <>4__this.Dp1MR05v0fvo0sC2qX63Uk8jF, index);
		});
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x0001EEEC File Offset: 0x0001D0EC
	public void DnyO5bROCiMkb54qUmFSa8bFW()
	{
		bool flag = this.DwZ7Z54hU3geOuLi7znZcZNPL > 4;
		if (flag)
		{
			this.DPDJcKyOSg962jmz0040EIhkk = HServerQuery.Invalid;
			this.D3zFvZAi09cBSxWAvTM1b0siq("", 0f, this.DALodMKeS9axpvOsEho1VfKTR);
		}
		else
		{
			this.DwZ7Z54hU3geOuLi7znZcZNPL++;
			this.DPDJcKyOSg962jmz0040EIhkk = SteamMatchmakingServers.PlayerDetails(this.DsNFEkKBCjLT4O6N6uUCXKToQ, this.D9ohC55FK03CkgnihWYQCq9ay, this.D8Zy9DnOf0ezOEi8ieC9c7REN);
		}
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x0001EF60 File Offset: 0x0001D160
	public void DVYjVFHAyEVUledIU16erGrAX()
	{
		bool flag = this.DPDJcKyOSg962jmz0040EIhkk != HServerQuery.Invalid;
		if (flag)
		{
			SteamMatchmakingServers.CancelServerQuery(this.DPDJcKyOSg962jmz0040EIhkk);
			this.DPDJcKyOSg962jmz0040EIhkk = HServerQuery.Invalid;
		}
	}

	// Token: 0x040001F0 RID: 496
	public uint DsNFEkKBCjLT4O6N6uUCXKToQ;

	// Token: 0x040001F1 RID: 497
	public ushort D9ohC55FK03CkgnihWYQCq9ay;

	// Token: 0x040001F2 RID: 498
	public ushort Dp6QKhnkZeoY58jNuKWNF0YpF;

	// Token: 0x040001F3 RID: 499
	public int DALodMKeS9axpvOsEho1VfKTR;

	// Token: 0x040001F4 RID: 500
	public Action<string, float, int> D3zFvZAi09cBSxWAvTM1b0siq;

	// Token: 0x040001F5 RID: 501
	public string DD0nmEpaEgzC1wtFsr4SY601n = "";

	// Token: 0x040001F6 RID: 502
	public float Dp1MR05v0fvo0sC2qX63Uk8jF = 0f;

	// Token: 0x040001F7 RID: 503
	public HServerQuery DPDJcKyOSg962jmz0040EIhkk;

	// Token: 0x040001F8 RID: 504
	public ISteamMatchmakingPlayersResponse D8Zy9DnOf0ezOEi8ieC9c7REN;

	// Token: 0x040001F9 RID: 505
	public int DwZ7Z54hU3geOuLi7znZcZNPL = 0;
}
