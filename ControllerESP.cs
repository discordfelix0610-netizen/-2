using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using SDG.Unturned;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x02000025 RID: 37
	internal class ControllerESP : global::UnityEngine.MonoBehaviour
	{
		// Token: 0x060000FE RID: 254 RVA: 0x0000FD7D File Offset: 0x0000DF7D
		private void Start()
		{
			base.StartCoroutine(this.UpdateCacheOptimized());
			global::Unturned_IMW.ESPReflectionCache.Initialize();
			base.StartCoroutine(this.CleanupReflectionCache());
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000FD9E File Offset: 0x0000DF9E
		private global::System.Collections.IEnumerator CleanupReflectionCache()
		{
			return new global::Unturned_IMW.ControllerESP.<CleanupReflectionCache>d__29(0);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000FDA6 File Offset: 0x0000DFA6
		private global::System.Collections.IEnumerator UpdateCacheOptimized()
		{
			return new global::Unturned_IMW.ControllerESP.<UpdateCacheOptimized>d__30(0);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000FDB0 File Offset: 0x0000DFB0
		private static void UpdatePlayerCache()
		{
			try
			{
				if (global::SDG.Unturned.Provider.clients != null)
				{
					bool hasLocalQuests = global::SDG.Unturned.Player.LocalPlayer != null && global::SDG.Unturned.Player.LocalPlayer.quests != null;
					global::Unturned_IMW.ControllerESP.cachedPlayers = (from p in global::SDG.Unturned.Provider.clients
					where p != null && p.player != null && p.player != global::SDG.Unturned.Player.LocalPlayer && p.player.life != null && !p.player.life.isDead && (!hasLocalQuests || p.player.quests == null || !p.player.quests.isMemberOfSameGroupAs(global::SDG.Unturned.Player.LocalPlayer))
					select p).ToList<global::SDG.Unturned.SteamPlayer>();
				}
				else
				{
					global::Unturned_IMW.ControllerESP.cachedPlayers.Clear();
				}
			}
			catch
			{
				global::Unturned_IMW.ControllerESP.cachedPlayers.Clear();
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000FE3C File Offset: 0x0000E03C
		private static void UpdateZombieCache()
		{
			try
			{
				global::Unturned_IMW.ControllerESP.cachedZombies = (from z in global::UnityEngine.Object.FindObjectsOfType<global::SDG.Unturned.Zombie>()
				where z != null && !z.isDead
				select z).ToList<global::SDG.Unturned.Zombie>();
			}
			catch
			{
				global::Unturned_IMW.ControllerESP.cachedZombies.Clear();
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000FE9C File Offset: 0x0000E09C
		private static void UpdateItemCache()
		{
			try
			{
				global::Unturned_IMW.ControllerESP.cachedItems = (from i in global::UnityEngine.Object.FindObjectsOfType<global::SDG.Unturned.InteractableItem>()
				where i != null
				select i).ToList<global::SDG.Unturned.InteractableItem>();
			}
			catch
			{
				global::Unturned_IMW.ControllerESP.cachedItems.Clear();
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000FEFC File Offset: 0x0000E0FC
		private static void UpdateVehicleCache()
		{
			try
			{
				global::Unturned_IMW.ControllerESP.cachedVehicles = (from v in global::UnityEngine.Object.FindObjectsOfType<global::SDG.Unturned.InteractableVehicle>()
				where v != null
				select v).ToList<global::SDG.Unturned.InteractableVehicle>();
			}
			catch
			{
				global::Unturned_IMW.ControllerESP.cachedVehicles.Clear();
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000FF5C File Offset: 0x0000E15C
		private static void UpdateStructureCache()
		{
			try
			{
				global::Unturned_IMW.ControllerESP.cachedStructures = global::UnityEngine.GameObject.FindGameObjectsWithTag("Structure");
			}
			catch
			{
				global::Unturned_IMW.ControllerESP.cachedStructures = new global::UnityEngine.GameObject[0];
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000FF98 File Offset: 0x0000E198
		private static void UpdateFriendCache()
		{
			try
			{
				if (global::SDG.Unturned.Provider.clients != null && global::SDG.Unturned.Player.LocalPlayer != null && global::SDG.Unturned.Player.LocalPlayer.quests != null)
				{
					global::Unturned_IMW.ControllerESP.cachedFriends = (from p in global::SDG.Unturned.Provider.clients
					where p != null && p.player != null && p.player != global::SDG.Unturned.Player.LocalPlayer && p.player.life != null && !p.player.life.isDead && p.player.quests != null && p.player.quests.isMemberOfSameGroupAs(global::SDG.Unturned.Player.LocalPlayer)
					select p).ToList<global::SDG.Unturned.SteamPlayer>();
				}
				else
				{
					global::Unturned_IMW.ControllerESP.cachedFriends.Clear();
				}
			}
			catch
			{
				global::Unturned_IMW.ControllerESP.cachedFriends.Clear();
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0001002C File Offset: 0x0000E22C
		private void OnGUI()
		{
			if (!global::SDG.Unturned.Provider.isConnected || global::SDG.Unturned.Player.LocalPlayer == null)
			{
				return;
			}
			if (global::UnityEngine.Camera.main == null)
			{
				return;
			}
			if (global::Unturned_IMW.AntiSpy.IsSpying || global::Unturned_IMW.Menu.Config.misc.antiSpyPanicMode)
			{
				return;
			}
			global::Unturned_IMW.ESPTextOptimizer.ResetVisibleTextsCounter();
			global::Unturned_IMW.ControllerESP.DrawPlayerESP();
			global::Unturned_IMW.ControllerESP.DrawZombieESP();
			global::Unturned_IMW.ControllerESP.DrawItemESP();
			global::Unturned_IMW.ControllerESP.DrawVehicleESP();
			global::Unturned_IMW.ControllerESP.DrawStructureESP();
			global::Unturned_IMW.ControllerESP.DrawFriendESP();
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00010098 File Offset: 0x0000E298
		public static void DrawPlayerESP()
		{
			global::Unturned_IMW.ESPConfig players = global::Unturned_IMW.Menu.Config.players;
			if (!players.enabled && !players.show3DBox && !players.show2DBox && !players.glowEnabled && !players.chamsEnabled && !players.lineToTarget && !players.showName && !players.showSkeleton)
			{
				try
				{
					foreach (global::SDG.Unturned.SteamPlayer steamPlayer in global::Unturned_IMW.ControllerESP.cachedPlayers)
					{
						if (steamPlayer != null && steamPlayer.player != null && steamPlayer.player.gameObject != null)
						{
							global::Unturned_IMW.ESP.RemoveGlow(steamPlayer.player.gameObject);
							global::Unturned_IMW.ESP.RemoveChams(steamPlayer.player.gameObject);
						}
					}
				}
				catch
				{
				}
				return;
			}
			if (global::Unturned_IMW.ControllerESP.cachedPlayers == null || global::Unturned_IMW.ControllerESP.cachedPlayers.Count == 0)
			{
				return;
			}
			global::UnityEngine.Vector3 position = global::SDG.Unturned.Player.LocalPlayer.transform.position;
			float num = players.maxDistance * players.maxDistance;
			global::System.Collections.Generic.List<global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float>> list = new global::System.Collections.Generic.List<global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float>>();
			foreach (global::SDG.Unturned.SteamPlayer steamPlayer2 in global::Unturned_IMW.ControllerESP.cachedPlayers)
			{
				if (steamPlayer2 != null && !(steamPlayer2.player == null))
				{
					global::SDG.Unturned.Player player = steamPlayer2.player;
					if (!(player == global::SDG.Unturned.Player.LocalPlayer) && !(player.life == null) && !player.life.isDead && !(player.transform == null))
					{
						float sqrMagnitude = (position - player.transform.position).sqrMagnitude;
						if (sqrMagnitude > num)
						{
							if (player.gameObject != null)
							{
								global::Unturned_IMW.ESP.RemoveGlow(player.gameObject);
								global::Unturned_IMW.ESP.RemoveChams(player.gameObject);
							}
						}
						else
						{
							list.Add(new global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float>(steamPlayer2, player, sqrMagnitude));
						}
					}
				}
			}
			list.Sort(([global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"steamPlayer",
				"player",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float> a, [global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"steamPlayer",
				"player",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float> b) => a.Item3.CompareTo(b.Item3));
			foreach (global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float> valueTuple in list)
			{
				global::SDG.Unturned.SteamPlayer item = valueTuple.Item1;
				global::SDG.Unturned.Player item2 = valueTuple.Item2;
				float item3 = valueTuple.Item3;
				float distance = global::UnityEngine.Mathf.Sqrt(item3);
				global::UnityEngine.Camera main = global::UnityEngine.Camera.main;
				if (!(main == null))
				{
					global::UnityEngine.Vector3 vector = main.WorldToScreenPoint(item2.transform.position);
					if (vector.z > 0f)
					{
						vector.y = (float)global::UnityEngine.Screen.height - vector.y;
						if (players.lineToTarget && vector.x >= 0f && vector.x <= (float)global::UnityEngine.Screen.width && vector.y >= 0f && vector.y <= (float)global::UnityEngine.Screen.height)
						{
							global::UnityEngine.Vector2 pointB;
							pointB..ctor(vector.x, vector.y);
							global::UnityEngine.Vector2 pointA;
							if (players.lineType == 0)
							{
								pointA..ctor((float)(global::UnityEngine.Screen.width / 2), (float)global::UnityEngine.Screen.height);
							}
							else
							{
								pointA..ctor((float)(global::UnityEngine.Screen.width / 2), (float)(global::UnityEngine.Screen.height / 2));
							}
							global::Unturned_IMW.ESP.DrawSimpleLine(pointA, pointB, players.lineColor, 2f);
						}
						float num2 = 0f;
						float num3 = 0f;
						float num4 = 0f;
						bool flag = false;
						if (players.show2DBox)
						{
							flag = global::Unturned_IMW.Box2DComponent.Draw2DBoxForPlayer(item2, main, players.box2DColor, players.box2DOutlineColor, players.box2DTransparency, out num2, out num3, out num4);
						}
						if (!flag && (players.showName || players.showDistance || players.showHealth))
						{
							global::Unturned_IMW.Box2DComponent.Draw2DBoxForPlayer(item2, main, global::UnityEngine.Color.clear, global::UnityEngine.Color.clear, 0f, out num2, out num3, out num4);
							flag = (num2 > 0f && num3 > 0f);
						}
						string text = null;
						string text2 = null;
						int objectId = global::Unturned_IMW.ESPTextOptimizer.GetObjectId(item2);
						if (players.showDistance)
						{
							text = global::Unturned_IMW.ESPTextOptimizer.FormatDistance(distance, objectId);
						}
						if (players.showHealth && item2.life != null)
						{
							byte health = 0;
							byte maxHealth = 0;
							if (global::Unturned_IMW.ESPReflectionCache.GetPlayerHealth(item2, out health, out maxHealth))
							{
								text2 = global::Unturned_IMW.ESPTextOptimizer.FormatHealth(health, maxHealth, objectId);
							}
						}
						if (players.showDistance || players.showHealth)
						{
							string text3 = "";
							if (!string.IsNullOrEmpty(text2))
							{
								text3 = text2;
							}
							if (!string.IsNullOrEmpty(text))
							{
								if (!string.IsNullOrEmpty(text3))
								{
									text3 += " ";
								}
								text3 += text;
							}
							if (!string.IsNullOrEmpty(text3))
							{
								float num5 = flag ? (num2 - 15f) : (vector.y - 15f);
								global::Unturned_IMW.ESP.DrawLabelWithOutline(new global::UnityEngine.Vector2(vector.x, num5), text3, players.textColor, global::UnityEngine.Color.black, 0xA);
							}
						}
						if (players.showName)
						{
							string text4 = "[Player] " + item.playerID.characterName;
							float num6 = flag ? (num3 + 5f) : (vector.y + 5f);
							global::Unturned_IMW.ESP.DrawLabelWithOutline(new global::UnityEngine.Vector2(vector.x, num6), text4, players.textColor, global::UnityEngine.Color.black, 0xA);
						}
						if (players.show3DBox && item2.transform != null)
						{
							global::Unturned_IMW.ESP.Draw3DBox(global::Unturned_IMW.ControllerESP.CalculateDynamicBounds(item2.transform), players.boxColor, 2f);
						}
						if (players.showSkeleton)
						{
							global::Unturned_IMW.ESP.DrawBouds(item2, players.skeletonColor);
						}
						if (players.glowEnabled && players.enabled && item3 <= num)
						{
							global::Unturned_IMW.ESP.GlowPlayer(item2, players.glowColor);
						}
						else
						{
							global::Unturned_IMW.ESP.RemoveGlow(item2.gameObject);
						}
						if (!players.chamsEnabled)
						{
							global::Unturned_IMW.ESP.RemoveChams(item2.gameObject);
						}
						else if (players.enabled && item3 <= num && item2 != global::SDG.Unturned.Player.LocalPlayer)
						{
							global::Unturned_IMW.ESP.ApplyChams(item2.gameObject, players.chamsVisibleColor, players.chamsHiddenColor, players.chamsTransparency * 100f);
						}
						else
						{
							global::Unturned_IMW.ESP.RemoveChams(item2.gameObject);
						}
					}
				}
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00010730 File Offset: 0x0000E930
		public static void DrawZombieESP()
		{
			if (!global::Unturned_IMW.Menu.Config.zombies.enabled && !global::Unturned_IMW.Menu.Config.zombies.show3DBox && !global::Unturned_IMW.Menu.Config.zombies.show2DBox && !global::Unturned_IMW.Menu.Config.zombies.glowEnabled && !global::Unturned_IMW.Menu.Config.zombies.chamsEnabled && !global::Unturned_IMW.Menu.Config.zombies.lineToTarget && !global::Unturned_IMW.Menu.Config.zombies.showName && !global::Unturned_IMW.Menu.Config.zombies.showSkeleton)
			{
				try
				{
					foreach (global::SDG.Unturned.Zombie zombie in global::Unturned_IMW.ControllerESP.cachedZombies)
					{
						if (zombie != null && zombie.gameObject != null)
						{
							global::Unturned_IMW.ESP.RemoveGlow(zombie.gameObject);
							global::Unturned_IMW.ESP.RemoveChams(zombie.gameObject);
						}
					}
				}
				catch
				{
				}
				return;
			}
			if (global::Unturned_IMW.ControllerESP.cachedZombies == null || global::Unturned_IMW.ControllerESP.cachedZombies.Count == 0)
			{
				return;
			}
			global::UnityEngine.Vector3 position = global::SDG.Unturned.Player.LocalPlayer.transform.position;
			float num = global::Unturned_IMW.Menu.Config.zombies.maxDistance * global::Unturned_IMW.Menu.Config.zombies.maxDistance;
			global::System.Collections.Generic.List<global::System.ValueTuple<global::SDG.Unturned.Zombie, float>> list = new global::System.Collections.Generic.List<global::System.ValueTuple<global::SDG.Unturned.Zombie, float>>();
			foreach (global::SDG.Unturned.Zombie zombie2 in global::Unturned_IMW.ControllerESP.cachedZombies)
			{
				if (!(zombie2 == null) && !zombie2.isDead)
				{
					float sqrMagnitude = (position - zombie2.transform.position).sqrMagnitude;
					if (sqrMagnitude > num)
					{
						if (zombie2.gameObject != null)
						{
							global::Unturned_IMW.ESP.RemoveGlow(zombie2.gameObject);
							global::Unturned_IMW.ESP.RemoveChams(zombie2.gameObject);
						}
					}
					else
					{
						list.Add(new global::System.ValueTuple<global::SDG.Unturned.Zombie, float>(zombie2, sqrMagnitude));
					}
				}
			}
			list.Sort(([global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"zombie",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.Zombie, float> a, [global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"zombie",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.Zombie, float> b) => a.Item2.CompareTo(b.Item2));
			foreach (global::System.ValueTuple<global::SDG.Unturned.Zombie, float> valueTuple in list)
			{
				global::SDG.Unturned.Zombie item = valueTuple.Item1;
				float item2 = valueTuple.Item2;
				float distance = global::UnityEngine.Mathf.Sqrt(item2);
				global::UnityEngine.Camera main = global::UnityEngine.Camera.main;
				if (!(main == null))
				{
					global::UnityEngine.Vector3 vector = main.WorldToScreenPoint(item.transform.position);
					if (vector.z > 0f)
					{
						vector.y = (float)global::UnityEngine.Screen.height - vector.y;
						if (global::Unturned_IMW.Menu.Config.zombies.lineToTarget && vector.x >= 0f && vector.x <= (float)global::UnityEngine.Screen.width && vector.y >= 0f && vector.y <= (float)global::UnityEngine.Screen.height)
						{
							global::UnityEngine.Vector2 pointB;
							pointB..ctor(vector.x, vector.y);
							global::UnityEngine.Vector2 pointA;
							if (global::Unturned_IMW.Menu.Config.zombies.lineType == 0)
							{
								pointA..ctor((float)(global::UnityEngine.Screen.width / 2), (float)global::UnityEngine.Screen.height);
							}
							else
							{
								pointA..ctor((float)(global::UnityEngine.Screen.width / 2), (float)(global::UnityEngine.Screen.height / 2));
							}
							global::Unturned_IMW.ESP.DrawSimpleLine(pointA, pointB, global::Unturned_IMW.Menu.Config.zombies.lineColor, 2f);
						}
						float num2 = 0f;
						float num3 = 0f;
						float num4 = 0f;
						bool flag = false;
						if (global::Unturned_IMW.Menu.Config.zombies.show2DBox)
						{
							flag = global::Unturned_IMW.Box2DComponent.Draw2DBoxForZombie(item, main, global::Unturned_IMW.Menu.Config.zombies.box2DColor, global::Unturned_IMW.Menu.Config.zombies.box2DOutlineColor, global::Unturned_IMW.Menu.Config.zombies.box2DTransparency, out num2, out num3, out num4);
						}
						if (!flag && (global::Unturned_IMW.Menu.Config.zombies.showName || global::Unturned_IMW.Menu.Config.zombies.showDistance || global::Unturned_IMW.Menu.Config.zombies.showHealth))
						{
							global::Unturned_IMW.Box2DComponent.Draw2DBoxForZombie(item, main, global::UnityEngine.Color.clear, global::UnityEngine.Color.clear, 0f, out num2, out num3, out num4);
							flag = (num2 > 0f && num3 > 0f);
						}
						string text = null;
						string text2 = null;
						int objectId = global::Unturned_IMW.ESPTextOptimizer.GetObjectId(item);
						if (global::Unturned_IMW.Menu.Config.zombies.showDistance)
						{
							text = global::Unturned_IMW.ESPTextOptimizer.FormatDistance(distance, objectId);
						}
						if (global::Unturned_IMW.Menu.Config.zombies.showHealth)
						{
							ushort num5 = 0;
							ushort num6 = 0;
							if (global::Unturned_IMW.ESPReflectionCache.GetZombieHealth(item, out num5, out num6))
							{
								text2 = global::Unturned_IMW.ESPTextOptimizer.FormatHealth((byte)num5, (byte)num6, objectId);
							}
						}
						if (global::Unturned_IMW.Menu.Config.zombies.showDistance || global::Unturned_IMW.Menu.Config.zombies.showHealth)
						{
							string text3 = "";
							if (!string.IsNullOrEmpty(text2))
							{
								text3 = text2;
							}
							if (!string.IsNullOrEmpty(text))
							{
								if (!string.IsNullOrEmpty(text3))
								{
									text3 += " ";
								}
								text3 += text;
							}
							if (!string.IsNullOrEmpty(text3))
							{
								float num7 = flag ? (num2 - 15f) : (vector.y - 15f);
								global::Unturned_IMW.ESP.DrawLabelWithOutline(new global::UnityEngine.Vector2(vector.x, num7), text3, global::Unturned_IMW.Menu.Config.zombies.textColor, global::UnityEngine.Color.black, 0xA);
							}
						}
						if (global::Unturned_IMW.Menu.Config.zombies.showName)
						{
							string text4 = "[Zombie]";
							float num8 = flag ? (num3 + 5f) : (vector.y + 5f);
							global::Unturned_IMW.ESP.DrawLabelWithOutline(new global::UnityEngine.Vector2(vector.x, num8), text4, global::Unturned_IMW.Menu.Config.zombies.textColor, global::UnityEngine.Color.black, 0xA);
						}
						if (global::Unturned_IMW.Menu.Config.zombies.show3DBox && item.transform != null)
						{
							global::Unturned_IMW.ESP.Draw3DBox(global::Unturned_IMW.ControllerESP.CalculateDynamicBounds(item.transform), global::Unturned_IMW.Menu.Config.zombies.boxColor, 2f);
						}
						if (global::Unturned_IMW.Menu.Config.zombies.showSkeleton)
						{
							global::Unturned_IMW.ESP.DrawBouds(item, global::Unturned_IMW.Menu.Config.zombies.skeletonColor);
						}
						if (global::Unturned_IMW.Menu.Config.zombies.glowEnabled && global::Unturned_IMW.Menu.Config.zombies.enabled && item2 <= num)
						{
							global::Unturned_IMW.ESP.GlowZombie(item, global::Unturned_IMW.Menu.Config.zombies.glowColor);
						}
						else
						{
							global::Unturned_IMW.ESP.RemoveGlow(item.gameObject);
						}
						if (!global::Unturned_IMW.Menu.Config.zombies.chamsEnabled)
						{
							global::Unturned_IMW.ESP.RemoveChams(item.gameObject);
						}
						else if (global::Unturned_IMW.Menu.Config.zombies.enabled && item2 <= num)
						{
							global::Unturned_IMW.ESP.ApplyChams(item.gameObject, global::Unturned_IMW.Menu.Config.zombies.chamsVisibleColor, global::Unturned_IMW.Menu.Config.zombies.chamsHiddenColor, global::Unturned_IMW.Menu.Config.zombies.chamsTransparency * 100f);
						}
						else
						{
							global::Unturned_IMW.ESP.RemoveChams(item.gameObject);
						}
					}
				}
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00010E80 File Offset: 0x0000F080
		public static void DrawItemESP()
		{
			if (!global::Unturned_IMW.Menu.Config.items.enabled)
			{
				try
				{
					foreach (global::SDG.Unturned.InteractableItem interactableItem in global::Unturned_IMW.ControllerESP.cachedItems)
					{
						if (interactableItem != null && interactableItem.gameObject != null)
						{
							global::Unturned_IMW.ESP.RemoveGlow(interactableItem.gameObject);
						}
					}
				}
				catch
				{
				}
				return;
			}
			if (global::Unturned_IMW.ControllerESP.cachedItems == null || global::Unturned_IMW.ControllerESP.cachedItems.Count == 0)
			{
				return;
			}
			global::UnityEngine.Vector3 position = global::SDG.Unturned.Player.LocalPlayer.transform.position;
			float num = global::Unturned_IMW.Menu.Config.items.maxDistance * global::Unturned_IMW.Menu.Config.items.maxDistance;
			global::System.Collections.Generic.List<global::System.ValueTuple<global::SDG.Unturned.InteractableItem, float>> list = new global::System.Collections.Generic.List<global::System.ValueTuple<global::SDG.Unturned.InteractableItem, float>>();
			foreach (global::SDG.Unturned.InteractableItem interactableItem2 in global::Unturned_IMW.ControllerESP.cachedItems)
			{
				if (!(interactableItem2 == null))
				{
					float sqrMagnitude = (position - interactableItem2.transform.position).sqrMagnitude;
					if (sqrMagnitude > num)
					{
						if (interactableItem2.gameObject != null)
						{
							global::Unturned_IMW.ESP.RemoveGlow(interactableItem2.gameObject);
						}
					}
					else
					{
						list.Add(new global::System.ValueTuple<global::SDG.Unturned.InteractableItem, float>(interactableItem2, sqrMagnitude));
					}
				}
			}
			list.Sort(([global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"item",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.InteractableItem, float> a, [global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"item",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.InteractableItem, float> b) => a.Item2.CompareTo(b.Item2));
			foreach (global::System.ValueTuple<global::SDG.Unturned.InteractableItem, float> valueTuple in list)
			{
				global::SDG.Unturned.InteractableItem item = valueTuple.Item1;
				float item2 = valueTuple.Item2;
				global::Unturned_IMW.MenuConfig.ItemCategoryFilter itemCategoryFilter = global::Unturned_IMW.ControllerESP.GetItemCategoryFilter(item.asset);
				if (itemCategoryFilter != null && !itemCategoryFilter.enabled)
				{
					global::Unturned_IMW.ESP.RemoveGlow(item.gameObject);
				}
				else
				{
					bool flag = itemCategoryFilter != null && itemCategoryFilter.showGlow;
					bool flag2 = itemCategoryFilter != null && itemCategoryFilter.showLine;
					bool flag3 = itemCategoryFilter != null && itemCategoryFilter.showText;
					global::UnityEngine.Color color = (itemCategoryFilter != null) ? itemCategoryFilter.glowColor : global::Unturned_IMW.Menu.Config.items.glowColor;
					global::UnityEngine.Color color2 = (itemCategoryFilter != null) ? itemCategoryFilter.lineColor : global::Unturned_IMW.Menu.Config.items.lineColor;
					global::UnityEngine.Color textColor = (itemCategoryFilter != null) ? itemCategoryFilter.textColor : global::Unturned_IMW.Menu.Config.items.textColor;
					if (flag)
					{
						global::Unturned_IMW.ESP.GlowItem(item, color);
					}
					else
					{
						global::Unturned_IMW.ESP.RemoveGlow(item.gameObject);
					}
					float distance = global::UnityEngine.Mathf.Sqrt(item2);
					global::UnityEngine.Camera main = global::UnityEngine.Camera.main;
					if (!(main == null))
					{
						global::UnityEngine.Vector3 vector = main.WorldToScreenPoint(item.transform.position);
						if (vector.z > 0f)
						{
							vector.y = (float)global::UnityEngine.Screen.height - vector.y;
							if (flag2 && vector.x >= 0f && vector.x <= (float)global::UnityEngine.Screen.width && vector.y >= 0f && vector.y <= (float)global::UnityEngine.Screen.height)
							{
								global::UnityEngine.Vector2 pointB;
								pointB..ctor(vector.x, vector.y);
								global::UnityEngine.Vector2 pointA;
								if (global::Unturned_IMW.Menu.Config.items.lineType == 0)
								{
									pointA..ctor((float)(global::UnityEngine.Screen.width / 2), (float)global::UnityEngine.Screen.height);
								}
								else
								{
									pointA..ctor((float)(global::UnityEngine.Screen.width / 2), (float)(global::UnityEngine.Screen.height / 2));
								}
								global::Unturned_IMW.ESP.DrawSimpleLine(pointA, pointB, color2, 2f);
							}
							if (flag3)
							{
								string name = null;
								string distance2 = null;
								int objectId = global::Unturned_IMW.ESPTextOptimizer.GetObjectId(item);
								if (itemCategoryFilter != null && itemCategoryFilter.showText)
								{
									global::SDG.Unturned.ItemAsset asset = item.asset;
									string str = ((asset != null) ? asset.itemName : null) ?? "Item";
									name = "[Item] " + str;
								}
								if (itemCategoryFilter != null && itemCategoryFilter.showText)
								{
									distance2 = global::Unturned_IMW.ESPTextOptimizer.FormatDistance(distance, objectId);
								}
								string text = global::Unturned_IMW.ESPTextOptimizer.BuildESPText(name, distance2, null, null);
								if (!string.IsNullOrEmpty(text))
								{
									global::Unturned_IMW.ESP.DrawLabelWithOutline(new global::UnityEngine.Vector2(vector.x, vector.y - 30f), text, textColor, global::UnityEngine.Color.black, 0xC);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00011308 File Offset: 0x0000F508
		private static global::UnityEngine.Bounds CalculateDynamicBounds(global::UnityEngine.Transform targetTransform)
		{
			if (targetTransform == null)
			{
				return new global::UnityEngine.Bounds(global::UnityEngine.Vector3.zero, global::UnityEngine.Vector3.one);
			}
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> objectPoints = global::Unturned_IMW.Box2DComponent.GetObjectPoints(targetTransform);
			if (objectPoints.Count != 0)
			{
				global::UnityEngine.Vector3 vector = objectPoints[0];
				global::UnityEngine.Vector3 vector2 = objectPoints[0];
				foreach (global::UnityEngine.Vector3 vector3 in objectPoints)
				{
					if (vector3.x < vector.x)
					{
						vector.x = vector3.x;
					}
					if (vector3.y < vector.y)
					{
						vector.y = vector3.y;
					}
					if (vector3.z < vector.z)
					{
						vector.z = vector3.z;
					}
					if (vector3.x > vector2.x)
					{
						vector2.x = vector3.x;
					}
					if (vector3.y > vector2.y)
					{
						vector2.y = vector3.y;
					}
					if (vector3.z > vector2.z)
					{
						vector2.z = vector3.z;
					}
				}
				global::UnityEngine.Vector3 vector4 = (vector + vector2) / 2f;
				global::UnityEngine.Vector3 vector5 = vector2 - vector;
				vector5 += global::UnityEngine.Vector3.one * 0.1f;
				return new global::UnityEngine.Bounds(vector4, vector5);
			}
			global::UnityEngine.Collider component = targetTransform.GetComponent<global::UnityEngine.Collider>();
			if (component != null)
			{
				return component.bounds;
			}
			return new global::UnityEngine.Bounds(targetTransform.position, global::UnityEngine.Vector3.one * 2f);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000114A8 File Offset: 0x0000F6A8
		private static global::Unturned_IMW.MenuConfig.ItemCategoryFilter GetItemCategoryFilter(global::SDG.Unturned.ItemAsset asset)
		{
			if (asset == null)
			{
				return global::Unturned_IMW.Menu.Config.itemFilters.other;
			}
			if (asset is global::SDG.Unturned.ItemGunAsset)
			{
				return global::Unturned_IMW.Menu.Config.itemFilters.weapons;
			}
			if (asset is global::SDG.Unturned.ItemMeleeAsset)
			{
				return global::Unturned_IMW.Menu.Config.itemFilters.melee;
			}
			if (asset is global::SDG.Unturned.ItemMedicalAsset)
			{
				return global::Unturned_IMW.Menu.Config.itemFilters.medical;
			}
			if (asset is global::SDG.Unturned.ItemFoodAsset)
			{
				return global::Unturned_IMW.Menu.Config.itemFilters.food;
			}
			if (asset is global::SDG.Unturned.ItemWaterAsset)
			{
				return global::Unturned_IMW.Menu.Config.itemFilters.water;
			}
			if (asset is global::SDG.Unturned.ItemBackpackAsset)
			{
				return global::Unturned_IMW.Menu.Config.itemFilters.backpack;
			}
			if (asset is global::SDG.Unturned.ItemClothingAsset)
			{
				return global::Unturned_IMW.Menu.Config.itemFilters.clothing;
			}
			if (asset is global::SDG.Unturned.ItemFarmAsset)
			{
				return global::Unturned_IMW.Menu.Config.itemFilters.plants;
			}
			if (asset is global::SDG.Unturned.ItemMagazineAsset || asset is global::SDG.Unturned.ItemCaliberAsset)
			{
				return global::Unturned_IMW.Menu.Config.itemFilters.ammo;
			}
			if (asset is global::SDG.Unturned.ItemBarrelAsset || asset is global::SDG.Unturned.ItemOpticAsset || asset is global::SDG.Unturned.ItemTacticalAsset || asset is global::SDG.Unturned.ItemGripAsset)
			{
				return global::Unturned_IMW.Menu.Config.itemFilters.attachments;
			}
			if (asset is global::SDG.Unturned.ItemFuelAsset)
			{
				return global::Unturned_IMW.Menu.Config.itemFilters.fuel;
			}
			if (asset is global::SDG.Unturned.ItemThrowableAsset)
			{
				return global::Unturned_IMW.Menu.Config.itemFilters.throwable;
			}
			return global::Unturned_IMW.Menu.Config.itemFilters.other;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00011618 File Offset: 0x0000F818
		public static void DrawVehicleESP()
		{
			if (!global::Unturned_IMW.Menu.Config.vehicles.lineToTarget && !global::Unturned_IMW.Menu.Config.vehicles.showName && !global::Unturned_IMW.Menu.Config.vehicles.showDistance && !global::Unturned_IMW.Menu.Config.vehicles.glowEnabled)
			{
				return;
			}
			if (global::Unturned_IMW.ControllerESP.cachedVehicles == null || global::Unturned_IMW.ControllerESP.cachedVehicles.Count == 0)
			{
				return;
			}
			int num = 0x14;
			int num2 = 0;
			foreach (global::SDG.Unturned.InteractableVehicle interactableVehicle in global::Unturned_IMW.ControllerESP.cachedVehicles)
			{
				if (num2++ >= num)
				{
					break;
				}
				if (!(interactableVehicle == null))
				{
					float sqrMagnitude = (global::SDG.Unturned.Player.LocalPlayer.transform.position - interactableVehicle.transform.position).sqrMagnitude;
					float num3 = global::Unturned_IMW.Menu.Config.vehicles.maxDistance * global::Unturned_IMW.Menu.Config.vehicles.maxDistance;
					if (global::Unturned_IMW.Menu.Config.vehicles.glowEnabled && global::Unturned_IMW.Menu.Config.vehicles.enabled && sqrMagnitude <= num3)
					{
						global::Unturned_IMW.ESP.GlowVehicle(interactableVehicle, global::Unturned_IMW.Menu.Config.vehicles.glowColor);
					}
					else
					{
						global::Unturned_IMW.ESP.RemoveGlow(interactableVehicle.gameObject);
					}
					if (sqrMagnitude <= num3)
					{
						float distance = global::UnityEngine.Mathf.Sqrt(sqrMagnitude);
						global::UnityEngine.Camera main = global::UnityEngine.Camera.main;
						if (!(main == null))
						{
							global::UnityEngine.Vector3 vector = main.WorldToScreenPoint(interactableVehicle.transform.position);
							if (vector.z > 0f)
							{
								vector.y = (float)global::UnityEngine.Screen.height - vector.y;
								if (global::Unturned_IMW.Menu.Config.vehicles.lineToTarget && vector.x >= 0f && vector.x <= (float)global::UnityEngine.Screen.width && vector.y >= 0f && vector.y <= (float)global::UnityEngine.Screen.height)
								{
									global::UnityEngine.Vector2 pointB;
									pointB..ctor(vector.x, vector.y);
									global::UnityEngine.Vector2 pointA;
									if (global::Unturned_IMW.Menu.Config.vehicles.lineType == 0)
									{
										pointA..ctor((float)(global::UnityEngine.Screen.width / 2), (float)global::UnityEngine.Screen.height);
									}
									else
									{
										pointA..ctor((float)(global::UnityEngine.Screen.width / 2), (float)(global::UnityEngine.Screen.height / 2));
									}
									global::Unturned_IMW.ESP.DrawSimpleLine(pointA, pointB, global::Unturned_IMW.Menu.Config.vehicles.lineColor, 2f);
								}
								if (global::Unturned_IMW.Menu.Config.vehicles.showName || global::Unturned_IMW.Menu.Config.vehicles.showDistance)
								{
									string name = null;
									string distance2 = null;
									int objectId = global::Unturned_IMW.ESPTextOptimizer.GetObjectId(interactableVehicle);
									if (global::Unturned_IMW.Menu.Config.vehicles.showName)
									{
										global::SDG.Unturned.VehicleAsset asset = interactableVehicle.asset;
										string str = ((asset != null) ? asset.vehicleName : null) ?? "Vehicle";
										name = "[Vehicle] " + str;
									}
									if (global::Unturned_IMW.Menu.Config.vehicles.showDistance)
									{
										distance2 = global::Unturned_IMW.ESPTextOptimizer.FormatDistance(distance, objectId);
									}
									string text = global::Unturned_IMW.ESPTextOptimizer.BuildESPText(name, distance2, null, null);
									if (!string.IsNullOrEmpty(text))
									{
										global::Unturned_IMW.ESP.DrawLabelWithOutline(new global::UnityEngine.Vector2(vector.x, vector.y - 30f), text, global::Unturned_IMW.Menu.Config.vehicles.textColor, global::UnityEngine.Color.black, 0xC);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00011980 File Offset: 0x0000FB80
		public static void DrawStructureESP()
		{
			if (!global::Unturned_IMW.Menu.Config.structures.lineToTarget && !global::Unturned_IMW.Menu.Config.structures.showName && !global::Unturned_IMW.Menu.Config.structures.show3DBox)
			{
				return;
			}
			if (global::Unturned_IMW.ControllerESP.cachedStructures == null || global::Unturned_IMW.ControllerESP.cachedStructures.Length == 0)
			{
				return;
			}
			int num = 0x32;
			int num2 = 0;
			foreach (global::UnityEngine.GameObject gameObject in global::Unturned_IMW.ControllerESP.cachedStructures)
			{
				if (num2++ >= num)
				{
					break;
				}
				if (!(gameObject == null))
				{
					float sqrMagnitude = (global::SDG.Unturned.Player.LocalPlayer.transform.position - gameObject.transform.position).sqrMagnitude;
					float num3 = global::Unturned_IMW.Menu.Config.structures.maxDistance * global::Unturned_IMW.Menu.Config.structures.maxDistance;
					if (sqrMagnitude <= num3)
					{
						float distance = global::UnityEngine.Mathf.Sqrt(sqrMagnitude);
						global::UnityEngine.Camera main = global::UnityEngine.Camera.main;
						if (!(main == null))
						{
							global::UnityEngine.Vector3 vector = main.WorldToScreenPoint(gameObject.transform.position);
							if (vector.z > 0f)
							{
								vector.y = (float)global::UnityEngine.Screen.height - vector.y;
								if (global::Unturned_IMW.Menu.Config.structures.lineToTarget && vector.x >= 0f && vector.x <= (float)global::UnityEngine.Screen.width && vector.y >= 0f && vector.y <= (float)global::UnityEngine.Screen.height)
								{
									global::Unturned_IMW.ESP.DrawSimpleLine(new global::UnityEngine.Vector2(vector.x, vector.y), new global::UnityEngine.Vector2((float)(global::UnityEngine.Screen.width / 2), (float)(global::UnityEngine.Screen.height / 2)), global::Unturned_IMW.Menu.Config.structures.lineColor, 2f);
								}
								if (global::Unturned_IMW.Menu.Config.structures.showName)
								{
									string name = "[Structure]";
									int objectId = global::Unturned_IMW.ESPTextOptimizer.GetObjectId(gameObject);
									string distance2 = global::Unturned_IMW.ESPTextOptimizer.FormatDistance(distance, objectId);
									string text = global::Unturned_IMW.ESPTextOptimizer.BuildESPText(name, distance2, null, null);
									if (!string.IsNullOrEmpty(text))
									{
										global::Unturned_IMW.ESP.DrawLabelWithOutline(new global::UnityEngine.Vector2(vector.x, vector.y - 30f), text, global::Unturned_IMW.Menu.Config.structures.textColor, global::UnityEngine.Color.black, 0xC);
									}
								}
								if (global::Unturned_IMW.Menu.Config.structures.show3DBox && gameObject.transform != null)
								{
									global::UnityEngine.Bounds bounds;
									bounds..ctor(gameObject.transform.position, global::UnityEngine.Vector3.one * 2f);
									global::UnityEngine.Collider cachedCollider = global::Unturned_IMW.ESPReflectionCache.GetCachedCollider(gameObject);
									if (cachedCollider != null)
									{
										bounds = cachedCollider.bounds;
									}
									global::Unturned_IMW.ESP.Draw3DBox(bounds, global::Unturned_IMW.Menu.Config.structures.boxColor, 2f);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00011C38 File Offset: 0x0000FE38
		public static void DrawFriendESP()
		{
			global::Unturned_IMW.ESPConfig friends = global::Unturned_IMW.Menu.Config.friends;
			if (!friends.enabled && !friends.show3DBox && !friends.glowEnabled && !friends.chamsEnabled && !friends.lineToTarget && !friends.showName && !friends.showSkeleton)
			{
				try
				{
					foreach (global::SDG.Unturned.SteamPlayer steamPlayer in global::Unturned_IMW.ControllerESP.cachedFriends)
					{
						if (steamPlayer != null && steamPlayer.player != null && steamPlayer.player.gameObject != null)
						{
							global::Unturned_IMW.ESP.RemoveGlow(steamPlayer.player.gameObject);
							global::Unturned_IMW.ESP.RemoveChams(steamPlayer.player.gameObject);
						}
					}
				}
				catch
				{
				}
				return;
			}
			if (global::Unturned_IMW.ControllerESP.cachedFriends == null || global::Unturned_IMW.ControllerESP.cachedFriends.Count == 0)
			{
				return;
			}
			if (global::SDG.Unturned.Player.LocalPlayer == null || global::SDG.Unturned.Player.LocalPlayer.quests == null)
			{
				return;
			}
			global::UnityEngine.Vector3 position = global::SDG.Unturned.Player.LocalPlayer.transform.position;
			float num = friends.maxDistance * friends.maxDistance;
			global::System.Collections.Generic.List<global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float>> list = new global::System.Collections.Generic.List<global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float>>();
			foreach (global::SDG.Unturned.SteamPlayer steamPlayer2 in global::Unturned_IMW.ControllerESP.cachedFriends)
			{
				if (steamPlayer2 != null && !(steamPlayer2.player == null))
				{
					global::SDG.Unturned.Player player = steamPlayer2.player;
					if (!(player == global::SDG.Unturned.Player.LocalPlayer) && !(player.life == null) && !player.life.isDead && !(player.quests == null) && player.quests.isMemberOfSameGroupAs(global::SDG.Unturned.Player.LocalPlayer) && !(player.transform == null))
					{
						float sqrMagnitude = (position - player.transform.position).sqrMagnitude;
						if (sqrMagnitude > num)
						{
							if (player.gameObject != null)
							{
								global::Unturned_IMW.ESP.RemoveGlow(player.gameObject);
								global::Unturned_IMW.ESP.RemoveChams(player.gameObject);
							}
						}
						else
						{
							list.Add(new global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float>(steamPlayer2, player, sqrMagnitude));
						}
					}
				}
			}
			list.Sort(([global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"steamPlayer",
				"player",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float> a, [global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"steamPlayer",
				"player",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float> b) => a.Item3.CompareTo(b.Item3));
			foreach (global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float> valueTuple in list)
			{
				global::SDG.Unturned.SteamPlayer item = valueTuple.Item1;
				global::SDG.Unturned.Player item2 = valueTuple.Item2;
				float item3 = valueTuple.Item3;
				float distance = global::UnityEngine.Mathf.Sqrt(item3);
				global::UnityEngine.Vector3 vector = global::UnityEngine.Camera.main.WorldToScreenPoint(item2.transform.position);
				if (vector.z > 0f)
				{
					vector.y = (float)global::UnityEngine.Screen.height - vector.y;
					if (friends.lineToTarget && vector.x >= 0f && vector.x <= (float)global::UnityEngine.Screen.width && vector.y >= 0f && vector.y <= (float)global::UnityEngine.Screen.height)
					{
						global::UnityEngine.Vector2 pointB;
						pointB..ctor(vector.x, vector.y);
						global::UnityEngine.Vector2 pointA;
						if (friends.lineType == 0)
						{
							pointA..ctor((float)(global::UnityEngine.Screen.width / 2), (float)global::UnityEngine.Screen.height);
						}
						else
						{
							pointA..ctor((float)(global::UnityEngine.Screen.width / 2), (float)(global::UnityEngine.Screen.height / 2));
						}
						global::Unturned_IMW.ESP.DrawSimpleLine(pointA, pointB, friends.lineColor, 2f);
					}
					if (friends.showName || friends.showDistance || friends.showHealth || friends.showWeapon)
					{
						string name = null;
						string distance2 = null;
						string health = null;
						string weapon = null;
						int objectId = global::Unturned_IMW.ESPTextOptimizer.GetObjectId(item2);
						if (friends.showName)
						{
							name = "[Friend] " + item.playerID.characterName;
						}
						if (friends.showDistance)
						{
							distance2 = global::Unturned_IMW.ESPTextOptimizer.FormatDistance(distance, objectId);
						}
						if (friends.showHealth && item2.life != null)
						{
							byte health2 = 0;
							byte maxHealth = 0;
							if (global::Unturned_IMW.ESPReflectionCache.GetPlayerHealth(item2, out health2, out maxHealth))
							{
								health = global::Unturned_IMW.ESPTextOptimizer.FormatHealth(health2, maxHealth, objectId);
							}
						}
						if (friends.showWeapon && item2.equipment != null && item2.equipment.asset != null)
						{
							weapon = global::Unturned_IMW.ESPTextOptimizer.FormatWeapon(item2.equipment.asset.itemName ?? "Unknown", objectId);
						}
						string text = global::Unturned_IMW.ESPTextOptimizer.BuildESPText(name, distance2, health, weapon);
						if (!string.IsNullOrEmpty(text))
						{
							global::Unturned_IMW.ESP.DrawLabelWithOutline(new global::UnityEngine.Vector2(vector.x, vector.y - 30f), text, friends.textColor, global::UnityEngine.Color.black, 0xC);
						}
					}
					if (friends.show3DBox && item2.transform != null)
					{
						global::UnityEngine.Bounds bounds;
						bounds..ctor(item2.transform.position, global::UnityEngine.Vector3.one * 2f);
						global::UnityEngine.Collider cachedCollider = global::Unturned_IMW.ESPReflectionCache.GetCachedCollider(item2.gameObject);
						if (cachedCollider != null)
						{
							bounds = cachedCollider.bounds;
						}
						global::Unturned_IMW.ESP.Draw3DBox(bounds, friends.boxColor, 2f);
					}
					if (friends.showSkeleton)
					{
						global::Unturned_IMW.ESP.DrawBouds(item2, friends.skeletonColor);
					}
					if (friends.glowEnabled && friends.enabled && item3 <= num)
					{
						global::Unturned_IMW.ESP.GlowPlayer(item2, friends.glowColor);
					}
					else
					{
						global::Unturned_IMW.ESP.RemoveGlow(item2.gameObject);
					}
					if (!friends.chamsEnabled)
					{
						global::Unturned_IMW.ESP.RemoveChams(item2.gameObject);
					}
					else if (friends.enabled && item3 <= num)
					{
						global::Unturned_IMW.ESP.ApplyChams(item2.gameObject, friends.chamsVisibleColor, friends.chamsHiddenColor, friends.chamsTransparency * 100f);
					}
					else
					{
						global::Unturned_IMW.ESP.RemoveChams(item2.gameObject);
					}
				}
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00012270 File Offset: 0x00010470
		public ControllerESP()
		{
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00012278 File Offset: 0x00010478
		// Note: this type is marked as 'beforefieldinit'.
		static ControllerESP()
		{
		}

		// Token: 0x04000150 RID: 336
		private static global::System.Collections.Generic.List<global::SDG.Unturned.SteamPlayer> cachedPlayers = new global::System.Collections.Generic.List<global::SDG.Unturned.SteamPlayer>();

		// Token: 0x04000151 RID: 337
		private static global::System.Collections.Generic.List<global::SDG.Unturned.Zombie> cachedZombies = new global::System.Collections.Generic.List<global::SDG.Unturned.Zombie>();

		// Token: 0x04000152 RID: 338
		private static global::System.Collections.Generic.List<global::SDG.Unturned.InteractableItem> cachedItems = new global::System.Collections.Generic.List<global::SDG.Unturned.InteractableItem>();

		// Token: 0x04000153 RID: 339
		private static global::System.Collections.Generic.List<global::SDG.Unturned.InteractableVehicle> cachedVehicles = new global::System.Collections.Generic.List<global::SDG.Unturned.InteractableVehicle>();

		// Token: 0x04000154 RID: 340
		private static global::UnityEngine.GameObject[] cachedStructures = new global::UnityEngine.GameObject[0];

		// Token: 0x04000155 RID: 341
		private static global::System.Collections.Generic.List<global::SDG.Unturned.SteamPlayer> cachedFriends = new global::System.Collections.Generic.List<global::SDG.Unturned.SteamPlayer>();

		// Token: 0x04000156 RID: 342
		private static float cacheUpdateInterval = 0.5f;

		// Token: 0x04000157 RID: 343
		private static float playerUpdateInterval = 0.3f;

		// Token: 0x04000158 RID: 344
		private static float zombieUpdateInterval = 0.4f;

		// Token: 0x04000159 RID: 345
		private static float itemUpdateInterval = 0.6f;

		// Token: 0x0400015A RID: 346
		private static float vehicleUpdateInterval = 1f;

		// Token: 0x0400015B RID: 347
		private static float structureUpdateInterval = 1.5f;

		// Token: 0x0400015C RID: 348
		private static float friendUpdateInterval = 0.3f;

		// Token: 0x0400015D RID: 349
		private static float lastPlayerUpdate = 0f;

		// Token: 0x0400015E RID: 350
		private static float lastZombieUpdate = 0f;

		// Token: 0x0400015F RID: 351
		private static float lastItemUpdate = 0f;

		// Token: 0x04000160 RID: 352
		private static float lastVehicleUpdate = 0f;

		// Token: 0x04000161 RID: 353
		private static float lastStructureUpdate = 0f;

		// Token: 0x04000162 RID: 354
		private static float lastFriendUpdate = 0f;

		// Token: 0x04000163 RID: 355
		private static bool lastPlayerEspState = false;

		// Token: 0x04000164 RID: 356
		private static bool lastZombieEspState = false;

		// Token: 0x04000165 RID: 357
		private static bool lastItemEspState = false;

		// Token: 0x04000166 RID: 358
		private static bool lastVehicleEspState = false;

		// Token: 0x04000167 RID: 359
		private static bool lastStructureEspState = false;

		// Token: 0x04000168 RID: 360
		private static bool lastFriendEspState = false;

		// Token: 0x04000169 RID: 361
		private static bool lastPlayerChamsEnabled = false;

		// Token: 0x0400016A RID: 362
		private static bool lastZombieChamsEnabled = false;

		// Token: 0x0400016B RID: 363
		private static bool lastFriendChamsEnabled = false;

		// Token: 0x0200003A RID: 58
		[global::System.Runtime.CompilerServices.CompilerGenerated]
		[global::System.Serializable]
		private sealed class <>c
		{
			// Token: 0x06000189 RID: 393 RVA: 0x000168F8 File Offset: 0x00014AF8
			// Note: this type is marked as 'beforefieldinit'.
			static <>c()
			{
			}

			// Token: 0x0600018A RID: 394 RVA: 0x00016904 File Offset: 0x00014B04
			public <>c()
			{
			}

			// Token: 0x0600018B RID: 395 RVA: 0x0001690C File Offset: 0x00014B0C
			internal bool <UpdateZombieCache>b__32_0(global::SDG.Unturned.Zombie z)
			{
				return z != null && !z.isDead;
			}

			// Token: 0x0600018C RID: 396 RVA: 0x00016922 File Offset: 0x00014B22
			internal bool <UpdateItemCache>b__33_0(global::SDG.Unturned.InteractableItem i)
			{
				return i != null;
			}

			// Token: 0x0600018D RID: 397 RVA: 0x0001692B File Offset: 0x00014B2B
			internal bool <UpdateVehicleCache>b__34_0(global::SDG.Unturned.InteractableVehicle v)
			{
				return v != null;
			}

			// Token: 0x0600018E RID: 398 RVA: 0x00016934 File Offset: 0x00014B34
			internal bool <UpdateFriendCache>b__36_0(global::SDG.Unturned.SteamPlayer p)
			{
				return p != null && p.player != null && p.player != global::SDG.Unturned.Player.LocalPlayer && p.player.life != null && !p.player.life.isDead && p.player.quests != null && p.player.quests.isMemberOfSameGroupAs(global::SDG.Unturned.Player.LocalPlayer);
			}

			// Token: 0x0600018F RID: 399 RVA: 0x000169B3 File Offset: 0x00014BB3
			internal int <DrawPlayerESP>b__38_0([global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"steamPlayer",
				"player",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float> a, [global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"steamPlayer",
				"player",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float> b)
			{
				return a.Item3.CompareTo(b.Item3);
			}

			// Token: 0x06000190 RID: 400 RVA: 0x000169C7 File Offset: 0x00014BC7
			internal int <DrawZombieESP>b__39_0([global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"zombie",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.Zombie, float> a, [global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"zombie",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.Zombie, float> b)
			{
				return a.Item2.CompareTo(b.Item2);
			}

			// Token: 0x06000191 RID: 401 RVA: 0x000169DB File Offset: 0x00014BDB
			internal int <DrawItemESP>b__40_0([global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"item",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.InteractableItem, float> a, [global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"item",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.InteractableItem, float> b)
			{
				return a.Item2.CompareTo(b.Item2);
			}

			// Token: 0x06000192 RID: 402 RVA: 0x000169EF File Offset: 0x00014BEF
			internal int <DrawFriendESP>b__45_0([global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"steamPlayer",
				"player",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float> a, [global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"steamPlayer",
				"player",
				"sqrDistance"
			})] global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float> b)
			{
				return a.Item3.CompareTo(b.Item3);
			}

			// Token: 0x040001F1 RID: 497
			public static readonly global::Unturned_IMW.ControllerESP.<>c <>9 = new global::Unturned_IMW.ControllerESP.<>c();

			// Token: 0x040001F2 RID: 498
			public static global::System.Func<global::SDG.Unturned.Zombie, bool> <>9__32_0;

			// Token: 0x040001F3 RID: 499
			public static global::System.Func<global::SDG.Unturned.InteractableItem, bool> <>9__33_0;

			// Token: 0x040001F4 RID: 500
			public static global::System.Func<global::SDG.Unturned.InteractableVehicle, bool> <>9__34_0;

			// Token: 0x040001F5 RID: 501
			public static global::System.Func<global::SDG.Unturned.SteamPlayer, bool> <>9__36_0;

			// Token: 0x040001F6 RID: 502
			[global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"steamPlayer",
				"player",
				"sqrDistance"
			})]
			public static global::System.Comparison<global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float>> <>9__38_0;

			// Token: 0x040001F7 RID: 503
			[global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"zombie",
				"sqrDistance"
			})]
			public static global::System.Comparison<global::System.ValueTuple<global::SDG.Unturned.Zombie, float>> <>9__39_0;

			// Token: 0x040001F8 RID: 504
			[global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"item",
				"sqrDistance"
			})]
			public static global::System.Comparison<global::System.ValueTuple<global::SDG.Unturned.InteractableItem, float>> <>9__40_0;

			// Token: 0x040001F9 RID: 505
			[global::System.Runtime.CompilerServices.TupleElementNames(new string[]
			{
				"steamPlayer",
				"player",
				"sqrDistance"
			})]
			public static global::System.Comparison<global::System.ValueTuple<global::SDG.Unturned.SteamPlayer, global::SDG.Unturned.Player, float>> <>9__45_0;
		}

		// Token: 0x0200003B RID: 59
		[global::System.Runtime.CompilerServices.CompilerGenerated]
		private sealed class <>c__DisplayClass31_0
		{
			// Token: 0x06000193 RID: 403 RVA: 0x00016A03 File Offset: 0x00014C03
			public <>c__DisplayClass31_0()
			{
			}

			// Token: 0x06000194 RID: 404 RVA: 0x00016A0C File Offset: 0x00014C0C
			internal bool <UpdatePlayerCache>b__0(global::SDG.Unturned.SteamPlayer p)
			{
				return p != null && p.player != null && p.player != global::SDG.Unturned.Player.LocalPlayer && p.player.life != null && !p.player.life.isDead && (!this.hasLocalQuests || p.player.quests == null || !p.player.quests.isMemberOfSameGroupAs(global::SDG.Unturned.Player.LocalPlayer));
			}

			// Token: 0x040001FA RID: 506
			public bool hasLocalQuests;
		}

		// Token: 0x0200003C RID: 60
		[global::System.Runtime.CompilerServices.CompilerGenerated]
		private sealed class <CleanupReflectionCache>d__29 : global::System.Collections.Generic.IEnumerator<object>, global::System.IDisposable, global::System.Collections.IEnumerator
		{
			// Token: 0x06000195 RID: 405 RVA: 0x00016A98 File Offset: 0x00014C98
			[global::System.Diagnostics.DebuggerHidden]
			public <CleanupReflectionCache>d__29(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			// Token: 0x06000196 RID: 406 RVA: 0x00016AA7 File Offset: 0x00014CA7
			[global::System.Diagnostics.DebuggerHidden]
			void global::System.IDisposable.Dispose()
			{
				this.<>1__state = -2;
			}

			// Token: 0x06000197 RID: 407 RVA: 0x00016AB4 File Offset: 0x00014CB4
			bool global::System.Collections.IEnumerator.MoveNext()
			{
				int num = this.<>1__state;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					this.<>1__state = -1;
					global::Unturned_IMW.ESPReflectionCache.CleanupCache();
				}
				else
				{
					this.<>1__state = -1;
				}
				this.<>2__current = new global::UnityEngine.WaitForSeconds(5f);
				this.<>1__state = 1;
				return true;
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x06000198 RID: 408 RVA: 0x00016AFE File Offset: 0x00014CFE
			object global::System.Collections.Generic.IEnumerator<object>.Current
			{
				[global::System.Diagnostics.DebuggerHidden]
				get
				{
					return this.<>2__current;
				}
			}

			// Token: 0x06000199 RID: 409 RVA: 0x00016B06 File Offset: 0x00014D06
			[global::System.Diagnostics.DebuggerHidden]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x0600019A RID: 410 RVA: 0x00016B0D File Offset: 0x00014D0D
			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHidden]
				get
				{
					return this.<>2__current;
				}
			}

			// Token: 0x040001FB RID: 507
			private int <>1__state;

			// Token: 0x040001FC RID: 508
			private object <>2__current;
		}

		// Token: 0x0200003D RID: 61
		[global::System.Runtime.CompilerServices.CompilerGenerated]
		private sealed class <UpdateCacheOptimized>d__30 : global::System.Collections.Generic.IEnumerator<object>, global::System.IDisposable, global::System.Collections.IEnumerator
		{
			// Token: 0x0600019B RID: 411 RVA: 0x00016B15 File Offset: 0x00014D15
			[global::System.Diagnostics.DebuggerHidden]
			public <UpdateCacheOptimized>d__30(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			// Token: 0x0600019C RID: 412 RVA: 0x00016B24 File Offset: 0x00014D24
			[global::System.Diagnostics.DebuggerHidden]
			void global::System.IDisposable.Dispose()
			{
				this.<>1__state = -2;
			}

			// Token: 0x0600019D RID: 413 RVA: 0x00016B30 File Offset: 0x00014D30
			bool global::System.Collections.IEnumerator.MoveNext()
			{
				int num = this.<>1__state;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					this.<>1__state = -1;
				}
				else
				{
					this.<>1__state = -1;
				}
				float time = global::UnityEngine.Time.time;
				bool flag = global::Unturned_IMW.Menu.Config.players.enabled || global::Unturned_IMW.Menu.Config.players.show3DBox || global::Unturned_IMW.Menu.Config.players.glowEnabled || global::Unturned_IMW.Menu.Config.players.chamsEnabled || global::Unturned_IMW.Menu.Config.players.lineToTarget || global::Unturned_IMW.Menu.Config.players.showName || global::Unturned_IMW.Menu.Config.players.showSkeleton;
				bool flag2 = global::Unturned_IMW.Menu.Config.zombies.enabled || global::Unturned_IMW.Menu.Config.zombies.show3DBox || global::Unturned_IMW.Menu.Config.zombies.glowEnabled || global::Unturned_IMW.Menu.Config.zombies.chamsEnabled || global::Unturned_IMW.Menu.Config.zombies.lineToTarget || global::Unturned_IMW.Menu.Config.zombies.showName || global::Unturned_IMW.Menu.Config.zombies.showSkeleton;
				bool flag3 = global::Unturned_IMW.Menu.Config.items.enabled || global::Unturned_IMW.Menu.Config.items.lineToTarget || global::Unturned_IMW.Menu.Config.items.showName || global::Unturned_IMW.Menu.Config.items.glowEnabled;
				bool flag4 = global::Unturned_IMW.Menu.Config.vehicles.enabled || global::Unturned_IMW.Menu.Config.vehicles.lineToTarget || global::Unturned_IMW.Menu.Config.vehicles.showName || global::Unturned_IMW.Menu.Config.vehicles.glowEnabled;
				bool flag5 = global::Unturned_IMW.Menu.Config.structures.enabled || global::Unturned_IMW.Menu.Config.structures.lineToTarget || global::Unturned_IMW.Menu.Config.structures.showName || global::Unturned_IMW.Menu.Config.structures.show3DBox;
				bool flag6 = global::Unturned_IMW.Menu.Config.friends.enabled || global::Unturned_IMW.Menu.Config.friends.show3DBox || global::Unturned_IMW.Menu.Config.friends.glowEnabled || global::Unturned_IMW.Menu.Config.friends.chamsEnabled || global::Unturned_IMW.Menu.Config.friends.lineToTarget || global::Unturned_IMW.Menu.Config.friends.showName || global::Unturned_IMW.Menu.Config.friends.showSkeleton;
				bool chamsEnabled = global::Unturned_IMW.Menu.Config.players.chamsEnabled;
				if (global::Unturned_IMW.ControllerESP.lastPlayerChamsEnabled && !chamsEnabled)
				{
					try
					{
						foreach (global::SDG.Unturned.SteamPlayer steamPlayer in global::Unturned_IMW.ControllerESP.cachedPlayers)
						{
							if (steamPlayer != null && steamPlayer.player != null && steamPlayer.player.gameObject != null)
							{
								global::Unturned_IMW.ESP.RemoveChams(steamPlayer.player.gameObject);
							}
						}
					}
					catch
					{
					}
				}
				global::Unturned_IMW.ControllerESP.lastPlayerChamsEnabled = chamsEnabled;
				if (flag && !global::Unturned_IMW.ControllerESP.lastPlayerEspState)
				{
					global::Unturned_IMW.ControllerESP.UpdatePlayerCache();
					global::Unturned_IMW.ControllerESP.lastPlayerUpdate = time;
				}
				else if (!flag && global::Unturned_IMW.ControllerESP.lastPlayerEspState)
				{
					global::Unturned_IMW.ControllerESP.cachedPlayers.Clear();
				}
				else if (flag && time - global::Unturned_IMW.ControllerESP.lastPlayerUpdate >= global::Unturned_IMW.ControllerESP.playerUpdateInterval)
				{
					global::Unturned_IMW.ControllerESP.UpdatePlayerCache();
					global::Unturned_IMW.ControllerESP.lastPlayerUpdate = time;
				}
				global::Unturned_IMW.ControllerESP.lastPlayerEspState = flag;
				bool chamsEnabled2 = global::Unturned_IMW.Menu.Config.zombies.chamsEnabled;
				if (global::Unturned_IMW.ControllerESP.lastZombieChamsEnabled && !chamsEnabled2)
				{
					try
					{
						foreach (global::SDG.Unturned.Zombie zombie in global::Unturned_IMW.ControllerESP.cachedZombies)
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
				global::Unturned_IMW.ControllerESP.lastZombieChamsEnabled = chamsEnabled2;
				if (flag2 && !global::Unturned_IMW.ControllerESP.lastZombieEspState)
				{
					global::Unturned_IMW.ControllerESP.UpdateZombieCache();
					global::Unturned_IMW.ControllerESP.lastZombieUpdate = time;
				}
				else if (!flag2 && global::Unturned_IMW.ControllerESP.lastZombieEspState)
				{
					global::Unturned_IMW.ControllerESP.cachedZombies.Clear();
				}
				else if (flag2 && time - global::Unturned_IMW.ControllerESP.lastZombieUpdate >= global::Unturned_IMW.ControllerESP.zombieUpdateInterval)
				{
					global::Unturned_IMW.ControllerESP.UpdateZombieCache();
					global::Unturned_IMW.ControllerESP.lastZombieUpdate = time;
				}
				global::Unturned_IMW.ControllerESP.lastZombieEspState = flag2;
				if (flag3 && !global::Unturned_IMW.ControllerESP.lastItemEspState)
				{
					global::Unturned_IMW.ControllerESP.UpdateItemCache();
					global::Unturned_IMW.ControllerESP.lastItemUpdate = time;
				}
				else if (!flag3 && global::Unturned_IMW.ControllerESP.lastItemEspState)
				{
					global::Unturned_IMW.ControllerESP.cachedItems.Clear();
				}
				else if (flag3 && time - global::Unturned_IMW.ControllerESP.lastItemUpdate >= global::Unturned_IMW.ControllerESP.itemUpdateInterval)
				{
					global::Unturned_IMW.ControllerESP.UpdateItemCache();
					global::Unturned_IMW.ControllerESP.lastItemUpdate = time;
				}
				global::Unturned_IMW.ControllerESP.lastItemEspState = flag3;
				if (flag4 && !global::Unturned_IMW.ControllerESP.lastVehicleEspState)
				{
					global::Unturned_IMW.ControllerESP.UpdateVehicleCache();
					global::Unturned_IMW.ControllerESP.lastVehicleUpdate = time;
				}
				else if (!flag4 && global::Unturned_IMW.ControllerESP.lastVehicleEspState)
				{
					try
					{
						foreach (global::SDG.Unturned.InteractableVehicle interactableVehicle in global::Unturned_IMW.ControllerESP.cachedVehicles)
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
					global::Unturned_IMW.ControllerESP.cachedVehicles.Clear();
				}
				else if (flag4 && time - global::Unturned_IMW.ControllerESP.lastVehicleUpdate >= global::Unturned_IMW.ControllerESP.vehicleUpdateInterval)
				{
					global::Unturned_IMW.ControllerESP.UpdateVehicleCache();
					global::Unturned_IMW.ControllerESP.lastVehicleUpdate = time;
				}
				global::Unturned_IMW.ControllerESP.lastVehicleEspState = flag4;
				if (flag5 && !global::Unturned_IMW.ControllerESP.lastStructureEspState)
				{
					global::Unturned_IMW.ControllerESP.UpdateStructureCache();
					global::Unturned_IMW.ControllerESP.lastStructureUpdate = time;
				}
				else if (!flag5 && global::Unturned_IMW.ControllerESP.lastStructureEspState)
				{
					global::Unturned_IMW.ControllerESP.cachedStructures = new global::UnityEngine.GameObject[0];
				}
				else if (flag5 && time - global::Unturned_IMW.ControllerESP.lastStructureUpdate >= global::Unturned_IMW.ControllerESP.structureUpdateInterval)
				{
					global::Unturned_IMW.ControllerESP.UpdateStructureCache();
					global::Unturned_IMW.ControllerESP.lastStructureUpdate = time;
				}
				global::Unturned_IMW.ControllerESP.lastStructureEspState = flag5;
				bool chamsEnabled3 = global::Unturned_IMW.Menu.Config.friends.chamsEnabled;
				if (global::Unturned_IMW.ControllerESP.lastFriendChamsEnabled && !chamsEnabled3)
				{
					try
					{
						foreach (global::SDG.Unturned.SteamPlayer steamPlayer2 in global::Unturned_IMW.ControllerESP.cachedFriends)
						{
							if (steamPlayer2 != null && steamPlayer2.player != null && steamPlayer2.player.gameObject != null)
							{
								global::Unturned_IMW.ESP.RemoveChams(steamPlayer2.player.gameObject);
							}
						}
					}
					catch
					{
					}
				}
				global::Unturned_IMW.ControllerESP.lastFriendChamsEnabled = chamsEnabled3;
				if (flag6 && !global::Unturned_IMW.ControllerESP.lastFriendEspState)
				{
					global::Unturned_IMW.ControllerESP.UpdateFriendCache();
					global::Unturned_IMW.ControllerESP.lastFriendUpdate = time;
				}
				else if (!flag6 && global::Unturned_IMW.ControllerESP.lastFriendEspState)
				{
					try
					{
						foreach (global::SDG.Unturned.SteamPlayer steamPlayer3 in global::Unturned_IMW.ControllerESP.cachedFriends)
						{
							if (steamPlayer3 != null && steamPlayer3.player != null && steamPlayer3.player.gameObject != null)
							{
								global::Unturned_IMW.ESP.RemoveGlow(steamPlayer3.player.gameObject);
								global::Unturned_IMW.ESP.RemoveChams(steamPlayer3.player.gameObject);
							}
						}
					}
					catch
					{
					}
					global::Unturned_IMW.ControllerESP.cachedFriends.Clear();
				}
				else if (flag6 && time - global::Unturned_IMW.ControllerESP.lastFriendUpdate >= global::Unturned_IMW.ControllerESP.friendUpdateInterval)
				{
					global::Unturned_IMW.ControllerESP.UpdateFriendCache();
					global::Unturned_IMW.ControllerESP.lastFriendUpdate = time;
				}
				global::Unturned_IMW.ControllerESP.lastFriendEspState = flag6;
				this.<>2__current = new global::UnityEngine.WaitForSeconds(global::Unturned_IMW.ControllerESP.cacheUpdateInterval);
				this.<>1__state = 1;
				return true;
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x0600019E RID: 414 RVA: 0x000172AC File Offset: 0x000154AC
			object global::System.Collections.Generic.IEnumerator<object>.Current
			{
				[global::System.Diagnostics.DebuggerHidden]
				get
				{
					return this.<>2__current;
				}
			}

			// Token: 0x0600019F RID: 415 RVA: 0x000172B4 File Offset: 0x000154B4
			[global::System.Diagnostics.DebuggerHidden]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x060001A0 RID: 416 RVA: 0x000172BB File Offset: 0x000154BB
			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHidden]
				get
				{
					return this.<>2__current;
				}
			}

			// Token: 0x040001FD RID: 509
			private int <>1__state;

			// Token: 0x040001FE RID: 510
			private object <>2__current;
		}
	}
}
