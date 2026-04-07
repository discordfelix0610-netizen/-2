using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x02000006 RID: 6
[Serializable]
public class D4soAwnVvYcjgFUTr60bhekNa
{
	// Token: 0x0600001D RID: 29 RVA: 0x00003D78 File Offset: 0x00001F78
	public D4soAwnVvYcjgFUTr60bhekNa(Dk7SuehtDmID08XeLvHhpiSb2 packetType)
	{
		this.Dsekrgzy98p7aJ9OnzCKjfiOU = new List<byte>();
		this.DG6PhEtpkQfilVc1eyR0ufVcr(packetType);
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00003D95 File Offset: 0x00001F95
	public D4soAwnVvYcjgFUTr60bhekNa()
	{
		this.Dsekrgzy98p7aJ9OnzCKjfiOU = new List<byte>();
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00003DAA File Offset: 0x00001FAA
	public void DG6PhEtpkQfilVc1eyR0ufVcr(Dk7SuehtDmID08XeLvHhpiSb2 packetType)
	{
		this.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)packetType);
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00003DB6 File Offset: 0x00001FB6
	public void DA92Z0JQbTVNQ6pTYuWSa1sAx(byte b)
	{
		this.Dsekrgzy98p7aJ9OnzCKjfiOU.Add(b);
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00003DC6 File Offset: 0x00001FC6
	public void D7S5DWN4TMcrCPV0ETBrLe6iv(ushort s)
	{
		this.Dsekrgzy98p7aJ9OnzCKjfiOU.AddRange(BitConverter.GetBytes(s));
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00003DDB File Offset: 0x00001FDB
	public void DMUMe0Ra6DEqPnNVCuc0o4yb2(ulong i)
	{
		this.Dsekrgzy98p7aJ9OnzCKjfiOU.AddRange(BitConverter.GetBytes(i));
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00003DF0 File Offset: 0x00001FF0
	public void DzyIrFSvVl5BMLXvMbtMerXiD(int i)
	{
		this.Dsekrgzy98p7aJ9OnzCKjfiOU.AddRange(BitConverter.GetBytes((ushort)i));
	}

	// Token: 0x06000024 RID: 36 RVA: 0x00003E06 File Offset: 0x00002006
	public void DEmUP5iYpcFYMJQdelMOP2C1N(int i)
	{
		this.Dsekrgzy98p7aJ9OnzCKjfiOU.AddRange(BitConverter.GetBytes(i));
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00003E1B File Offset: 0x0000201B
	public void D3RXAgXUk0CR7zVVyFY6Y2kkG(float f)
	{
		this.Dsekrgzy98p7aJ9OnzCKjfiOU.AddRange(BitConverter.GetBytes(f));
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00003E30 File Offset: 0x00002030
	public void DAwVGrM5B8ktP9WQa7EzpZitJ(Rect rect)
	{
		this.D3RXAgXUk0CR7zVVyFY6Y2kkG(rect.x);
		this.D3RXAgXUk0CR7zVVyFY6Y2kkG(rect.y);
		this.D3RXAgXUk0CR7zVVyFY6Y2kkG(rect.width);
		this.D3RXAgXUk0CR7zVVyFY6Y2kkG(rect.height);
	}

	// Token: 0x06000027 RID: 39 RVA: 0x00003E6B File Offset: 0x0000206B
	public void DJQsYvaNbJkXkDVkA9r3iH01R(Vector2 vector)
	{
		this.D3RXAgXUk0CR7zVVyFY6Y2kkG(vector.x);
		this.D3RXAgXUk0CR7zVVyFY6Y2kkG(vector.y);
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00003E88 File Offset: 0x00002088
	public void D1bGNGTPgo57eqG87hgby2BFX(Vector3 vector)
	{
		this.D3RXAgXUk0CR7zVVyFY6Y2kkG(vector.x);
		this.D3RXAgXUk0CR7zVVyFY6Y2kkG(vector.y);
		this.D3RXAgXUk0CR7zVVyFY6Y2kkG(vector.z);
	}

	// Token: 0x06000029 RID: 41 RVA: 0x00007284 File Offset: 0x00005484
	public void DHwY9NXJQUW4548DR99wNu86C(Color color)
	{
		this.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)(color.r * 255f));
		this.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)(color.g * 255f));
		this.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)(color.b * 255f));
		this.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)(color.a * 255f));
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00003EB2 File Offset: 0x000020B2
	public void DYM9f9J6g6UmUpgZraSnVFhh0(Color32 color)
	{
		this.DA92Z0JQbTVNQ6pTYuWSa1sAx(color.r);
		this.DA92Z0JQbTVNQ6pTYuWSa1sAx(color.g);
		this.DA92Z0JQbTVNQ6pTYuWSa1sAx(color.b);
		this.DA92Z0JQbTVNQ6pTYuWSa1sAx(color.a);
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00003EE9 File Offset: 0x000020E9
	public void DbEsXfd2XCc0PrymEB0INL0b4(byte[] bytes)
	{
		this.D7S5DWN4TMcrCPV0ETBrLe6iv((ushort)bytes.Length);
		this.Dsekrgzy98p7aJ9OnzCKjfiOU.AddRange(bytes);
	}

	// Token: 0x0600002C RID: 44 RVA: 0x00003F04 File Offset: 0x00002104
	public void DHfaCEQ3LqpbAtu3fZPPhDruj(bool val)
	{
		this.Dsekrgzy98p7aJ9OnzCKjfiOU.Add(val ? 1 : 0);
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00003F1B File Offset: 0x0000211B
	public void D753vdnmmHreLs0WXEhK1uIuV(string val)
	{
		this.DbEsXfd2XCc0PrymEB0INL0b4(Encoding.UTF8.GetBytes(val));
	}

	// Token: 0x0600002E RID: 46 RVA: 0x00003F30 File Offset: 0x00002130
	public void DVlCRNks0S0TGJjSWI189W87u(uint i)
	{
		this.Dsekrgzy98p7aJ9OnzCKjfiOU.AddRange(BitConverter.GetBytes(i));
	}

	// Token: 0x04000014 RID: 20
	public List<byte> Dsekrgzy98p7aJ9OnzCKjfiOU;
}
