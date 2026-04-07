using System;
using System.Reflection;

// Token: 0x02000062 RID: 98
public struct ConfigVarData
{
	// Token: 0x06000200 RID: 512 RVA: 0x00004CB0 File Offset: 0x00002EB0
	public ConfigVarData(VarType varType, Type originalType, string originalVarName, string varName, bool isProperty)
	{
		this.DZ5PUFmtMeO1pF31TB5u1mno2 = varType;
		this.DKc8nKxZ9kppZ8tbQbfLFT11F = originalType;
		this.Ddy2lIfecBGk0jLgIbX2ltSUI = originalVarName;
		this.Dv5v1LppCo3LAespTk6VtHeHq = varName;
		this.DaUIJ1vpX0lgxxaYQafTtAFQ1 = isProperty;
	}

	// Token: 0x06000201 RID: 513 RVA: 0x0001F470 File Offset: 0x0001D670
	public object DNA4stm9ommAOz0hErY1f61Hk()
	{
		bool daUIJ1vpX0lgxxaYQafTtAFQ = this.DaUIJ1vpX0lgxxaYQafTtAFQ1;
		object value;
		if (daUIJ1vpX0lgxxaYQafTtAFQ)
		{
			value = this.DKc8nKxZ9kppZ8tbQbfLFT11F.GetProperty(this.Ddy2lIfecBGk0jLgIbX2ltSUI, BindingFlags.Static | BindingFlags.Public).GetValue(null);
		}
		else
		{
			value = this.DKc8nKxZ9kppZ8tbQbfLFT11F.GetField(this.Ddy2lIfecBGk0jLgIbX2ltSUI, BindingFlags.Static | BindingFlags.Public).GetValue(null);
		}
		return value;
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0001F4C4 File Offset: 0x0001D6C4
	public T DebzPT8R8XWOBgKnYyx7gicNv<T>()
	{
		bool daUIJ1vpX0lgxxaYQafTtAFQ = this.DaUIJ1vpX0lgxxaYQafTtAFQ1;
		T result;
		if (daUIJ1vpX0lgxxaYQafTtAFQ)
		{
			result = (T)((object)this.DKc8nKxZ9kppZ8tbQbfLFT11F.GetProperty(this.Ddy2lIfecBGk0jLgIbX2ltSUI, BindingFlags.Static | BindingFlags.Public).GetValue(null));
		}
		else
		{
			result = (T)((object)this.DKc8nKxZ9kppZ8tbQbfLFT11F.GetField(this.Ddy2lIfecBGk0jLgIbX2ltSUI, BindingFlags.Static | BindingFlags.Public).GetValue(null));
		}
		return result;
	}

	// Token: 0x06000203 RID: 515 RVA: 0x0001F520 File Offset: 0x0001D720
	public Type D60RveHJfYlHBGX9Rqer4wTX5()
	{
		bool daUIJ1vpX0lgxxaYQafTtAFQ = this.DaUIJ1vpX0lgxxaYQafTtAFQ1;
		Type result;
		if (daUIJ1vpX0lgxxaYQafTtAFQ)
		{
			result = this.DKc8nKxZ9kppZ8tbQbfLFT11F.GetProperty(this.Ddy2lIfecBGk0jLgIbX2ltSUI, BindingFlags.Static | BindingFlags.Public).PropertyType;
		}
		else
		{
			result = this.DKc8nKxZ9kppZ8tbQbfLFT11F.GetField(this.Ddy2lIfecBGk0jLgIbX2ltSUI, BindingFlags.Static | BindingFlags.Public).FieldType;
		}
		return result;
	}

	// Token: 0x06000204 RID: 516 RVA: 0x0001F570 File Offset: 0x0001D770
	public void DRhiR86GoWJR3UtwaWWVc9ySA(object o)
	{
		try
		{
			bool daUIJ1vpX0lgxxaYQafTtAFQ = this.DaUIJ1vpX0lgxxaYQafTtAFQ1;
			if (daUIJ1vpX0lgxxaYQafTtAFQ)
			{
				this.DKc8nKxZ9kppZ8tbQbfLFT11F.GetProperty(this.Ddy2lIfecBGk0jLgIbX2ltSUI, BindingFlags.Static | BindingFlags.Public).SetValue(null, o);
			}
			else
			{
				this.DKc8nKxZ9kppZ8tbQbfLFT11F.GetField(this.Ddy2lIfecBGk0jLgIbX2ltSUI, BindingFlags.Static | BindingFlags.Public).SetValue(null, o);
			}
		}
		catch
		{
		}
	}

	// Token: 0x0400020D RID: 525
	public VarType DZ5PUFmtMeO1pF31TB5u1mno2;

	// Token: 0x0400020E RID: 526
	public Type DKc8nKxZ9kppZ8tbQbfLFT11F;

	// Token: 0x0400020F RID: 527
	public string Dv5v1LppCo3LAespTk6VtHeHq;

	// Token: 0x04000210 RID: 528
	public string Ddy2lIfecBGk0jLgIbX2ltSUI;

	// Token: 0x04000211 RID: 529
	public bool DaUIJ1vpX0lgxxaYQafTtAFQ1;
}
