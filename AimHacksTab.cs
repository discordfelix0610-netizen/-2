using System;
using UnityEngine;

// Token: 0x0200002D RID: 45
public class AimHacksTab : TabBase
{
	// Token: 0x06000116 RID: 278 RVA: 0x0000458C File Offset: 0x0000278C
	public override int SortId()
	{
		return 1;
	}

	// Token: 0x06000117 RID: 279 RVA: 0x0000458F File Offset: 0x0000278F
	public override string GetName()
	{
		return "Aim Hacks";
	}

	// Token: 0x06000118 RID: 280 RVA: 0x00004596 File Offset: 0x00002796
	public override TabCount GetTabCounts()
	{
		return TabCount.Three;
	}

	// Token: 0x06000119 RID: 281 RVA: 0x000139E8 File Offset: 0x00011BE8
	public override void DoTab(TabCount tc)
	{
		bool flag = tc == TabCount.One;
		if (flag)
		{
			base.DASl4VN3xc6lVBv0v4I15gyat("Slient aim");
			this.DHIxinuB6N9rnYJE7lS2ASufu = GUILayout.BeginScrollView(this.DHIxinuB6N9rnYJE7lS2ASufu, Array.Empty<GUILayoutOption>());
			AimOptions.enableSilentAim = GUILayout.Toggle(AimOptions.enableSilentAim, "Enable slient aim", Array.Empty<GUILayoutOption>());
			bool enableSilentAim = AimOptions.enableSilentAim;
			if (enableSilentAim)
			{
				AimOptions.straightRaycasting = GUILayout.Toggle(AimOptions.straightRaycasting, "Straight raycasting", Array.Empty<GUILayoutOption>());
			}
			AimOptions.enableMeleeSilentAim = GUILayout.Toggle(AimOptions.enableMeleeSilentAim, "Enable melee slient aim", Array.Empty<GUILayoutOption>());
			bool flag2 = AimOptions.enableSilentAim || AimOptions.enableMeleeSilentAim;
			if (flag2)
			{
				AimOptions.hitPointToTransform = GUILayout.Toggle(AimOptions.hitPointToTransform, "Hit point to main player point", Array.Empty<GUILayoutOption>());
				bool flag3 = !AimOptions.hitPointToTransform;
				if (flag3)
				{
					AimOptions.bestSilentAimPartPreselective = GUILayout.Toggle(AimOptions.bestSilentAimPartPreselective, "Best silent aim part preselective", Array.Empty<GUILayoutOption>());
				}
				bool flag4 = !AimOptions.hitPointToTransform && !AimOptions.bestSilentAimPartPreselective && DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Silent aim hit point limb: " + AimOptions.silentAimHitPointLimb.DRdxW5208yo5YjVxCI3ijtfvz(), -1, true);
				if (flag4)
				{
					AimOptions.silentAimHitPointLimb = AimOptions.silentAimHitPointLimb.Dy0I3gzd5N8OU1EPvwdRbdvDy<AimLimb>();
				}
				AimOptions.silentAimLimb = AimOptions.silentAimLimb.DwV7vJRTuMvTDQwbPnuO9NqwA("Silent aim limb: ", AimOptions.silentAimLimb.DRdxW5208yo5YjVxCI3ijtfvz());
				AimOptions.silentAimType = AimOptions.silentAimType.DwV7vJRTuMvTDQwbPnuO9NqwA("Silent aim type: ", AimOptions.silentAimType.DHX0eoDtfh3ZyFoKvGo0JoIzE());
				AimOptions.aimingChance = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Aim chance: ", AimOptions.aimingChance, 0, 100, -1);
				switch (AimOptions.silentAimType)
				{
				case D99SdIBv2BKgI0UxXgs0DGJhB.HitByDistance:
				{
					AimOptions.distanceToHit = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Distance to hit: ", AimOptions.distanceToHit, 1, 15, -1);
					AimOptions.verifyForwardHitPointAviablity = GUILayout.Toggle(AimOptions.verifyForwardHitPointAviablity, "Verify forward hit point possibility", Array.Empty<GUILayoutOption>());
					AimOptions.traceFromOrigin = GUILayout.Toggle(AimOptions.traceFromOrigin, "Trace from origin", Array.Empty<GUILayoutOption>());
					bool traceFromOrigin = AimOptions.traceFromOrigin;
					if (traceFromOrigin)
					{
						AimOptions.verifyTraceByLinecast = GUILayout.Toggle(AimOptions.verifyTraceByLinecast, "Verify trace by linecast", Array.Empty<GUILayoutOption>());
					}
					break;
				}
				case D99SdIBv2BKgI0UxXgs0DGJhB.GetPointBySphere:
				{
					AimOptions.hookSpherePointToBullet = GUILayout.Toggle(AimOptions.hookSpherePointToBullet, "Hook sphere point to bullet", Array.Empty<GUILayoutOption>());
					GUILayout.Label("Spheres: ", Array.Empty<GUILayoutOption>());
					GUILayout.Space(4f);
					for (int i = 0; i < AimOptions.Dp2vDOp1CbULLDExtNhWOLP7r.Count; i++)
					{
						AimOptions.Dp2vDOp1CbULLDExtNhWOLP7r[i].sphereSize = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Size: ", AimOptions.Dp2vDOp1CbULLDExtNhWOLP7r[i].sphereSize, 2, 15, -1);
						AimOptions.Dp2vDOp1CbULLDExtNhWOLP7r[i].sphereSegments = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Segments: ", AimOptions.Dp2vDOp1CbULLDExtNhWOLP7r[i].sphereSegments, 2, 32, -1);
						bool flag5 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Remove", -1, true);
						if (flag5)
						{
							AimOptions.Dp2vDOp1CbULLDExtNhWOLP7r.RemoveAt(i);
							DQmFrQb7bXrXViVZ9jMDQgCuI.DpuzqIgkNreUdSrT576NqV4iS();
						}
					}
					bool flag6 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Sort & Optimize", -1, true);
					if (flag6)
					{
						DQmFrQb7bXrXViVZ9jMDQgCuI.DWE0KS5bqMHB0rypOX009cgWw();
					}
					bool flag7 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Add sphere", -1, true);
					if (flag7)
					{
						AimOptions.Dp2vDOp1CbULLDExtNhWOLP7r.Add(new AimSphereOptions(12, 8));
						AimOptions.D0eQBEhZkVflloC8w2n5Vo0an = Mathf.Max(AimOptions.D0eQBEhZkVflloC8w2n5Vo0an, 12);
					}
					AimOptions.ignoreMiscLimbConfiguring = GUILayout.Toggle(AimOptions.ignoreMiscLimbConfiguring, "Ignore misc tab limb configuring", Array.Empty<GUILayoutOption>());
					AimOptions.debugSpherePoints = GUILayout.Toggle(AimOptions.debugSpherePoints, "Debug sphere points", Array.Empty<GUILayoutOption>());
					AimOptions.setHitPointToCameraIfAviable = GUILayout.Toggle(AimOptions.setHitPointToCameraIfAviable, "Set hit point to camera if aviable", Array.Empty<GUILayoutOption>());
					AimOptions.additiveRangeBySphereSize = GUILayout.Toggle(AimOptions.additiveRangeBySphereSize, "Additive range by sphere size", Array.Empty<GUILayoutOption>());
					AimOptions.previewHitPoint = GUILayout.Toggle(AimOptions.previewHitPoint, "Preview sphere point", Array.Empty<GUILayoutOption>());
					bool previewHitPoint = AimOptions.previewHitPoint;
					if (previewHitPoint)
					{
						AimOptions.drawLineFromHitPoint = GUILayout.Toggle(AimOptions.drawLineFromHitPoint, "Draw line from sphere point", Array.Empty<GUILayoutOption>());
					}
					AimOptions.verifySphereToPlayerPointByLinecast = GUILayout.Toggle(AimOptions.verifySphereToPlayerPointByLinecast, "Verify sphere to player point by linecast", Array.Empty<GUILayoutOption>());
					break;
				}
				}
				string text = "";
				foreach (AimGoal aimGoal in AimOptions.DfFrDMAu1rJLmbvHtCwzutclz)
				{
					bool flag8 = !string.IsNullOrEmpty(text);
					if (flag8)
					{
						text += string.Format("->{0}", aimGoal);
					}
					else
					{
						text += aimGoal.ToString();
					}
				}
				bool flag9 = !string.IsNullOrEmpty(text);
				if (flag9)
				{
					GUILayout.Label("Sorting type: " + text, Array.Empty<GUILayoutOption>());
				}
				else
				{
					GUILayout.Label("Sorting type: None", Array.Empty<GUILayoutOption>());
				}
				byte b = 0;
				while ((int)b < Enum.GetValues(typeof(AimGoal)).Length)
				{
					AimGoal item = (AimGoal)b;
					bool flag10 = AimOptions.DfFrDMAu1rJLmbvHtCwzutclz.Contains(item);
					flag10 = GUILayout.Toggle(flag10, "Attack " + item.ToString(), Array.Empty<GUILayoutOption>());
					bool flag11 = !AimOptions.DfFrDMAu1rJLmbvHtCwzutclz.Contains(item) && flag10;
					if (flag11)
					{
						AimOptions.DfFrDMAu1rJLmbvHtCwzutclz.Add(item);
					}
					else
					{
						bool flag12 = AimOptions.DfFrDMAu1rJLmbvHtCwzutclz.Contains(item) && !flag10;
						if (flag12)
						{
							AimOptions.DfFrDMAu1rJLmbvHtCwzutclz.Remove(item);
						}
					}
					b += 1;
				}
			}
			GUILayout.EndScrollView();
		}
		else
		{
			bool flag13 = tc == TabCount.Two;
			if (flag13)
			{
				base.DASl4VN3xc6lVBv0v4I15gyat("Aimbot");
				AimOptions.enableAimbot = GUILayout.Toggle(AimOptions.enableAimbot, "Enable aimbot", Array.Empty<GUILayoutOption>());
				bool enableAimbot = AimOptions.enableAimbot;
				if (enableAimbot)
				{
					AimOptions.bestAimbotPartPreselective = GUILayout.Toggle(AimOptions.bestAimbotPartPreselective, "Best aimbot part preselective", Array.Empty<GUILayoutOption>());
					bool flag14 = !AimOptions.bestAimbotPartPreselective && DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Aimbot limb: " + AimOptions.aimbotLimb.DRdxW5208yo5YjVxCI3ijtfvz(), -1, true);
					if (flag14)
					{
						AimOptions.aimbotLimb = AimOptions.aimbotLimb.Dy0I3gzd5N8OU1EPvwdRbdvDy<AimLimb>();
					}
					AimOptions.smoothAimbot = GUILayout.Toggle(AimOptions.smoothAimbot, "Smooth aimbot", Array.Empty<GUILayoutOption>());
					bool smoothAimbot = AimOptions.smoothAimbot;
					if (smoothAimbot)
					{
						AimOptions.smoothAimbotSpeed = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("Smooth aimbot speed: ", AimOptions.smoothAimbotSpeed, 1f, 25f, -1);
					}
					AimOptions.alwaysAim = GUILayout.Toggle(AimOptions.alwaysAim, "Always aim", Array.Empty<GUILayoutOption>());
				}
			}
			else
			{
				base.DASl4VN3xc6lVBv0v4I15gyat("Shared options");
				this.Dz4qETDW0Ff1zxg6duO5AuLCX = GUILayout.BeginScrollView(this.Dz4qETDW0Ff1zxg6duO5AuLCX, Array.Empty<GUILayoutOption>());
				AimOptions.setDistanceByGunRange = GUILayout.Toggle(AimOptions.setDistanceByGunRange, "Set distance by gun range", Array.Empty<GUILayoutOption>());
				bool flag15 = !AimOptions.setDistanceByGunRange;
				if (flag15)
				{
					AimOptions.aimTargetDistance = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Aim distance: ", AimOptions.aimTargetDistance, 0, 500, -1);
				}
				AimOptions.restrictAimByFov = GUILayout.Toggle(AimOptions.restrictAimByFov, "Restrict aim by FOV", Array.Empty<GUILayoutOption>());
				AimOptions.drawTarget = GUILayout.Toggle(AimOptions.drawTarget, "Draw aim target", Array.Empty<GUILayoutOption>());
				AimOptions.checkWithLinecast = GUILayout.Toggle(AimOptions.checkWithLinecast, "Check target with linecast", Array.Empty<GUILayoutOption>());
				AimOptions.dontShootPlayersOnSafezone = GUILayout.Toggle(AimOptions.dontShootPlayersOnSafezone, "Don't shoot players on safezone", Array.Empty<GUILayoutOption>());
				AimOptions.manuallyCalculateBallisticDistance = GUILayout.Toggle(AimOptions.manuallyCalculateBallisticDistance, "Manually calculate ballistic distance", Array.Empty<GUILayoutOption>());
				AimOptions.aimSorting = AimOptions.aimSorting.DwV7vJRTuMvTDQwbPnuO9NqwA("Player sorting: ", "");
				bool flag16 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Player sorting: " + AimOptions.aimSorting.ToString(), -1, true);
				if (flag16)
				{
					AimOptions.aimSorting = AimOptions.aimSorting.Dy0I3gzd5N8OU1EPvwdRbdvDy<PlayerSorting>();
				}
				AimOptions.previewHitLimb = GUILayout.Toggle(AimOptions.previewHitLimb, "Preview hit limb", Array.Empty<GUILayoutOption>());
				bool previewHitLimb = AimOptions.previewHitLimb;
				if (previewHitLimb)
				{
					AimOptions.hitMarkSize = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Hit mark size: ", AimOptions.hitMarkSize, 4, 20, -1);
				}
				GUILayout.Label("Aim target line position: ", Array.Empty<GUILayoutOption>());
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("X:", Array.Empty<GUILayoutOption>());
				AimOptions.targetLineStartX = DaykZgFYUc6iiIYc7svVfIhkj.DPzTsdassF12YMRHbilTjviHK(AimOptions.targetLineStartX);
				GUILayout.Label("Y:", Array.Empty<GUILayoutOption>());
				AimOptions.targetLineStartY = DaykZgFYUc6iiIYc7svVfIhkj.DPzTsdassF12YMRHbilTjviHK(AimOptions.targetLineStartY);
				GUILayout.EndHorizontal();
				AimOptions.bulletDelaying = GUILayout.Toggle(AimOptions.bulletDelaying, "Bullet delaying", Array.Empty<GUILayoutOption>());
				bool bulletDelaying = AimOptions.bulletDelaying;
				if (bulletDelaying)
				{
					AimOptions.showBulletDelayingTimer = GUILayout.Toggle(AimOptions.showBulletDelayingTimer, "Show bullet delaying timer", Array.Empty<GUILayoutOption>());
					AimOptions.unholdDelayByMouse = GUILayout.Toggle(AimOptions.unholdDelayByMouse, "Unhold delay by mouse", Array.Empty<GUILayoutOption>());
					bool unholdDelayByMouse = AimOptions.unholdDelayByMouse;
					if (unholdDelayByMouse)
					{
						AimOptions.momentalyUnhold = GUILayout.Toggle(AimOptions.momentalyUnhold, "Momentaly unhold", Array.Empty<GUILayoutOption>());
					}
				}
				GUILayout.EndScrollView();
			}
		}
	}

	// Token: 0x0400007D RID: 125
	public Vector2 Dz4qETDW0Ff1zxg6duO5AuLCX = Vector2.zero;

	// Token: 0x0400007E RID: 126
	public Vector2 DHIxinuB6N9rnYJE7lS2ASufu = Vector2.zero;
}
