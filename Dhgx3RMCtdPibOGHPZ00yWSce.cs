using System;
using System.Reflection;

// Token: 0x02000075 RID: 117
public class Dhgx3RMCtdPibOGHPZ00yWSce<T>
{
	// Token: 0x17000024 RID: 36
	// (get) Token: 0x06000258 RID: 600 RVA: 0x0000524F File Offset: 0x0000344F
	// (set) Token: 0x06000259 RID: 601 RVA: 0x00005267 File Offset: 0x00003467
	public T value
	{
		get
		{
			return (T)((object)this.pi.GetValue(this.instance));
		}
		set
		{
			this.pi.SetValue(this.instance, value);
		}
	}

	// Token: 0x0600025A RID: 602 RVA: 0x00005281 File Offset: 0x00003481
	public Dhgx3RMCtdPibOGHPZ00yWSce(Type _class, string name)
	{
		this.pi = _class.GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
	}

	// Token: 0x0600025B RID: 603 RVA: 0x000052A1 File Offset: 0x000034A1
	public Dhgx3RMCtdPibOGHPZ00yWSce(Type _class, string name, BindingFlags reflectionFlags)
	{
		this.pi = _class.GetProperty(name, reflectionFlags);
	}

	// Token: 0x0600025C RID: 604 RVA: 0x000052C0 File Offset: 0x000034C0
	public Dhgx3RMCtdPibOGHPZ00yWSce(string _class, string name)
	{
		this.pi = DGniMVCrTEzsxwx1s0xbKwSDy.Dnkq8g09jJhHz39EQ2md2jbvh(_class).GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
	}

	// Token: 0x0600025D RID: 605 RVA: 0x000052E5 File Offset: 0x000034E5
	public Dhgx3RMCtdPibOGHPZ00yWSce(string _class, string name, BindingFlags reflectionFlags)
	{
		this.pi = DGniMVCrTEzsxwx1s0xbKwSDy.Dnkq8g09jJhHz39EQ2md2jbvh(_class).GetProperty(name, reflectionFlags);
	}

	// Token: 0x0600025E RID: 606 RVA: 0x00005309 File Offset: 0x00003509
	public void Instance(object instance)
	{
		this.instance = instance;
	}

	// Token: 0x0600025F RID: 607 RVA: 0x00005312 File Offset: 0x00003512
	public void Set(object value)
	{
		this.pi.SetValue(this.instance, value);
	}

	// Token: 0x06000260 RID: 608 RVA: 0x00005327 File Offset: 0x00003527
	public void Set(object instance, object value)
	{
		this.pi.SetValue(instance, value);
	}

	// Token: 0x06000261 RID: 609 RVA: 0x0000524F File Offset: 0x0000344F
	public T Get()
	{
		return (T)((object)this.pi.GetValue(this.instance));
	}

	// Token: 0x06000262 RID: 610 RVA: 0x00005337 File Offset: 0x00003537
	public T Get(object instance)
	{
		return (T)((object)this.pi.GetValue(instance));
	}

	// Token: 0x06000263 RID: 611 RVA: 0x0000524F File Offset: 0x0000344F
	public static implicit operator T(Dhgx3RMCtdPibOGHPZ00yWSce<T> field)
	{
		return (T)((object)field.pi.GetValue(field.instance));
	}

	// Token: 0x04000277 RID: 631
	public PropertyInfo pi;

	// Token: 0x04000278 RID: 632
	public object instance = null;
}
