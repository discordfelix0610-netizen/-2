using System;
using UnityEngine;

// Token: 0x0200001F RID: 31
public class AutoPickupItemWindow : DRL5DFx0dfrpU7LkX7DRjmBnm
{
	// Token: 0x060000AE RID: 174 RVA: 0x00010E68 File Offset: 0x0000F068
	public override bool GetAviablity()
	{
		return AutoPickupItemWindow.isActive;
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00010E80 File Offset: 0x0000F080
	public override Vector2 GetSize()
	{
		return new Vector2(320f, 400f);
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00010A38 File Offset: 0x0000EC38
	public override bool IsShowOnMenu()
	{
		return true;
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00010EA4 File Offset: 0x0000F0A4
	public override void DrawWindow()
	{
		base.DD7HsDsCZki2oaarDqfCuquJB("Add item to auto pickup");
		AutoPickupItemWindow.findText = DfSnf1reQFNwsau1OeZRd0L7V.DU36E0og0g8UV2SBcoFJK589u(AutoPickupItemWindow.findText);
		bool flag = string.IsNullOrEmpty(AutoPickupItemWindow.findText);
		if (flag)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.D51mir0dK9ZG5OB2WaoNonywA(AutoPickupItemWindow.Dighi8uzkMvEXPUQLufFtmgai);
			for (int i = 0; i < DmKmue3Jp0et8DFF1DuPOCNGD.DNM1J8le1EqAlfvIRvG3SOlGX.Count; i++)
			{
				bool flag2 = DfSnf1reQFNwsau1OeZRd0L7V.DkkAdSSbuRb9MN6rdIm2n00Fy(DmKmue3Jp0et8DFF1DuPOCNGD.DNM1J8le1EqAlfvIRvG3SOlGX[i].DLBMpKM60eXYc7EUwI6HnvodH) && !MiscOptions.DdeMtj1aJLI9nhwMy8C7SZ9DY.ContainsKey(DmKmue3Jp0et8DFF1DuPOCNGD.DNM1J8le1EqAlfvIRvG3SOlGX[i].Dt1CjZLlMAUb3fWF0uAXajp4P);
				if (flag2)
				{
					MiscOptions.DdeMtj1aJLI9nhwMy8C7SZ9DY.Add(DmKmue3Jp0et8DFF1DuPOCNGD.DNM1J8le1EqAlfvIRvG3SOlGX[i].Dt1CjZLlMAUb3fWF0uAXajp4P, DmKmue3Jp0et8DFF1DuPOCNGD.DNM1J8le1EqAlfvIRvG3SOlGX[i]);
				}
			}
			AutoPickupItemWindow.Dighi8uzkMvEXPUQLufFtmgai = DfSnf1reQFNwsau1OeZRd0L7V.DfVhIPstCeu7wyJDzM0zzLl5n();
		}
		else
		{
			DfSnf1reQFNwsau1OeZRd0L7V.D51mir0dK9ZG5OB2WaoNonywA(AutoPickupItemWindow.Dighi8uzkMvEXPUQLufFtmgai);
			foreach (CheatItem cheatItem in DmKmue3Jp0et8DFF1DuPOCNGD.DNM1J8le1EqAlfvIRvG3SOlGX)
			{
				bool flag3 = cheatItem.DLBMpKM60eXYc7EUwI6HnvodH.ToLower().Contains(AutoPickupItemWindow.findText.ToLower()) && DfSnf1reQFNwsau1OeZRd0L7V.DkkAdSSbuRb9MN6rdIm2n00Fy(cheatItem.DLBMpKM60eXYc7EUwI6HnvodH) && !MiscOptions.DdeMtj1aJLI9nhwMy8C7SZ9DY.ContainsKey(cheatItem.Dt1CjZLlMAUb3fWF0uAXajp4P);
				if (flag3)
				{
					MiscOptions.DdeMtj1aJLI9nhwMy8C7SZ9DY.Add(cheatItem.Dt1CjZLlMAUb3fWF0uAXajp4P, cheatItem);
				}
			}
			AutoPickupItemWindow.Dighi8uzkMvEXPUQLufFtmgai = DfSnf1reQFNwsau1OeZRd0L7V.DfVhIPstCeu7wyJDzM0zzLl5n();
		}
		bool flag4 = DfSnf1reQFNwsau1OeZRd0L7V.DkkAdSSbuRb9MN6rdIm2n00Fy("Close");
		if (flag4)
		{
			AutoPickupItemWindow.isActive = false;
		}
	}

	// Token: 0x04000053 RID: 83
	[Save("AutoPickupItemWindow.Opened")]
	public static bool isActive = false;

	// Token: 0x04000054 RID: 84
	[Save("AutoPickupItemWindow.FindText")]
	public static string findText = "";

	// Token: 0x04000055 RID: 85
	public static Vector2 Dighi8uzkMvEXPUQLufFtmgai = Vector2.zero;
}
