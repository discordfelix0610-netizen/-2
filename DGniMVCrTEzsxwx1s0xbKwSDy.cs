using System;
using System.Collections.Generic;
using System.Reflection;
using SDG.Unturned;

// Token: 0x02000015 RID: 21
public static class DGniMVCrTEzsxwx1s0xbKwSDy
{
	// Token: 0x06000071 RID: 113 RVA: 0x0000412E File Offset: 0x0000232E
	public static Type DaO2R8Ihelmed7lPWx1mkXl6Z(string type)
	{
		return DGniMVCrTEzsxwx1s0xbKwSDy.Dm45f1VaK1dAOT4TcDGe0emk9(type, typeof(Setup));
	}

	// Token: 0x06000072 RID: 114 RVA: 0x0000AE74 File Offset: 0x00009074
	public static Type Dm45f1VaK1dAOT4TcDGe0emk9(string type, Type assemblyRefType)
	{
		bool flag = DGniMVCrTEzsxwx1s0xbKwSDy.DHgQPB6ifnE2Ke7YQ5rFBr4dh.ContainsKey(type);
		Type result;
		if (flag)
		{
			result = DGniMVCrTEzsxwx1s0xbKwSDy.DHgQPB6ifnE2Ke7YQ5rFBr4dh[type];
		}
		else
		{
			foreach (Type type2 in Assembly.GetAssembly(assemblyRefType).GetTypes())
			{
				bool flag2 = type2.Name == type;
				if (flag2)
				{
					DGniMVCrTEzsxwx1s0xbKwSDy.DHgQPB6ifnE2Ke7YQ5rFBr4dh.Add(type2.Name, type2);
					return type2;
				}
			}
			result = null;
		}
		return result;
	}

	// Token: 0x06000073 RID: 115 RVA: 0x0000AEF4 File Offset: 0x000090F4
	public static Type Dnkq8g09jJhHz39EQ2md2jbvh(string type)
	{
		foreach (Type type2 in Assembly.GetAssembly(typeof(Setup)).GetTypes())
		{
			bool flag = type2.Name == type;
			if (flag)
			{
				return type2;
			}
		}
		return null;
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00004140 File Offset: 0x00002340
	public static T DK96iAe0g4JY1uadynxVkRLNM<T>(Type script, string varName, object obj)
	{
		return (T)((object)DGniMVCrTEzsxwx1s0xbKwSDy.DkDL6H7l012k7OAxNgi0THhAr(script, varName, obj));
	}

	// Token: 0x06000075 RID: 117 RVA: 0x0000AF48 File Offset: 0x00009148
	public static object DkDL6H7l012k7OAxNgi0THhAr(Type script, string varName, object obj)
	{
		BindingFlags bindingFlags = (obj == null) ? BindingFlags.Static : BindingFlags.Instance;
		FieldInfo fieldInfo;
		bool flag = DGniMVCrTEzsxwx1s0xbKwSDy.Di3wALJfo9AaZV7mQj388xsh5.TryGetValue(varName, out fieldInfo);
		FieldInfo fieldInfo2;
		if (flag)
		{
			fieldInfo2 = fieldInfo;
		}
		else
		{
			fieldInfo2 = script.GetField(varName, BindingFlags.NonPublic | bindingFlags);
			DGniMVCrTEzsxwx1s0xbKwSDy.Di3wALJfo9AaZV7mQj388xsh5.Add(varName, fieldInfo2);
		}
		return fieldInfo2.GetValue(obj);
	}

	// Token: 0x06000076 RID: 118 RVA: 0x0000AFA4 File Offset: 0x000091A4
	public static void DfTeQfcqUTdmuM9lkjqlmYIfk(Type script, string varName, object obj, object value)
	{
		try
		{
			BindingFlags bindingFlags = (obj == null) ? BindingFlags.Static : BindingFlags.Instance;
			FieldInfo fieldInfo;
			bool flag = DGniMVCrTEzsxwx1s0xbKwSDy.Di3wALJfo9AaZV7mQj388xsh5.TryGetValue(varName, out fieldInfo);
			FieldInfo fieldInfo2;
			if (flag)
			{
				fieldInfo2 = fieldInfo;
			}
			else
			{
				fieldInfo2 = script.GetField(varName, BindingFlags.NonPublic | bindingFlags);
				DGniMVCrTEzsxwx1s0xbKwSDy.Di3wALJfo9AaZV7mQj388xsh5.Add(varName, fieldInfo2);
			}
			fieldInfo2.SetValue(obj, value);
		}
		catch (Exception ex)
		{
			Logger.LogDHack(string.Concat(new string[]
			{
				"Cannot set a ",
				varName,
				" value in ",
				script.Name,
				" class: ",
				ex.Message,
				" ||||| ",
				ex.StackTrace
			}));
		}
	}

	// Token: 0x06000077 RID: 119 RVA: 0x0000414F File Offset: 0x0000234F
	public static T DV3YkDuiV0cTxChcZiK9p6RBZ<T>(Type script, string methodName, object obj, params object[] arguments)
	{
		return (T)((object)DGniMVCrTEzsxwx1s0xbKwSDy.D2aZ3esj9mFKhm0CtdBLFkGVg(script, methodName, obj, arguments));
	}

	// Token: 0x06000078 RID: 120 RVA: 0x0000B060 File Offset: 0x00009260
	public static object D2aZ3esj9mFKhm0CtdBLFkGVg(Type script, string methodName, object obj, params object[] arguments)
	{
		BindingFlags bindingFlags = (obj == null) ? BindingFlags.Static : BindingFlags.Instance;
		MethodInfo methodInfo;
		bool flag = DGniMVCrTEzsxwx1s0xbKwSDy.DJy0Tq55u6q1dusEhQhvNHqMX.TryGetValue(methodName, out methodInfo);
		MethodInfo methodInfo2;
		if (flag)
		{
			methodInfo2 = methodInfo;
		}
		else
		{
			methodInfo2 = script.GetMethod(methodName, BindingFlags.NonPublic | bindingFlags);
			DGniMVCrTEzsxwx1s0xbKwSDy.DJy0Tq55u6q1dusEhQhvNHqMX.Add(methodName, methodInfo2);
		}
		return methodInfo2.Invoke(obj, arguments);
	}

	// Token: 0x0400003D RID: 61
	public static Dictionary<string, Type> DHgQPB6ifnE2Ke7YQ5rFBr4dh = new Dictionary<string, Type>();

	// Token: 0x0400003E RID: 62
	public static Dictionary<string, FieldInfo> Di3wALJfo9AaZV7mQj388xsh5 = new Dictionary<string, FieldInfo>();

	// Token: 0x0400003F RID: 63
	public static Dictionary<string, MethodInfo> DJy0Tq55u6q1dusEhQhvNHqMX = new Dictionary<string, MethodInfo>();
}
