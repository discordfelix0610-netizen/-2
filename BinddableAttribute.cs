using System;

// Token: 0x0200010A RID: 266
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field)]
public class BinddableAttribute : Attribute
{
	// Token: 0x06000500 RID: 1280 RVA: 0x000066C4 File Offset: 0x000048C4
	public BinddableAttribute(string categoryName, string variableName)
	{
		this.categoryName = categoryName;
		this.variableName = variableName;
	}

	// Token: 0x0400050C RID: 1292
	public string categoryName;

	// Token: 0x0400050D RID: 1293
	public string variableName;
}
