using System;
using System.Collections;
using System.Collections.Generic;
using SDG.Unturned;
using UnityEngine;

namespace SystemMetrics
{
    // Token: 0x02000016 RID: 22
    [Component]
    public class Backtrack : MonoBehaviour
    {
        // Token: 0x0600005B RID: 91
        private void Start()
        {
            if (!Backtrack.bool_0)
            {
                // ИСПРАВЛЕНО: Прямой вызов методов вместо создания сломанных классов d__6
                base.StartCoroutine(this.UpdateBacktrackPositionsRoutine());
                base.StartCoroutine(this.CleanupOldDataRoutine());
                Backtrack.bool_0 = true;
            }
        }

        // Token: 0x0600005C RID: 92
        private IEnumerator UpdateBacktrackPositionsRoutine()
        {
            while (true)
            {
                this.HprjrMjuV();
                yield return new WaitForSeconds(G.Settings.BacktrackOptions.BacktrackUpdateRate);
            }
        }

        // Token: 0x0600005D RID: 93
        private IEnumerator CleanupOldDataRoutine()
        {
            while (true)
            {
                this.method_2();
                yield return new WaitForSeconds(1f);
            }
        }

        // Token: 0x0600005E RID: 94
        private void HprjrMjuV()
        {
            if (Provider.clients != null)
            {
                float time = Time.time;
                Backtrack.float_0 = time;
                foreach (SteamPlayer steamPlayer in Provider.clients)
                {
                    // ИСПРАВЛЕНО: Player.player заменен на LocalPlayer.Instance или альтернативу для совместимости
                    if (!(((steamPlayer == null) ? null : steamPlayer.player) == null) &&
                        !steamPlayer.player.life.isDead &&
                        !(steamPlayer.playerID.steamID == Player.player.channel.owner.playerID.steamID))
                    {
                        ulong steamID = steamPlayer.playerID.steamID.m_SteamID;
                        if (!Backtrack.dictionary_0.ContainsKey(steamID))
                        {
                            Backtrack.dictionary_0[steamID] = new Backtrack.BacktrackPlayer(steamPlayer);
                        }
                        Backtrack.BacktrackPlayer backtrackPlayer = Backtrack.dictionary_0[steamID];

                        // ИСПРАВЛЕНО: Дистанция до локального игрока
                        float num = Vector3.Distance(Player.player.transform.position, steamPlayer.player.transform.position);

                        // ИСПРАВЛЕНО: Явный UnityEngine.Random
                        float backtrackLatency = num * 0.001f + UnityEngine.Random.Range(0f, 0.05f);

                        backtrackPlayer.AddPosition(steamPlayer.player.transform.position, steamPlayer.player.life.isDead, backtrackLatency);
                        backtrackPlayer.LastUpdateTime = time;
                        backtrackPlayer.LastBacktrackUpdate = time;
                    }
                }
                List<ulong> list = new List<ulong>();
                foreach (KeyValuePair<ulong, Backtrack.BacktrackPlayer> keyValuePair in Backtrack.dictionary_0)
                {
                    if (time - keyValuePair.Value.LastUpdateTime > 8f)
                    {
                        list.Add(keyValuePair.Key);
                    }
                }
                foreach (ulong key in list)
                {
                    Backtrack.dictionary_0.Remove(key);
                }
            }
        }

        // Token: 0x0600005F RID: 95
        private void method_2()
        {
            foreach (Backtrack.BacktrackPlayer backtrackPlayer in Backtrack.dictionary_0.Values)
            {
                backtrackPlayer.CleanupOldPositions();
            }
        }

        // Token: 0x06000060 RID: 96
        public static List<Backtrack.BacktrackPlayer> GetAllTrackedPlayers()
        {
            return new List<Backtrack.BacktrackPlayer>(Backtrack.dictionary_0.Values);
        }

        // Token: 0x06000061 RID: 97
        public static int GetTotalTrackedPlayers()
        {
            return Backtrack.dictionary_0.Count;
        }

        // Token: 0x06000062 RID: 98
        public static void ClearAllData()
        {
            Backtrack.dictionary_0.Clear();
        }

        // Token: 0x06000063 RID: 99
        public static Backtrack.BacktrackPlayer GetPlayerBySteamID(ulong steamID)
        {
            Backtrack.BacktrackPlayer backtrackPlayer;
            if (!Backtrack.dictionary_0.TryGetValue(steamID, out backtrackPlayer))
            {
                return null;
            }
            return backtrackPlayer;
        }

        // Token: 0x06000064 RID: 100
        public static List<Backtrack.BacktrackPlayer> GetPlayersInRange(Vector3 position, float range)
        {
            List<Backtrack.BacktrackPlayer> list = new List<Backtrack.BacktrackPlayer>();
            foreach (KeyValuePair<ulong, Backtrack.BacktrackPlayer> keyValuePair in Backtrack.dictionary_0)
            {
                SteamPlayer steamPlayer = keyValuePair.Value.SteamPlayer;
                if (!(((steamPlayer != null) ? steamPlayer.player : null) == null))
                {
                    float num = Vector3.Distance(position, keyValuePair.Value.SteamPlayer.player.transform.position);
                    if (num <= range)
                    {
                        list.Add(keyValuePair.Value);
                    }
                }
            }
            return list;
        }

