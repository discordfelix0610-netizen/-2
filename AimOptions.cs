using System;
using System.Collections.Generic;

// Token: 0x02000040 RID: 64
public static class AimOptions
{
	// Token: 0x1700000C RID: 12
	// (get) Token: 0x0600017D RID: 381 RVA: 0x000048A6 File Offset: 0x00002AA6
	public static bool enableAim
	{
		get
		{
			return AimOptions.enableSilentAim || AimOptions.enableMeleeSilentAim || AimOptions.enableAimbot;
		}
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x0600017E RID: 382 RVA: 0x000048BE File Offset: 0x00002ABE
	public static bool expandRangeBySphere
	{
		get
		{
			return AimOptions.enableSilentAim && AimOptions.silentAimType == D99SdIBv2BKgI0UxXgs0DGJhB.GetPointBySphere && AimOptions.additiveRangeBySphereSize;
		}
	}

	// Token: 0x040000B8 RID: 184
	[Binddable("Aim options", "Enable aimbot")]
	[Save]
	public static bool enableAimbot = false;

	// Token: 0x040000B9 RID: 185
	[Binddable("Aim options", "Enable silent aim")]
	[Save]
	public static bool enableSilentAim = false;

	// Token: 0x040000BA RID: 186
	[Binddable("Aim options", "Enable melee silent aim")]
	[Save]
	public static bool enableMeleeSilentAim = false;

	// Token: 0x040000BB RID: 187
	public static List<AimSphereOptions> Dp2vDOp1CbULLDExtNhWOLP7r = new List<AimSphereOptions>
	{
		new AimSphereOptions(12, 8)
	};

	// Token: 0x040000BC RID: 188
	public static int D0eQBEhZkVflloC8w2n5Vo0an = 12;

	// Token: 0x040000BD RID: 189
	[Binddable("Aim options", "Distance to hit")]
	[Save]
	public static int distanceToHit = 15;

	// Token: 0x040000BE RID: 190
	[Binddable("Aim options", "Aim target distance")]
	[Save]
	public static int aimTargetDistance = 200;

	// Token: 0x040000BF RID: 191
	[Binddable("Aim options", "Auto damage required")]
	[Save]
	public static int autoShootDamageRequired = 100;

	// Token: 0x040000C0 RID: 192
	[Binddable("Aim options", "Aiming chance")]
	[Save]
	public static int aimingChance = 100;

	// Token: 0x040000C1 RID: 193
	[Binddable("Aim options", "Hit mark size")]
	[Save]
	public static int hitMarkSize = 10;

	// Token: 0x040000C2 RID: 194
	[Binddable("Aim options", "Preview hit point")]
	[Save]
	public static bool previewHitPoint = true;

	// Token: 0x040000C3 RID: 195
	[Binddable("Aim options", "Draw line from hit point")]
	[Save]
	public static bool drawLineFromHitPoint = false;

	// Token: 0x040000C4 RID: 196
	[Binddable("Aim options", "Smooth aimbot")]
	[Save]
	public static bool smoothAimbot = true;

	// Token: 0x040000C5 RID: 197
	[Binddable("Aim options", "Smooth aimbot speed")]
	[Save]
	public static float smoothAimbotSpeed = 3f;

	// Token: 0x040000C6 RID: 198
	[Binddable("Aim options", "Restrict aim by fov")]
	[Save]
	public static bool restrictAimByFov = true;

	// Token: 0x040000C7 RID: 199
	[Binddable("Aim options", "Check aim with linecast")]
	[Save]
	public static bool checkWithLinecast = true;

	// Token: 0x040000C8 RID: 200
	[Binddable("Aim options", "Always aim")]
	[Save]
	public static bool alwaysAim = false;

	// Token: 0x040000C9 RID: 201
	[Binddable("Aim options", "Draw target")]
	[Save]
	public static bool drawTarget = true;

	// Token: 0x040000CA RID: 202
	[Binddable("Aim options", "Set distance by gun range")]
	[Save]
	public static bool setDistanceByGunRange = true;

	// Token: 0x040000CB RID: 203
	[Binddable("Aim options", "Straight raycasting")]
	[Save]
	public static bool straightRaycasting = true;

	// Token: 0x040000CC RID: 204
	[Binddable("Aim options", "Trace from hit")]
	[Save]
	public static bool traceFromOrigin = false;

	// Token: 0x040000CD RID: 205
	[Binddable("Aim options", "Verify forward hit point aviablity")]
	[Save]
	public static bool verifyForwardHitPointAviablity = true;

	// Token: 0x040000CE RID: 206
	[Binddable("Aim options", "Verify trace by linecast")]
	[Save]
	public static bool verifyTraceByLinecast = false;

	// Token: 0x040000CF RID: 207
	[Binddable("Aim options", "Verify sphere to player point by linecast")]
	[Save]
	public static bool verifySphereToPlayerPointByLinecast = false;

	// Token: 0x040000D0 RID: 208
	[Binddable("Aim options", "Set hit point to transform")]
	[Save]
	public static bool hitPointToTransform = true;

	// Token: 0x040000D1 RID: 209
	[Binddable("Aim options", "Manually calculate ballistic distance")]
	[Save]
	public static bool manuallyCalculateBallisticDistance = true;

	// Token: 0x040000D2 RID: 210
	[Binddable("Aim options", "Hook sphere point to bullet")]
	[Save]
	public static bool hookSpherePointToBullet = true;

	// Token: 0x040000D3 RID: 211
	[Binddable("Aim options", "Ignore misc limb configuring")]
	[Save]
	public static bool ignoreMiscLimbConfiguring = true;

	// Token: 0x040000D4 RID: 212
	[Binddable("Aim options", "Don't shoot players on safezone")]
	[Save]
	public static bool dontShootPlayersOnSafezone = true;

	// Token: 0x040000D5 RID: 213
	[Binddable("Aim options", "Additive range by sphere size")]
	[Save]
	public static bool additiveRangeBySphereSize = true;

	// Token: 0x040000D6 RID: 214
	[Binddable("Aim options", "Set hit point to camera if aviable")]
	[Save]
	public static bool setHitPointToCameraIfAviable = true;

	// Token: 0x040000D7 RID: 215
	[Binddable("Aim options", "Debug sphere points")]
	[Save]
	public static bool debugSpherePoints = false;

	// Token: 0x040000D8 RID: 216
	[Binddable("Aim options", "Best silent aim part preselective")]
	[Save]
	public static bool bestSilentAimPartPreselective = true;

	// Token: 0x040000D9 RID: 217
	[Binddable("Aim options", "Best aimbot part preselective")]
	[Save]
	public static bool bestAimbotPartPreselective = true;

	// Token: 0x040000DA RID: 218
	[Binddable("Aim options", "Preview hit limb")]
	[Save]
	public static bool previewHitLimb = true;

	// Token: 0x040000DB RID: 219
	[Binddable("Aim options", "Bullet delaying")]
	[Save]
	public static bool bulletDelaying = false;

	// Token: 0x040000DC RID: 220
	[Binddable("Aim options", "Show bullet delaying timer")]
	[Save]
	public static bool showBulletDelayingTimer = true;

	// Token: 0x040000DD RID: 221
	[Binddable("Aim options", "Unhold delay by mouse")]
	[Save]
	public static bool unholdDelayByMouse = true;

	// Token: 0x040000DE RID: 222
	[Binddable("Aim options", "Momentaly unhold")]
	[Save]
	public static bool momentalyUnhold = false;

	// Token: 0x040000DF RID: 223
	[Binddable("Aim options", "Target line start X")]
	[Save]
	public static float targetLineStartX = 0.5f;

	// Token: 0x040000E0 RID: 224
	[Binddable("Aim options", "Target line start Y")]
	[Save]
	public static float targetLineStartY = 0.5f;

	// Token: 0x040000E1 RID: 225
	[Binddable("Aim options", "Aim sorting")]
	[Save]
	public static PlayerSorting aimSorting = PlayerSorting.FOV;

	// Token: 0x040000E2 RID: 226
	[Binddable("Aim options", "Silent aim type")]
	[Save]
	public static D99SdIBv2BKgI0UxXgs0DGJhB silentAimType = D99SdIBv2BKgI0UxXgs0DGJhB.GetPointBySphere;

	// Token: 0x040000E3 RID: 227
	[Binddable("Aim options", "Aimbot limb")]
	[Save]
	public static AimLimb aimbotLimb = AimLimb.Head;

	// Token: 0x040000E4 RID: 228
	[Binddable("Aim options", "Silent aim limb")]
	[Save]
	public static AimLimb silentAimLimb = AimLimb.Head;

	// Token: 0x040000E5 RID: 229
	[Binddable("Aim options", "Silent aim hit point limb")]
	[Save]
	public static AimLimb silentAimHitPointLimb = AimLimb.Head;

	// Token: 0x040000E6 RID: 230
	public static List<AimGoal> DfFrDMAu1rJLmbvHtCwzutclz = new List<AimGoal>
	{
		AimGoal.Player
	};

	// Token: 0x040000E7 RID: 231
	public static bool DHw70NjqXv1D06M6BgKelrSXs = false;
}
