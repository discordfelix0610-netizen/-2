using System;

// Token: 0x02000084 RID: 132
public class AimSphereOptions
{
	// Token: 0x17000026 RID: 38
	// (get) Token: 0x06000282 RID: 642 RVA: 0x000055C0 File Offset: 0x000037C0
	// (set) Token: 0x06000283 RID: 643 RVA: 0x00020EA0 File Offset: 0x0001F0A0
	[Binddable("Aim options", "Sphere size")]
	[Save]
	public int sphereSize
	{
		get
		{
			return this.DX97UWwzffybLv4qwGMNOpuvW;
		}
		set
		{
			bool flag = value != this.DX97UWwzffybLv4qwGMNOpuvW;
			if (flag)
			{
				this.DX97UWwzffybLv4qwGMNOpuvW = value;
				try
				{
					DQmFrQb7bXrXViVZ9jMDQgCuI.DpuzqIgkNreUdSrT576NqV4iS();
				}
				catch
				{
				}
			}
			else
			{
				this.DX97UWwzffybLv4qwGMNOpuvW = value;
			}
		}
	}

	// Token: 0x17000027 RID: 39
	// (get) Token: 0x06000284 RID: 644 RVA: 0x000055C8 File Offset: 0x000037C8
	// (set) Token: 0x06000285 RID: 645 RVA: 0x00020EF0 File Offset: 0x0001F0F0
	[Binddable("Aim options", "Sphere segments")]
	[Save]
	public int sphereSegments
	{
		get
		{
			return this.DguxqjAyUjNlttutFX87140WZ;
		}
		set
		{
			bool flag = value != this.DguxqjAyUjNlttutFX87140WZ;
			if (flag)
			{
				this.DguxqjAyUjNlttutFX87140WZ = value;
				try
				{
					DQmFrQb7bXrXViVZ9jMDQgCuI.DpuzqIgkNreUdSrT576NqV4iS();
				}
				catch
				{
				}
			}
			else
			{
				this.DguxqjAyUjNlttutFX87140WZ = value;
			}
		}
	}

	// Token: 0x06000286 RID: 646 RVA: 0x000055D0 File Offset: 0x000037D0
	public AimSphereOptions(int sphereSize, int sphereSegments)
	{
		this.sphereSize = sphereSize;
		this.sphereSegments = sphereSegments;
	}

	// Token: 0x040002B1 RID: 689
	public int DX97UWwzffybLv4qwGMNOpuvW = 15;

	// Token: 0x040002B2 RID: 690
	public int DguxqjAyUjNlttutFX87140WZ = 8;
}
