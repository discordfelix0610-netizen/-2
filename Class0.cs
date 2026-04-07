using System;
using System.Reflection;

// Token: 0x02000094 RID: 148
internal class Class0
{
	// Token: 0x06000316 RID: 790 RVA: 0x000244C4 File Offset: 0x000226C4
	internal static void smethod_0(int typemdt)
	{
		Type type = Class0.gyEkbBsIoH.ResolveType(33554432 + typemdt);
		foreach (FieldInfo fieldInfo in type.GetFields())
		{
			MethodInfo method = (MethodInfo)Class0.gyEkbBsIoH.ResolveMethod(fieldInfo.MetadataToken + 100663296);
			fieldInfo.SetValue(null, (MulticastDelegate)Delegate.CreateDelegate(type, method));
		}
	}

	// Token: 0x040003D0 RID: 976
	internal static Module gyEkbBsIoH = typeof(Class0).Assembly.ManifestModule;

	// Token: 0x02000095 RID: 149
	// (Invoke) Token: 0x0600031A RID: 794
	internal delegate void Delegate0(object o);
}
