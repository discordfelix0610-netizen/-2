using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200001E RID: 30
public class AddItemWindow : DRL5DFx0dfrpU7LkX7DRjmBnm
{
	// Token: 0x060000A7 RID: 167 RVA: 0x000109FC File Offset: 0x0000EBFC
	public override bool GetAviablity()
	{
		return AddItemWindow.isActive;
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00010A14 File Offset: 0x0000EC14
	public override Vector2 GetSize()
	{
		return new Vector2(404f, 404f);
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x00010A38 File Offset: 0x0000EC38
	public override bool IsShowOnMenu()
	{
		return true;
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00010A4C File Offset: 0x0000EC4C
	public static string Du8BFekOrClPV2scuZUjRLMGB(string text)
	{
		string text2 = text.Replace("Asset", "");
		for (int i = 0; i < text2.Length - 1; i++)
		{
			bool flag = i > 0 && text2[i - 1] != ' ' && text2[i] != ' ' && text2[i + 1] != ' ' && char.IsLower(text2[i]) && char.IsUpper(text2[i + 1]);
			if (flag)
			{
				text2 = text2.Insert(i + 1, " ");
			}
		}
		return text2.ToLower();
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00010AEC File Offset: 0x0000ECEC
	public override void DrawWindow()
	{
		base.DD7HsDsCZki2oaarDqfCuquJB("Add item");
		try
		{
			AddItemWindow.findText = DfSnf1reQFNwsau1OeZRd0L7V.DU36E0og0g8UV2SBcoFJK589u(AddItemWindow.findText);
			DSLOWoZ2oyya70KtsC6jGiNLV currentArea = DfSnf1reQFNwsau1OeZRd0L7V.currentArea;
			currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.x = currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.x + 5f;
			DSLOWoZ2oyya70KtsC6jGiNLV currentArea2 = DfSnf1reQFNwsau1OeZRd0L7V.currentArea;
			currentArea2.DSC07LuqhbTcO0tQrYS0OFPWJ.width = currentArea2.DSC07LuqhbTcO0tQrYS0OFPWJ.width - 10f;
			(ColorSettings.DTJRzsyMN8O6SW3nv6EssY08B[2].D1l0CzUeyUpMw4g82r5fdoNBf[0].D2HQr1FXH81xPI6d5w8HubrNu as DsoYgT8a5MuTmhzCyovCRwg9t).D52x6cEm9dChu8qehnQDLET8Y = DfSnf1reQFNwsau1OeZRd0L7V.DWnLZLClk4N2xZeIiy0ybZfm1((ColorSettings.DTJRzsyMN8O6SW3nv6EssY08B[2].D1l0CzUeyUpMw4g82r5fdoNBf[0].D2HQr1FXH81xPI6d5w8HubrNu as DsoYgT8a5MuTmhzCyovCRwg9t).D52x6cEm9dChu8qehnQDLET8Y, "Is use category filtering");
			int offset = DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset;
			bool d52x6cEm9dChu8qehnQDLET8Y = (ColorSettings.DTJRzsyMN8O6SW3nv6EssY08B[2].D1l0CzUeyUpMw4g82r5fdoNBf[0].D2HQr1FXH81xPI6d5w8HubrNu as DsoYgT8a5MuTmhzCyovCRwg9t).D52x6cEm9dChu8qehnQDLET8Y;
			if (d52x6cEm9dChu8qehnQDLET8Y)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.width = 220f;
			}
			bool flag = string.IsNullOrEmpty(AddItemWindow.findText);
			if (flag)
			{
				DfSnf1reQFNwsau1OeZRd0L7V.D51mir0dK9ZG5OB2WaoNonywA(AddItemWindow.DvQjk5zBf59qITxOydQDgTwjT);
				for (int i = 0; i < DmKmue3Jp0et8DFF1DuPOCNGD.DNM1J8le1EqAlfvIRvG3SOlGX.Count; i++)
				{
					bool flag2 = DfSnf1reQFNwsau1OeZRd0L7V.DkkAdSSbuRb9MN6rdIm2n00Fy(DmKmue3Jp0et8DFF1DuPOCNGD.DNM1J8le1EqAlfvIRvG3SOlGX[i].DLBMpKM60eXYc7EUwI6HnvodH);
					if (flag2)
					{
						DmKmue3Jp0et8DFF1DuPOCNGD.DI0lCta31r1vX0DCP0HKLKe0m(DmKmue3Jp0et8DFF1DuPOCNGD.DNM1J8le1EqAlfvIRvG3SOlGX[i]);
					}
				}
				AddItemWindow.DvQjk5zBf59qITxOydQDgTwjT = DfSnf1reQFNwsau1OeZRd0L7V.DfVhIPstCeu7wyJDzM0zzLl5n();
			}
			else
			{
				DfSnf1reQFNwsau1OeZRd0L7V.D51mir0dK9ZG5OB2WaoNonywA(AddItemWindow.DvQjk5zBf59qITxOydQDgTwjT);
				foreach (CheatItem cheatItem in DmKmue3Jp0et8DFF1DuPOCNGD.DNM1J8le1EqAlfvIRvG3SOlGX)
				{
					bool flag3 = cheatItem.DLBMpKM60eXYc7EUwI6HnvodH.ToLower().Contains(AddItemWindow.findText.ToLower()) && DfSnf1reQFNwsau1OeZRd0L7V.DkkAdSSbuRb9MN6rdIm2n00Fy(cheatItem.DLBMpKM60eXYc7EUwI6HnvodH);
					if (flag3)
					{
						DmKmue3Jp0et8DFF1DuPOCNGD.DI0lCta31r1vX0DCP0HKLKe0m(cheatItem);
					}
				}
				AddItemWindow.DvQjk5zBf59qITxOydQDgTwjT = DfSnf1reQFNwsau1OeZRd0L7V.DfVhIPstCeu7wyJDzM0zzLl5n();
			}
			bool d52x6cEm9dChu8qehnQDLET8Y2 = (ColorSettings.DTJRzsyMN8O6SW3nv6EssY08B[2].D1l0CzUeyUpMw4g82r5fdoNBf[0].D2HQr1FXH81xPI6d5w8HubrNu as DsoYgT8a5MuTmhzCyovCRwg9t).D52x6cEm9dChu8qehnQDLET8Y;
			if (d52x6cEm9dChu8qehnQDLET8Y2)
			{
				DSLOWoZ2oyya70KtsC6jGiNLV currentArea3 = DfSnf1reQFNwsau1OeZRd0L7V.currentArea;
				currentArea3.DSC07LuqhbTcO0tQrYS0OFPWJ.x = currentArea3.DSC07LuqhbTcO0tQrYS0OFPWJ.x + 230f;
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset = offset;
				DfSnf1reQFNwsau1OeZRd0L7V.currentArea.DSC07LuqhbTcO0tQrYS0OFPWJ.width = 160f;
				byte b = 0;
				while ((int)b < DmKmue3Jp0et8DFF1DuPOCNGD.DIZuKPkoJT6J4oocQ9Pjd9uZM.Count)
				{
					try
					{
						List<Type> dhjtlSp2WuHZXH8v1sNxzS24p = (ColorSettings.DTJRzsyMN8O6SW3nv6EssY08B[2].D1l0CzUeyUpMw4g82r5fdoNBf[0].D2HQr1FXH81xPI6d5w8HubrNu as DsoYgT8a5MuTmhzCyovCRwg9t).DHJTlSp2WuHZXH8v1sNxzS24p;
						Type type = DmKmue3Jp0et8DFF1DuPOCNGD.DIZuKPkoJT6J4oocQ9Pjd9uZM[(int)b];
						bool flag4 = dhjtlSp2WuHZXH8v1sNxzS24p.Contains(type);
						flag4 = DfSnf1reQFNwsau1OeZRd0L7V.DWnLZLClk4N2xZeIiy0ybZfm1(flag4, "Filter " + AddItemWindow.Du8BFekOrClPV2scuZUjRLMGB(type.Name));
						bool flag5 = !dhjtlSp2WuHZXH8v1sNxzS24p.Contains(type) && flag4;
						if (flag5)
						{
							dhjtlSp2WuHZXH8v1sNxzS24p.Add(type);
						}
						else
						{
							bool flag6 = dhjtlSp2WuHZXH8v1sNxzS24p.Contains(type) && !flag4;
							if (flag6)
							{
								dhjtlSp2WuHZXH8v1sNxzS24p.Remove(type);
							}
						}
					}
					catch
					{
					}
					b += 1;
				}
			}
		}
		catch
		{
		}
		bool flag7 = DfSnf1reQFNwsau1OeZRd0L7V.DkkAdSSbuRb9MN6rdIm2n00Fy("Close");
		if (flag7)
		{
			AddItemWindow.isActive = false;
		}
	}

	// Token: 0x0400004F RID: 79
	[Save("AddItemWindow.Opened")]
	public static bool isActive = false;

	// Token: 0x04000050 RID: 80
	[Save("AddItemWindow.IsUseFiltering")]
	public static bool isUseFiltering = false;

	// Token: 0x04000051 RID: 81
	[Save("AddItemWindow.FindText")]
	public static string findText = "";

	// Token: 0x04000052 RID: 82
	public static Vector2 DvQjk5zBf59qITxOydQDgTwjT = Vector2.zero;
}
