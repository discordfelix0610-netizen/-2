using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using SDG.NetPak;
using SDG.Unturned;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x02000006 RID: 6
	internal class AntiSpy : global::UnityEngine.MonoBehaviour
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00003E40 File Offset: 0x00002040
		public static bool IsSpying
		{
			get
			{
				return global::Unturned_IMW.AntiSpy.isSpying;
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003E48 File Offset: 0x00002048
		static AntiSpy()
		{
			try
			{
				global::Unturned_IMW.AntiSpy.SendScreenshotRelay = global::SDG.Unturned.ServerInstanceMethod.Get(typeof(global::SDG.Unturned.Player), "ReceiveScreenshotRelay");
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError("[ANTI-SPY] Failed to initialize ServerInstanceMethod: " + ex.Message);
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003E98 File Offset: 0x00002098
		private void Start()
		{
			global::Unturned_IMW.AntiSpy.instance = this;
			global::UnityEngine.Debug.Log("[ANTI-SPY] AntiSpy component initialized");
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003EAA File Offset: 0x000020AA
		private void OnDestroy()
		{
			global::Unturned_IMW.AntiSpy.instance = null;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003EB2 File Offset: 0x000020B2
		public static global::System.Collections.IEnumerator TakeScreenshot()
		{
			return new global::Unturned_IMW.AntiSpy.<TakeScreenshot>d__52(0);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003EBA File Offset: 0x000020BA
		private static global::System.Collections.IEnumerator ShowSpyAlert()
		{
			return new global::Unturned_IMW.AntiSpy.<ShowSpyAlert>d__53(0);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003EC2 File Offset: 0x000020C2
		public static bool ShouldShowSpyAlert()
		{
			return global::Unturned_IMW.AntiSpy.showSpyAlert && global::UnityEngine.Time.realtimeSinceStartup < global::Unturned_IMW.AntiSpy.spyAlertEndTime && !global::Unturned_IMW.Menu.Config.misc.antiSpyPanicMode && !global::Unturned_IMW.AntiSpy.isSpying;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003EF4 File Offset: 0x000020F4
		private static void SaveAllVisualStates()
		{
			global::Unturned_IMW.AntiSpy.wasMenuVisible = global::Unturned_IMW.Menu.showMenu;
			global::Unturned_IMW.AntiSpy.wasPlayerEspEnabled = global::Unturned_IMW.Menu.Config.players.enabled;
			global::Unturned_IMW.AntiSpy.wasZombieEspEnabled = global::Unturned_IMW.Menu.Config.zombies.enabled;
			global::Unturned_IMW.AntiSpy.wasItemEspEnabled = global::Unturned_IMW.Menu.Config.items.enabled;
			global::Unturned_IMW.AntiSpy.wasVehicleEspEnabled = global::Unturned_IMW.Menu.Config.vehicles.enabled;
			global::Unturned_IMW.AntiSpy.wasStructureEspEnabled = global::Unturned_IMW.Menu.Config.structures.enabled;
			global::Unturned_IMW.AntiSpy.wasPlayerEsp3D = global::Unturned_IMW.Menu.Config.players.show3DBox;
			global::Unturned_IMW.AntiSpy.wasPlayerEspGlow = global::Unturned_IMW.Menu.Config.players.glowEnabled;
			global::Unturned_IMW.AntiSpy.wasPlayerEspChams = global::Unturned_IMW.Menu.Config.players.chamsEnabled;
			global::Unturned_IMW.AntiSpy.wasPlayerEspLine = global::Unturned_IMW.Menu.Config.players.lineToTarget;
			global::Unturned_IMW.AntiSpy.wasPlayerEspText = global::Unturned_IMW.Menu.Config.players.showName;
			global::Unturned_IMW.AntiSpy.wasPlayerEspSkeleton = global::Unturned_IMW.Menu.Config.players.showSkeleton;
			global::Unturned_IMW.AntiSpy.wasZombieEsp3D = global::Unturned_IMW.Menu.Config.zombies.show3DBox;
			global::Unturned_IMW.AntiSpy.wasZombieEspGlow = global::Unturned_IMW.Menu.Config.zombies.glowEnabled;
			global::Unturned_IMW.AntiSpy.wasZombieEspChams = global::Unturned_IMW.Menu.Config.zombies.chamsEnabled;
			global::Unturned_IMW.AntiSpy.wasZombieEspLine = global::Unturned_IMW.Menu.Config.zombies.lineToTarget;
			global::Unturned_IMW.AntiSpy.wasZombieEspText = global::Unturned_IMW.Menu.Config.zombies.showName;
			global::Unturned_IMW.AntiSpy.wasZombieEspSkeleton = global::Unturned_IMW.Menu.Config.zombies.showSkeleton;
			global::Unturned_IMW.AntiSpy.wasFriendEspEnabled = global::Unturned_IMW.Menu.Config.friends.enabled;
			global::Unturned_IMW.AntiSpy.wasFriendEsp3D = global::Unturned_IMW.Menu.Config.friends.show3DBox;
			global::Unturned_IMW.AntiSpy.wasFriendEspGlow = global::Unturned_IMW.Menu.Config.friends.glowEnabled;
			global::Unturned_IMW.AntiSpy.wasFriendEspChams = global::Unturned_IMW.Menu.Config.friends.chamsEnabled;
			global::Unturned_IMW.AntiSpy.wasFriendEspLine = global::Unturned_IMW.Menu.Config.friends.lineToTarget;
			global::Unturned_IMW.AntiSpy.wasFriendEspText = global::Unturned_IMW.Menu.Config.friends.showName;
			global::Unturned_IMW.AntiSpy.wasFriendEspSkeleton = global::Unturned_IMW.Menu.Config.friends.showSkeleton;
			global::Unturned_IMW.AntiSpy.wasItemEspGlow = global::Unturned_IMW.Menu.Config.items.glowEnabled;
			global::Unturned_IMW.AntiSpy.wasItemEspLine = global::Unturned_IMW.Menu.Config.items.lineToTarget;
			global::Unturned_IMW.AntiSpy.wasItemEspText = global::Unturned_IMW.Menu.Config.items.showName;
			global::Unturned_IMW.AntiSpy.wasVehicleEspLine = global::Unturned_IMW.Menu.Config.vehicles.lineToTarget;
			global::Unturned_IMW.AntiSpy.wasVehicleEspText = global::Unturned_IMW.Menu.Config.vehicles.showName;
			global::Unturned_IMW.AntiSpy.wasStructureEspLine = global::Unturned_IMW.Menu.Config.structures.lineToTarget;
			global::Unturned_IMW.AntiSpy.wasStructureEspText = global::Unturned_IMW.Menu.Config.structures.showName;
			global::Unturned_IMW.AntiSpy.wasStructureEsp3DBox = global::Unturned_IMW.Menu.Config.structures.show3DBox;
			global::Unturned_IMW.AntiSpy.wasAimbotEnabled = global::Unturned_IMW.Menu.Config.aimbot.enabled;
			global::Unturned_IMW.AntiSpy.wasNoRecoil = global::Unturned_IMW.WeaponOptions.NoRecoil;
			global::Unturned_IMW.AntiSpy.wasNoSpread = global::Unturned_IMW.WeaponOptions.NoSpread;
			global::Unturned_IMW.AntiSpy.wasNoSway = global::Unturned_IMW.WeaponOptions.NoSway;
			global::Unturned_IMW.AntiSpy.wasNoDrop = global::Unturned_IMW.WeaponOptions.NoDrop;
			global::Unturned_IMW.AntiSpy.wasAutoReload = global::Unturned_IMW.WeaponOptions.AutoReload;
			global::Unturned_IMW.AntiSpy.wasTriggerbot = global::Unturned_IMW.WeaponOptions.Triggerbot;
			global::Unturned_IMW.AntiSpy.wasVehicleFly = global::Unturned_IMW.MiscOptions.VehicleFly;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000041E8 File Offset: 0x000023E8
		private static void DisableAllVisuals()
		{
			global::Unturned_IMW.Menu.showMenu = false;
			global::Unturned_IMW.Menu.Config.players.enabled = false;
			global::Unturned_IMW.Menu.Config.zombies.enabled = false;
			global::Unturned_IMW.Menu.Config.items.enabled = false;
			global::Unturned_IMW.Menu.Config.vehicles.enabled = false;
			global::Unturned_IMW.Menu.Config.structures.enabled = false;
			global::Unturned_IMW.Menu.Config.players.show3DBox = false;
			global::Unturned_IMW.Menu.Config.players.glowEnabled = false;
			global::Unturned_IMW.Menu.Config.players.chamsEnabled = false;
			global::Unturned_IMW.Menu.Config.players.lineToTarget = false;
			global::Unturned_IMW.Menu.Config.players.showName = false;
			global::Unturned_IMW.Menu.Config.players.showSkeleton = false;
			global::Unturned_IMW.Menu.Config.zombies.show3DBox = false;
			global::Unturned_IMW.Menu.Config.zombies.glowEnabled = false;
			global::Unturned_IMW.Menu.Config.zombies.chamsEnabled = false;
			global::Unturned_IMW.Menu.Config.zombies.lineToTarget = false;
			global::Unturned_IMW.Menu.Config.zombies.showName = false;
			global::Unturned_IMW.Menu.Config.zombies.showSkeleton = false;
			global::Unturned_IMW.Menu.Config.friends.enabled = false;
			global::Unturned_IMW.Menu.Config.friends.show3DBox = false;
			global::Unturned_IMW.Menu.Config.friends.glowEnabled = false;
			global::Unturned_IMW.Menu.Config.friends.chamsEnabled = false;
			global::Unturned_IMW.Menu.Config.friends.lineToTarget = false;
			global::Unturned_IMW.Menu.Config.friends.showName = false;
			global::Unturned_IMW.Menu.Config.friends.showSkeleton = false;
			global::Unturned_IMW.Menu.Config.items.glowEnabled = false;
			global::Unturned_IMW.Menu.Config.items.lineToTarget = false;
			global::Unturned_IMW.Menu.Config.items.showName = false;
			global::Unturned_IMW.Menu.Config.vehicles.lineToTarget = false;
			global::Unturned_IMW.Menu.Config.vehicles.showName = false;
			global::Unturned_IMW.Menu.Config.structures.lineToTarget = false;
			global::Unturned_IMW.Menu.Config.structures.showName = false;
			global::Unturned_IMW.Menu.Config.structures.show3DBox = false;
			global::Unturned_IMW.Menu.Config.aimbot.enabled = false;
			global::Unturned_IMW.WeaponOptions.NoRecoil = false;
			global::Unturned_IMW.WeaponOptions.NoSpread = false;
			global::Unturned_IMW.WeaponOptions.NoSway = false;
			global::Unturned_IMW.WeaponOptions.NoDrop = false;
			global::Unturned_IMW.WeaponOptions.AutoReload = false;
			global::Unturned_IMW.WeaponOptions.Triggerbot = false;
			global::Unturned_IMW.MiscOptions.VehicleFly = false;
			if (global::SDG.Unturned.Player.LocalPlayer != null)
			{
				try
				{
					global::SDG.Unturned.Player.LocalPlayer.movement.pluginGravityMultiplier = 1f;
					global::SDG.Unturned.PlayerEquipment equipment = global::SDG.Unturned.Player.LocalPlayer.equipment;
					global::SDG.Unturned.ItemCloudAsset itemCloudAsset = ((equipment != null) ? equipment.asset : null) as global::SDG.Unturned.ItemCloudAsset;
					if (itemCloudAsset != null)
					{
						global::SDG.Unturned.Player.LocalPlayer.movement.itemGravityMultiplier = itemCloudAsset.gravity;
					}
					else
					{
						global::SDG.Unturned.Player.LocalPlayer.movement.itemGravityMultiplier = 1f;
					}
				}
				catch
				{
				}
			}
			if (global::SDG.Unturned.Player.LocalPlayer != null)
			{
				try
				{
					global::SDG.Unturned.PlayerMovement movement = global::SDG.Unturned.Player.LocalPlayer.movement;
					global::SDG.Unturned.InteractableVehicle interactableVehicle = (movement != null) ? movement.getVehicle() : null;
					if (interactableVehicle != null)
					{
						global::UnityEngine.Rigidbody component = interactableVehicle.GetComponent<global::UnityEngine.Rigidbody>();
						if (component != null)
						{
							component.useGravity = true;
							component.isKinematic = false;
						}
					}
				}
				catch
				{
				}
			}
			global::Unturned_IMW.AntiSpy.RemoveAllGlowComponents();
			global::Unturned_IMW.AntiSpy.RemoveAllChamsComponents();
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000451C File Offset: 0x0000271C
		private static void RemoveAllGlowComponents()
		{
			try
			{
				if (global::SDG.Unturned.Provider.clients != null)
				{
					foreach (global::SDG.Unturned.SteamPlayer steamPlayer in global::SDG.Unturned.Provider.clients.ToArray())
					{
						if (steamPlayer != null && steamPlayer.player != null && steamPlayer.player.gameObject != null)
						{
							global::Unturned_IMW.ESP.RemoveGlow(steamPlayer.player.gameObject);
						}
					}
				}
				foreach (global::SDG.Unturned.Zombie zombie in global::UnityEngine.Object.FindObjectsOfType<global::SDG.Unturned.Zombie>())
				{
					if (zombie != null && zombie.gameObject != null)
					{
						global::Unturned_IMW.ESP.RemoveGlow(zombie.gameObject);
					}
				}
				foreach (global::SDG.Unturned.InteractableItem interactableItem in global::UnityEngine.Object.FindObjectsOfType<global::SDG.Unturned.InteractableItem>())
				{
					if (interactableItem != null && interactableItem.gameObject != null)
					{
						global::Unturned_IMW.ESP.RemoveGlow(interactableItem.gameObject);
					}
				}
				foreach (global::SDG.Unturned.InteractableVehicle interactableVehicle in global::UnityEngine.Object.FindObjectsOfType<global::SDG.Unturned.InteractableVehicle>())
				{
					if (interactableVehicle != null && interactableVehicle.gameObject != null)
					{
						global::Unturned_IMW.ESP.RemoveGlow(interactableVehicle.gameObject);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00004664 File Offset: 0x00002864
		private static void RemoveAllChamsComponents()
		{
			try
			{
				if (global::SDG.Unturned.Provider.clients != null)
				{
					foreach (global::SDG.Unturned.SteamPlayer steamPlayer in global::SDG.Unturned.Provider.clients.ToArray())
					{
						if (steamPlayer != null && steamPlayer.player != null && steamPlayer.player.gameObject != null)
						{
							global::Unturned_IMW.ESP.RemoveChams(steamPlayer.player.gameObject);
						}
					}
				}
				foreach (global::SDG.Unturned.Zombie zombie in global::UnityEngine.Object.FindObjectsOfType<global::SDG.Unturned.Zombie>())
				{
					if (zombie != null && zombie.gameObject != null)
					{
						global::Unturned_IMW.ESP.RemoveChams(zombie.gameObject);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000471C File Offset: 0x0000291C
		private static void EnableAllVisuals()
		{
			global::Unturned_IMW.Menu.showMenu = global::Unturned_IMW.AntiSpy.wasMenuVisible;
			global::Unturned_IMW.Menu.Config.players.show3DBox = global::Unturned_IMW.AntiSpy.wasPlayerEsp3D;
			global::Unturned_IMW.Menu.Config.players.glowEnabled = global::Unturned_IMW.AntiSpy.wasPlayerEspGlow;
			global::Unturned_IMW.Menu.Config.players.chamsEnabled = global::Unturned_IMW.AntiSpy.wasPlayerEspChams;
			global::Unturned_IMW.Menu.Config.players.lineToTarget = global::Unturned_IMW.AntiSpy.wasPlayerEspLine;
			global::Unturned_IMW.Menu.Config.players.showName = global::Unturned_IMW.AntiSpy.wasPlayerEspText;
			global::Unturned_IMW.Menu.Config.players.showSkeleton = global::Unturned_IMW.AntiSpy.wasPlayerEspSkeleton;
			global::Unturned_IMW.Menu.Config.players.enabled = global::Unturned_IMW.AntiSpy.wasPlayerEspEnabled;
			global::Unturned_IMW.Menu.Config.zombies.show3DBox = global::Unturned_IMW.AntiSpy.wasZombieEsp3D;
			global::Unturned_IMW.Menu.Config.zombies.glowEnabled = global::Unturned_IMW.AntiSpy.wasZombieEspGlow;
			global::Unturned_IMW.Menu.Config.zombies.chamsEnabled = global::Unturned_IMW.AntiSpy.wasZombieEspChams;
			global::Unturned_IMW.Menu.Config.zombies.lineToTarget = global::Unturned_IMW.AntiSpy.wasZombieEspLine;
			global::Unturned_IMW.Menu.Config.zombies.showName = global::Unturned_IMW.AntiSpy.wasZombieEspText;
			global::Unturned_IMW.Menu.Config.zombies.showSkeleton = global::Unturned_IMW.AntiSpy.wasZombieEspSkeleton;
			global::Unturned_IMW.Menu.Config.zombies.enabled = global::Unturned_IMW.AntiSpy.wasZombieEspEnabled;
			global::Unturned_IMW.Menu.Config.friends.enabled = global::Unturned_IMW.AntiSpy.wasFriendEspEnabled;
			global::Unturned_IMW.Menu.Config.friends.show3DBox = global::Unturned_IMW.AntiSpy.wasFriendEsp3D;
			global::Unturned_IMW.Menu.Config.friends.glowEnabled = global::Unturned_IMW.AntiSpy.wasFriendEspGlow;
			global::Unturned_IMW.Menu.Config.friends.chamsEnabled = global::Unturned_IMW.AntiSpy.wasFriendEspChams;
			global::Unturned_IMW.Menu.Config.friends.lineToTarget = global::Unturned_IMW.AntiSpy.wasFriendEspLine;
			global::Unturned_IMW.Menu.Config.friends.showName = global::Unturned_IMW.AntiSpy.wasFriendEspText;
			global::Unturned_IMW.Menu.Config.friends.showSkeleton = global::Unturned_IMW.AntiSpy.wasFriendEspSkeleton;
			global::Unturned_IMW.Menu.Config.items.glowEnabled = global::Unturned_IMW.AntiSpy.wasItemEspGlow;
			global::Unturned_IMW.Menu.Config.items.lineToTarget = global::Unturned_IMW.AntiSpy.wasItemEspLine;
			global::Unturned_IMW.Menu.Config.items.showName = global::Unturned_IMW.AntiSpy.wasItemEspText;
			global::Unturned_IMW.Menu.Config.items.enabled = global::Unturned_IMW.AntiSpy.wasItemEspEnabled;
			global::Unturned_IMW.Menu.Config.vehicles.lineToTarget = global::Unturned_IMW.AntiSpy.wasVehicleEspLine;
			global::Unturned_IMW.Menu.Config.vehicles.showName = global::Unturned_IMW.AntiSpy.wasVehicleEspText;
			global::Unturned_IMW.Menu.Config.vehicles.enabled = global::Unturned_IMW.AntiSpy.wasVehicleEspEnabled;
			global::Unturned_IMW.Menu.Config.structures.lineToTarget = global::Unturned_IMW.AntiSpy.wasStructureEspLine;
			global::Unturned_IMW.Menu.Config.structures.showName = global::Unturned_IMW.AntiSpy.wasStructureEspText;
			global::Unturned_IMW.Menu.Config.structures.show3DBox = global::Unturned_IMW.AntiSpy.wasStructureEsp3DBox;
			global::Unturned_IMW.Menu.Config.structures.enabled = global::Unturned_IMW.AntiSpy.wasStructureEspEnabled;
			global::Unturned_IMW.Menu.Config.aimbot.enabled = global::Unturned_IMW.AntiSpy.wasAimbotEnabled;
			global::Unturned_IMW.WeaponOptions.NoRecoil = global::Unturned_IMW.AntiSpy.wasNoRecoil;
			global::Unturned_IMW.WeaponOptions.NoSpread = global::Unturned_IMW.AntiSpy.wasNoSpread;
			global::Unturned_IMW.WeaponOptions.NoSway = global::Unturned_IMW.AntiSpy.wasNoSway;
			global::Unturned_IMW.WeaponOptions.NoDrop = global::Unturned_IMW.AntiSpy.wasNoDrop;
			global::Unturned_IMW.WeaponOptions.AutoReload = global::Unturned_IMW.AntiSpy.wasAutoReload;
			global::Unturned_IMW.WeaponOptions.Triggerbot = global::Unturned_IMW.AntiSpy.wasTriggerbot;
			global::Unturned_IMW.MiscOptions.VehicleFly = global::Unturned_IMW.AntiSpy.wasVehicleFly;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00004A0D File Offset: 0x00002C0D
		public AntiSpy()
		{
		}

		// Token: 0x0400001E RID: 30
		private static float lastSpy;

		// Token: 0x0400001F RID: 31
		private static bool isSpying;

		// Token: 0x04000020 RID: 32
		private static bool showSpyAlert;

		// Token: 0x04000021 RID: 33
		private static float spyAlertEndTime;

		// Token: 0x04000022 RID: 34
		private static global::Unturned_IMW.AntiSpy instance;

		// Token: 0x04000023 RID: 35
		private static bool wasMenuVisible;

		// Token: 0x04000024 RID: 36
		private static bool wasPlayerEspEnabled;

		// Token: 0x04000025 RID: 37
		private static bool wasZombieEspEnabled;

		// Token: 0x04000026 RID: 38
		private static bool wasItemEspEnabled;

		// Token: 0x04000027 RID: 39
		private static bool wasVehicleEspEnabled;

		// Token: 0x04000028 RID: 40
		private static bool wasStructureEspEnabled;

		// Token: 0x04000029 RID: 41
		private static bool wasPlayerEsp3D;

		// Token: 0x0400002A RID: 42
		private static bool wasPlayerEspGlow;

		// Token: 0x0400002B RID: 43
		private static bool wasPlayerEspChams;

		// Token: 0x0400002C RID: 44
		private static bool wasPlayerEspLine;

		// Token: 0x0400002D RID: 45
		private static bool wasPlayerEspText;

		// Token: 0x0400002E RID: 46
		private static bool wasPlayerEspSkeleton;

		// Token: 0x0400002F RID: 47
		private static bool wasZombieEsp3D;

		// Token: 0x04000030 RID: 48
		private static bool wasZombieEspGlow;

		// Token: 0x04000031 RID: 49
		private static bool wasZombieEspChams;

		// Token: 0x04000032 RID: 50
		private static bool wasZombieEspLine;

		// Token: 0x04000033 RID: 51
		private static bool wasZombieEspText;

		// Token: 0x04000034 RID: 52
		private static bool wasZombieEspSkeleton;

		// Token: 0x04000035 RID: 53
		private static bool wasFriendEspEnabled;

		// Token: 0x04000036 RID: 54
		private static bool wasFriendEsp3D;

		// Token: 0x04000037 RID: 55
		private static bool wasFriendEspGlow;

		// Token: 0x04000038 RID: 56
		private static bool wasFriendEspChams;

		// Token: 0x04000039 RID: 57
		private static bool wasFriendEspLine;

		// Token: 0x0400003A RID: 58
		private static bool wasFriendEspText;

		// Token: 0x0400003B RID: 59
		private static bool wasFriendEspSkeleton;

		// Token: 0x0400003C RID: 60
		private static bool wasItemEspGlow;

		// Token: 0x0400003D RID: 61
		private static bool wasItemEspLine;

		// Token: 0x0400003E RID: 62
		private static bool wasItemEspText;

		// Token: 0x0400003F RID: 63
		private static bool wasVehicleEspLine;

		// Token: 0x04000040 RID: 64
		private static bool wasVehicleEspText;

		// Token: 0x04000041 RID: 65
		private static bool wasStructureEspLine;

		// Token: 0x04000042 RID: 66
		private static bool wasStructureEspText;

		// Token: 0x04000043 RID: 67
		private static bool wasStructureEsp3DBox;

		// Token: 0x04000044 RID: 68
		private static bool wasAimbotEnabled;

		// Token: 0x04000045 RID: 69
		private static bool wasNoRecoil;

		// Token: 0x04000046 RID: 70
		private static bool wasNoSpread;

		// Token: 0x04000047 RID: 71
		private static bool wasNoSway;

		// Token: 0x04000048 RID: 72
		private static bool wasNoDrop;

		// Token: 0x04000049 RID: 73
		private static bool wasAutoReload;

		// Token: 0x0400004A RID: 74
		private static bool wasTriggerbot;

		// Token: 0x0400004B RID: 75
		private static bool wasVehicleFly;

		// Token: 0x0400004C RID: 76
		private static global::SDG.Unturned.ServerInstanceMethod SendScreenshotRelay;

		// Token: 0x0200002F RID: 47
		[global::System.Runtime.CompilerServices.CompilerGenerated]
		private sealed class <>c__DisplayClass52_0
		{
			// Token: 0x06000156 RID: 342 RVA: 0x000157A9 File Offset: 0x000139A9
			public <>c__DisplayClass52_0()
			{
			}

			// Token: 0x06000157 RID: 343 RVA: 0x000157B4 File Offset: 0x000139B4
			internal void <TakeScreenshot>b__0(global::SDG.NetPak.NetPakWriter writer)
			{
				ushort num = (ushort)this.data.Length;
				global::SDG.NetPak.SystemNetPakWriterEx.WriteUInt16(writer, num);
				writer.WriteBytes(this.data, (int)num);
			}

			// Token: 0x06000158 RID: 344 RVA: 0x000157E4 File Offset: 0x000139E4
			internal void <TakeScreenshot>b__1(global::SDG.NetPak.NetPakWriter writer)
			{
				ushort num = (ushort)this.data.Length;
				global::SDG.NetPak.SystemNetPakWriterEx.WriteUInt16(writer, num);
				writer.WriteBytes(this.data, (int)num);
			}

			// Token: 0x040001C2 RID: 450
			public byte[] data;
		}

		// Token: 0x02000030 RID: 48
		[global::System.Runtime.CompilerServices.CompilerGenerated]
		private sealed class <ShowSpyAlert>d__53 : global::System.Collections.Generic.IEnumerator<object>, global::System.IDisposable, global::System.Collections.IEnumerator
		{
			// Token: 0x06000159 RID: 345 RVA: 0x00015811 File Offset: 0x00013A11
			[global::System.Diagnostics.DebuggerHidden]
			public <ShowSpyAlert>d__53(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			// Token: 0x0600015A RID: 346 RVA: 0x00015820 File Offset: 0x00013A20
			[global::System.Diagnostics.DebuggerHidden]
			void global::System.IDisposable.Dispose()
			{
				this.<>1__state = -2;
			}

			// Token: 0x0600015B RID: 347 RVA: 0x0001582C File Offset: 0x00013A2C
			bool global::System.Collections.IEnumerator.MoveNext()
			{
				switch (this.<>1__state)
				{
				case 0:
					this.<>1__state = -1;
					if (global::Unturned_IMW.AntiSpy.showSpyAlert && global::UnityEngine.Time.realtimeSinceStartup < global::Unturned_IMW.AntiSpy.spyAlertEndTime)
					{
						global::Unturned_IMW.AntiSpy.spyAlertEndTime = global::UnityEngine.Time.realtimeSinceStartup + 5f;
						return false;
					}
					this.<>2__current = new global::UnityEngine.WaitForSeconds(0.1f);
					this.<>1__state = 1;
					return true;
				case 1:
					this.<>1__state = -1;
					global::Unturned_IMW.AntiSpy.showSpyAlert = true;
					global::Unturned_IMW.AntiSpy.spyAlertEndTime = global::UnityEngine.Time.realtimeSinceStartup + 5f;
					this.<>2__current = new global::UnityEngine.WaitForSeconds(5f);
					this.<>1__state = 2;
					return true;
				case 2:
					this.<>1__state = -1;
					global::Unturned_IMW.AntiSpy.showSpyAlert = false;
					return false;
				default:
					return false;
				}
			}

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x0600015C RID: 348 RVA: 0x000158DD File Offset: 0x00013ADD
			object global::System.Collections.Generic.IEnumerator<object>.Current
			{
				[global::System.Diagnostics.DebuggerHidden]
				get
				{
					return this.<>2__current;
				}
			}

			// Token: 0x0600015D RID: 349 RVA: 0x000158E5 File Offset: 0x00013AE5
			[global::System.Diagnostics.DebuggerHidden]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x0600015E RID: 350 RVA: 0x000158EC File Offset: 0x00013AEC
			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHidden]
				get
				{
					return this.<>2__current;
				}
			}

			// Token: 0x040001C3 RID: 451
			private int <>1__state;

			// Token: 0x040001C4 RID: 452
			private object <>2__current;
		}

		// Token: 0x02000031 RID: 49
		[global::System.Runtime.CompilerServices.CompilerGenerated]
		private sealed class <TakeScreenshot>d__52 : global::System.Collections.Generic.IEnumerator<object>, global::System.IDisposable, global::System.Collections.IEnumerator
		{
			// Token: 0x0600015F RID: 351 RVA: 0x000158F4 File Offset: 0x00013AF4
			[global::System.Diagnostics.DebuggerHidden]
			public <TakeScreenshot>d__52(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			// Token: 0x06000160 RID: 352 RVA: 0x00015903 File Offset: 0x00013B03
			[global::System.Diagnostics.DebuggerHidden]
			void global::System.IDisposable.Dispose()
			{
				this.<>8__1 = null;
				this.<>1__state = -2;
			}

			// Token: 0x06000161 RID: 353 RVA: 0x00015914 File Offset: 0x00013B14
			bool global::System.Collections.IEnumerator.MoveNext()
			{
				switch (this.<>1__state)
				{
				case 0:
					this.<>1__state = -1;
					this.<>8__1 = new global::Unturned_IMW.AntiSpy.<>c__DisplayClass52_0();
					global::UnityEngine.Debug.Log("[ANTI-SPY] \ud83d\udee1️ TakeScreenshot called! AntiSpy activated!");
					if (global::UnityEngine.Time.realtimeSinceStartup - global::Unturned_IMW.AntiSpy.lastSpy < 0.5f || global::Unturned_IMW.AntiSpy.isSpying)
					{
						global::UnityEngine.Debug.LogWarning("[ANTI-SPY] Screenshot call ignored (spam protection)");
						return false;
					}
					global::Unturned_IMW.AntiSpy.isSpying = true;
					global::Unturned_IMW.AntiSpy.lastSpy = global::UnityEngine.Time.realtimeSinceStartup;
					global::UnityEngine.Debug.Log("[ANTI-SPY] Starting screenshot processing...");
					global::Unturned_IMW.AntiSpy.SaveAllVisualStates();
					if (global::Unturned_IMW.Menu.Config.misc.antiSpyPanicMode)
					{
						global::Unturned_IMW.AntiSpy.DisableAllVisuals();
					}
					else if (global::Unturned_IMW.Menu.Config.misc.antiSpy)
					{
						global::Unturned_IMW.AntiSpy.DisableAllVisuals();
					}
					this.<>2__current = new global::UnityEngine.WaitForFixedUpdate();
					this.<>1__state = 1;
					return true;
				case 1:
					this.<>1__state = -1;
					this.<>2__current = new global::UnityEngine.WaitForEndOfFrame();
					this.<>1__state = 2;
					return true;
				case 2:
					this.<>1__state = -1;
					this.<>2__current = new global::UnityEngine.WaitForEndOfFrame();
					this.<>1__state = 3;
					return true;
				case 3:
				{
					this.<>1__state = -1;
					global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(global::UnityEngine.Screen.width, global::UnityEngine.Screen.height, 3, false)
					{
						name = "Screenshot_Raw",
						hideFlags = 0x3D
					};
					texture2D.ReadPixels(new global::UnityEngine.Rect(0f, 0f, (float)global::UnityEngine.Screen.width, (float)global::UnityEngine.Screen.height), 0, 0, false);
					global::UnityEngine.Texture2D texture2D2 = new global::UnityEngine.Texture2D(0x280, 0x1E0, 3, false)
					{
						name = "Screenshot_Final",
						hideFlags = 0x3D
					};
					global::UnityEngine.Color[] pixels = texture2D.GetPixels();
					global::UnityEngine.Color[] array = new global::UnityEngine.Color[texture2D2.width * texture2D2.height];
					float num = (float)texture2D.width / (float)texture2D2.width;
					float num2 = (float)texture2D.height / (float)texture2D2.height;
					for (int i = 0; i < texture2D2.height; i++)
					{
						int num3 = (int)((float)i * num2) * texture2D.width;
						int num4 = i * texture2D2.width;
						for (int j = 0; j < texture2D2.width; j++)
						{
							int num5 = (int)((float)j * num);
							array[num4 + j] = pixels[num3 + num5];
						}
					}
					texture2D2.SetPixels(array);
					texture2D2.Apply();
					this.<>8__1.data = global::UnityEngine.ImageConversion.EncodeToJPG(texture2D2, 0x21);
					global::UnityEngine.Object.Destroy(texture2D);
					global::UnityEngine.Object.Destroy(texture2D2);
					if (this.<>8__1.data.Length < 0x7530 && global::SDG.Unturned.Player.LocalPlayer != null)
					{
						try
						{
							if (global::Unturned_IMW.AntiSpy.SendScreenshotRelay != null)
							{
								global::Unturned_IMW.AntiSpy.SendScreenshotRelay.Invoke(global::SDG.Unturned.Player.LocalPlayer.GetNetId(), 0, new global::System.Action<global::SDG.NetPak.NetPakWriter>(this.<>8__1.<TakeScreenshot>b__0));
								global::UnityEngine.Debug.Log("[ANTI-SPY] ✅ Screenshot sent successfully via ServerInstanceMethod");
							}
							else
							{
								try
								{
									global::Unturned_IMW.AntiSpy.SendScreenshotRelay = global::SDG.Unturned.ServerInstanceMethod.Get(typeof(global::SDG.Unturned.Player), "ReceiveScreenshotRelay");
									if (global::Unturned_IMW.AntiSpy.SendScreenshotRelay != null)
									{
										global::Unturned_IMW.AntiSpy.SendScreenshotRelay.Invoke(global::SDG.Unturned.Player.LocalPlayer.GetNetId(), 0, new global::System.Action<global::SDG.NetPak.NetPakWriter>(this.<>8__1.<TakeScreenshot>b__1));
										global::UnityEngine.Debug.Log("[ANTI-SPY] ✅ Screenshot sent successfully via ServerInstanceMethod (fallback init)");
									}
									else
									{
										global::UnityEngine.Debug.LogError("[ANTI-SPY] ❌ ServerInstanceMethod is null even after fallback init");
									}
								}
								catch (global::System.Exception ex)
								{
									global::UnityEngine.Debug.LogError("[ANTI-SPY] ❌ Failed to send screenshot (fallback): " + ex.Message);
								}
							}
							goto IL_379;
						}
						catch (global::System.Exception ex2)
						{
							global::UnityEngine.Debug.LogError("[ANTI-SPY] ❌ Failed to send screenshot: " + ex2.Message + "\n" + ex2.StackTrace);
							goto IL_379;
						}
					}
					if (this.<>8__1.data.Length >= 0x7530)
					{
						global::UnityEngine.Debug.LogWarning(string.Format("[ANTI-SPY] Screenshot too large: {0} bytes (max 30000)", this.<>8__1.data.Length));
					}
					IL_379:
					this.<>2__current = new global::UnityEngine.WaitForFixedUpdate();
					this.<>1__state = 4;
					return true;
				}
				case 4:
					this.<>1__state = -1;
					this.<>2__current = new global::UnityEngine.WaitForEndOfFrame();
					this.<>1__state = 5;
					return true;
				case 5:
					this.<>1__state = -1;
					global::Unturned_IMW.AntiSpy.isSpying = false;
					if (global::Unturned_IMW.Menu.Config.misc.antiSpyPanicMode)
					{
						global::UnityEngine.Debug.Log("[ANTI-SPY] Panic mode active - all features remain disabled");
					}
					else if (global::Unturned_IMW.Menu.Config.misc.antiSpy)
					{
						global::Unturned_IMW.AntiSpy.EnableAllVisuals();
						if (global::Unturned_IMW.Menu.Config.misc.antiSpyAlert && global::Unturned_IMW.AntiSpy.instance != null)
						{
							global::Unturned_IMW.AntiSpy.instance.StartCoroutine(global::Unturned_IMW.AntiSpy.ShowSpyAlert());
						}
					}
					return false;
				default:
					return false;
				}
			}

			// Token: 0x1700000C RID: 12
			// (get) Token: 0x06000162 RID: 354 RVA: 0x00015D54 File Offset: 0x00013F54
			object global::System.Collections.Generic.IEnumerator<object>.Current
			{
				[global::System.Diagnostics.DebuggerHidden]
				get
				{
					return this.<>2__current;
				}
			}

			// Token: 0x06000163 RID: 355 RVA: 0x00015D5C File Offset: 0x00013F5C
			[global::System.Diagnostics.DebuggerHidden]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x06000164 RID: 356 RVA: 0x00015D63 File Offset: 0x00013F63
			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHidden]
				get
				{
					return this.<>2__current;
				}
			}

			// Token: 0x040001C5 RID: 453
			private int <>1__state;

			// Token: 0x040001C6 RID: 454
			private object <>2__current;

			// Token: 0x040001C7 RID: 455
			private global::Unturned_IMW.AntiSpy.<>c__DisplayClass52_0 <>8__1;
		}
	}
}
