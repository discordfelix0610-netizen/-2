using System;
using UnityEngine;

// Token: 0x0200004B RID: 75
public struct AimObjective
{
	// Token: 0x060001BE RID: 446 RVA: 0x000049E3 File Offset: 0x00002BE3
	public AimObjective(AimGoal goal, object objective, Vector3 pointOffset)
	{
		this.objectiveType = goal;
		this.objective = objective;
		this.D3j06cx5OAN1ZrTdFXxG1PS5G = pointOffset;
	}

	// Token: 0x040001B0 RID: 432
	public AimGoal objectiveType;

	// Token: 0x040001B1 RID: 433
	public object objective;

	// Token: 0x040001B2 RID: 434
	public Vector3 D3j06cx5OAN1ZrTdFXxG1PS5G;
}
