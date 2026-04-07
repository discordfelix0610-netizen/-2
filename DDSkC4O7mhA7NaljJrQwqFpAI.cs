using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200006D RID: 109
public class DDSkC4O7mhA7NaljJrQwqFpAI
{
	// Token: 0x17000020 RID: 32
	// (get) Token: 0x06000227 RID: 551 RVA: 0x00004E32 File Offset: 0x00003032
	// (set) Token: 0x06000228 RID: 552 RVA: 0x00020B7C File Offset: 0x0001ED7C
	public Color32 settedColor
	{
		get
		{
			return this.D2DHy54YkWoE7T5uh7kiBnUuj;
		}
		set
		{
			bool flag = (value.r != this.D2DHy54YkWoE7T5uh7kiBnUuj.r || value.g != this.D2DHy54YkWoE7T5uh7kiBnUuj.g || value.b != this.D2DHy54YkWoE7T5uh7kiBnUuj.b || value.a != this.D2DHy54YkWoE7T5uh7kiBnUuj.a) && this.DajWo1UeNhKCnUqca2qV50QSr != null;
			if (flag)
			{
				this.DajWo1UeNhKCnUqca2qV50QSr(value);
			}
			this.D2DHy54YkWoE7T5uh7kiBnUuj = value;
		}
	}

	// Token: 0x17000021 RID: 33
	// (get) Token: 0x06000229 RID: 553 RVA: 0x00004E3A File Offset: 0x0000303A
	// (set) Token: 0x0600022A RID: 554 RVA: 0x00020BFC File Offset: 0x0001EDFC
	public bool isGradient
	{
		get
		{
			return this.DxGtToVunpRYHyMRphWXPvoWX;
		}
		set
		{
			bool flag = this.DxGtToVunpRYHyMRphWXPvoWX != value;
			if (flag)
			{
				if (value)
				{
					DDSkC4O7mhA7NaljJrQwqFpAI.DRYF1yv3N5yeKbbHc2gma3NW5.Add(this);
				}
				else
				{
					DDSkC4O7mhA7NaljJrQwqFpAI.DRYF1yv3N5yeKbbHc2gma3NW5.Remove(this);
				}
			}
			this.DxGtToVunpRYHyMRphWXPvoWX = value;
		}
	}

	// Token: 0x0600022B RID: 555 RVA: 0x00004E42 File Offset: 0x00003042
	public DDSkC4O7mhA7NaljJrQwqFpAI(Color32 color, string colorName, bool isGradient = false)
	{
		this.D0LWgH0vw2W0N1trzJXPZeAvC = colorName;
		this.D2DHy54YkWoE7T5uh7kiBnUuj = color;
		this.DAR08mgitoV39ys0cuuDP3Eiz = 0f;
		this.D0tf0SqqycbnppqLHVjFHjiJL = 0.4f;
		this.DxGtToVunpRYHyMRphWXPvoWX = isGradient;
		this.DajWo1UeNhKCnUqca2qV50QSr = null;
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00004E7E File Offset: 0x0000307E
	public DDSkC4O7mhA7NaljJrQwqFpAI(Color32 color, string colorName, DvEKdjObnj6kV5e98OhN9DKEQ onColorChanged, bool isGradient = false)
	{
		this.D0LWgH0vw2W0N1trzJXPZeAvC = colorName;
		this.D2DHy54YkWoE7T5uh7kiBnUuj = color;
		this.DAR08mgitoV39ys0cuuDP3Eiz = 0f;
		this.D0tf0SqqycbnppqLHVjFHjiJL = 0.4f;
		this.DxGtToVunpRYHyMRphWXPvoWX = isGradient;
		this.DajWo1UeNhKCnUqca2qV50QSr = onColorChanged;
	}

	// Token: 0x0400024F RID: 591
	public static List<DDSkC4O7mhA7NaljJrQwqFpAI> DRYF1yv3N5yeKbbHc2gma3NW5 = new List<DDSkC4O7mhA7NaljJrQwqFpAI>();

	// Token: 0x04000250 RID: 592
	public Color32 D2DHy54YkWoE7T5uh7kiBnUuj;

	// Token: 0x04000251 RID: 593
	public string D0LWgH0vw2W0N1trzJXPZeAvC;

	// Token: 0x04000252 RID: 594
	public bool DxGtToVunpRYHyMRphWXPvoWX;

	// Token: 0x04000253 RID: 595
	public float DAR08mgitoV39ys0cuuDP3Eiz;

	// Token: 0x04000254 RID: 596
	public float D0tf0SqqycbnppqLHVjFHjiJL;

	// Token: 0x04000255 RID: 597
	public DvEKdjObnj6kV5e98OhN9DKEQ DajWo1UeNhKCnUqca2qV50QSr;
}
