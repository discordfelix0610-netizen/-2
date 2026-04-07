using System;
using UnityEngine;

// Token: 0x02000065 RID: 101
public class DEbEqyQsIn1j0rNMAqYRs6zsO : Db7LMfGN3qNdUXegSbXXoe3kI
{
	// Token: 0x1700001E RID: 30
	// (get) Token: 0x0600020B RID: 523 RVA: 0x00004D0A File Offset: 0x00002F0A
	// (set) Token: 0x0600020C RID: 524 RVA: 0x00004D17 File Offset: 0x00002F17
	public bool option
	{
		get
		{
			return (bool)this.D2HQr1FXH81xPI6d5w8HubrNu;
		}
		set
		{
			this.D2HQr1FXH81xPI6d5w8HubrNu = value;
		}
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00004D25 File Offset: 0x00002F25
	public DEbEqyQsIn1j0rNMAqYRs6zsO(bool option, string optionName)
	{
		this.option = option;
		this.DbB3AnoN5DU2IHqcsdSmj0acN = optionName;
	}

	// Token: 0x0600020E RID: 526 RVA: 0x00004D3E File Offset: 0x00002F3E
	public override void Serialize(D4soAwnVvYcjgFUTr60bhekNa writer)
	{
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.option);
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00004D4E File Offset: 0x00002F4E
	public override void Deserialize(NetReader reader)
	{
		this.option = reader.D4mFXIBCMfyd2AM67fB00vZA5();
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00004D5E File Offset: 0x00002F5E
	public override void DisplayOption()
	{
		this.option = GUILayout.Toggle(this.option, this.DbB3AnoN5DU2IHqcsdSmj0acN, Array.Empty<GUILayoutOption>());
	}

	// Token: 0x04000238 RID: 568
	public string DbB3AnoN5DU2IHqcsdSmj0acN;
}
