using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Token: 0x020000BA RID: 186
public class CheatBinder : MonoBehaviour
{
	// Token: 0x06000381 RID: 897 RVA: 0x00031588 File Offset: 0x0002F788
	public static void DecFg4Sbw8y2dITUreMEA2ieI()
	{
		CheatBinder.D7HQM76XNucF8TRtJ6tid2mDb.Clear();
		CheatBinder.D9oYOR0rRzflith6Qe8H5Pz28.Clear();
		CheatBinder.DuOnP1m1l73tvh5p8O3AX6Mmj.Clear();
		CheatBinder.DeorczdWmYktiW0P65AGtzMPR.Clear();
		foreach (PropertyInfo propertyInfo in AttributeManager.Dz8tFix1RoDwOI9oOqpiijIsb[typeof(BinddableAttribute)])
		{
			try
			{
				BinddableAttribute binddableAttribute = (BinddableAttribute)propertyInfo.GetCustomAttribute(typeof(BinddableAttribute));
				bool flag = !CheatBinder.DeorczdWmYktiW0P65AGtzMPR.ContainsKey(binddableAttribute.variableName);
				if (flag)
				{
					VarType varType = ConfigManager.GetVarType(propertyInfo.PropertyType);
					bool flag2 = varType == VarType.Unknown;
					if (!flag2)
					{
						CheatBinder.DeorczdWmYktiW0P65AGtzMPR.Add(binddableAttribute.variableName, new DrJQCNeasma2J3RBy6tRu0C8r(propertyInfo, binddableAttribute.categoryName.DXFgb7HXdJcttSifJJOzBhadx(varType), binddableAttribute.variableName, varType));
						bool flag3 = !CheatBinder.D9oYOR0rRzflith6Qe8H5Pz28.Contains(binddableAttribute.categoryName.DXFgb7HXdJcttSifJJOzBhadx(varType));
						if (flag3)
						{
							CheatBinder.D9oYOR0rRzflith6Qe8H5Pz28.Add(binddableAttribute.categoryName.DXFgb7HXdJcttSifJJOzBhadx(varType));
						}
					}
				}
				else
				{
					Logger.LogDHack("Bind with name " + binddableAttribute.variableName + " have a copy, skip it");
				}
			}
			catch
			{
			}
		}
		foreach (FieldInfo fieldInfo in AttributeManager.D7Il2GHNnvXq7HJVbHL9QaBHO[typeof(BinddableAttribute)])
		{
			try
			{
				VarType varType2 = ConfigManager.GetVarType(fieldInfo.FieldType);
				bool flag4 = varType2 == VarType.Unknown;
				if (!flag4)
				{
					BinddableAttribute binddableAttribute2 = (BinddableAttribute)fieldInfo.GetCustomAttribute(typeof(BinddableAttribute));
					bool flag5 = !CheatBinder.DeorczdWmYktiW0P65AGtzMPR.ContainsKey(binddableAttribute2.variableName);
					if (flag5)
					{
						CheatBinder.DeorczdWmYktiW0P65AGtzMPR.Add(binddableAttribute2.variableName, new DrJQCNeasma2J3RBy6tRu0C8r(fieldInfo, binddableAttribute2.categoryName.DXFgb7HXdJcttSifJJOzBhadx(varType2), binddableAttribute2.variableName, varType2));
						bool flag6 = !CheatBinder.D9oYOR0rRzflith6Qe8H5Pz28.Contains(binddableAttribute2.categoryName.DXFgb7HXdJcttSifJJOzBhadx(varType2));
						if (flag6)
						{
							CheatBinder.D9oYOR0rRzflith6Qe8H5Pz28.Add(binddableAttribute2.categoryName.DXFgb7HXdJcttSifJJOzBhadx(varType2));
						}
					}
					else
					{
						Logger.LogDHack("Bind with name " + binddableAttribute2.variableName + " have a copy, skip it");
					}
				}
			}
			catch (Exception ex)
			{
				Logger.LogDHack("Error due to interact with " + fieldInfo.Name + " field");
				Logger.LogDHack(ex.Message);
				Logger.LogDHack(ex.StackTrace);
			}
		}
		foreach (MethodInfo methodInfo in AttributeManager.DKthtyea0L0WJzTA19vakZ6MA[typeof(BinddableAttribute)])
		{
			try
			{
				BinddableAttribute binddableAttribute3 = (BinddableAttribute)methodInfo.GetCustomAttribute(typeof(BinddableAttribute));
				bool flag7 = !CheatBinder.DeorczdWmYktiW0P65AGtzMPR.ContainsKey(binddableAttribute3.variableName);
				if (flag7)
				{
					CheatBinder.DeorczdWmYktiW0P65AGtzMPR.Add(binddableAttribute3.variableName, new DrJQCNeasma2J3RBy6tRu0C8r(methodInfo, binddableAttribute3.categoryName + "->Methods", binddableAttribute3.variableName));
					bool flag8 = !CheatBinder.D9oYOR0rRzflith6Qe8H5Pz28.Contains(binddableAttribute3.categoryName + "->Methods");
					if (flag8)
					{
						CheatBinder.D9oYOR0rRzflith6Qe8H5Pz28.Add(binddableAttribute3.categoryName + "->Methods");
					}
				}
				else
				{
					Logger.LogDHack("Bind with name " + binddableAttribute3.variableName + " have a copy, skip it");
				}
			}
			catch (Exception ex2)
			{
				Logger.LogDHack("Error due to interact with " + methodInfo.Name + " field");
				Logger.LogDHack(ex2.Message);
				Logger.LogDHack(ex2.StackTrace);
			}
		}
		CheatBinder.DiZEucBrYZgW8CqzZxxlcbq5J(282, "Open menu");
		CheatMain.DlP8uRZ0KvXVqDwE9uvJsE3KY.AddComponent<CheatBinder>();
	}

