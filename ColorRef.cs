using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x02000007 RID: 7
	internal class ColorRef
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00004A15 File Offset: 0x00002C15
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00004A1D File Offset: 0x00002C1D
		public global::UnityEngine.Color Value
		{
			[global::System.Runtime.CompilerServices.CompilerGenerated]
			get
			{
				return this.<Value>k__BackingField;
			}
			[global::System.Runtime.CompilerServices.CompilerGenerated]
			set
			{
				this.<Value>k__BackingField = value;
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00004A26 File Offset: 0x00002C26
		public ColorRef(global::UnityEngine.Color color)
		{
			this.Value = color;
		}

		// Token: 0x0400004D RID: 77
		[global::System.Runtime.CompilerServices.CompilerGenerated]
		private global::UnityEngine.Color <Value>k__BackingField;
	}
}