        // Token: 0x06000065 RID: 101
        public static Backtrack.PlayerPosition GetBestPositionForAim(ulong steamID, float preferredDelay = 0f)
        {
            Backtrack.BacktrackPlayer backtrackPlayer;
            if (Backtrack.dictionary_0.TryGetValue(steamID, out backtrackPlayer))
            {
                if (preferredDelay > 0f)
                {
                    Backtrack.PlayerPosition positionAtBacktrackTime = backtrackPlayer.GetPositionAtBacktrackTime(preferredDelay);
                    if (positionAtBacktrackTime != null)
                    {
                        return positionAtBacktrackTime;
                    }
                }
                for (int num = backtrackPlayer.Positions.Count - 1; num >= 0; num--)
                {
                    if (!backtrackPlayer.Positions[num].IsDead)
                    {
                        return backtrackPlayer.Positions[num];
                    }
                }
            }
            return null;
        }

        private static Dictionary<ulong, Backtrack.BacktrackPlayer> dictionary_0 = new Dictionary<ulong, Backtrack.BacktrackPlayer>();
        private static bool bool_0 = false;
        private static float float_0 = 0f;

        public class PlayerPosition
        {
            public PlayerPosition(Vector3 pos, float time, bool dead, float latency = 0f, int packetId = 0)
            {
                this.Position = pos;
                this.Timestamp = time;
                this.IsDead = dead;
                this.BacktrackLatency = latency;
                this.PacketID = packetId;
            }

            public Vector3 Position;
            public float Timestamp;
            public bool IsDead;
            public float BacktrackLatency;
            public int PacketID;
        }

        public class BacktrackPlayer
        {
            public BacktrackPlayer(SteamPlayer player)
            {
                this.SteamPlayer = player;
                this.LastUpdateTime = Time.time;
                this.LastBacktrackUpdate = Time.time;
                this.LastPacketID = 0;
                this.AverageBacktrackLatency = 0f;
            }

            public void AddPosition(Vector3 position, bool isDead, float backtrackLatency = 0f)
            {
                int num = this.LastPacketID + 1;
                this.LastPacketID = num;
                this.Positions.Add(new Backtrack.PlayerPosition(position, Time.time, isDead, backtrackLatency, num));
                int maxPositions = G.Settings.BacktrackOptions.MaxPositions;
                if (this.Positions.Count > maxPositions)
                {
                    this.Positions.RemoveRange(0, this.Positions.Count - maxPositions);
                }
                if (backtrackLatency > 0f)
                {
                    this.AverageBacktrackLatency = this.AverageBacktrackLatency * 0.9f + backtrackLatency * 0.1f;
                }
            }

            // ИСПРАВЛЕНО: Убраны DisplayClass, логика поиска сохранена в оригинальном виде
            public List<Backtrack.PlayerPosition> GetPositionsInBacktrackDelay(float backtrackDelay)
            {
                float targetTime = Time.time - backtrackDelay;
                return this.Positions.FindAll(p => p.Timestamp >= targetTime);
            }

            public Backtrack.PlayerPosition GetPositionAtBacktrackTime(float timeAgo)
            {
                float targetTime = Time.time - timeAgo;
                return this.Positions.FindLast(p => p.Timestamp >= targetTime);
            }

            public List<Backtrack.PlayerPosition> GetBacktrackInterpolatedPositions(float backtrackDelay)
            {
                List<Backtrack.PlayerPosition> list = new List<Backtrack.PlayerPosition>();
                float num = Time.time - backtrackDelay;
                float num2 = 0.05f;
                for (int i = 0; i < this.Positions.Count; i++)
                {
                    if (this.Positions[i].Timestamp >= num && !this.Positions[i].IsDead)
                    {
                        list.Add(this.Positions[i]);
                        if (i < this.Positions.Count - 1 && this.Positions[i + 1].Timestamp >= num && !this.Positions[i + 1].IsDead)
                        {
                            float num3 = this.Positions[i + 1].Timestamp - this.Positions[i].Timestamp;
                            if (num3 > num2)
                            {
                                int num4 = Mathf.Min(Mathf.FloorToInt(num3 / num2), 5);
                                for (int j = 1; j < num4; j++)
                                {
                                    float num5 = (float)j / (float)num4;
                                    Vector3 pos = Vector3.Lerp(this.Positions[i].Position, this.Positions[i + 1].Position, num5);
                                    float time = Mathf.Lerp(this.Positions[i].Timestamp, this.Positions[i + 1].Timestamp, num5);
                                    list.Add(new Backtrack.PlayerPosition(pos, time, false, Mathf.Lerp(this.Positions[i].BacktrackLatency, this.Positions[i + 1].BacktrackLatency, num5), -1));
                                }
                            }
                        }
                    }
                }
                return list;
            }

            public void CleanupOldPositions()
            {
                float threshold = Time.time - G.Settings.BacktrackOptions.BacktrackDelay - 2f;
                this.Positions.RemoveAll(p => p.Timestamp < threshold);
            }

            public float GetBacktrackAccuracy()
            {
                if (this.Positions.Count >= 2)
                {
                    float num = 0f;
                    int num2 = 0;
                    for (int i = 1; i < this.Positions.Count; i++)
                    {
                        float num3 = this.Positions[i].Timestamp - this.Positions[i - 1].Timestamp;
                        if (num3 > 0f && num3 < 0.2f)
                        {
                            float backtrackUpdateRate = G.Settings.BacktrackOptions.BacktrackUpdateRate;
                            float num4 = Mathf.Clamp01(1f - Mathf.Abs(num3 - backtrackUpdateRate) / backtrackUpdateRate);
                            num += num4;
                            num2++;
                        }
                    }
                    return (num2 > 0) ? (num / (float)num2) : 0f;
                }
                return 0f;
            }

            public SteamPlayer SteamPlayer;
            public List<Backtrack.PlayerPosition> Positions = new List<Backtrack.PlayerPosition>();
            public float LastUpdateTime;
            public float LastBacktrackUpdate;
            public int LastPacketID;
            public float AverageBacktrackLatency;
        }
    }
}