	// Token: 0x06000382 RID: 898 RVA: 0x00031A44 File Offset: 0x0002FC44
	public void Update()
	{
		foreach (DknRM6hRQzgnbdQW0QjbA9GRV dknRM6hRQzgnbdQW0QjbA9GRV in CheatBinder.D7HQM76XNucF8TRtJ6tid2mDb)
		{
			try
			{
				bool flag = false;
				switch (dknRM6hRQzgnbdQW0QjbA9GRV.DA0rYMeu6h9sbwVvOztuO64lY)
				{
				case D4uMyuIGmU030VdhRN0u7Djpz.LeftMouse:
					flag = Input.GetMouseButtonDown(0);
					break;
				case D4uMyuIGmU030VdhRN0u7Djpz.RightMouse:
					flag = Input.GetMouseButtonDown(1);
					break;
				case D4uMyuIGmU030VdhRN0u7Djpz.MouseScrollButton:
					flag = Input.GetMouseButtonDown(2);
					break;
				case D4uMyuIGmU030VdhRN0u7Djpz.Mouse4:
					flag = Input.GetMouseButtonDown(3);
					break;
				case D4uMyuIGmU030VdhRN0u7Djpz.Mouse5:
					flag = Input.GetMouseButtonDown(4);
					break;
				case D4uMyuIGmU030VdhRN0u7Djpz.Keyboard:
					flag = Input.GetKeyDown(dknRM6hRQzgnbdQW0QjbA9GRV.DumB0nxsijactGnVpgz8BQtlx);
					break;
				}
				bool flag2 = flag;
				if (flag2)
				{
					bool flag3 = CheatBinder.DeorczdWmYktiW0P65AGtzMPR[dknRM6hRQzgnbdQW0QjbA9GRV.Dn37dIis6URVaoy1MbruUtJ5j].DWf5Lk5uwivmXhhlna906WhR2 != null;
					if (flag3)
					{
						CheatBinder.DeorczdWmYktiW0P65AGtzMPR[dknRM6hRQzgnbdQW0QjbA9GRV.Dn37dIis6URVaoy1MbruUtJ5j].D4a9IHwOsMCyIX10Lpto2GlA8.Proceed();
					}
					else
					{
						CheatBinder.DeorczdWmYktiW0P65AGtzMPR[dknRM6hRQzgnbdQW0QjbA9GRV.Dn37dIis6URVaoy1MbruUtJ5j].D4a9IHwOsMCyIX10Lpto2GlA8.Proceed();
					}
				}
			}
			catch
			{
				CheatBinder.D7HQM76XNucF8TRtJ6tid2mDb.Remove(dknRM6hRQzgnbdQW0QjbA9GRV);
			}
		}
	}

	// Token: 0x06000383 RID: 899 RVA: 0x00005CB7 File Offset: 0x00003EB7
	public static void DD5MiOeY6LjLjE6uDab4dR1O2(string varNameForBinding)
	{
		CheatBinder.D01O4l96pOf4PBzfYUYF5h4yy = true;
		CheatMain.DlP8uRZ0KvXVqDwE9uvJsE3KY.gameObject.AddComponent<DKiOl0004go8179C5emwxKDgA>().DzMKhx6FhZws0vpYsDnBqpwNc = varNameForBinding;
	}

