using System;
using System.Collections.Generic;
using System.Reflection;

// Token: 0x02000008 RID: 8
public class AttributeManager
{
	// Token: 0x06000033 RID: 51 RVA: 0x00007684 File Offset: 0x00005884
	public static void Dc9RTO5USFN0weUY6ffKeQXvJ()
	{
		AttributeManager.Dz8tFix1RoDwOI9oOqpiijIsb.Add(typeof(BinddableAttribute), new List<PropertyInfo>());
		AttributeManager.Dz8tFix1RoDwOI9oOqpiijIsb.Add(typeof(SaveAttribute), new List<PropertyInfo>());
		AttributeManager.D7Il2GHNnvXq7HJVbHL9QaBHO.Add(typeof(BinddableAttribute), new List<FieldInfo>());
		AttributeManager.D7Il2GHNnvXq7HJVbHL9QaBHO.Add(typeof(SaveAttribute), new List<FieldInfo>());
		AttributeManager.DKthtyea0L0WJzTA19vakZ6MA.Add(typeof(BinddableAttribute), new List<MethodInfo>());
		AttributeManager.DKthtyea0L0WJzTA19vakZ6MA.Add(typeof(OverrideAttribute), new List<MethodInfo>());
		try
		{
			foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
			{
				try
				{
					foreach (PropertyInfo propertyInfo in type.GetProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
					{
						bool flag = propertyInfo.IsDefined(typeof(BinddableAttribute));
						if (flag)
						{
							AttributeManager.Dz8tFix1RoDwOI9oOqpiijIsb[typeof(BinddableAttribute)].Add(propertyInfo);
						}
						bool flag2 = propertyInfo.IsDefined(typeof(SaveAttribute));
						if (flag2)
						{
							AttributeManager.Dz8tFix1RoDwOI9oOqpiijIsb[typeof(SaveAttribute)].Add(propertyInfo);
						}
					}
					foreach (FieldInfo fieldInfo in type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
					{
						bool flag3 = fieldInfo.IsDefined(typeof(BinddableAttribute));
						if (flag3)
						{
							AttributeManager.D7Il2GHNnvXq7HJVbHL9QaBHO[typeof(BinddableAttribute)].Add(fieldInfo);
						}
						bool flag4 = fieldInfo.IsDefined(typeof(SaveAttribute));
						if (flag4)
						{
							AttributeManager.D7Il2GHNnvXq7HJVbHL9QaBHO[typeof(SaveAttribute)].Add(fieldInfo);
						}
					}
					foreach (MethodInfo methodInfo in type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
					{
						bool flag5 = methodInfo.IsDefined(typeof(OverrideAttribute));
						if (flag5)
						{
							AttributeManager.DKthtyea0L0WJzTA19vakZ6MA[typeof(OverrideAttribute)].Add(methodInfo);
						}
						bool flag6 = methodInfo.IsDefined(typeof(BinddableAttribute)) && methodInfo.IsStatic;
						if (flag6)
						{
							AttributeManager.DKthtyea0L0WJzTA19vakZ6MA[typeof(BinddableAttribute)].Add(methodInfo);
						}
						bool flag7 = methodInfo.IsDefined(typeof(OnConnectedAttribute)) && methodInfo.IsStatic;
						if (flag7)
						{
							Logger.LogDHack("Begin invoking " + type.Name + "." + methodInfo.Name);
							try
							{
								methodInfo.Invoke(null, new object[0]);
							}
							catch (Exception ex)
							{
								Logger.LogDHack("Error due to invoking a init method");
								Logger.LogDHack(ex.Message);
								Logger.LogDHack(ex.StackTrace);
							}
						}
					}
				}
				catch (Exception ex2)
				{
					Logger.LogDHack("Error due to attributes initialize on type");
					Logger.LogDHack(ex2.Message);
					Logger.LogDHack(ex2.StackTrace);
				}
			}
		}
		catch (Exception ex3)
		{
			Logger.LogDHack("Error due to attributes initialize");
			Logger.LogDHack(ex3.Message);
			Logger.LogDHack(ex3.StackTrace);
		}
	}

	// Token: 0x04000019 RID: 25
	public static Dictionary<Type, List<MethodInfo>> DKthtyea0L0WJzTA19vakZ6MA = new Dictionary<Type, List<MethodInfo>>();

	// Token: 0x0400001A RID: 26
	public static Dictionary<Type, List<FieldInfo>> D7Il2GHNnvXq7HJVbHL9QaBHO = new Dictionary<Type, List<FieldInfo>>();

	// Token: 0x0400001B RID: 27
	public static Dictionary<Type, List<PropertyInfo>> Dz8tFix1RoDwOI9oOqpiijIsb = new Dictionary<Type, List<PropertyInfo>>();
}
