using System;
using System.Collections.Generic;

namespace SystemMetrics
{
	// Token: 0x0200002C RID: 44
	public class Config
	{
		// Token: 0x040000E8 RID: 232
		public VisualOptions BedOptions = new VisualOptions();

		// Token: 0x040000E9 RID: 233
		public VisualOptions PlayerOptions = new VisualOptions();

		// Token: 0x040000EA RID: 234
		public VisualOptions ItemOptions = new VisualOptions();

		// Token: 0x040000EB RID: 235
		public VisualOptions StorageOptions = new VisualOptions();

		// Token: 0x040000EC RID: 236
		public VisualOptions VehicleOptions = new VisualOptions();

		// Token: 0x040000ED RID: 237
		public VisualOptions AirdropOptions = new VisualOptions();

		// Token: 0x040000EE RID: 238
		public VisualOptions SentryOptions = new VisualOptions();

		// Token: 0x040000EF RID: 239
		public VisualOptions ZombieOptions = new VisualOptions();

		// Token: 0x040000F0 RID: 240
		public VisualOptions FlagOptions = new VisualOptions();

		// Token: 0x040000F1 RID: 241
		public VisualOptions visualOptions_0 = new VisualOptions();

		// Token: 0x040000F2 RID: 242
		public VisualOptions FarmOptions = new VisualOptions();

		// Token: 0x040000F3 RID: 243
		public VisualOptions ResourcesOptions = new VisualOptions();

		// Token: 0x040000F4 RID: 244
		public OtherOptions GlobalOptions = new OtherOptions();

		// Token: 0x040000F5 RID: 245
		public SilentOptions SilentOptions = new SilentOptions();

		// Token: 0x040000F6 RID: 246
		public AimbotOptions AimbotOptions = new AimbotOptions();

		// Token: 0x040000F7 RID: 247
		public MiscOptions MiscOptions = new MiscOptions();

		// Token: 0x040000F8 RID: 248
		public BacktrackOptions BacktrackOptions = new BacktrackOptions();

		// Token: 0x040000F9 RID: 249
		public SkinOptions SkinOptions = new SkinOptions();

		// Token: 0x040000FA RID: 250
		public Dictionary<ulong, Visual.Priority> Priority = new Dictionary<ulong, Visual.Priority>();
	}
}