	// Token: 0x06000384 RID: 900 RVA: 0x00031B88 File Offset: 0x0002FD88
	public static void DiZEucBrYZgW8CqzZxxlcbq5J(KeyCode key, string varNameForBinding)
	{
		BinderTab.DdFIjq5l2x4uqaZ0uCnyaNtfI = false;
		CheatBinder.D01O4l96pOf4PBzfYUYF5h4yy = false;
		bool flag = CheatBinder.DuOnP1m1l73tvh5p8O3AX6Mmj.Contains(varNameForBinding);
		if (flag)
		{
			foreach (DknRM6hRQzgnbdQW0QjbA9GRV dknRM6hRQzgnbdQW0QjbA9GRV in CheatBinder.D7HQM76XNucF8TRtJ6tid2mDb)
			{
				bool flag2 = dknRM6hRQzgnbdQW0QjbA9GRV.Dn37dIis6URVaoy1MbruUtJ5j == varNameForBinding;
				if (flag2)
				{
					CheatBinder.D7HQM76XNucF8TRtJ6tid2mDb.Remove(dknRM6hRQzgnbdQW0QjbA9GRV);
					break;
				}
			}
		}
		else
		{
			CheatBinder.DuOnP1m1l73tvh5p8O3AX6Mmj.Add(varNameForBinding);
		}
		CheatBinder.D7HQM76XNucF8TRtJ6tid2mDb.Add(new DknRM6hRQzgnbdQW0QjbA9GRV
		{
			DumB0nxsijactGnVpgz8BQtlx = key,
			Dn37dIis6URVaoy1MbruUtJ5j = varNameForBinding
		});
	}

	// Token: 0x06000385 RID: 901 RVA: 0x00031C40 File Offset: 0x0002FE40
	public static void DFLtD6YCZtoK8Hh8qbYZFYKo4(KeyCode key, D4uMyuIGmU030VdhRN0u7Djpz bindType, string varNameForBinding)
	{
		BinderTab.DdFIjq5l2x4uqaZ0uCnyaNtfI = false;
		CheatBinder.D01O4l96pOf4PBzfYUYF5h4yy = false;
		bool flag = CheatBinder.DuOnP1m1l73tvh5p8O3AX6Mmj.Contains(varNameForBinding);
		if (flag)
		{
			foreach (DknRM6hRQzgnbdQW0QjbA9GRV dknRM6hRQzgnbdQW0QjbA9GRV in CheatBinder.D7HQM76XNucF8TRtJ6tid2mDb)
			{
				bool flag2 = dknRM6hRQzgnbdQW0QjbA9GRV.Dn37dIis6URVaoy1MbruUtJ5j == varNameForBinding;
				if (flag2)
				{
					CheatBinder.D7HQM76XNucF8TRtJ6tid2mDb.Remove(dknRM6hRQzgnbdQW0QjbA9GRV);
					break;
				}
			}
		}
		else
		{
			CheatBinder.DuOnP1m1l73tvh5p8O3AX6Mmj.Add(varNameForBinding);
		}
		CheatBinder.D7HQM76XNucF8TRtJ6tid2mDb.Add(new DknRM6hRQzgnbdQW0QjbA9GRV
		{
			DumB0nxsijactGnVpgz8BQtlx = key,
			Dn37dIis6URVaoy1MbruUtJ5j = varNameForBinding,
			DA0rYMeu6h9sbwVvOztuO64lY = bindType
		});
	}

	// Token: 0x0400039D RID: 925
	public static Dictionary<VarType, Type> DLgP2Qsj0NECpAYvLjhfxvm01 = new Dictionary<VarType, Type>
	{
		{
			VarType.Bool,
			typeof(DPRtqfU0X7Kcvpuvaq90wyZTP)
		},
		{
			VarType.Int,
			typeof(DewN1O0ogPGd2u9T0ODI0UdTO)
		},
		{
			VarType.Float,
			typeof(DIx1brJZUgUWtVELOyTZqnPjE)
		},
		{
			VarType.Enum,
			typeof(DkEB7zIPzxYCKViXiCFIqKXeE)
		}
	};

	// Token: 0x0400039E RID: 926
	public static Dictionary<string, DrJQCNeasma2J3RBy6tRu0C8r> DeorczdWmYktiW0P65AGtzMPR = new Dictionary<string, DrJQCNeasma2J3RBy6tRu0C8r>();

	// Token: 0x0400039F RID: 927
	public static List<DknRM6hRQzgnbdQW0QjbA9GRV> D7HQM76XNucF8TRtJ6tid2mDb = new List<DknRM6hRQzgnbdQW0QjbA9GRV>();

	// Token: 0x040003A0 RID: 928
	public static List<string> D9oYOR0rRzflith6Qe8H5Pz28 = new List<string>();

	// Token: 0x040003A1 RID: 929
	public static List<string> DuOnP1m1l73tvh5p8O3AX6Mmj = new List<string>();

	// Token: 0x040003A2 RID: 930
	public static bool D01O4l96pOf4PBzfYUYF5h4yy = false;
}
