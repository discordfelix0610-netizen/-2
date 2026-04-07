using System;
using System.Reflection;

// Token: 0x02000071 RID: 113
public class DGMCZZrRyFA7ltgZvAwi2DwbA<T>
{
	// Token: 0x17000022 RID: 34
	// (get) Token: 0x0600022F RID: 559 RVA: 0x00004EC7 File Offset: 0x000030C7
	// (set) Token: 0x06000230 RID: 560 RVA: 0x00004EDF File Offset: 0x000030DF
	public T value
	{
		get
		{
			return (T)((object)this.fi.GetValue(this.instance));
		}
		set
		{
			this.fi.SetValue(this.instance, value);
		}
	}

	// Token: 0x06000231 RID: 561 RVA: 0x00004EF9 File Offset: 0x000030F9
	public DGMCZZrRyFA7ltgZvAwi2DwbA(Type _class, string name)
	{
		this.fi = _class.GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00004F19 File Offset: 0x00003119
	public DGMCZZrRyFA7ltgZvAwi2DwbA(Type _class, string name, BindingFlags reflectionFlags)
	{
		this.fi = _class.GetField(name, reflectionFlags);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x00004F38 File Offset: 0x00003138
	public DGMCZZrRyFA7ltgZvAwi2DwbA(string _class, string name)
	{
		this.fi = DGniMVCrTEzsxwx1s0xbKwSDy.Dnkq8g09jJhHz39EQ2md2jbvh(_class).GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
	}

	// Token: 0x06000234 RID: 564 RVA: 0x00004F5D File Offset: 0x0000315D
	public DGMCZZrRyFA7ltgZvAwi2DwbA(string _class, string name, BindingFlags reflectionFlags)
	{
		this.fi = DGniMVCrTEzsxwx1s0xbKwSDy.Dnkq8g09jJhHz39EQ2md2jbvh(_class).GetField(name, reflectionFlags);
	}

	// Token: 0x06000235 RID: 565 RVA: 0x00004F81 File Offset: 0x00003181
	public void RefereshFieldValue()
	{
		this.fldValue = this.Get();
	}

	// Token: 0x06000236 RID: 566 RVA: 0x00004F8F File Offset: 0x0000318F
	public void RefereshFieldValue(object instance)
	{
		this.fldValue = this.Get(instance);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x00004F9E File Offset: 0x0000319E
	public void Instance(object instance)
	{
		this.instance = instance;
	}

	// Token: 0x06000238 RID: 568 RVA: 0x00004FA7 File Offset: 0x000031A7
	public void Set(object value)
	{
		this.fi.SetValue(this.instance, value);
	}

	// Token: 0x06000239 RID: 569 RVA: 0x00004FBC File Offset: 0x000031BC
	public void Set(object instance, object value)
	{
		this.fi.SetValue(instance, value);
	}

	// Token: 0x0600023A RID: 570 RVA: 0x00004EC7 File Offset: 0x000030C7
	public T Get()
	{
		return (T)((object)this.fi.GetValue(this.instance));
	}

	// Token: 0x0600023B RID: 571 RVA: 0x00004FCC File Offset: 0x000031CC
	public T Get(object instance)
	{
		return (T)((object)this.fi.GetValue(instance));
	}

	// Token: 0x0600023C RID: 572 RVA: 0x00004EC7 File Offset: 0x000030C7
	public static implicit operator T(DGMCZZrRyFA7ltgZvAwi2DwbA<T> field)
	{
		return (T)((object)field.fi.GetValue(field.instance));
	}

	// Token: 0x0400026D RID: 621
	public FieldInfo fi;

	// Token: 0x0400026E RID: 622
	public T fldValue;

	// Token: 0x0400026F RID: 623
	public object instance = null;
}
