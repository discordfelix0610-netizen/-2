using System;
using System.Collections.Generic;
using SDG.Unturned;
using UnityEngine;

// Token: 0x02000066 RID: 102
public class D64cY6BIWn04oyqH01gwmjrR9 : Db7LMfGN3qNdUXegSbXXoe3kI
{
	// Token: 0x06000211 RID: 529 RVA: 0x00020074 File Offset: 0x0001E274
	public D64cY6BIWn04oyqH01gwmjrR9()
	{
		this.D2HQr1FXH81xPI6d5w8HubrNu = new DsoYgT8a5MuTmhzCyovCRwg9t();
		DsoYgT8a5MuTmhzCyovCRwg9t dsoYgT8a5MuTmhzCyovCRwg9t = this.D2HQr1FXH81xPI6d5w8HubrNu as DsoYgT8a5MuTmhzCyovCRwg9t;
		dsoYgT8a5MuTmhzCyovCRwg9t.DtD1EFAtQL0vmOmLSE8t2BrkY = false;
		dsoYgT8a5MuTmhzCyovCRwg9t.Dw20Z4qwtbKZAjOtBVFwLU2zm = false;
		dsoYgT8a5MuTmhzCyovCRwg9t.D52x6cEm9dChu8qehnQDLET8Y = false;
		dsoYgT8a5MuTmhzCyovCRwg9t.Das4X0u4cGHwbDKqPeDTVSTW8 = new Dictionary<ushort, CheatItem>();
		dsoYgT8a5MuTmhzCyovCRwg9t.DHJTlSp2WuHZXH8v1sNxzS24p = new List<Type>();
	}

	// Token: 0x06000212 RID: 530 RVA: 0x000200CC File Offset: 0x0001E2CC
	public override void Serialize(D4soAwnVvYcjgFUTr60bhekNa writer)
	{
		DsoYgT8a5MuTmhzCyovCRwg9t dsoYgT8a5MuTmhzCyovCRwg9t = this.D2HQr1FXH81xPI6d5w8HubrNu as DsoYgT8a5MuTmhzCyovCRwg9t;
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(dsoYgT8a5MuTmhzCyovCRwg9t.DtD1EFAtQL0vmOmLSE8t2BrkY);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(dsoYgT8a5MuTmhzCyovCRwg9t.Dw20Z4qwtbKZAjOtBVFwLU2zm);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(dsoYgT8a5MuTmhzCyovCRwg9t.D52x6cEm9dChu8qehnQDLET8Y);
		writer.DzyIrFSvVl5BMLXvMbtMerXiD(dsoYgT8a5MuTmhzCyovCRwg9t.Das4X0u4cGHwbDKqPeDTVSTW8.Count);
		foreach (CheatItem cheatItem in dsoYgT8a5MuTmhzCyovCRwg9t.Das4X0u4cGHwbDKqPeDTVSTW8.Values)
		{
			writer.D7S5DWN4TMcrCPV0ETBrLe6iv(cheatItem.Dt1CjZLlMAUb3fWF0uAXajp4P);
		}
		writer.DzyIrFSvVl5BMLXvMbtMerXiD(dsoYgT8a5MuTmhzCyovCRwg9t.DHJTlSp2WuHZXH8v1sNxzS24p.Count);
		foreach (Type type in dsoYgT8a5MuTmhzCyovCRwg9t.DHJTlSp2WuHZXH8v1sNxzS24p)
		{
			writer.D753vdnmmHreLs0WXEhK1uIuV(type.Name);
		}
	}

