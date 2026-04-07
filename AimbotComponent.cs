using System;
using System.Reflection;
using SDG.Unturned;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x02000005 RID: 5
	public class AimbotComponent : global::UnityEngine.MonoBehaviour
	{
		// Token: 0x06000023 RID: 35 RVA: 0x00003041 File Offset: 0x00001241
		static AimbotComponent()
		{
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000307C File Offset: 0x0000127C
		private void Start()
		{
			if (global::Unturned_IMW.AimbotComponent.lineMaterial == null)
			{
				global::UnityEngine.Shader shader = global::UnityEngine.Shader.Find("Hidden/Internal-Colored");
				if (shader != null)
				{
					global::Unturned_IMW.AimbotComponent.lineMaterial = new global::UnityEngine.Material(shader);
					global::Unturned_IMW.AimbotComponent.lineMaterial.hideFlags = 0x3D;
					global::Unturned_IMW.AimbotComponent.lineMaterial.SetInt("_SrcBlend", 5);
					global::Unturned_IMW.AimbotComponent.lineMaterial.SetInt("_DstBlend", 0xA);
					global::Unturned_IMW.AimbotComponent.lineMaterial.SetInt("_Cull", 0);
					global::Unturned_IMW.AimbotComponent.lineMaterial.SetInt("_ZWrite", 0);
					return;
				}
				global::UnityEngine.Debug.LogError("[AIMBOT] Failed to find shader 'Hidden/Internal-Colored'");
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003110 File Offset: 0x00001310
		private void Update()
		{
			if (global::Unturned_IMW.AntiSpy.IsSpying || global::Unturned_IMW.Menu.Config.misc.antiSpyPanicMode)
			{
				return;
			}
			if (!global::Unturned_IMW.Menu.Config.aimbot.enabled || global::SDG.Unturned.Player.LocalPlayer == null)
			{
				global::Unturned_IMW.AimbotComponent.currentTargetPlayer = null;
				global::Unturned_IMW.AimbotComponent.currentTargetZombie = null;
				return;
			}
			if (global::Unturned_IMW.Menu.Config.aimbot.onKey && !global::UnityEngine.Input.GetKey(global::Unturned_IMW.Menu.Config.aimbot.key))
			{
				global::Unturned_IMW.AimbotComponent.currentTargetPlayer = null;
				global::Unturned_IMW.AimbotComponent.currentTargetZombie = null;
				return;
			}
			if (global::Unturned_IMW.AimbotComponent.mainCamera == null)
			{
				global::Unturned_IMW.AimbotComponent.mainCamera = global::UnityEngine.Camera.main;
			}
			if (global::Unturned_IMW.AimbotComponent.mainCamera == null)
			{
				return;
			}
			this.FindNearestTarget();
			if (global::Unturned_IMW.AimbotComponent.currentTargetPlayer != null)
			{
				this.AimAtTarget(global::Unturned_IMW.AimbotComponent.currentTargetPlayer.transform, global::Unturned_IMW.Menu.Config.aimbot.targetLimb, global::Unturned_IMW.Menu.Config.aimbot.smooth, global::Unturned_IMW.Menu.Config.aimbot.aimSpeed);
				return;
			}
			if (global::Unturned_IMW.AimbotComponent.currentTargetZombie != null)
			{
				this.AimAtTarget(global::Unturned_IMW.AimbotComponent.currentTargetZombie.transform, global::Unturned_IMW.Menu.Config.aimbot.targetLimb, global::Unturned_IMW.Menu.Config.aimbot.smooth, global::Unturned_IMW.Menu.Config.aimbot.aimSpeed);
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003258 File Offset: 0x00001458
		private void OnGUI()
		{
			if (global::Unturned_IMW.AntiSpy.IsSpying || global::Unturned_IMW.Menu.Config.misc.antiSpyPanicMode)
			{
				return;
			}
			if (!global::Unturned_IMW.Menu.Config.aimbot.enabled || global::SDG.Unturned.Player.LocalPlayer == null)
			{
				return;
			}
			if (global::Unturned_IMW.Menu.Config.aimbot.showFOV)
			{
				this.DrawFOVCircle(global::Unturned_IMW.Menu.Config.aimbot.fov, global::Unturned_IMW.Menu.Config.aimbot.fovColor);
			}
			if ((global::Unturned_IMW.AimbotComponent.currentTargetPlayer != null || global::Unturned_IMW.AimbotComponent.currentTargetZombie != null) && global::Unturned_IMW.Menu.Config.aimbot.showLine)
			{
				global::UnityEngine.Transform transform = (global::Unturned_IMW.AimbotComponent.currentTargetPlayer != null) ? global::Unturned_IMW.AimbotComponent.currentTargetPlayer.transform : global::Unturned_IMW.AimbotComponent.currentTargetZombie.transform;
				this.DrawTargetLine(transform, global::Unturned_IMW.Menu.Config.aimbot.targetLimb, global::Unturned_IMW.Menu.Config.aimbot.lineColor);
				global::UnityEngine.Vector3 limbPosition = this.GetLimbPosition(transform, global::Unturned_IMW.Menu.Config.aimbot.targetLimb);
				if (limbPosition != global::UnityEngine.Vector3.zero && global::Unturned_IMW.AimbotComponent.mainCamera != null)
				{
					global::UnityEngine.Vector3 vector = global::Unturned_IMW.AimbotComponent.mainCamera.WorldToScreenPoint(limbPosition);
					if (vector.z > 0f)
					{
						global::UnityEngine.Vector2 vector2;
						vector2..ctor(vector.x, (float)global::UnityEngine.Screen.height - vector.y);
						global::Unturned_IMW.Drawing.DrawCircle(new global::UnityEngine.Rect(vector2.x - 8f, vector2.y - 8f, 16f, 16f), global::UnityEngine.Color.red);
					}
				}
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000033E4 File Offset: 0x000015E4
		private void FindNearestTarget()
		{
			global::Unturned_IMW.AimbotComponent.currentTargetPlayer = null;
			global::Unturned_IMW.AimbotComponent.currentTargetZombie = null;
			if (global::SDG.Unturned.Player.LocalPlayer == null || global::SDG.Unturned.Player.LocalPlayer.look == null)
			{
				return;
			}
			global::UnityEngine.Vector3 position = global::SDG.Unturned.Player.LocalPlayer.look.aim.position;
			global::UnityEngine.Vector3 forward = global::SDG.Unturned.Player.LocalPlayer.look.aim.forward;
			float num = float.MaxValue;
			if (global::Unturned_IMW.Menu.Config.aimbot.targetPlayers)
			{
				if (global::SDG.Unturned.Provider.clients == null)
				{
					return;
				}
				foreach (global::SDG.Unturned.SteamPlayer steamPlayer in global::SDG.Unturned.Provider.clients)
				{
					if (steamPlayer != null && !(steamPlayer.player == null))
					{
						global::SDG.Unturned.Player player = steamPlayer.player;
						if (!(player == global::SDG.Unturned.Player.LocalPlayer) && !(player.life == null) && !player.life.isDead && !(player.transform == null) && (!(global::SDG.Unturned.Player.LocalPlayer != null) || !(global::SDG.Unturned.Player.LocalPlayer.quests != null) || !(player.quests != null) || !player.quests.isMemberOfSameGroupAs(global::SDG.Unturned.Player.LocalPlayer)))
						{
							float num2 = global::UnityEngine.Vector3.Distance(position, player.transform.position);
							if (num2 <= 1000f)
							{
								global::UnityEngine.Vector3 vector = this.GetLimbPosition(player.transform, global::Unturned_IMW.Menu.Config.aimbot.targetLimb);
								if (vector == global::UnityEngine.Vector3.zero)
								{
									vector = player.transform.position + global::UnityEngine.Vector3.up * 1.6f;
								}
								if (!global::Unturned_IMW.Menu.Config.aimbot.visibleOnly || this.IsTargetVisible(position, vector, player.transform))
								{
									float angleDelta = this.GetAngleDelta(position, forward, vector);
									if (angleDelta <= global::Unturned_IMW.Menu.Config.aimbot.fov)
									{
										float num3 = global::Unturned_IMW.Menu.Config.aimbot.prioritizeClosest ? num2 : angleDelta;
										if (num3 < num)
										{
											num = num3;
											global::Unturned_IMW.AimbotComponent.currentTargetPlayer = player;
											global::Unturned_IMW.AimbotComponent.currentTargetZombie = null;
										}
									}
								}
							}
						}
					}
				}
			}
			if (global::Unturned_IMW.Menu.Config.aimbot.targetZombies)
			{
				global::SDG.Unturned.Zombie[] array = null;
				try
				{
					array = global::UnityEngine.Object.FindObjectsOfType<global::SDG.Unturned.Zombie>();
				}
				catch
				{
					return;
				}
				if (array == null)
				{
					return;
				}
				foreach (global::SDG.Unturned.Zombie zombie in array)
				{
					if (!(zombie == null) && !zombie.isDead && !(zombie.transform == null))
					{
						float num4 = global::UnityEngine.Vector3.Distance(position, zombie.transform.position);
						if (num4 <= 500f)
						{
							global::UnityEngine.Vector3 vector2 = this.GetLimbPosition(zombie.transform, global::Unturned_IMW.Menu.Config.aimbot.targetLimb);
							if (vector2 == global::UnityEngine.Vector3.zero)
							{
								vector2 = zombie.transform.position + global::UnityEngine.Vector3.up * 1.6f;
							}
							if (!global::Unturned_IMW.Menu.Config.aimbot.visibleOnly || this.IsTargetVisible(position, vector2, zombie.transform))
							{
								float angleDelta2 = this.GetAngleDelta(position, forward, vector2);
								if (angleDelta2 <= global::Unturned_IMW.Menu.Config.aimbot.fov)
								{
									float num5 = global::Unturned_IMW.Menu.Config.aimbot.prioritizeClosest ? num4 : angleDelta2;
									if (num5 < num)
									{
										num = num5;
										global::Unturned_IMW.AimbotComponent.currentTargetZombie = zombie;
										global::Unturned_IMW.AimbotComponent.currentTargetPlayer = null;
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000037B4 File Offset: 0x000019B4
		private bool IsTargetVisible(global::UnityEngine.Vector3 startPosition, global::UnityEngine.Vector3 targetPosition, global::UnityEngine.Transform targetTransform)
		{
			global::UnityEngine.Vector3 normalized = (targetPosition - startPosition).normalized;
			float num = global::UnityEngine.Vector3.Distance(startPosition, targetPosition);
			global::UnityEngine.RaycastHit raycastHit;
			return !global::UnityEngine.Physics.Raycast(startPosition, normalized, ref raycastHit, num + 0.5f, global::SDG.Unturned.RayMasks.DAMAGE_CLIENT) || (targetTransform != null && raycastHit.transform != null && (raycastHit.transform.IsChildOf(targetTransform) || targetTransform.IsChildOf(raycastHit.transform) || raycastHit.transform == targetTransform));
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003840 File Offset: 0x00001A40
		private void AimAtTarget(global::UnityEngine.Transform target, global::SDG.Unturned.ELimb targetLimb, bool smooth, float aimSpeed)
		{
			if (global::SDG.Unturned.Player.LocalPlayer == null || global::SDG.Unturned.Player.LocalPlayer.look == null || target == null)
			{
				return;
			}
			global::UnityEngine.Vector3 vector = this.GetLimbPosition(target, targetLimb);
			if (vector == global::UnityEngine.Vector3.zero)
			{
				vector = target.position + global::UnityEngine.Vector3.up * 1.6f;
			}
			global::UnityEngine.Vector3 position = global::SDG.Unturned.Player.LocalPlayer.look.aim.position;
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.LookRotation((vector - position).normalized);
			float num = quaternion.eulerAngles.x;
			float y = quaternion.eulerAngles.y;
			if (num > 180f)
			{
				num -= 360f;
			}
			num += 90f;
			num = global::UnityEngine.Mathf.Clamp(num, 1f, 179f);
			if (smooth)
			{
				float num2 = (float)global::Unturned_IMW.AimbotComponent.pitchField.GetValue(global::SDG.Unturned.Player.LocalPlayer.look);
				float num3 = (float)global::Unturned_IMW.AimbotComponent.yawField.GetValue(global::SDG.Unturned.Player.LocalPlayer.look);
				float num4 = aimSpeed * global::UnityEngine.Time.deltaTime * 10f;
				float num5 = global::UnityEngine.Mathf.LerpAngle(num2, num, num4);
				float num6 = global::UnityEngine.Mathf.LerpAngle(num3, y, num4);
				global::Unturned_IMW.AimbotComponent.pitchField.SetValue(global::SDG.Unturned.Player.LocalPlayer.look, num5);
				global::Unturned_IMW.AimbotComponent.yawField.SetValue(global::SDG.Unturned.Player.LocalPlayer.look, num6);
				return;
			}
			global::Unturned_IMW.AimbotComponent.pitchField.SetValue(global::SDG.Unturned.Player.LocalPlayer.look, num);
			global::Unturned_IMW.AimbotComponent.yawField.SetValue(global::SDG.Unturned.Player.LocalPlayer.look, y);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000039E4 File Offset: 0x00001BE4
		private global::UnityEngine.Vector3 GetLimbPosition(global::UnityEngine.Transform parent, global::SDG.Unturned.ELimb limb)
		{
			if (parent == null)
			{
				return global::UnityEngine.Vector3.zero;
			}
			string text;
			switch (limb)
			{
			case 0:
				text = "Left_Foot";
				goto IL_AB;
			case 1:
				text = "Left_Leg";
				goto IL_AB;
			case 2:
				text = "Right_Foot";
				goto IL_AB;
			case 3:
				text = "Right_Leg";
				goto IL_AB;
			case 4:
				text = "Left_Hand";
				goto IL_AB;
			case 5:
				text = "Left_Arm";
				goto IL_AB;
			case 6:
				text = "Right_Hand";
				goto IL_AB;
			case 7:
				text = "Right_Arm";
				goto IL_AB;
			case 0xC:
				text = "Spine";
				goto IL_AB;
			case 0xD:
				text = "Skull";
				goto IL_AB;
			}
			text = "Skull";
			IL_AB:
			global::UnityEngine.Transform transform = this.FindChildRecursive(parent, "Skeleton");
			if (transform == null)
			{
				transform = parent.Find("Character/Skeleton");
			}
			if (transform == null)
			{
				return global::UnityEngine.Vector3.zero;
			}
			global::UnityEngine.Transform transform2 = this.FindChildRecursive(transform, text);
			if (transform2 == null && text == "Skull")
			{
				global::UnityEngine.Transform transform3 = this.FindChildRecursive(transform, "Spine");
				if (transform3 != null)
				{
					transform2 = this.FindChildRecursive(transform3, "Skull");
				}
			}
			if (transform2 != null)
			{
				return transform2.position;
			}
			return global::UnityEngine.Vector3.zero;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003B24 File Offset: 0x00001D24
		private global::UnityEngine.Transform FindChildRecursive(global::UnityEngine.Transform parent, string name)
		{
			if (parent == null)
			{
				return null;
			}
			foreach (object obj in parent)
			{
				global::UnityEngine.Transform transform = (global::UnityEngine.Transform)obj;
				if (transform.name.Trim() == name)
				{
					return transform;
				}
				global::UnityEngine.Transform transform2 = this.FindChildRecursive(transform, name);
				if (transform2 != null)
				{
					return transform2;
				}
			}
			return null;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003BB0 File Offset: 0x00001DB0
		private float GetAngleDelta(global::UnityEngine.Vector3 mainPos, global::UnityEngine.Vector3 forward, global::UnityEngine.Vector3 target)
		{
			global::UnityEngine.Vector3 normalized = (target - mainPos).normalized;
			return global::UnityEngine.Mathf.Acos(global::UnityEngine.Mathf.Clamp(global::UnityEngine.Vector3.Dot(forward, normalized), -1f, 1f)) * 57.29578f;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003BF0 File Offset: 0x00001DF0
		private float GetFOVRadius(float fov)
		{
			if (global::Unturned_IMW.AimbotComponent.mainCamera == null)
			{
				global::Unturned_IMW.AimbotComponent.mainCamera = global::UnityEngine.Camera.main;
			}
			if (global::Unturned_IMW.AimbotComponent.mainCamera == null)
			{
				return 0f;
			}
			float num = fov * 0.017453292f / 2f;
			float num2 = 0.7853982f;
			return global::UnityEngine.Mathf.Tan(num) / global::UnityEngine.Mathf.Tan(num2) * (float)global::UnityEngine.Screen.height;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003C50 File Offset: 0x00001E50
		private void DrawFOVCircle(float fov, global::UnityEngine.Color fovColor)
		{
			if (global::Unturned_IMW.AimbotComponent.mainCamera == null)
			{
				global::Unturned_IMW.AimbotComponent.mainCamera = global::UnityEngine.Camera.main;
			}
			if (global::Unturned_IMW.AimbotComponent.mainCamera == null || global::Unturned_IMW.AimbotComponent.lineMaterial == null)
			{
				return;
			}
			try
			{
				float fovradius = this.GetFOVRadius(fov);
				if (fovradius > 0f)
				{
					global::UnityEngine.Vector2 center = new global::UnityEngine.Vector2((float)global::UnityEngine.Screen.width / 2f, (float)global::UnityEngine.Screen.height / 2f);
					if (fovColor.a == 0f)
					{
						fovColor.a = 0.8f;
					}
					global::Unturned_IMW.Drawing.DrawCircleOutline(center, fovradius, fovColor, global::Unturned_IMW.AimbotComponent.lineMaterial, 0x40);
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003CFC File Offset: 0x00001EFC
		private void DrawTargetLine(global::UnityEngine.Transform target, global::SDG.Unturned.ELimb targetLimb, global::UnityEngine.Color lineColor)
		{
			if (global::Unturned_IMW.AimbotComponent.mainCamera == null)
			{
				global::Unturned_IMW.AimbotComponent.mainCamera = global::UnityEngine.Camera.main;
			}
			if (global::Unturned_IMW.AimbotComponent.mainCamera == null || target == null)
			{
				return;
			}
			global::UnityEngine.Vector3 vector = this.GetLimbPosition(target, targetLimb);
			if (vector == global::UnityEngine.Vector3.zero)
			{
				vector = target.position + global::UnityEngine.Vector3.up * 1.6f;
			}
			global::UnityEngine.Vector3 vector2 = global::Unturned_IMW.AimbotComponent.mainCamera.WorldToScreenPoint(vector);
			if (vector2.z <= 0f)
			{
				return;
			}
			global::UnityEngine.Vector2 vector3;
			vector3..ctor(vector2.x, (float)global::UnityEngine.Screen.height - vector2.y);
			global::UnityEngine.Vector2 pointA;
			pointA..ctor((float)global::UnityEngine.Screen.width / 2f, (float)global::UnityEngine.Screen.height / 2f);
			if (lineColor.a == 0f)
			{
				lineColor.a = 1f;
			}
			try
			{
				global::Unturned_IMW.ESP.DrawSimpleLine(pointA, vector3, lineColor, 2f);
			}
			catch
			{
			}
			try
			{
				global::Unturned_IMW.Drawing.DrawCircle(new global::UnityEngine.Rect(vector3.x - 4f, vector3.y - 4f, 8f, 8f), lineColor);
			}
			catch
			{
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003E38 File Offset: 0x00002038
		public AimbotComponent()
		{
		}

		// Token: 0x04000018 RID: 24
		private static global::SDG.Unturned.Player currentTargetPlayer;

		// Token: 0x04000019 RID: 25
		private static global::SDG.Unturned.Zombie currentTargetZombie;

		// Token: 0x0400001A RID: 26
		private static global::UnityEngine.Camera mainCamera;

		// Token: 0x0400001B RID: 27
		private static global::System.Reflection.FieldInfo pitchField = typeof(global::SDG.Unturned.PlayerLook).GetField("_pitch", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.NonPublic);

		// Token: 0x0400001C RID: 28
		private static global::System.Reflection.FieldInfo yawField = typeof(global::SDG.Unturned.PlayerLook).GetField("_yaw", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.NonPublic);

		// Token: 0x0400001D RID: 29
		private static global::UnityEngine.Material lineMaterial;
	}
}
