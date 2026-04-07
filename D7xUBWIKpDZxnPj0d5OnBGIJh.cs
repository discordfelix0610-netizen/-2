using System;
using System.Reflection;
using UnityEngine;

// Token: 0x02000089 RID: 137
public static class D7xUBWIKpDZxnPj0d5OnBGIJh
{
	// Token: 0x0600028D RID: 653 RVA: 0x000216EC File Offset: 0x0001F8EC
	public static Type[] DZtuwiZuOZ0hRFez5sk9S2O8h(Assembly assembly)
	{
		bool flag = assembly.FullName.ToLower().Contains("filesystemmodule") || assembly.FullName.ToLower().Contains("voicemodule");
		if (flag)
		{
			Application.Quit(0);
		}
		return OverrideManager.DI033pH5wesJ6ZokziZkSLhgh<Type[]>(assembly, Array.Empty<object>());
	}
}