	// Token: 0x06000213 RID: 531 RVA: 0x000201D0 File Offset: 0x0001E3D0
	public override void Deserialize(NetReader reader)
	{
		bool flag = ConfigManager.LoadedConfigVersion < 5;
		if (!flag)
		{
			DsoYgT8a5MuTmhzCyovCRwg9t dsoYgT8a5MuTmhzCyovCRwg9t = this.D2HQr1FXH81xPI6d5w8HubrNu as DsoYgT8a5MuTmhzCyovCRwg9t;
			dsoYgT8a5MuTmhzCyovCRwg9t.DtD1EFAtQL0vmOmLSE8t2BrkY = reader.D4mFXIBCMfyd2AM67fB00vZA5();
			dsoYgT8a5MuTmhzCyovCRwg9t.Dw20Z4qwtbKZAjOtBVFwLU2zm = reader.D4mFXIBCMfyd2AM67fB00vZA5();
			dsoYgT8a5MuTmhzCyovCRwg9t.D52x6cEm9dChu8qehnQDLET8Y = reader.D4mFXIBCMfyd2AM67fB00vZA5();
			MiscOptions.DdeMtj1aJLI9nhwMy8C7SZ9DY.Clear();
			ushort num = reader.D0MF6G3FoN3HCByzxOmryDZwc();
			for (int i = 0; i < (int)num; i++)
			{
				ushort num2 = reader.D0MF6G3FoN3HCByzxOmryDZwc();
				Asset asset = Assets.find(1, num2);
				bool flag2 = asset != null && asset is ItemAsset && (asset as ItemAsset).itemName.ToLower() != "name";
				if (flag2)
				{
					MiscOptions.DdeMtj1aJLI9nhwMy8C7SZ9DY.Add(num2, new CheatItem(num2, asset.name));
				}
			}
			dsoYgT8a5MuTmhzCyovCRwg9t.DHJTlSp2WuHZXH8v1sNxzS24p.Clear();
			ushort num3 = reader.D0MF6G3FoN3HCByzxOmryDZwc();
			for (int j = 0; j < (int)num3; j++)
			{
				string key = reader.DXPYodJ7aHxG0xi5YWau4aAiO();
				dsoYgT8a5MuTmhzCyovCRwg9t.DHJTlSp2WuHZXH8v1sNxzS24p.Add(DmKmue3Jp0et8DFF1DuPOCNGD.DLkrEEOWNdSHRXuN52bWC4ivP[key]);
			}
		}
	}

	// Token: 0x06000214 RID: 532 RVA: 0x000202F4 File Offset: 0x0001E4F4
	public override void DisplayOption()
	{
		DsoYgT8a5MuTmhzCyovCRwg9t dsoYgT8a5MuTmhzCyovCRwg9t = this.D2HQr1FXH81xPI6d5w8HubrNu as DsoYgT8a5MuTmhzCyovCRwg9t;
		dsoYgT8a5MuTmhzCyovCRwg9t.DtD1EFAtQL0vmOmLSE8t2BrkY = GUILayout.Toggle(dsoYgT8a5MuTmhzCyovCRwg9t.DtD1EFAtQL0vmOmLSE8t2BrkY, "Sort items", Array.Empty<GUILayoutOption>());
		bool dtD1EFAtQL0vmOmLSE8t2BrkY = dsoYgT8a5MuTmhzCyovCRwg9t.DtD1EFAtQL0vmOmLSE8t2BrkY;
		if (dtD1EFAtQL0vmOmLSE8t2BrkY)
		{
			dsoYgT8a5MuTmhzCyovCRwg9t.Dw20Z4qwtbKZAjOtBVFwLU2zm = GUILayout.Toggle(dsoYgT8a5MuTmhzCyovCRwg9t.Dw20Z4qwtbKZAjOtBVFwLU2zm, "Is blacklist", Array.Empty<GUILayoutOption>());
			try
			{
				foreach (CheatItem cheatItem in dsoYgT8a5MuTmhzCyovCRwg9t.Das4X0u4cGHwbDKqPeDTVSTW8.Values)
				{
					bool flag = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW(cheatItem.DLBMpKM60eXYc7EUwI6HnvodH, -1, true);
					if (flag)
					{
						DmKmue3Jp0et8DFF1DuPOCNGD.DKLkp6YWUlEtY0TBob52FDMBe(cheatItem.Dt1CjZLlMAUb3fWF0uAXajp4P);
					}
				}
			}
			catch
			{
			}
		}
		bool flag2 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Manage sort items", -1, true);
		if (flag2)
		{
			AddItemWindow.isActive = !AddItemWindow.isActive;
		}
	}
}
