using KhaledMohamed.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KhaledMohamed.Network.GamePackets;
using System.Threading;
using System.Threading.Generic;
using KhaledMohamed.Network.Sockets;
using KhaledMohamed.Game.ConquerStructures;
using KhaledMohamed.Game.ConquerStructures.Society;
using KhaledMohamed.Client;
using System.Drawing;
using KhaledMohamed.Network.GamePackets.EventAlert;
using KhaledMohamed.Game.Events;
using KhaledMohamed.Database;
using System.Data.SqlClient;
using System.Configuration;
using KhaledMohamed.Copra;
using KhaledMohamed.Game.Features.Tournaments;
using KhaledMohamed.Interfaces;
using KhaledMohamed.MaTrix;

namespace KhaledMohamed
{
    public class World
    {
        /// <summary>
        /// </summary>
        /// 
        public static TimerRule<Poker.Structures.PokerTable> PokerTables;
        public static ProjectX_V3_Lib.ScriptEngine.ScriptEngine ScriptEngine;
        public static long Carnaval = 0;
        #region Cyclone War
        public static bool cycolne = false;
        public static bool cycolne1 = false;
        public static bool LastTeam = false;
        #endregion Cyclone War
        public static bool Faster = false;
        public static bool Faster1 = false;
        public static bool Faster2 = false;
        public static StaticPool GenericThreadPool;
        public static StaticPool ReceivePool, SendPool;
        public TimerRule<GameState> Buffers, Characters, AutoAttack, Prayer;
        public TimerRule<ClientWrapper> ConnectionReceive, ConnectionReview, ConnectionSend;

        public const uint
            NobilityMapBase = 700,
            ClassPKMapBase = 1730;

        public List<KillTournament> Tournaments;

        private bool ClanWarAI;
        private bool UnionWarAI;
        public bool PureLand;
        public HeroOfGame HeroOfGame = new HeroOfGame();
        public DelayedTask DelayedTask;
        public World()
        {
            GenericThreadPool = new StaticPool(32).Run();
            ReceivePool = new StaticPool(32).Run();
            SendPool = new StaticPool(32).Run();
        }

        public void Init(bool onlylogin = false)
        {
            if (!onlylogin)
            {
                Buffers = new TimerRule<GameState>(BuffersCallback, 1000, ThreadPriority.BelowNormal);
                Characters = new TimerRule<GameState>(CharactersCallback, 1000, ThreadPriority.BelowNormal);
                AutoAttack = new TimerRule<GameState>(AutoAttackCallback, 1000, ThreadPriority.BelowNormal);
                PokerTables = new TimerRule<Poker.Structures.PokerTable>(PokerHandler.PokerTablesCallback, 1000, ThreadPriority.Highest);
                Prayer = new TimerRule<GameState>(PrayerCallback, 1000, ThreadPriority.BelowNormal);
                Subscribe(WorldTournaments, 1000);
                Subscribe(ServerFunctions, 5000);
                Subscribe(ArenaFunctions, 1000, ThreadPriority.AboveNormal);
            }
            /*ConnectionReview = new TimerRule<ClientWrapper>(connectionReview, 60000, ThreadPriority.Lowest);
           ConnectionReceive = new TimerRule<ClientWrapper>(connectionReceive, 1);
           ConnectionSend = new TimerRule<ClientWrapper>(connectionSend, 1);*/
        }

        public void CreateTournaments()
        {
            DelayedTask = new DelayedTask();
            var map = Kernel.Maps[700];
            ClanWarArena.Create();
            Game.Features.Tournaments.TeamPk.TeamTournament.Create();
            Game.Features.Tournaments.SkillPk.SkillTournament.Create();
            //new Game.StatuesWar();
            //new GuildScoreWar();
            //new ClassPoleWar();
            //new NobiltyPoleWar();
            //new Lobby();
            ElitePKTournament.Create();

            // CTF = new CaptureTheFlag();
        }


        public bool Register(GameState client)
        {
            if (client.TimerSubscriptions == null)
            {
                client.TimerSyncRoot = new object();
                client.TimerSubscriptions = new IDisposable[]
                {
                    Buffers.Add(client),
                    Characters.Add(client),
                    AutoAttack.Add(client),
                    Prayer.Add(client),
                };
                return true;
            }
            return false;
        }
        public void Unregister(GameState client)
        {
            if (client.TimerSubscriptions == null) return;
            lock (client.TimerSyncRoot)
            {
                if (client.TimerSubscriptions != null)
                {
                    foreach (var timer in client.TimerSubscriptions)
                        timer.Dispose();
                    client.TimerSubscriptions = null;
                }
            }
        }
        private bool Valid(GameState client)
        {
            if (!client.Socket.IsAlive || client.Entity == null)
            {
                client.Disconnect();
                return false;
            }
            return true;
        }
        private void BuffersCallback(GameState client, int time)
        {
            if (!Valid(client)) return;
            Time32 Now = new Time32(time);
            if (client.Entity.MyJiang != null)
            {
                client.Entity.MyJiang.TheadTime(client);
            }
            //if (client.Entity.kingDay != 0)
            //{
            //    TimeSpan span1 = new TimeSpan(client.Entity.King.AddDays(client.Entity.kingDay).Ticks);
            //    TimeSpan span2 = new TimeSpan(DateTime.Now.Ticks);
            //    int secondsleft = (int)(span1.TotalSeconds - span2.TotalSeconds);
            //    if (secondsleft <= 0)
            //    {
            //        client.Entity.NobilityRank = NobilityRank.Serf;
            //    }
            //    else
            //    {
            //        client.Entity.NobilityRank = NobilityRank.King;
            //    }
            //}
            #region XpBlueStamp
            if (client.Entity.ContainsFlag3(Update.Flags3.WarriorEpicShield))
            {
                if (Time32.Now > client.Entity.XpBlueStamp.AddSeconds(33))
                {
                    client.Entity.ShieldIncrease = 0;
                    client.Entity.ShieldTime = 0;
                    client.Entity.MagicShieldIncrease = 0;
                    client.Entity.MagicShieldTime = 0;
                    client.Entity.RemoveFlag3(Update.Flags3.WarriorEpicShield);
                }
            }
            #endregion
            #region JiangCalmDown
            if (client.Entity.MyJiang != null && client.Entity.JiangActive && client.Entity.MyJiang.OnShutDown)
            {
                if (Now > client.Entity.MyJiang.StartJiang.AddSeconds(1))
                {
                    client.Entity.MyJiang.StartJiang = Time32.Now;
                    if (client.Entity.MyJiang.SecondsEnd != 0)
                    {
                        client.Entity.MyJiang.SecondsEnd--;
                        new Database.MySqlCommand(Database.MySqlCommandType.UPDATE).Update("jianghu").Set("SecondsLeft", client.Entity.MyJiang.SecondsEnd).Where("EntityID", client.Entity.UID).Execute();
                    }
                    else
                    {
                        client.Entity.MyJiang.SendOnline(client, false);
                        client.Entity.SendMessage("Your jiang has diabled!");
                    }
                }
            }
            #endregion
            #region Arena Quit
            if (client.InArenaQualifier() && client.Map.BaseID != 700)
            {
                Game.Arena.QualifyEngine.DoGiveUp(client);
            }
            #endregion
            #region Aura
            if (client.Entity.Aura_isActive)
            {
                if (client.Entity.Aura_isActive)
                {
                    if (Time32.Now >= client.Entity.AuraStamp.AddSeconds(client.Entity.AuraTime))
                    {
                        client.Entity.RemoveFlag2(client.Entity.Aura_actType);
                        client.removeAuraBonuses(client.Entity.Aura_actType, client.Entity.Aura_actPower, 1);
                        client.Entity.Aura_isActive = false;
                        client.Entity.AuraTime = 0;
                        client.Entity.Aura_actType = 0;
                        client.Entity.Aura_actPower = 0;
                        client.Entity.Aura_actLevel = 0;
                    }
                }
            }
            #endregion
            #region Bless
            if (client.Entity.ContainsFlag((ulong)Update.Flags.CastPray))
            {
                if (client.BlessTime <= 7198500)
                    client.BlessTime += 1000;
                else
                    client.BlessTime = 7200000;
                client.Entity.Update((byte)Update.DataType.LuckyTimeTimer, client.BlessTime, false);
            }
            else if (client.Entity.ContainsFlag((ulong)Update.Flags.Praying))
            {
                if (client.PrayLead != null)
                {
                    if (client.PrayLead.Socket.IsAlive)
                    {
                        if (client.BlessTime <= 7199000)
                            client.BlessTime += 500;
                        else
                            client.BlessTime = 7200000;
                        client.Entity.Update((byte)Update.DataType.LuckyTimeTimer, client.BlessTime, false);
                    }
                    else
                        client.Entity.RemoveFlag((ulong)Update.Flags.Praying);
                }
                else
                    client.Entity.RemoveFlag((ulong)Update.Flags.Praying);
            }
            else
            {
                if (client.BlessTime > 0)
                {
                    if (client.BlessTime >= 500)
                        client.BlessTime -= 500;
                    else
                        client.BlessTime = 0;
                    client.Entity.Update((byte)Update.DataType.LuckyTimeTimer, client.BlessTime, false);
                }
            }
            #endregion
            #region Flashing name
            if (client.Entity.ContainsFlag(Network.GamePackets.Update.Flags.FlashingName))
            {
                if (Now > client.Entity.FlashingNameStamp.AddSeconds(client.Entity.FlashingNameTime))
                {
                    client.Entity.RemoveFlag(Network.GamePackets.Update.Flags.FlashingName);
                }
            }
            #endregion
            #region XPList
            if (!client.Entity.ContainsFlag(Network.GamePackets.Update.Flags.XPList))
            {
                if (Now > client.XPCountStamp.AddSeconds(3))
                {
                    #region Arrows
                    if (client.Equipment != null)
                    {
                        if (!client.Equipment.Free(5))
                        {
                            if (Network.PacketHandler.IsArrow(client.Equipment.TryGetItem(5).ID))
                            {
                                Database.ConquerItemTable.UpdateDurabilityItem(client.Equipment.TryGetItem(5));
                            }
                        }
                    }
                    #endregion
                    client.XPCountStamp = Now;
                    client.XPCount++;
                    if (client.XPCount >= 100)
                    {
                        client.Entity.AddFlag(Network.GamePackets.Update.Flags.XPList);
                        client.XPCount = 0;
                        client.XPListStamp = Now;
                    }
                }
            }
            else
            {
                if (Now > client.XPListStamp.AddSeconds(20))
                {
                    client.Entity.RemoveFlag(Network.GamePackets.Update.Flags.XPList);
                }
            }
            #endregion
            #region KOSpell
            if (client.Entity.OnKOSpell())
            {
                if (client.Entity.OnCyclone())
                {
                    int Seconds = Now.AllSeconds() - client.Entity.CycloneStamp.AddSeconds(client.Entity.CycloneTime).AllSeconds();
                    if (Seconds >= 1)
                    {
                        client.Entity.RemoveFlag(Network.GamePackets.Update.Flags.Cyclone);
                    }
                }
                if (client.Entity.OnSuperman())
                {
                    int Seconds = Now.AllSeconds() - client.Entity.SupermanStamp.AddSeconds(client.Entity.SupermanTime).AllSeconds();
                    if (Seconds >= 1)
                    {
                        client.Entity.RemoveFlag(Network.GamePackets.Update.Flags.Superman);
                    }
                }
                if (client.Entity.OnSuperCyclone())
                {
                    int Seconds = Now.AllSeconds() - client.Entity.SuperCycloneStamp.AddSeconds(client.Entity.SuperCycloneTime).AllSeconds();
                    if (Seconds >= 1)
                    {
                        client.Entity.RemoveFlag3(Network.GamePackets.Update.Flags3.SuperCyclone);
                    }
                }
                if (!client.Entity.OnKOSpell())
                {
                    client.Entity.KOCount = 0;
                }
            }
            #endregion
            #region Buffers
            if (client.Entity.Aura_isActive)
            {
                if (Now >= client.Entity.AuraStamp.AddSeconds(client.Entity.AuraTime) || client.Entity.Dead)
                {

                    client.Entity.AuraTime = 0;
                    client.Entity.Aura_isActive = false;
                    Update.AuraType aura = Update.AuraType.TyrantAura;
                    switch (client.Entity.Aura_actType)
                    {
                        case Update.Flags2.EarthAura: aura = Update.AuraType.EarthAura; break;
                        case Update.Flags2.FireAura: aura = Update.AuraType.FireAura; break;
                        case Update.Flags2.WaterAura: aura = Update.AuraType.WaterAura; break;
                        case Update.Flags2.WoodAura: aura = Update.AuraType.WoodAura; break;
                        case Update.Flags2.MetalAura: aura = Update.AuraType.MetalAura; break;
                        case Update.Flags2.FendAura: aura = Update.AuraType.FendAura; break;
                        case Update.Flags2.TyrantAura: aura = Update.AuraType.TyrantAura; break;
                    }
                    new Update(true).Aura(client.Entity, Update.AuraDataTypes.Remove, aura, client.Entity.Aura_actLevel, client.Entity.Aura_actPower);

                    client.removeAuraBonuses(client.Entity.Aura_actType, client.Entity.Aura_actPower, 1);
                    client.Entity.RemoveFlag2(client.Entity.Aura_actType);
                    client.Entity.RemoveFlag2(client.Entity.Aura_actType2);
                    client.Entity.Aura_actType = 0;
                    client.Entity.Aura_actType2 = 0;
                    client.Entity.Aura_actPower = 0;
                    client.Entity.Aura_actLevel = 0;
                }


            }
            //if (client.Entity.ContainsFlag2(Network.GamePackets.Update.Flags2.TyrantAura) && !client.TeamAura)
            //{
            //    if (Now >= client.Entity.AuraStamp.AddSeconds(client.Entity.AuraTime))
            //    {
            //        client.Entity.AuraTime = 0;
            //        client.Entity.Aura_isActive = false;
            //        //client.Entity.StigmaIncrease = 0;
            //        client.Entity.RemoveFlag2(Network.GamePackets.Update.Flags2.TyrantAura);
            //    }
            //}
            //if (client.Entity.ContainsFlag2(Network.GamePackets.Update.Flags2.FendAura) && !client.TeamAura)
            //{
            //    if (Now >= client.Entity.AuraStamp.AddSeconds(client.Entity.AuraTime))
            //    {
            //        client.Entity.AuraTime = 0;
            //        client.Entity.Aura_isActive = false;
            //        //client.Entity.StigmaIncrease = 0;
            //        client.Entity.RemoveFlag2(Network.GamePackets.Update.Flags2.FendAura);
            //    }
            //}
            //if (client.Entity.ContainsFlag2(Network.GamePackets.Update.Flags2.MetalAura) && !client.TeamAura)
            //{
            //    if (Now >= client.Entity.AuraStamp.AddSeconds(client.Entity.AuraTime))
            //    {
            //        client.Entity.AuraTime = 0;
            //        client.Entity.Aura_isActive = false;
            //        //client.Entity.StigmaIncrease = 0;
            //        client.Entity.RemoveFlag2(Network.GamePackets.Update.Flags2.MetalAura);
            //    }
            //}
            //if (client.Entity.ContainsFlag2(Network.GamePackets.Update.Flags2.WoodAura) && !client.TeamAura)
            //{
            //    if (Now >= client.Entity.AuraStamp.AddSeconds(client.Entity.AuraTime))
            //    {
            //        client.Entity.AuraTime = 0;
            //        client.Entity.Aura_isActive = false;
            //        //client.Entity.StigmaIncrease = 0;
            //        client.Entity.RemoveFlag2(Network.GamePackets.Update.Flags2.WoodAura);
            //    }
            //}
            //if (client.Entity.ContainsFlag2(Network.GamePackets.Update.Flags2.WaterAura) && !client.TeamAura)
            //{
            //    if (Now >= client.Entity.AuraStamp.AddSeconds(client.Entity.AuraTime))
            //    {
            //        client.Entity.AuraTime = 0;
            //        client.Entity.Aura_isActive = false;
            //        //client.Entity.StigmaIncrease = 0;
            //        client.Entity.RemoveFlag2(Network.GamePackets.Update.Flags2.WaterAura);
            //    }
            //}
            //if (client.Entity.ContainsFlag2(Network.GamePackets.Update.Flags2.EarthAura) && !client.TeamAura)
            //{
            //    if (Now >= client.Entity.AuraStamp.AddSeconds(client.Entity.AuraTime))
            //    {
            //        client.Entity.AuraTime = 0;
            //        client.Entity.Aura_isActive = false;
            //        //client.Entity.StigmaIncrease = 0;
            //        client.Entity.RemoveFlag2(Network.GamePackets.Update.Flags2.EarthAura);
            //    }
            //}
            //if (client.Entity.ContainsFlag2(Network.GamePackets.Update.Flags2.FireAura) && !client.TeamAura)
            //{
            //    if (Now >= client.Entity.AuraStamp.AddSeconds(client.Entity.AuraTime))
            //    {
            //        client.Entity.AuraTime = 0;
            //        client.Entity.Aura_isActive = false;
            //        //client.Entity.StigmaIncrease = 0;
            //        client.Entity.RemoveFlag2(Network.GamePackets.Update.Flags2.FireAura);
            //    }
            //}

            if (client.Entity.ContainsFlag(Network.GamePackets.Update.Flags.Stigma))
            {
                if (Now >= client.Entity.StigmaStamp.AddSeconds(client.Entity.StigmaTime))
                {
                    client.Entity.StigmaTime = 0;
                    client.Entity.StigmaIncrease = 0;
                    client.Entity.RemoveFlag(Network.GamePackets.Update.Flags.Stigma);
                }
            }
            if (client.Entity.ContainsFlag(Network.GamePackets.Update.Flags.Dodge))
            {
                if (Now >= client.Entity.DodgeStamp.AddSeconds(client.Entity.DodgeTime))
                {
                    client.Entity.DodgeTime = 0;
                    client.Entity.DodgeIncrease = 0;
                    //Console.WriteLine("dodge removed !");
                    client.Entity.RemoveFlag(Network.GamePackets.Update.Flags.Dodge);
                }
            }
            if (client.Entity.ContainsFlag(Network.GamePackets.Update.Flags.Invisibility))
            {
                if (Now >= client.Entity.InvisibilityStamp.AddSeconds(client.Entity.InvisibilityTime))
                {
                    client.Entity.RemoveFlag(Network.GamePackets.Update.Flags.Invisibility);
                }
            }
            if (client.Entity.ContainsFlag(Network.GamePackets.Update.Flags.StarOfAccuracy))
            {
                if (client.Entity.StarOfAccuracyTime != 0)
                {
                    if (Now >= client.Entity.StarOfAccuracyStamp.AddSeconds(client.Entity.StarOfAccuracyTime))
                    {
                        client.Entity.RemoveFlag(Network.GamePackets.Update.Flags.StarOfAccuracy);
                    }
                }
                else
                {
                    if (Now >= client.Entity.AccuracyStamp.AddSeconds(client.Entity.AccuracyTime))
                    {
                        client.Entity.RemoveFlag(Network.GamePackets.Update.Flags.StarOfAccuracy);
                    }
                }
            }
            if (client.Entity.ContainsFlag(Network.GamePackets.Update.Flags.MagicShield))
            {
                if (client.Entity.MagicShieldTime != 0)
                {
                    if (Now >= client.Entity.MagicShieldStamp.AddSeconds(client.Entity.MagicShieldTime))
                    {
                        client.Entity.MagicShieldIncrease = 0;
                        client.Entity.MagicShieldTime = 0;
                        client.Entity.RemoveFlag(Network.GamePackets.Update.Flags.MagicShield);
                    }
                }
                else
                {
                    if (Now >= client.Entity.ShieldStamp.AddSeconds(client.Entity.ShieldTime))
                    {
                        client.Entity.ShieldIncrease = 0;
                        client.Entity.ShieldTime = 0;
                        client.Entity.RemoveFlag(Network.GamePackets.Update.Flags.MagicShield);
                    }
                }
            }
            #endregion
            #region AuroraLotus
            if (client.Spells.ContainsKey(12370))
            {
                if (!client.Entity.ContainsFlag3(Update.Flags3.AuroraLotus))
                {
                    client.Entity.AuroraLotusEnergy = 0;
                    if (client.Entity.Lotus(client.Entity.AuroraLotusEnergy, Update.AuroraLotus))
                        client.Entity.AddFlag3(Update.Flags3.AuroraLotus);
                }

            }
            #endregion AuroraLotus
            #region FlameLotus
            if (client.Spells.ContainsKey(12380))
            {
                if (!client.Entity.ContainsFlag3(Update.Flags3.FlameLotus))
                {
                    client.Entity.FlameLotusEnergy = 0;
                    if (client.Entity.Lotus(client.Entity.FlameLotusEnergy, Update.FlameLotus))
                        client.Entity.AddFlag3(Update.Flags3.FlameLotus);
                }
            }
            #endregion FlameLotus
            client.CheckTeamAura();

            #region No Attak ShadowClone
            if (client.Entity.MyClones.Count > 0 && (Constants.NoAttackShadowClone.Contains(client.Entity.MapID)))
            {
                var clones = client.Entity.MyClones.Values.ToArray();
                for (int i = 0; i < clones.Length; i++)
                {
                    var item = clones[i];
                    if (item == null)
                        continue;
                    Data data = new Data(true);
                    data.UID = item.UID;
                    data.ID = Network.GamePackets.Data.RemoveEntity;
                    client.Entity.Owner.SendScreen(data);
                    client.Entity.MyClones[item.UID] = null;
                }
                client.Entity.MyClones.Clear();
                Kernel.SendWorldMessage(new Message("Mr: " + client.Entity.Name + " You Can`t Use This Spell in This Map !!!", System.Drawing.Color.White, Message.Talk), Program.Values);
            }
            #endregion  No Attak ShadowClone
            //////////////////////
            #region Team Aura
            //if (!client.TeamAura && !client.Entity.Aura_isActive)
            //{
            //    if (client.Team != null && !client.Entity.Dead && client.Team.Teammates != null)
            //    {
            //        foreach (Client.GameState pClient in client.Team.Teammates)
            //        {
            //            if (client.Entity.UID != pClient.Entity.UID && Kernel.GetDistance(client.Entity.X, client.Entity.Y, pClient.Entity.X, pClient.Entity.Y) <= Constants.pScreenDistance)
            //            {
            //                if (pClient.Entity.Aura_isActive && pClient.Socket.Alive && pClient.Entity.UID != client.Entity.UID && pClient.Entity.MapID == client.Entity.MapID && !pClient.Entity.Dead)
            //                {
            //                    //   if (pClient.Entity.Aura_actType == Update.Flags2.FendAura || pClient.Entity.Aura_actType == Update.Flags2.TyrantAura)
            //                    {
            //                        client.TeamAura = true;
            //                        client.TeamAuraOwner = pClient;
            //                        client.TeamAuraStatusFlag = pClient.Entity.Aura_actType;
            //                        client.TeamAuraPower = pClient.Entity.Aura_actPower;
            //                        client.TeamAuraLevel = pClient.Entity.Aura_actLevel;
            //                        client.Entity.AddFlag2(client.TeamAuraStatusFlag);
            //                        Update.AuraType aura = Update.AuraType.TyrantAura;
            //                        switch (pClient.Entity.Aura_actType)
            //                        {
            //                            case Update.Flags2.EarthAura: aura = Update.AuraType.EarthAura; break;
            //                            case Update.Flags2.FireAura: aura = Update.AuraType.FireAura; break;
            //                            case Update.Flags2.WaterAura: aura = Update.AuraType.WaterAura; break;
            //                            case Update.Flags2.WoodAura: aura = Update.AuraType.WoodAura; break;
            //                            case Update.Flags2.MetalAura: aura = Update.AuraType.MetalAura; break;
            //                            case Update.Flags2.FendAura: aura = Update.AuraType.FendAura; break;
            //                            case Update.Flags2.TyrantAura: aura = Update.AuraType.TyrantAura; break;
            //                        }
            //                        new Update(true).Aura(client.Entity, Update.AuraDataTypes.Add, aura, client.TeamAuraLevel, client.TeamAuraPower);
            //                        client.doAuraBonuses(client.TeamAuraStatusFlag, client.TeamAuraPower, 1);
            //                        break;
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    Update.AuraType aura = Update.AuraType.TyrantAura;
            //    switch (client.TeamAuraStatusFlag)
            //    {
            //        case Update.Flags2.EarthAura: aura = Update.AuraType.EarthAura; break;
            //        case Update.Flags2.FireAura: aura = Update.AuraType.FireAura; break;
            //        case Update.Flags2.WaterAura: aura = Update.AuraType.WaterAura; break;
            //        case Update.Flags2.WoodAura: aura = Update.AuraType.WoodAura; break;
            //        case Update.Flags2.MetalAura: aura = Update.AuraType.MetalAura; break;
            //        case Update.Flags2.FendAura: aura = Update.AuraType.FendAura; break;
            //        case Update.Flags2.TyrantAura: aura = Update.AuraType.TyrantAura; break;
            //    }
            //    var pClient = client.TeamAuraOwner;

            //    if (pClient == null)
            //    {
            //        client.TeamAura = false;
            //        new Update(true).Aura(client.Entity, Update.AuraDataTypes.Remove, aura, client.TeamAuraLevel, client.TeamAuraPower);
            //        //client.removeAuraBonuses(client.TeamAuraStatusFlag, client.TeamAuraPower, 1);
            //        client.removeAuraBonuses(client.TeamAuraStatusFlag, client.TeamAuraPower, 1);
            //        client.Entity.RemoveFlag2(client.TeamAuraStatusFlag);
            //        client.TeamAuraStatusFlag = 0;
            //        client.TeamAuraPower = 0;
            //        client.TeamAuraLevel = 0;
            //    }
            //    else
            //    {
            //        if (!pClient.Entity.Aura_isActive || !pClient.Socket.Alive || pClient.Entity.Dead || pClient.Entity.MapID != client.Entity.MapID || pClient.Entity.Aura_actType != client.TeamAuraStatusFlag)
            //        {
            //            client.TeamAura = false;
            //            new Update(true).Aura(client.Entity, Update.AuraDataTypes.Remove, aura, client.TeamAuraLevel, client.TeamAuraPower);
            //            //client.removeAuraBonuses(client.TeamAuraStatusFlag, client.TeamAuraPower, 1);
            //            client.removeAuraBonuses(client.TeamAuraStatusFlag, client.TeamAuraPower, 1);
            //            client.Entity.RemoveFlag2(client.TeamAuraStatusFlag);
            //            client.TeamAuraStatusFlag = 0;
            //            client.TeamAuraPower = 0;
            //            client.TeamAuraLevel = 0;
            //        }
            //        else
            //        {
            //            if (client.Team == null || (pClient.Team == null || (pClient.Team != null && !pClient.Team.IsTeammate(client.Entity.UID))) || client.Entity.Dead || Kernel.GetDistance(client.Entity.X, client.Entity.Y, pClient.Entity.X, pClient.Entity.Y) > Constants.pScreenDistance)
            //            {
            //                client.TeamAura = false;
            //                new Update(true).Aura(client.Entity, Update.AuraDataTypes.Remove, aura, client.TeamAuraLevel, client.TeamAuraPower);
            //                client.removeAuraBonuses(client.TeamAuraStatusFlag, client.TeamAuraPower, 1);
            //                client.Entity.RemoveFlag2(client.TeamAuraStatusFlag);
            //                client.TeamAuraStatusFlag = 0;
            //                client.TeamAuraPower = 0;
            //                client.TeamAuraLevel = 0;
            //            }
            //        }
            //    }

            //}
            #endregion
            #region Fly
            if (client.Entity.ContainsFlag(Network.GamePackets.Update.Flags.Fly))
            {
                if (Now >= client.Entity.FlyStamp.AddSeconds(client.Entity.FlyTime))
                {
                    client.Entity.RemoveFlag(Network.GamePackets.Update.Flags.Fly);
                    client.Entity.FlyTime = 0;
                }
            }
            #endregion
            #region PoisonStar
            if (client.Entity.NoDrugsTime > 0)
            {
                if (Now > client.Entity.NoDrugsStamp.AddSeconds(client.Entity.NoDrugsTime))
                {
                    client.Entity.NoDrugsTime = 0;
                    client.Entity.RemoveFlag2(Update.Flags2.EffectBall);
                }
            }
            #endregion
            #region ToxicFog
            if (client.Entity.ToxicFogLeft > 0)
            {
                if (Now >= client.Entity.ToxicFogStamp.AddSeconds(2))
                {
                    float Percent = client.Entity.ToxicFogPercent;
                    if (client.Entity.Detoxication != 0)
                    {
                        float immu = 1 - client.Entity.Detoxication / 100F;
                        Percent = Percent * immu;
                    }
                    client.Entity.ToxicFogLeft--;
                    if (client.Entity.ToxicFogLeft == 0)
                    {
                        client.Entity.RemoveFlag(Update.Flags.Poisoned);
                        return;
                    }
                    client.Entity.ToxicFogStamp = Now;
                    if (client.Entity.Hitpoints > 1)
                    {
                        uint damage = Game.Attacking.Calculate.Percent(client.Entity, Percent);
                        if (client.Entity.ContainsFlag2(Network.GamePackets.Update.Flags2.AzureShield))
                        {

                            if (damage > client.Entity.AzureShieldDefence)
                            {
                                damage -= client.Entity.AzureShieldDefence;
                                Game.Attacking.Calculate.CreateAzureDMG(client.Entity.AzureShieldDefence, client.Entity, client.Entity);
                                client.Entity.RemoveFlag2(Network.GamePackets.Update.Flags2.AzureShield);
                            }
                            else
                            {
                                Game.Attacking.Calculate.CreateAzureDMG((uint)damage, client.Entity, client.Entity);
                                client.Entity.AzureShieldDefence -= (ushort)damage;
                                client.Entity.AzureShieldPacket();
                                damage = 1;
                            }
                        }
                        else
                            client.Entity.Hitpoints -= damage;

                        Network.GamePackets.SpellUse suse = new Network.GamePackets.SpellUse(true);
                        suse.Attacker = client.Entity.UID;
                        suse.SpellID = 10010;
                        suse.AddTarget(client.Entity, damage, null);
                        client.SendScreen(suse, true);
                        if (client != null)
                            client.UpdateQualifier(damage, true);

                    }
                }
            }
            else
            {
                if (client.Entity.ContainsFlag(Update.Flags.Poisoned))
                    client.Entity.RemoveFlag(Update.Flags.Poisoned);
            }
            #endregion
            #region lianhuaran
            if (client.Entity.lianhuaranLeft > 0)
            {
                if (Now >= client.Entity.lianhuaranStamp.AddSeconds(2))
                {
                    float Percent = client.Entity.lianhuaranPercent;
                    if (client.Entity.Detoxication != 0)
                    {
                        float immu = 1 - client.Entity.Detoxication / 100F;
                        Percent = Percent * immu;
                    }
                    client.Entity.lianhuaranLeft--;
                    if (client.Entity.lianhuaranLeft == 0)
                    {
                        client.Entity.RemoveFlag3(Update.Flags3.lianhuaran01);
                        client.Entity.RemoveFlag3(Update.Flags3.lianhuaran02);
                        client.Entity.RemoveFlag3(Update.Flags3.lianhuaran03);
                        client.Entity.RemoveFlag3(Update.Flags3.lianhuaran04);
                        return;
                    }
                    client.Entity.lianhuaranStamp = Now;
                    if (client.Entity.Hitpoints > 1)
                    {
                        uint damage = Game.Attacking.Calculate.Percent(client.Entity, Percent);
                        if (client.Entity.ContainsFlag2(Network.GamePackets.Update.Flags2.AzureShield))
                        {

                            if (damage > client.Entity.AzureShieldDefence)
                            {
                                damage -= client.Entity.AzureShieldDefence;
                                Game.Attacking.Calculate.CreateAzureDMG(client.Entity.AzureShieldDefence, client.Entity, client.Entity);
                                client.Entity.RemoveFlag2(Network.GamePackets.Update.Flags2.AzureShield);
                            }
                            else
                            {
                                Game.Attacking.Calculate.CreateAzureDMG((uint)damage, client.Entity, client.Entity);
                                client.Entity.AzureShieldDefence -= (ushort)damage;
                                client.Entity.AzureShieldPacket();
                                damage = 1;
                            }
                        }
                        else
                            client.Entity.Hitpoints -= damage;


                        client.UpdateQualifier(damage, true);

                    }
                }
            }
            else
            {
                if (client.Entity.ContainsFlag3(Update.Flags3.lianhuaran01))
                    client.Entity.RemoveFlag3(Update.Flags3.lianhuaran01);
                if (client.Entity.ContainsFlag3(Update.Flags3.lianhuaran02))
                    client.Entity.RemoveFlag3(Update.Flags3.lianhuaran02);
                if (client.Entity.ContainsFlag3(Update.Flags3.lianhuaran03))
                    client.Entity.RemoveFlag3(Update.Flags3.lianhuaran03);
                if (client.Entity.ContainsFlag3(Update.Flags3.lianhuaran04))
                    client.Entity.RemoveFlag3(Update.Flags3.lianhuaran04);

            }
            #endregion
            #region FatalStrike
            if (client.Entity.OnFatalStrike())
            {
                if (Now > client.Entity.FatalStrikeStamp.AddSeconds(client.Entity.FatalStrikeTime))
                {
                    client.Entity.RemoveFlag(Network.GamePackets.Update.Flags.FatalStrike);
                }
            }
            #endregion
            #region Oblivion
            if (client.Entity.OnOblivion())
            {
                if (Now > client.Entity.OblivionStamp.AddSeconds(client.Entity.OblivionTime))
                {
                    client.Entity.RemoveFlag2(Network.GamePackets.Update.Flags2.Oblivion);
                }
            }
            #endregion
            #region ShurikenVortex
            if (client.Entity.ContainsFlag(Network.GamePackets.Update.Flags.ShurikenVortex))
            {
                if (Now > client.Entity.ShurikenVortexStamp.AddSeconds(client.Entity.ShurikenVortexTime))
                {
                    client.Entity.RemoveFlag(Network.GamePackets.Update.Flags.ShurikenVortex);
                }
            }
            #endregion
            #region Transformations
            if (client.Entity.Transformed)
            {
                if (Now > client.Entity.TransformationStamp.AddSeconds(client.Entity.TransformationTime))
                {
                    client.Entity.Untransform();
                }
            }
            #endregion
            #region soulshackle
            if (client.Entity.ContainsFlag2(Network.GamePackets.Update.Flags2.SoulShackle))
            {
                if (Now > client.Entity.ShackleStamp.AddSeconds(client.Entity.ShackleTime))
                {
                    client.Entity.RemoveFlag2(Network.GamePackets.Update.Flags2.SoulShackle);
                }
            }
            #endregion
            #region EpicWarrior
            //ManiacDance
            #region ManiacDance
            if (client.Entity.ContainsFlag3((ulong)Network.GamePackets.Update.Flags3.ManiacDance))
            {
                if (Now > client.Entity.ManiacDanceStamp.AddSeconds(15))// 45 34an 5ater hassan :D
                {
                    client.Entity.RemoveFlag3((ulong)Network.GamePackets.Update.Flags3.ManiacDance);
                }
                else
                {
                    var spell = Database.SpellTable.GetSpell(12700, client);
                    if (spell != null)
                    {
                        SpellUse suse = new SpellUse(true);
                        var attack = new Attack(true);
                        attack.Attacker = suse.Attacker = client.Entity.UID;
                        suse.SpellID = spell.ID;
                        suse.SpellLevel = spell.Level;
                        suse.X = client.Entity.X;
                        suse.Y = client.Entity.Y;

                        foreach (Interfaces.IMapObject _obj in client.Screen.Objects)
                        {
                            if (_obj == null)
                                continue;
                            if (_obj.MapObjType == MapObjectType.Monster ||
                                _obj.MapObjType == MapObjectType.Entity)
                            {
                                var attacked = _obj as Entity;
                                if (Kernel.GetDistance(client.Entity.X, client.Entity.Y, attacked.X, attacked.Y) <=
                                    spell.Range)
                                {
                                    if (Game.Attacking.Handle.CanAttack(client.Entity, attacked, spell,
                                        attack.AttackType == Attack.Melee))
                                    {
                                        uint damage = Game.Attacking.Calculate.Melee(client.Entity, attacked,
                                            ref attack);
                                        damage = (UInt32)(damage / 2);
                                        suse.Effect1 = attack.Effect1;

                                        Game.Attacking.Handle.ReceiveAttack(client.Entity, attacked, attack, ref damage, spell);

                                        suse.AddTarget(attacked, damage, attack);
                                    }
                                }
                            }
                        }
                        client.SendScreen(suse, true);
                    }
                }
            }
            #endregion
            #region BackFire
            if (client.Entity.ContainsFlag3((ulong)Update.Flags3.BackFire))
            {
                if (Now > client.Entity.BackFireStamp.AddSeconds(10))
                    client.Entity.RemoveFlag3((ulong)Update.Flags3.BackFire);
            }
            #endregion
            #endregion
            #region Wanted
            if (client.Entity.inkillmode == 1)
            {
                if (client.Entity.wantedeffect.AddSeconds(2) < Time32.Now)
                {
                    client.Entity.wantedeffect = Time32.Now;
                    client.Entity.Update(_String.Effect, "juren", true);
                }
            }
            if (client.Entity.inkillmode == 1)
            {
                if (client.Entity.KillerTime.AddHours(3) < DateTime.Now)
                {
                    client.Send(new Network.GamePackets.Message("" + client.Entity.Name + "  Got :" + (client.Entity.KillerCps / 2) + "Forme Wonted System FOr No One Can Kill Him ", System.Drawing.Color.Red, Network.GamePackets.Message.Qualifier));
                    client.Entity.inkillmode = 0;
                    client.Entity.ConquerPoints += (client.Entity.KillerCps / 2);
                    Program.AddCpsWin(client.Entity.Name + " Won " + (client.Entity.KillerCps / 2) + " Cps From  Wanted Hes Is Serviv :");
                    client.Entity.KillerCps = 0;
                    EntityTable.KillerTime(client);
                }
            }
            #endregion
            #region AutoHunting
            if (client.Entity.ContainsFlag3((uint)Update.Flags3.AutoHunting))
            {
                if (Now > client.Entity.AutoHuntStamp.AddMinutes(15))
                {
                    client.Entity.RemoveFlag3((uint)Update.Flags3.AutoHunting);
                }
            }
            #endregion
            #region Intensify
            if (client.Entity.IntensifyPercent != 0)
            {
                if (Now > client.Entity.IntensifyStamp.AddSeconds(5))
                {
                    client.Entity.AddFlag(Update.Flags.Intensify);
                }
            }
            #endregion
            #region AzureShield
            if (client.Entity.ContainsFlag2(Network.GamePackets.Update.Flags2.AzureShield))
            {
                if (Now > client.Entity.MagicShieldStamp.AddSeconds(client.Entity.MagicShieldTime))
                {
                    client.Entity.RemoveFlag2(Network.GamePackets.Update.Flags2.AzureShield);
                }
            }
            #endregion
            #region Blade Flurry
            if (client.Entity.ContainsFlag3(Update.Flags3.BladeFlurry))
            {
                if (Time32.Now > client.Entity.BladeFlurryStamp.AddSeconds(45))
                {
                    client.Entity.RemoveFlag3(Update.Flags3.BladeFlurry);
                }
            }
            #endregion
            #region Flustered
            if (client.Entity.ContainsFlag(Update.Flags.Frightened))
            {
                if (client.RaceFrightened)
                {
                    if (Now > client.FrightenStamp.AddSeconds(20))
                    {
                        client.RaceFrightened = false;
                        {
                            GameCharacterUpdates update = new GameCharacterUpdates(true);
                            update.UID = client.Entity.UID;
                            update.Remove(GameCharacterUpdates.Flustered);
                            client.SendScreen(update, true);
                        }
                        client.Entity.RemoveFlag(Update.Flags.Frightened);
                    }
                    else
                    {
                        int rand;
                        ushort x, y;
                        do
                        {
                            rand = Kernel.Random.Next(Game.Map.XDir.Length);
                            x = (ushort)(client.Entity.X + Game.Map.XDir[rand]);
                            y = (ushort)(client.Entity.Y + Game.Map.YDir[rand]);
                        }
                        while (!client.Map.Floor[x, y, MapObjectType.Entity]);
                        client.Entity.Facing = Kernel.GetAngle(
                            client.Entity.X, client.Entity.Y, x, y);
                        client.Entity.X = x;
                        client.Entity.Y = y;

                        client.SendScreen(
                            new TwoMovements()
                            {
                                EntityCount = 1,
                                Facing = client.Entity.Facing,
                                FirstEntity = client.Entity.UID,
                                WalkType = 9,
                                X = client.Entity.X,
                                Y = client.Entity.Y,
                                MovementType = TwoMovements.Walk
                            }, true);
                    }
                }
            }
            #endregion
            #region Stunned
            if (client.Entity.Stunned)
            {
                if (Now > client.Entity.StunStamp.AddMilliseconds(2000))
                {
                    client.Entity.Stunned = false;
                }
            }
            #endregion
            #region Frozen
            if (client.Entity.ContainsFlag(Update.Flags.Freeze))
            {
                if (Now > client.Entity.FrozenStamp.AddSeconds(client.Entity.FrozenTime))
                {
                    client.Entity.FrozenD = false;
                    client.Entity.FrozenTime = 0;
                    client.Entity.RemoveFlag(Update.Flags.Freeze);

                    GameCharacterUpdates update = new GameCharacterUpdates(true);
                    update.UID = client.Entity.UID;
                    update.Remove(GameCharacterUpdates.Freeze);
                    client.SendScreen(update, true);
                }
            }
            #endregion
            #region IceBlock
            if (client.Entity.ContainsFlag((ulong)Update.Flags.FreezeSmall))
            {
                if (Now > client.FrightenStamp.AddSeconds(client.Entity.Fright))
                {
                    GameCharacterUpdates update = new GameCharacterUpdates(true);
                    update.UID = client.Entity.UID;
                    update.Remove(GameCharacterUpdates.Dizzy);
                    client.SendScreen(update, true);
                    client.Entity.RemoveFlag((ulong)Update.Flags.FreezeSmall);
                }
                else
                {
                    int rand;
                    ushort x, y;
                    do
                    {
                        rand = Kernel.Random.Next(Game.Map.XDir.Length);
                        x = (ushort)(client.Entity.X + Game.Map.XDir[rand]);
                        y = (ushort)(client.Entity.Y + Game.Map.YDir[rand]);
                    }
                    while (!client.Map.Floor[x, y, MapObjectType.Entity]);
                    client.Entity.Facing = Kernel.GetAngle(client.Entity.X, client.Entity.Y, x, y);
                    client.Entity.X = x;
                    client.Entity.Y = y;
                    client.SendScreen(new TwoMovements()
                    {
                        EntityCount = 1,
                        Facing = client.Entity.Facing,
                        FirstEntity = client.Entity.UID,
                        WalkType = 9,
                        X = client.Entity.X,
                        Y = client.Entity.Y,
                        MovementType = TwoMovements.Walk
                    }, true);
                }
            }
            #endregion
            #region Dizzy
            if (client.Entity.ContainsFlag(Update.Flags.Dizzy))
            {
                if (client.RaceDizzy)
                {
                    if (Now > client.DizzyStamp.AddSeconds(5))
                    {
                        client.RaceDizzy = false;
                        {
                            GameCharacterUpdates update = new GameCharacterUpdates(true);
                            update.UID = client.Entity.UID;
                            update.Remove(GameCharacterUpdates.Dizzy);
                            client.SendScreen(update);
                        }
                        client.Entity.RemoveFlag(Update.Flags.Dizzy);
                    }
                }
            }
            #endregion
            #region Confused
            if (client.Entity.ContainsFlag(Update.Flags.Confused))
            {
                if (Now > client.FrightenStamp.AddSeconds(15))
                {
                    client.RaceFrightened = false;
                    {
                        GameCharacterUpdates update = new GameCharacterUpdates(true);
                        update.UID = client.Entity.UID;
                        update.Remove(GameCharacterUpdates.Flustered);
                        client.SendScreen(update);
                    }
                    client.Entity.RemoveFlag(Update.Flags.Confused);
                }
            }
            #endregion
            #region Divine Shield
            if (client.Entity.ContainsFlag(Update.Flags.GodlyShield))
            {
                if (Now > client.GuardStamp.AddSeconds(10))
                {
                    client.RaceGuard = false;
                    {
                        GameCharacterUpdates update = new GameCharacterUpdates(true);
                        update.UID = client.Entity.UID;
                        update.Remove(GameCharacterUpdates.DivineShield);
                        client.SendScreen(update);
                    }
                    client.Entity.RemoveFlag(Update.Flags.GodlyShield);
                }
            }
            #endregion
            #region Extra Speed
            if (client.Entity.ContainsFlag(Update.Flags.OrangeSparkles) && !client.InQualifier())
            {
                if (Time32.Now > client.RaceExcitementStamp.AddSeconds(15))
                {
                    var upd = new GameCharacterUpdates(true)
                    {
                        UID = client.Entity.UID
                    };
                    upd.Remove(GameCharacterUpdates.Accelerated);
                    client.SendScreen(upd);
                    client.SpeedChange = null;
                    client.Entity.RemoveFlag(Update.Flags.OrangeSparkles);
                }
            }
            #endregion
            #region Decelerated
            if (client.Entity.ContainsFlag(Update.Flags.PurpleSparkles) && !client.InQualifier())
            {
                if (Time32.Now > client.DecelerateStamp.AddSeconds(10))
                {
                    {
                        client.RaceDecelerated = false;
                        var upd = new GameCharacterUpdates(true)
                        {
                            UID = client.Entity.UID
                        };
                        upd.Remove(GameCharacterUpdates.Decelerated);
                        client.SendScreen(upd);
                        client.SpeedChange = null;
                    }
                    client.Entity.RemoveFlag(Update.Flags.PurpleSparkles);
                }
            }
            #endregion
            #region ShockDaze
            if (client.Entity.ContainsFlag((ulong)Update.Flags.Stun))
            {
                if (Now > client.Entity.ShockStamp.AddSeconds(client.Entity.Shock))
                {
                    client.Entity.RemoveFlag((ulong)Update.Flags.Stun);
                }
            }
            #endregion
            #region ChaosCycle
            if (client.Entity.ContainsFlag((ulong)Update.Flags.ChaosCycle))
            {
                if (Now > client.FrightenStamp.AddSeconds(5))
                {
                    client.RaceFrightened = false;
                    {
                        GameCharacterUpdates update = new GameCharacterUpdates(true);
                        update.UID = client.Entity.UID;
                        update.Remove(GameCharacterUpdates.Flustered);
                        client.SendScreen(update);
                    }
                    client.Entity.RemoveFlag((ulong)Update.Flags.ChaosCycle);
                }
            }
            #endregion
            #region FreezeSmall
            if (client.Entity.ContainsFlag((ulong)Update.Flags.FreezeSmall))
            {
                // if (client.RaceFrightened)
                {
                    if (Now > client.FrightenStamp.AddSeconds(20))
                    {
                        client.RaceFrightened = false;
                        {
                            GameCharacterUpdates update = new GameCharacterUpdates(true);
                            update.UID = client.Entity.UID;
                            update.Remove(GameCharacterUpdates.Flustered);
                            client.SendScreen(update, true);
                        }
                        client.Entity.RemoveFlag((ulong)Update.Flags.FreezeSmall);
                    }
                    else
                    {
                        int rand;
                        ushort x, y;
                        do
                        {
                            rand = Kernel.Random.Next(Game.Map.XDir.Length);
                            x = (ushort)(client.Entity.X + Game.Map.XDir[rand]);
                            y = (ushort)(client.Entity.Y + Game.Map.YDir[rand]);
                        }
                        while (!client.Map.Floor[x, y, MapObjectType.Entity]);
                        client.Entity.Facing = Kernel.GetAngle(client.Entity.X, client.Entity.Y, x, y);
                        client.Entity.X = x;
                        client.Entity.Y = y;
                        client.SendScreen(new TwoMovements()
                        {
                            EntityCount = 1,
                            Facing = client.Entity.Facing,
                            FirstEntity = client.Entity.UID,
                            WalkType = 9,
                            X = client.Entity.X,
                            Y = client.Entity.Y,
                            MovementType = TwoMovements.Walk
                        }, true);
                    }
                }
            }
            #endregion
            #region CTF Flag
            if (client.Entity.ContainsFlag2(Update.Flags2.CarryingFlag))
            {
                if (Time32.Now > client.Entity.FlagStamp.AddSeconds(60))
                {
                    client.Entity.RemoveFlag2(Update.Flags2.CarryingFlag);
                }
            }
            #endregion
            #region Congelado
            if (client.Entity.ContainsFlag(Update.Flags2.Congelado))
            {
                if (DateTime.Now > client.Entity.CongeladoTimeStamp.AddSeconds(client.Entity.CongeladoTime))
                {
                    client.Entity.RemoveFlag(Update.Flags2.Congelado);
                }
            }
            #endregion
            #region Cursed
            if (client.Entity.ContainsFlag(Update.Flags.Cursed))
            {
                if (Time32.Now > client.Entity.Cursed.AddSeconds(300))
                {
                    client.Entity.RemoveFlag(Update.Flags.Cursed);
                }
            }
            #endregion
            #region SuperCycloneStamp
            if (client.Entity.ContainsFlag3((uint)Update.Flags3.SuperCyclone))
            {
                if (Time32.Now > client.Entity.SuperCycloneStamp.AddSeconds(45))
                {
                    client.Entity.RemoveFlag3((uint)Update.Flags3.SuperCyclone);
                }
            }
            #endregion
            #region DragonCyclone
            if (client.Entity.ContainsFlag3(Update.Flags3.DragonCyclone))
            {
                if (Time32.Now > client.Entity.DragonCycloneStamp.AddSeconds(45))
                {
                    client.Entity.RemoveFlag3(Update.Flags3.DragonCyclone);
                }
            }
            #endregion
            #region DragonFury
            if (client.Entity.ContainsFlag3(Update.Flags3.DragonFury))
            {
                if (Time32.Now > client.Entity.DragonFuryStamp.AddSeconds(client.Entity.DragonFuryTime))
                {
                    client.Entity.RemoveFlag3(Update.Flags3.DragonFury);

                    Network.GamePackets.Update upgrade = new Network.GamePackets.Update(true);
                    upgrade.UID = client.Entity.UID;
                    upgrade.Append(74
                        , 0
                        , 0, 0, 0);
                    client.Entity.Owner.Send(upgrade.ToArray());
                }
            }
            #endregion
            #region DragonFlow
            if (client.Entity.ContainsFlag3(Update.Flags3.DragonFlow))
            {
                if (Time32.Now > client.Entity.DragonFlowStamp.AddSeconds(8))
                {
                    if (client.Spells.ContainsKey(12270))
                    {
                        var spell = Database.SpellTable.GetSpell(client.Spells[12270].ID, client.Spells[12270].Level);
                        if (spell != null)
                        {
                            int stamina = 100;
                            if (client.Entity.HeavenBlessing > 0)
                                stamina += 50;
                            if (client.Entity.Stamina != stamina)
                            {
                                client.Entity.Stamina += 20;
                                if (client.Entity.ContainsFlag3(Update.Flags3.DragonCyclone))
                                    if (client.Entity.Stamina != stamina)
                                        client.Entity.Stamina += 10;
                                _String str = new _String(true);
                                str.UID = client.Entity.UID;
                                str.TextsCount = 1;
                                str.Type = _String.Effect;
                                str.Texts.Add("leedragonblood");
                                client.SendScreen(str, true);
                            }
                        }
                    }
                    client.Entity.DragonFlowStamp = Time32.Now;
                }
            }
            #endregion
            #region DragonSwing
            //if (client.Entity.ContainsFlag3(Update.Flags3.DragonSwing))
            //{
            //    if (Time32.Now > client.Entity.DragonSwingStamp.AddSeconds(160))
            //    {
            //        client.Entity.RemoveFlag3(Update.Flags3.DragonSwing);
            //        client.Entity.OnDragonSwing = false;
            //        Update upgrade = new Update(true);
            //        upgrade.UID = client.Entity.UID;
            //        upgrade.Append(Update.DragonSwing, 0, 0, 0, 0);
            //        client.Entity.Owner.Send(upgrade.ToArray());
            //    }
            //}
            #endregion
            #region The-Monster
            #region BigMonster [SavageBone]
            #region ThrillingSpook
            if (DateTime.Now.Minute == 45 && DateTime.Now.Second == 10)
            {
                ushort x = 0, y = 0;
                ushort MapID = 39984;
                y = 290;
                x = 152;
                uint id = 4172;
                string name = "ThrillingSpook";
                if (Database.DMaps.LoadMap(MapID))
                {
                    if (Program.ThrillingSpook)
                    {
                        if (Kernel.Maps.ContainsKey(MapID))
                        {
                            var Map = Kernel.Maps[MapID];
                            if (Database.MonsterInformation.MonsterInformations.ContainsKey(id))
                            {
                                Database.MonsterInformation mt = Database.MonsterInformation.MonsterInformations[id];
                                mt.BoundX = x;
                                Program.ThrillingSpook = false;
                                mt.BoundY = y;
                                Entity entity = new Entity(EntityFlag.Monster, false);
                                entity.MapObjType = MapObjectType.Monster;
                                entity.MonsterInfo = mt.Copy();
                                entity.MonsterInfo.Owner = entity;
                                entity.Name = mt.Name;
                                entity.MinAttack = mt.MinAttack;
                                entity.MaxAttack = entity.MagicAttack = mt.MaxAttack;
                                entity.Hitpoints = entity.MaxHitpoints = mt.Hitpoints;
                                entity.Defence = mt.Defence;
                                entity.Body = mt.Mesh;
                                entity.Level = mt.Level;
                                entity.UID = Map.EntityUIDCounter.Next;
                                entity.MapID = MapID;
                                entity.X = x;
                                entity.Boss = 1;
                                entity.Y = y;
                                if (x == 0 || y == 0)
                                {
                                    var cord = Map.RandomCoordinates();
                                    entity.X = cord.Item1;
                                    entity.Y = cord.Item2;
                                    do
                                    {
                                        cord = Map.RandomCoordinates();
                                        entity.X = cord.Item1;
                                        entity.Y = cord.Item2;
                                    }
                                    while (!Map.Floor[entity.X, entity.Y, MapObjectType.Monster]);
                                }

                                Map.AddEntity(entity);
                                Network.GamePackets._String stringPacket =
                                new Network.GamePackets._String(true);
                                stringPacket.UID = entity.UID;
                                stringPacket.Type = Network.GamePackets._String.Effect;
                                stringPacket.Texts.Add("MBStandard");
                                Data data = new Data(true);
                                data.UID = entity.UID;
                                data.ID = Network.GamePackets.Data.AddEntity;
                                data.wParam1 = entity.X;
                                data.wParam2 = entity.Y;
                                foreach (Client.GameState clllient in Program.Values)
                                {
                                    if (clllient.Map.ID == entity.MapID)
                                    {
                                        if (Kernel.GetDistance(clllient.Entity.X, clllient.Entity.Y, entity.X, entity.Y) <
                                            Constants.nScreenDistance)
                                        {
                                            entity.SendSpawn(clllient, false);
                                            clllient.Send(stringPacket);
                                            clllient.Send(data);
                                            if (entity.MaxHitpoints > 65535)
                                            {
                                                Update upd = new Update(true) { UID = entity.UID };
                                                upd.Append(Update.MaxHitpoints, entity.MaxHitpoints);
                                                upd.Append(Update.Hitpoints, entity.Hitpoints);
                                                clllient.Send(upd);
                                            }

                                        }
                                    }
                                }
                                foreach (var client10 in Program.Values)
                                {
                                    client10.Entity.SendSysMessage(name + " has appeared.  Hurry and go defeat the beast!");
                                    client10.MessageBox(name + " has appeared Would you Want to Kill-Monster?",
                                   (p) => { p.Entity.Teleport(MapID, x, y); }, null, 20);
                                }
                            }
                        }
                    }
                }
            }
            #endregion
            #region SnowBanshee
            if (DateTime.Now.Minute == 30 && DateTime.Now.Second == 10)
            {
                ushort x = 0, y = 0;
                ushort MapID = 39984;
                y = 226;
                x = 360;
                uint id = 4171;
                string name = "SnowBanshee";
                if (Database.DMaps.LoadMap(MapID))
                {
                    if (Program.SnowBa)
                    {
                        if (Kernel.Maps.ContainsKey(MapID))
                        {
                            var Map = Kernel.Maps[MapID];
                            if (Database.MonsterInformation.MonsterInformations.ContainsKey(id))
                            {
                                Database.MonsterInformation mt = Database.MonsterInformation.MonsterInformations[id];
                                mt.BoundX = x;
                                Program.SnowBa = false;
                                mt.BoundY = y;
                                Entity entity = new Entity(EntityFlag.Monster, false);
                                entity.MapObjType = MapObjectType.Monster;
                                entity.MonsterInfo = mt.Copy();
                                entity.MonsterInfo.Owner = entity;
                                entity.Name = mt.Name;
                                entity.MinAttack = mt.MinAttack;
                                entity.MaxAttack = entity.MagicAttack = mt.MaxAttack;
                                entity.Hitpoints = entity.MaxHitpoints = mt.Hitpoints;
                                entity.Defence = mt.Defence;
                                entity.Body = mt.Mesh;
                                entity.Level = mt.Level;
                                entity.UID = Map.EntityUIDCounter.Next;
                                entity.MapID = MapID;
                                entity.X = x;
                                entity.Boss = 1;
                                entity.Y = y;
                                if (x == 0 || y == 0)
                                {
                                    var cord = Map.RandomCoordinates();
                                    entity.X = cord.Item1;
                                    entity.Y = cord.Item2;
                                    do
                                    {
                                        cord = Map.RandomCoordinates();
                                        entity.X = cord.Item1;
                                        entity.Y = cord.Item2;
                                    }
                                    while (!Map.Floor[entity.X, entity.Y, MapObjectType.Monster]);
                                }

                                Map.AddEntity(entity);
                                Network.GamePackets._String stringPacket =
                                new Network.GamePackets._String(true);
                                stringPacket.UID = entity.UID;
                                stringPacket.Type = Network.GamePackets._String.Effect;
                                stringPacket.Texts.Add("MBStandard");
                                Data data = new Data(true);
                                data.UID = entity.UID;
                                data.ID = Network.GamePackets.Data.AddEntity;
                                data.wParam1 = entity.X;
                                data.wParam2 = entity.Y;
                                foreach (Client.GameState clllient in Program.Values)
                                {
                                    if (clllient.Map.ID == entity.MapID)
                                    {
                                        if (Kernel.GetDistance(clllient.Entity.X, clllient.Entity.Y, entity.X, entity.Y) <
                                            Constants.nScreenDistance)
                                        {
                                            entity.SendSpawn(clllient, false);
                                            clllient.Send(stringPacket);
                                            clllient.Send(data);
                                            if (entity.MaxHitpoints > 65535)
                                            {
                                                Update upd = new Update(true) { UID = entity.UID };
                                                upd.Append(Update.MaxHitpoints, entity.MaxHitpoints);
                                                upd.Append(Update.Hitpoints, entity.Hitpoints);
                                                clllient.Send(upd);
                                            }

                                        }
                                    }
                                }
                                foreach (var client10 in Program.Values)
                                {
                                    client10.Entity.SendSysMessage(name + " has appeared.  Hurry and go defeat the beast!");
                                    client10.MessageBox(name + " has appeared Would you Want to Kill-Monster?",
                                   (p) => { p.Entity.Teleport(MapID, x, y); }, null, 20);
                                }
                            }
                        }
                    }
                }
            }
            #endregion
            #region NemesisTyrant
            if (DateTime.Now.Minute == 15 && DateTime.Now.Second == 10)
            {
                ushort x = 0, y = 0;
                ushort MapID = 39984;
                y = 183;
                x = 132;
                uint id = 4220;
                string name = "NemesisTyrant";
                if (Database.DMaps.LoadMap(MapID))
                {
                    if (Program.Nemesis)
                    {
                        if (Kernel.Maps.ContainsKey(MapID))
                        {
                            var Map = Kernel.Maps[MapID];
                            if (Database.MonsterInformation.MonsterInformations.ContainsKey(id))
                            {
                                Database.MonsterInformation mt = Database.MonsterInformation.MonsterInformations[id];
                                mt.BoundX = x;
                                Program.Nemesis = false;
                                mt.BoundY = y;
                                Entity entity = new Entity(EntityFlag.Monster, false);
                                entity.MapObjType = MapObjectType.Monster;
                                entity.MonsterInfo = mt.Copy();
                                entity.MonsterInfo.Owner = entity;
                                entity.Name = mt.Name;
                                entity.MinAttack = mt.MinAttack;
                                entity.MaxAttack = entity.MagicAttack = mt.MaxAttack;
                                entity.Hitpoints = entity.MaxHitpoints = mt.Hitpoints;
                                entity.Defence = mt.Defence;
                                entity.Body = mt.Mesh;
                                entity.Level = mt.Level;
                                entity.UID = Map.EntityUIDCounter.Next;
                                entity.MapID = MapID;
                                entity.X = x;
                                entity.Boss = 1;
                                entity.Y = y;
                                if (x == 0 || y == 0)
                                {
                                    var cord = Map.RandomCoordinates();
                                    entity.X = cord.Item1;
                                    entity.Y = cord.Item2;
                                    do
                                    {
                                        cord = Map.RandomCoordinates();
                                        entity.X = cord.Item1;
                                        entity.Y = cord.Item2;
                                    }
                                    while (!Map.Floor[entity.X, entity.Y, MapObjectType.Monster]);
                                }

                                Map.AddEntity(entity);
                                Network.GamePackets._String stringPacket =
                                new Network.GamePackets._String(true);
                                stringPacket.UID = entity.UID;
                                stringPacket.Type = Network.GamePackets._String.Effect;
                                stringPacket.Texts.Add("MBStandard");
                                Data data = new Data(true);
                                data.UID = entity.UID;
                                data.ID = Network.GamePackets.Data.AddEntity;
                                data.wParam1 = entity.X;
                                data.wParam2 = entity.Y;
                                foreach (Client.GameState clllient in Program.Values)
                                {
                                    if (clllient.Map.ID == entity.MapID)
                                    {
                                        if (Kernel.GetDistance(clllient.Entity.X, clllient.Entity.Y, entity.X, entity.Y) <
                                            Constants.nScreenDistance)
                                        {
                                            entity.SendSpawn(clllient, false);
                                            clllient.Send(stringPacket);
                                            clllient.Send(data);
                                            if (entity.MaxHitpoints > 65535)
                                            {
                                                Update upd = new Update(true) { UID = entity.UID };
                                                upd.Append(Update.MaxHitpoints, entity.MaxHitpoints);
                                                upd.Append(Update.Hitpoints, entity.Hitpoints);
                                                clllient.Send(upd);
                                            }

                                        }
                                    }
                                }
                                foreach (var client10 in Program.Values)
                                {
                                    client10.Entity.SendSysMessage(name + " has appeared.  Hurry and go defeat the beast!");
                                    client10.MessageBox(name + " has appeared Would you Want to Kill-Monster?",
                                   (p) => { p.Entity.Teleport(MapID, x, y); }, null, 20);
                                }
                            }
                        }
                    }
                }
            }
            #endregion
            #region TeratoDragon
            if ((DateTime.Now.Minute == 00 && DateTime.Now.Second == 10))
            {
                ushort x = 0, y = 0;
                ushort MapID = 39984;
                y = 93;
                x = 212;
                uint id = 4152;
                string name = "TeratoDragon"; ;
                if (Database.DMaps.LoadMap(MapID))
                {
                    if (Program.TeratoDragon)
                    {
                        if (Kernel.Maps.ContainsKey(MapID))
                        {
                            var Map = Kernel.Maps[MapID];
                            if (Database.MonsterInformation.MonsterInformations.ContainsKey(id))
                            {
                                Database.MonsterInformation mt = Database.MonsterInformation.MonsterInformations[id];
                                mt.BoundX = x;
                                Program.TeratoDragon = false;
                                mt.BoundY = y;
                                Entity entity = new Entity(EntityFlag.Monster, false);
                                entity.MapObjType = MapObjectType.Monster;
                                entity.MonsterInfo = mt.Copy();
                                entity.MonsterInfo.Owner = entity;
                                entity.Name = mt.Name;
                                entity.MinAttack = mt.MinAttack;
                                entity.MaxAttack = entity.MagicAttack = mt.MaxAttack;
                                entity.Hitpoints = entity.MaxHitpoints = mt.Hitpoints;
                                entity.Defence = mt.Defence;
                                entity.Body = mt.Mesh;
                                entity.Level = mt.Level;
                                entity.UID = Map.EntityUIDCounter.Next;
                                entity.MapID = MapID;
                                entity.X = x;
                                entity.Boss = 1;
                                entity.Y = y;
                                if (x == 0 || y == 0)
                                {
                                    var cord = Map.RandomCoordinates();
                                    entity.X = cord.Item1;
                                    entity.Y = cord.Item2;
                                    do
                                    {
                                        cord = Map.RandomCoordinates();
                                        entity.X = cord.Item1;
                                        entity.Y = cord.Item2;
                                    }
                                    while (!Map.Floor[entity.X, entity.Y, MapObjectType.Monster]);
                                }

                                Map.AddEntity(entity);
                                Network.GamePackets._String stringPacket =
                                new Network.GamePackets._String(true);
                                stringPacket.UID = entity.UID;
                                stringPacket.Type = Network.GamePackets._String.Effect;
                                stringPacket.Texts.Add("MBStandard");
                                Data data = new Data(true);
                                data.UID = entity.UID;
                                data.ID = Network.GamePackets.Data.AddEntity;
                                data.wParam1 = entity.X;
                                data.wParam2 = entity.Y;
                                foreach (Client.GameState clllient in Program.Values)
                                {
                                    if (clllient.Map.ID == entity.MapID)
                                    {
                                        if (Kernel.GetDistance(clllient.Entity.X, clllient.Entity.Y, entity.X, entity.Y) <
                                            Constants.nScreenDistance)
                                        {
                                            entity.SendSpawn(clllient, false);
                                            clllient.Send(stringPacket);
                                            clllient.Send(data);
                                            if (entity.MaxHitpoints > 65535)
                                            {
                                                Update upd = new Update(true) { UID = entity.UID };
                                                upd.Append(Update.MaxHitpoints, entity.MaxHitpoints);
                                                upd.Append(Update.Hitpoints, entity.Hitpoints);
                                                clllient.Send(upd);
                                            }

                                        }
                                    }
                                }
                                foreach (var client10 in Program.Values)
                                {
                                    client10.Entity.SendSysMessage(name + " has appeared.  Hurry and go defeat the beast!");
                                    client10.MessageBox(name + " has appeared Would you Want to Kill-Monster?",
                                   (p) => { p.Entity.Teleport(MapID, x, y); }, null, 20);
                                }
                            }
                        }
                    }
                }
            }
            #endregion
            #endregion
            #region BigMonster [Stone]
            #region Shanghi
            if ((DateTime.Now.Minute == 09 && DateTime.Now.Second == 10))
            {
                ushort x = 0, y = 0;
                ushort MapID = 39990;
                y = 177;
                x = 114;
                uint id = 417109;
                string name = "Shanghi";
                if (Database.DMaps.LoadMap(MapID))
                {
                    if (Program.Shangi)
                    {
                        if (Kernel.Maps.ContainsKey(MapID))
                        {
                            var Map = Kernel.Maps[MapID];
                            if (Database.MonsterInformation.MonsterInformations.ContainsKey(id))
                            {
                                Database.MonsterInformation mt = Database.MonsterInformation.MonsterInformations[id];
                                mt.BoundX = x;
                                Program.Shangi = false;
                                mt.BoundY = y;
                                Entity entity = new Entity(EntityFlag.Monster, false);
                                entity.MapObjType = MapObjectType.Monster;
                                entity.MonsterInfo = mt.Copy();
                                entity.MonsterInfo.Owner = entity;
                                entity.Name = mt.Name;
                                entity.MinAttack = mt.MinAttack;
                                entity.MaxAttack = entity.MagicAttack = mt.MaxAttack;
                                entity.Hitpoints = entity.MaxHitpoints = mt.Hitpoints;
                                entity.Defence = mt.Defence;
                                entity.Body = mt.Mesh;
                                entity.Level = mt.Level;
                                entity.UID = Map.EntityUIDCounter.Next;
                                entity.MapID = MapID;
                                entity.X = x;
                                entity.Boss = 1;
                                entity.Y = y;
                                if (x == 0 || y == 0)
                                {
                                    var cord = Map.RandomCoordinates();
                                    entity.X = cord.Item1;
                                    entity.Y = cord.Item2;
                                    do
                                    {
                                        cord = Map.RandomCoordinates();
                                        entity.X = cord.Item1;
                                        entity.Y = cord.Item2;
                                    }
                                    while (!Map.Floor[entity.X, entity.Y, MapObjectType.Monster]);
                                }

                                Map.AddEntity(entity);
                                Network.GamePackets._String stringPacket =
                new Network.GamePackets._String(true);
                                stringPacket.UID = entity.UID;
                                stringPacket.Type = Network.GamePackets._String.Effect;
                                stringPacket.Texts.Add("MBStandard");
                                Data data = new Data(true);
                                data.UID = entity.UID;
                                data.ID = Network.GamePackets.Data.AddEntity;
                                data.wParam1 = entity.X;
                                data.wParam2 = entity.Y;
                                foreach (Client.GameState clllient in Program.Values)
                                {
                                    if (clllient.Map.ID == entity.MapID)
                                    {
                                        if (Kernel.GetDistance(clllient.Entity.X, clllient.Entity.Y, entity.X, entity.Y) <
                                            Constants.nScreenDistance)
                                        {
                                            entity.SendSpawn(clllient, false);
                                            clllient.Send(stringPacket);
                                            clllient.Send(data);
                                            if (entity.MaxHitpoints > 65535)
                                            {
                                                Update upd = new Update(true) { UID = entity.UID };
                                                upd.Append(Update.MaxHitpoints, entity.MaxHitpoints);
                                                upd.Append(Update.Hitpoints, entity.Hitpoints);
                                                clllient.Send(upd);
                                            }

                                        }
                                    }
                                }
                                foreach (var client10 in Program.Values)
                                {
                                    client10.Entity.SendSysMessage(name + " has appeared.  Hurry and go defeat the beast!");
                                    client10.MessageBox(name + " has appeared Would you Want to Kill-Monster?",
                                   (p) => { p.Entity.Teleport(MapID, x, y); }, null, 20);
                                }
                            }
                        }
                    }
                }
            }
            #endregion
            #region Destructive
            if ((DateTime.Now.Minute == 18 && DateTime.Now.Second == 10))
            {
                ushort x = 0, y = 0;
                ushort MapID = 39990;
                y = 266;
                x = 159;
                uint id = 417107;
                string name = "destructive";
                if (Database.DMaps.LoadMap(MapID))
                {
                    if (Program.Destructive)
                    {
                        if (Kernel.Maps.ContainsKey(MapID))
                        {
                            var Map = Kernel.Maps[MapID];
                            if (Database.MonsterInformation.MonsterInformations.ContainsKey(id))
                            {
                                Database.MonsterInformation mt = Database.MonsterInformation.MonsterInformations[id];
                                mt.BoundX = x;
                                Program.Destructive = false;
                                mt.BoundY = y;
                                Entity entity = new Entity(EntityFlag.Monster, false);
                                entity.MapObjType = MapObjectType.Monster;
                                entity.MonsterInfo = mt.Copy();
                                entity.MonsterInfo.Owner = entity;
                                entity.Name = mt.Name;
                                entity.MinAttack = mt.MinAttack;
                                entity.MaxAttack = entity.MagicAttack = mt.MaxAttack;
                                entity.Hitpoints = entity.MaxHitpoints = mt.Hitpoints;
                                entity.Defence = mt.Defence;
                                entity.Body = mt.Mesh;
                                entity.Level = mt.Level;
                                entity.UID = Map.EntityUIDCounter.Next;
                                entity.MapID = MapID;
                                entity.X = x;
                                entity.Boss = 1;
                                entity.Y = y;
                                if (x == 0 || y == 0)
                                {
                                    var cord = Map.RandomCoordinates();
                                    entity.X = cord.Item1;
                                    entity.Y = cord.Item2;
                                    do
                                    {
                                        cord = Map.RandomCoordinates();
                                        entity.X = cord.Item1;
                                        entity.Y = cord.Item2;
                                    }
                                    while (!Map.Floor[entity.X, entity.Y, MapObjectType.Monster]);
                                }

                                Map.AddEntity(entity);
                                Network.GamePackets._String stringPacket =
                new Network.GamePackets._String(true);
                                stringPacket.UID = entity.UID;
                                stringPacket.Type = Network.GamePackets._String.Effect;
                                stringPacket.Texts.Add("MBStandard");
                                Data data = new Data(true);
                                data.UID = entity.UID;
                                data.ID = Network.GamePackets.Data.AddEntity;
                                data.wParam1 = entity.X;
                                data.wParam2 = entity.Y;
                                foreach (Client.GameState clllient in Program.Values)
                                {
                                    if (clllient.Map.ID == entity.MapID)
                                    {
                                        if (Kernel.GetDistance(clllient.Entity.X, clllient.Entity.Y, entity.X, entity.Y) <
                                            Constants.nScreenDistance)
                                        {
                                            entity.SendSpawn(clllient, false);
                                            clllient.Send(stringPacket);
                                            clllient.Send(data);
                                            if (entity.MaxHitpoints > 65535)
                                            {
                                                Update upd = new Update(true) { UID = entity.UID };
                                                upd.Append(Update.MaxHitpoints, entity.MaxHitpoints);
                                                upd.Append(Update.Hitpoints, entity.Hitpoints);
                                                clllient.Send(upd);
                                            }

                                        }
                                    }
                                }
                                foreach (var client10 in Program.Values)
                                {
                                    client10.Entity.SendSysMessage(name + " has appeared.  Hurry and go defeat the beast!");
                                    client10.MessageBox(name + " has appeared Would you Want to Kill-Monster?",
                                   (p) => { p.Entity.Teleport(MapID, x, y); }, null, 20);
                                }
                            }
                        }
                    }
                }
            }
            #endregion
            #region DeadLady
            if ((DateTime.Now.Minute == 27 && DateTime.Now.Second == 10))
            {
                ushort x = 0, y = 0;
                ushort MapID = 39990;
                y = 345;
                x = 289;
                uint id = 417103;
                string name = "DeadLady";
                if (Database.DMaps.LoadMap(MapID))
                {
                    if (Program.DeadLady)
                    {
                        if (Kernel.Maps.ContainsKey(MapID))
                        {
                            var Map = Kernel.Maps[MapID];
                            if (Database.MonsterInformation.MonsterInformations.ContainsKey(id))
                            {
                                Database.MonsterInformation mt = Database.MonsterInformation.MonsterInformations[id];
                                mt.BoundX = x;
                                Program.DeadLady = false;
                                mt.BoundY = y;
                                Entity entity = new Entity(EntityFlag.Monster, false);
                                entity.MapObjType = MapObjectType.Monster;
                                entity.MonsterInfo = mt.Copy();
                                entity.MonsterInfo.Owner = entity;
                                entity.Name = mt.Name;
                                entity.MinAttack = mt.MinAttack;
                                entity.MaxAttack = entity.MagicAttack = mt.MaxAttack;
                                entity.Hitpoints = entity.MaxHitpoints = mt.Hitpoints;
                                entity.Defence = mt.Defence;
                                entity.Body = mt.Mesh;
                                entity.Level = mt.Level;
                                entity.UID = Map.EntityUIDCounter.Next;
                                entity.MapID = MapID;
                                entity.X = x;
                                entity.Boss = 1;
                                entity.Y = y;
                                if (x == 0 || y == 0)
                                {
                                    var cord = Map.RandomCoordinates();
                                    entity.X = cord.Item1;
                                    entity.Y = cord.Item2;
                                    do
                                    {
                                        cord = Map.RandomCoordinates();
                                        entity.X = cord.Item1;
                                        entity.Y = cord.Item2;
                                    }
                                    while (!Map.Floor[entity.X, entity.Y, MapObjectType.Monster]);
                                }

                                Map.AddEntity(entity);
                                Network.GamePackets._String stringPacket =
                new Network.GamePackets._String(true);
                                stringPacket.UID = entity.UID;
                                stringPacket.Type = Network.GamePackets._String.Effect;
                                stringPacket.Texts.Add("MBStandard");
                                Data data = new Data(true);
                                data.UID = entity.UID;
                                data.ID = Network.GamePackets.Data.AddEntity;
                                data.wParam1 = entity.X;
                                data.wParam2 = entity.Y;
                                foreach (Client.GameState clllient in Program.Values)
                                {
                                    if (clllient.Map.ID == entity.MapID)
                                    {
                                        if (Kernel.GetDistance(clllient.Entity.X, clllient.Entity.Y, entity.X, entity.Y) <
                                            Constants.nScreenDistance)
                                        {
                                            entity.SendSpawn(clllient, false);
                                            clllient.Send(stringPacket);
                                            clllient.Send(data);
                                            if (entity.MaxHitpoints > 65535)
                                            {
                                                Update upd = new Update(true) { UID = entity.UID };
                                                upd.Append(Update.MaxHitpoints, entity.MaxHitpoints);
                                                upd.Append(Update.Hitpoints, entity.Hitpoints);
                                                clllient.Send(upd);
                                            }

                                        }
                                    }
                                }
                                foreach (var client10 in Program.Values)
                                {
                                    client10.Entity.SendSysMessage(name + " has appeared.  Hurry and go defeat the beast!");
                                    client10.MessageBox(name + " has appeared Would you Want to Kill-Monster?",
                                   (p) => { p.Entity.Teleport(MapID, x, y); }, null, 20);
                                }
                            }
                        }
                    }
                }
            }
            #endregion
            #region DeadMan
            if ((DateTime.Now.Minute == 36 && DateTime.Now.Second == 10))
            {
                ushort x = 0, y = 0;
                ushort MapID = 39990;
                y = 273;
                x = 368;
                uint id = 417102;
                string name = "DeadMan";
                if (Database.DMaps.LoadMap(MapID))
                {
                    if (Program.DeadMan)
                    {
                        if (Kernel.Maps.ContainsKey(MapID))
                        {
                            var Map = Kernel.Maps[MapID];
                            if (Database.MonsterInformation.MonsterInformations.ContainsKey(id))
                            {
                                Database.MonsterInformation mt = Database.MonsterInformation.MonsterInformations[id];
                                mt.BoundX = x;
                                Program.DeadMan = false;
                                mt.BoundY = y;
                                Entity entity = new Entity(EntityFlag.Monster, false);
                                entity.MapObjType = MapObjectType.Monster;
                                entity.MonsterInfo = mt.Copy();
                                entity.MonsterInfo.Owner = entity;
                                entity.Name = mt.Name;
                                entity.MinAttack = mt.MinAttack;
                                entity.MaxAttack = entity.MagicAttack = mt.MaxAttack;
                                entity.Hitpoints = entity.MaxHitpoints = mt.Hitpoints;
                                entity.Defence = mt.Defence;
                                entity.Body = mt.Mesh;
                                entity.Level = mt.Level;
                                entity.UID = Map.EntityUIDCounter.Next;
                                entity.MapID = MapID;
                                entity.X = x;
                                entity.Boss = 1;
                                entity.Y = y;
                                if (x == 0 || y == 0)
                                {
                                    var cord = Map.RandomCoordinates();
                                    entity.X = cord.Item1;
                                    entity.Y = cord.Item2;
                                    do
                                    {
                                        cord = Map.RandomCoordinates();
                                        entity.X = cord.Item1;
                                        entity.Y = cord.Item2;
                                    }
                                    while (!Map.Floor[entity.X, entity.Y, MapObjectType.Monster]);
                                }

                                Map.AddEntity(entity);
                                Network.GamePackets._String stringPacket =
                new Network.GamePackets._String(true);
                                stringPacket.UID = entity.UID;
                                stringPacket.Type = Network.GamePackets._String.Effect;
                                stringPacket.Texts.Add("MBStandard");
                                Data data = new Data(true);
                                data.UID = entity.UID;
                                data.ID = Network.GamePackets.Data.AddEntity;
                                data.wParam1 = entity.X;
                                data.wParam2 = entity.Y;
                                foreach (Client.GameState clllient in Program.Values)
                                {
                                    if (clllient.Map.ID == entity.MapID)
                                    {
                                        if (Kernel.GetDistance(clllient.Entity.X, clllient.Entity.Y, entity.X, entity.Y) <
                                            Constants.nScreenDistance)
                                        {
                                            entity.SendSpawn(clllient, false);
                                            clllient.Send(stringPacket);
                                            clllient.Send(data);
                                            if (entity.MaxHitpoints > 65535)
                                            {
                                                Update upd = new Update(true) { UID = entity.UID };
                                                upd.Append(Update.MaxHitpoints, entity.MaxHitpoints);
                                                upd.Append(Update.Hitpoints, entity.Hitpoints);
                                                clllient.Send(upd);
                                            }

                                        }
                                    }
                                }
                                foreach (var client10 in Program.Values)
                                {
                                    client10.Entity.SendSysMessage(name + " has appeared.  Hurry and go defeat the beast!");
                                    client10.MessageBox(name + " has appeared Would you Want to Kill-Monster?",
                                   (p) => { p.Entity.Teleport(MapID, x, y); }, null, 20);
                                }
                            }
                        }
                    }
                }
            }
            #endregion
            #region Vampire
            if ((DateTime.Now.Minute == 45 && DateTime.Now.Second == 10))
            {
                ushort x = 0, y = 0;
                ushort MapID = 39990;
                y = 104;
                x = 226;
                uint id = 417114;
                string name = "Vampire";
                if (Database.DMaps.LoadMap(MapID))
                {
                    if (Program.Vampira)
                    {
                        if (Kernel.Maps.ContainsKey(MapID))
                        {
                            var Map = Kernel.Maps[MapID];
                            if (Database.MonsterInformation.MonsterInformations.ContainsKey(id))
                            {
                                Database.MonsterInformation mt = Database.MonsterInformation.MonsterInformations[id];
                                mt.BoundX = x;
                                Program.Vampira = false;
                                mt.BoundY = y;
                                Entity entity = new Entity(EntityFlag.Monster, false);
                                entity.MapObjType = MapObjectType.Monster;
                                entity.MonsterInfo = mt.Copy();
                                entity.MonsterInfo.Owner = entity;
                                entity.Name = mt.Name;
                                entity.MinAttack = mt.MinAttack;
                                entity.MaxAttack = entity.MagicAttack = mt.MaxAttack;
                                entity.Hitpoints = entity.MaxHitpoints = mt.Hitpoints;
                                entity.Defence = mt.Defence;
                                entity.Body = mt.Mesh;
                                entity.Level = mt.Level;
                                entity.UID = Map.EntityUIDCounter.Next;
                                entity.MapID = MapID;
                                entity.X = x;
                                entity.Boss = 1;
                                entity.Y = y;
                                if (x == 0 || y == 0)
                                {
                                    var cord = Map.RandomCoordinates();
                                    entity.X = cord.Item1;
                                    entity.Y = cord.Item2;
                                    do
                                    {
                                        cord = Map.RandomCoordinates();
                                        entity.X = cord.Item1;
                                        entity.Y = cord.Item2;
                                    }
                                    while (!Map.Floor[entity.X, entity.Y, MapObjectType.Monster]);
                                }

                                Map.AddEntity(entity);
                                Network.GamePackets._String stringPacket =
                new Network.GamePackets._String(true);
                                stringPacket.UID = entity.UID;
                                stringPacket.Type = Network.GamePackets._String.Effect;
                                stringPacket.Texts.Add("MBStandard");
                                Data data = new Data(true);
                                data.UID = entity.UID;
                                data.ID = Network.GamePackets.Data.AddEntity;
                                data.wParam1 = entity.X;
                                data.wParam2 = entity.Y;
                                foreach (Client.GameState clllient in Program.Values)
                                {
                                    if (clllient.Map.ID == entity.MapID)
                                    {
                                        if (Kernel.GetDistance(clllient.Entity.X, clllient.Entity.Y, entity.X, entity.Y) <
                                            Constants.nScreenDistance)
                                        {
                                            entity.SendSpawn(clllient, false);
                                            clllient.Send(stringPacket);
                                            clllient.Send(data);
                                            if (entity.MaxHitpoints > 65535)
                                            {
                                                Update upd = new Update(true) { UID = entity.UID };
                                                upd.Append(Update.MaxHitpoints, entity.MaxHitpoints);
                                                upd.Append(Update.Hitpoints, entity.Hitpoints);
                                                clllient.Send(upd);
                                            }

                                        }
                                    }
                                }
                                foreach (var client10 in Program.Values)
                                {
                                    client10.Entity.SendSysMessage(name + " has appeared.  Hurry and go defeat the beast!");
                                    client10.MessageBox(name + " has appeared Would you Want to Kill-Monster?",
                                   (p) => { p.Entity.Teleport(MapID, x, y); }, null, 20);
                                }
                            }
                        }
                    }
                }
            }
            #endregion
            #region SwordMaster
            if (DateTime.Now.Minute == 54 && DateTime.Now.Second == 05)
            {
                ushort x = 0, y = 0;
                ushort MapID = 39990;
                y = 83;
                x = 130;
                uint id = 4170;
                string name = "SwordMaster";
                if (Database.DMaps.LoadMap(MapID))
                {
                    if (Program.SwordMaster)
                    {
                        if (Kernel.Maps.ContainsKey(MapID))
                        {
                            var Map = Kernel.Maps[MapID];
                            if (Database.MonsterInformation.MonsterInformations.ContainsKey(id))
                            {
                                Database.MonsterInformation mt = Database.MonsterInformation.MonsterInformations[id];
                                mt.BoundX = x;
                                Program.SwordMaster = false;
                                mt.BoundY = y;
                                Entity entity = new Entity(EntityFlag.Monster, false);
                                entity.MapObjType = MapObjectType.Monster;
                                entity.MonsterInfo = mt.Copy();
                                entity.MonsterInfo.Owner = entity;
                                entity.Name = mt.Name;
                                entity.MinAttack = mt.MinAttack;
                                entity.MaxAttack = entity.MagicAttack = mt.MaxAttack;
                                entity.Hitpoints = entity.MaxHitpoints = mt.Hitpoints;
                                entity.Defence = mt.Defence;
                                entity.Body = mt.Mesh;
                                entity.Level = mt.Level;
                                entity.UID = Map.EntityUIDCounter.Next;
                                entity.MapID = MapID;
                                entity.X = x;
                                entity.Boss = 1;
                                entity.Y = y;
                                if (x == 0 || y == 0)
                                {
                                    var cord = Map.RandomCoordinates();
                                    entity.X = cord.Item1;
                                    entity.Y = cord.Item2;
                                    do
                                    {
                                        cord = Map.RandomCoordinates();
                                        entity.X = cord.Item1;
                                        entity.Y = cord.Item2;
                                    }
                                    while (!Map.Floor[entity.X, entity.Y, MapObjectType.Monster]);
                                }

                                Map.AddEntity(entity);
                                Network.GamePackets._String stringPacket =
                                new Network.GamePackets._String(true);
                                stringPacket.UID = entity.UID;
                                stringPacket.Type = Network.GamePackets._String.Effect;
                                stringPacket.Texts.Add("MBStandard");
                                Data data = new Data(true);
                                data.UID = entity.UID;
                                data.ID = Network.GamePackets.Data.AddEntity;
                                data.wParam1 = entity.X;
                                data.wParam2 = entity.Y;
                                foreach (Client.GameState clllient in Program.Values)
                                {
                                    if (clllient.Map.ID == entity.MapID)
                                    {
                                        if (Kernel.GetDistance(clllient.Entity.X, clllient.Entity.Y, entity.X, entity.Y) <
                                            Constants.nScreenDistance)
                                        {
                                            entity.SendSpawn(clllient, false);
                                            clllient.Send(stringPacket);
                                            clllient.Send(data);
                                            if (entity.MaxHitpoints > 65535)
                                            {
                                                Update upd = new Update(true) { UID = entity.UID };
                                                upd.Append(Update.MaxHitpoints, entity.MaxHitpoints);
                                                upd.Append(Update.Hitpoints, entity.Hitpoints);
                                                clllient.Send(upd);
                                            }

                                        }
                                    }
                                }
                                foreach (var client10 in Program.Values)
                                {
                                    client10.Entity.SendSysMessage(name + " has appeared.  Hurry and go defeat the beast!");
                                    client10.MessageBox(name + " has appeared Would you Want to Kill-Monster?",
                                   (p) => { p.Entity.Teleport(MapID, x, y); }, null, 20);
                                }
                            }
                        }
                    }
                }
            }
            #endregion
            #endregion
            #endregion
            #region new
            if (client.Entity.ContainsFlag3(Network.GamePackets.Update.Flags3.DivineGuard))
            {
                if (Time32.Now >= client.Entity.DivineGuardStamp.AddSeconds(10))
                {
                    client.Entity.RemoveFlag3(Network.GamePackets.Update.Flags3.DivineGuard);
                    client.LoadItemStats();
                }
            }
            if (client.Entity.ContainsFlag3(Network.GamePackets.Update.Flags3.ShieldBreak))
            {
                if (Time32.Now >= client.Entity.ShieldBreakStamp.AddSeconds(10))
                {
                    client.Entity.RemoveFlag3(Network.GamePackets.Update.Flags3.ShieldBreak);
                    client.LoadItemStats();
                }
            }
            if (client.Entity.ContainsFlag4(Update.Flags4.Omnipotence))
            {
                if (Time32.Now > client.Entity.OmnipotenceStamp.AddSeconds(20))
                {
                    client.Entity.RemoveFlag4(Update.Flags4.Omnipotence);
                }
            }
            if (client.Entity.ContainsFlag4(Update.Flags4.xChillingSnow))
            {
                if (Time32.Now >= client.Entity.ChillingSnowStamp.AddSeconds(client.Entity.ChillingSnow))
                {
                    client.Entity.RemoveFlag4(Update.Flags4.xChillingSnow);
                    client.Entity.ChillingSnow = 0;
                }
            }
            if (client.Entity.ContainsFlag4(Update.Flags4.xFreezingPelter))
            {
                if (Time32.Now >= client.Entity.FreezingPelterStamp.AddSeconds(client.Entity.FreezingPelter))
                {
                    client.Entity.RemoveFlag4(Update.Flags4.xFreezingPelter);
                    client.Entity.FreezingPelter = 0;
                }
            }
            if (client.Entity.ContainsFlag4(Update.Flags4.HealingSnow))
            {
                if (Time32.Now > client.Entity.HealingSnowStamp.AddSeconds(5))
                {
                    client.Entity.HealingSnowStamp = Time32.Now;
                    var spell = Database.SpellTable.GetSpell(12950, client);
                    client.Entity.Hitpoints += (uint)spell.FirstDamage;
                    if (client.Entity.Hitpoints > client.Entity.MaxHitpoints)
                        client.Entity.Hitpoints = client.Entity.MaxHitpoints;
                    client.Entity.Mana += (ushort)spell.SecondDamage;
                    if (client.Entity.Mana > client.Entity.MaxMana)
                        client.Entity.Mana = client.Entity.MaxMana;
                }
            }
            if (client.Entity.ContainsFlag4(Network.GamePackets.Update.Flags4.RevengeTaill))
            {
                if (Time32.Now >= client.Entity.RevengeTaillStamp.AddSeconds(10))
                {
                    client.Entity.RemoveFlag4(Network.GamePackets.Update.Flags4.RevengeTaill);
                }
            }

            if (client.Entity.ContainsFlag3(Network.GamePackets.Update.Flags3.BackFire))
            {
                if (Time32.Now >= client.Entity.BackFireStamp.AddSeconds(10))
                {
                    client.Entity.RemoveFlag3(Network.GamePackets.Update.Flags3.BackFire);
                }
            }

            if (client.Entity.ContainsFlag3(Network.GamePackets.Update.Flags3.WaniacDance))
            {
                if (Time32.Now >= client.Entity.ManiacDanceStamp.AddSeconds(15))
                {
                    client.Entity.RemoveFlag3(Network.GamePackets.Update.Flags3.WaniacDance);
                }
            }
            #endregion
            #region WardrobeTitles
            if (Time32.Now >= client.Entity.LastWardrobeStamp.AddMinutes(2)) { client.Entity.LastWardrobeStamp = Time32.Now; new TitleStorage().CheckTitles(client); }
            #endregion

            #region OverHP
            if (client.Entity.FullyLoaded)
            {
                if (client.Entity.Hitpoints > client.Entity.MaxHitpoints && client.Entity.MaxHitpoints > 1 && !client.Entity.Transformed)
                {
                    client.Entity.Hitpoints = client.Entity.MaxHitpoints;
                }
            }
            #endregion

        }
        private void CharactersCallback(GameState client, int time)
        {
            // Server Mr.khled 2018-2019 01096023205 //
            if (!Valid(client)) return;
            Time32 Now32 = new Time32(time);
            DateTime Now64 = DateTime.Now;
            if (client.Entity.Titles.Count > 0)
            {
                foreach (var titles in client.Entity.Titles)
                {
                    if (Now64 > titles.Value)
                    {
                        client.Entity.RemoveTopStatus((UInt64)titles.Key);
                    }
                }
            }
            #region News
            if ((client.Entity.attributes9 == true) && (DateTime.Now > client.Entity.attributestime9.AddSeconds(80.0)) && client.Entity.StartTimer)
            {
                client.Entity.MaxAttack -= 3000;
                client.Entity.MinAttack -= 3000;
                client.Entity.MaxHitpoints -= 3000;
                client.Entity.Hitpoints -= 3000;
                client.Entity.MagicAttack -= 3000;
                client.Entity.attributes9 = false;
            }
            if ((client.Entity.attributes8 == true) && (DateTime.Now > client.Entity.attributestime8.AddSeconds(80.0)) && client.Entity.StartTimer)
            {
                client.Entity.attributes8 = false;
            }
            if ((client.Entity.attributes7 == true) && (DateTime.Now > client.Entity.attributestime7.AddSeconds(80.0)) && client.Entity.StartTimer)
            {
                client.Entity.Breaktrough -= 1500;
                client.Entity.attributes7 = false;
            }
            if ((client.Entity.attributes6 == true) && (DateTime.Now > client.Entity.attributestime6.AddSeconds(80.0)) && client.Entity.StartTimer)
            {
                client.Entity.CriticalStrike -= 15000;
                client.Entity.SkillCStrike -= 15000;
                client.Entity.attributes6 = false;
            }
            if ((client.Entity.attributes5 == true) && (DateTime.Now > client.Entity.attributestime5.AddSeconds(80.0)) && client.Entity.StartTimer)
            {
                client.Entity.Counteraction -= 1500;
                client.Entity.attributes5 = false;
            }
            if ((client.Entity.attributes4 == true) && (DateTime.Now > client.Entity.attributestime4.AddSeconds(80.0)) && client.Entity.StartTimer)
            {
                client.Entity.Immunity -= 15000;
                client.Entity.attributes4 = false;
            }
            if ((client.Entity.attributes3 == true) && (DateTime.Now > client.Entity.attributestime3.AddSeconds(80.0)) && client.Entity.StartTimer)
            {
                client.Entity.PhysicalDamageIncrease -= 3000;
                client.Entity.attributes3 = false;
            }
            if ((client.Entity.attributes2 == true) && (DateTime.Now > client.Entity.attributestime2.AddSeconds(80.0)) && client.Entity.StartTimer)
            {
                client.Entity.MagicDamageIncrease -= 3000;
                client.Entity.attributes2 = false;
            }
            if ((client.Entity.attributes1 == true) && (DateTime.Now > client.Entity.attributestime1.AddSeconds(80.0)) && client.Entity.StartTimer)
            {
                client.Entity.PhysicalDamageDecrease -= 3000;
                client.Entity.attributes1 = false;
            }
            if ((client.Entity.attributes == true) && (DateTime.Now > client.Entity.attributestime.AddSeconds(80.0)) && client.Entity.StartTimer)
            {
                client.Entity.MagicDamageDecrease -= 3000;
                client.Entity.attributes = false;
            }
            #endregion News
            #region Training points
            if (client.Entity.HeavenBlessing > 0 && !client.Entity.Dead)
            {
                if (Now32 > client.LastTrainingPointsUp.AddMinutes(10))
                {
                    client.OnlineTrainingPoints += 10;
                    if (client.OnlineTrainingPoints >= 30)
                    {
                        client.OnlineTrainingPoints -= 30;
                        client.IncreaseExperience(client.ExpBall / 100, false);
                    }
                    client.LastTrainingPointsUp = Now32;
                    client.Entity.Update(Network.GamePackets.Update.OnlineTraining, client.OnlineTrainingPoints, false);
                }
            }
            #endregion
            #region Minning
            if (client.Mining && !client.Entity.Dead)
            {
                if (Now32 >= client.MiningStamp.AddSeconds(2))
                {
                    client.MiningStamp = Now32;
                    Game.ConquerStructures.Mining.Mine(client);
                }
            }
            #endregion
            #region MentorPrizeSave
            if (Now32 > client.LastMentorSave.AddSeconds(70))
            {
                client.LastMentorSave = Now32;
            }
            #endregion
            #region Attackable
            if (client.JustLoggedOn)
            {
                client.JustLoggedOn = false;
                client.ReviveStamp = Now32;
            }
            if (!client.Attackable)
            {
                if (Now32 > client.ReviveStamp.AddSeconds(5))
                {
                    client.Attackable = true;
                }
            }
            #endregion
            #region DoubleExperience
            if (client.Entity.DoubleExperienceTime == 0 && client.SuperPotion > 0)
            {
                client.SuperPotion = 0;
            }
            if (client.Entity.DoubleExperienceTime > 0)
            {
                if (Now32 >= client.Entity.DoubleExpStamp.AddMilliseconds(1000))
                {
                    client.Entity.DoubleExpStamp = Now32;
                    client.Entity.DoubleExperienceTime--;
                }

            }
            #endregion
            #region HeavenBlessing
            if (client.Entity.HeavenBlessing > 0)
            {
                if (Now32 > client.Entity.HeavenBlessingStamp.AddMilliseconds(1000))
                {
                    client.Entity.HeavenBlessingStamp = Now32;
                    client.Entity.HeavenBlessing--;
                }
            }
            #endregion
            #region Enlightment
            if (client.Entity.EnlightmentTime > 0)
            {
                if (Now32 >= client.Entity.EnlightmentStamp.AddMinutes(1))
                {
                    client.Entity.EnlightmentStamp = Now32;
                    client.Entity.EnlightmentTime--;
                    if (client.Entity.EnlightmentTime % 10 == 0 && client.Entity.EnlightmentTime > 0)
                        client.IncreaseExperience(Game.Attacking.Calculate.Percent((int)client.ExpBall, .10F), false);
                }
            }
            #endregion
            #region PKPoints
            if (Now32 >= client.Entity.PKPointDecreaseStamp.AddMinutes(5))
            {
                client.Entity.PKPointDecreaseStamp = Now32;
                if (client.Entity.PKPoints > 0)
                {
                    client.Entity.PKPoints--;
                }
                else
                    client.Entity.PKPoints = 0;
            }
            #endregion
            #region Die Delay
            if (client.Entity.Hitpoints == 0 && client.Entity.ContainsFlag(Network.GamePackets.Update.Flags.Dead) && !client.Entity.ContainsFlag(Network.GamePackets.Update.Flags.Ghost))
            {
                if (Now32 > client.Entity.DeathStamp.AddSeconds(2))
                {
                    client.Entity.AddFlag(Network.GamePackets.Update.Flags.Ghost);
                    if (client.Entity.Body % 10 < 3)
                        client.Entity.TransformationID = 99;
                    else
                        client.Entity.TransformationID = 98;

                    client.SendScreenSpawn(client.Entity, true);
                }
            }
            #endregion
            #region ChainBolt
            if (client.Entity.ContainsFlag2(Update.Flags2.ChainBoltActive))
                if (Now32 > client.Entity.ChainboltStamp.AddSeconds(client.Entity.ChainboltTime))
                    client.Entity.RemoveFlag2(Update.Flags2.ChainBoltActive);
            #endregion

            #region Monthly PK
            if (Now64.Hour == 21 && Now64.Minute == 00 && Now64.Second == 30)
            {
                client.MessageBox("MonthlyPK has begun! Would you like to join?",
                  (p) => { p.Entity.Teleport(1002, 316, 149); }, null, 20);
                Kernel.SendWorldMessage(new Message("MonthelyPk has ben started", Color.Red, Message.Center));
            }
            if (Now64.Hour == 21 && Now64.Minute == 15)
            {
                Kernel.SendWorldMessage(new Message("MonthelyPk Ended, Go to clam your reward now!", Color.Red, Message.Center));
            }
            #endregion

        }
        private void AutoAttackCallback(GameState client, int time)
        {
            if (!Valid(client)) return;
            Time32 Now = new Time32(time);
            #region WaniacDance
            if (client.Entity.EpicWarrior() && client.Entity.ContainsFlag3(Update.Flags3.WaniacDance))
            {
                var spell = Database.SpellTable.GetSpell(12700, client);
                SpellUse suse = new SpellUse(true);
                suse.Attacker = client.Entity.UID;
                suse.SpellID = 12700;
                suse.X = client.Entity.X;
                suse.Y = client.Entity.Y;
                foreach (var obj in client.Screen.Objects)
                {
                    if (obj == null) continue;
                    var attacked = obj as Entity;
                    if (attacked == null) continue;
                    if (Kernel.GetDistance(client.Entity.X, client.Entity.Y, attacked.X, attacked.Y) < 6)
                    {
                        if (Game.Attacking.Handle.CanAttack(client.Entity, attacked, null, true))
                        {
                            var attack = new Attack(true);
                            attack.Attacker = client.Entity.UID;
                            attack.Attacked = attacked.UID;

                            uint damage = Game.Attacking.Calculate.Melee(client.Entity, attacked, spell, ref attack);
                            attack.Damage = damage;
                            attack.SpellID = 12700;
                            suse.Effect1 = attack.Effect1;

                            Game.Attacking.Handle.ReceiveAttack(client.Entity, attacked, attack, ref damage, spell);

                            suse.AddTarget(attacked, damage, attack);
                        }
                    }
                }
                client.SendScreen(suse, true);
            }
            #endregion
            if (client.Entity.AttackPacket != null || client.Entity.VortexPacket != null)
            {
                try
                {
                    if (client.Entity.ContainsFlag(Network.GamePackets.Update.Flags.ShurikenVortex))
                    {
                        if (client.Entity.VortexPacket != null && client.Entity.VortexPacket.ToArray() != null)
                        {
                            if (Now > client.Entity.VortexAttackStamp.AddMilliseconds(1400))
                            {
                                client.Entity.VortexAttackStamp = Now;
                                client.Entity.VortexPacket.AttackType = Attack.Magic;
                                new Game.Attacking.Handle(client.Entity.VortexPacket, client.Entity, null);
                            }
                        }
                    }
                    else
                    {
                        var AttackPacket = client.Entity.AttackPacket;
                        if (AttackPacket != null && AttackPacket.ToArray() != null)
                        {
                            uint AttackType = AttackPacket.AttackType;
                            if (AttackType == Network.GamePackets.Attack.Magic || AttackType == Network.GamePackets.Attack.Melee || AttackType == Network.GamePackets.Attack.Ranged)
                            {
                                if (AttackType == Network.GamePackets.Attack.Magic)
                                {
                                    if (Now > client.Entity.AttackStamp.AddSeconds(1))
                                    {
                                        if (AttackPacket.Damage != 12160 &&
                                            AttackPacket.Damage != 12170 &&
                                            AttackPacket.Damage != 12120 &&
                                            AttackPacket.Damage != 12130 &&
                                            AttackPacket.Damage != 12140 &&
                                            AttackPacket.Damage != 12320 &&
                                            AttackPacket.Damage != 12330 &&
                                            AttackPacket.Damage != 12340 &&
                                            AttackPacket.Damage != 12570 &&
                                            AttackPacket.Damage != 12210)
                                        {
                                            new Game.Attacking.Handle(AttackPacket, client.Entity, null);
                                        }
                                    }
                                }

                                else
                                {
                                    int decrease = -300;
                                    if (client.Entity.ContainsFlag4(Update.Flags4.xFreezingPelter)) decrease += 1000;
                                    if (client.Entity.OnCyclone())
                                        decrease = 700;
                                    if (client.Entity.OnSuperman())
                                        decrease = 200;
                                    if (Now > client.Entity.AttackStamp.AddMilliseconds((900 - client.Entity.Agility - decrease) * (int)(AttackType == Network.GamePackets.Attack.Ranged ? 1 : 1)))
                                    {
                                        new Game.Attacking.Handle(AttackPacket, client.Entity, null);
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    Program.SaveException(e);
                    client.Entity.AttackPacket = null;
                    client.Entity.VortexPacket = null;
                }
            }
        }

        private void PrayerCallback(GameState client, int time)
        {
            if (!Valid(client)) return;
            Time32 Now = new Time32(time);

            if (client.Entity.Reborn > 1)
                return;
            if (!client.Entity.ContainsFlag(Network.GamePackets.Update.Flags.Praying))
            {
                foreach (Interfaces.IMapObject ClientObj in client.Screen.Objects)
                {
                    if (ClientObj != null)
                    {
                        if (ClientObj.MapObjType == Game.MapObjectType.Entity)
                        {
                            var Client = ClientObj.Owner;
                            if (Client.Entity.ContainsFlag(Network.GamePackets.Update.Flags.CastPray))
                            {
                                if (Kernel.GetDistance(client.Entity.X, client.Entity.Y, ClientObj.X, ClientObj.Y) <= 3)
                                {
                                    client.Entity.AddFlag(Network.GamePackets.Update.Flags.Praying);
                                    client.PrayLead = Client;
                                    client.Entity.Action = Client.Entity.Action;
                                    Client.Prayers.Add(client);
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                if (client.PrayLead != null)
                {
                    if (Kernel.GetDistance(client.Entity.X, client.Entity.Y, client.PrayLead.Entity.X, client.PrayLead.Entity.Y) > 4)
                    {
                        client.Entity.RemoveFlag(Network.GamePackets.Update.Flags.Praying);
                        client.PrayLead.Prayers.Remove(client);
                        client.PrayLead = null;
                    }
                }
            }
        }
        private void WorldTournaments(int time)
        {
            // Server Mr.khled 2018-2019 01096023205 //
            Time32 Now = new Time32(time);
            DateTime Now64 = DateTime.Now;
            #region HeroOfGame
            if (DateTime.Now.Minute == 30 && DateTime.Now.Second == 01)
            {
                HeroOfGame.CheakUp();
            }
            #endregion
            #region Elite GW [18H] To [19H]
            //if (Now64.DayOfWeek == DayOfWeek.Saturday || Now64.DayOfWeek == DayOfWeek.Sunday || Now64.DayOfWeek == DayOfWeek.Tuesday || Now64.DayOfWeek == DayOfWeek.Wednesday || Now64.DayOfWeek == DayOfWeek.Monday)
            {
                if (!Game.EliteGuildWar.IsWar)
                {
                    if (Copra_Times.Start.EliteGW /*&& Now64.Minute >= 00*/)
                    {
                        Game.EliteGuildWar.Start();
                        foreach (var client in Program.Values)

                            client.MessageBox("EliteGuildWar Begin Want Join [Prize : " + ServerRates.EliteGuildWar + "] CPs] ?",
                                p => { p.Entity.Teleport(1002, 349, 250); }, null);
                        foreach (var client in Program.Values)
                            //  if (client.Entity.GuildID != 0)
                            client.MessageBox("EliteGuildWar Begin Want Join [Prize : " + ServerRates.EliteGuildWar + "] CPs]",
                                   p => { p.Entity.Teleport(1002, 349, 250); }, null, 60, Languages.Arabic);
                    }
                }
                if (Game.EliteGuildWar.IsWar)
                {
                    if (Time32.Now > Game.EliteGuildWar.ScoreSendStamp.AddSeconds(3))
                    {
                        Game.EliteGuildWar.ScoreSendStamp = Time32.Now;
                        Game.EliteGuildWar.SendScores();
                    }
                    if (Copra_Times.Start.EliteGW && Now64.Minute == 20 && Now64.Second == 2)
                    {
                        Kernel.SendWorldMessage(new Network.GamePackets.Message("10 Minutes left till Elite GuildWar End Hurry kick other Guild's Ass!.", System.Drawing.Color.White, Network.GamePackets.Message.System), Program.Values);
                    }
                }
                if (Game.EliteGuildWar.IsWar)
                {
                    if (Copra_Times.End.EliteGW)
                        Game.EliteGuildWar.End();
                }
            }
            #endregion
            #region GuildWar Friday
            if (GuildWar.IsWar)
            {
                if (Time32.Now > GuildWar.ScoreSendStamp.AddSeconds(5))
                {
                    GuildWar.ScoreSendStamp = Time32.Now;
                    GuildWar.SendScores();
                }

            }
            if (Now64.Hour > 19 && Now64.Hour <= 20)
            {
                if (!GuildWar.IsWar)
                {
                    GuildWar.Start();
                    foreach (Client.GameState client in Kernel.GamePool.Values)
                    {
                        if (client.Map.BaseID != 6001 && client.Map.BaseID != 6000 && !client.Entity.Dead)
                        {
                            AutoInvite alert = new AutoInvite
                            {
                                StrResID = (uint)AutoInvite.Mode.GuildWar,
                                Countdown = 60,
                                Action = 1
                            };
                            client.Entity.StrResID = (uint)AutoInvite.Mode.GuildWar;
                            client.Send(alert.ToArray());
                        }
                    }
                }
            }
            if (GuildWar.IsWar)
            {
                if (Now64.Hour == 21 && Now64.Second <= 2)
                {
                    GuildWar.Flame10th = false;
                    GuildWar.End();
                }
            }
            #endregion
            #region GuildWar
            if (Now64.Hour == 19 && Now64.Minute == 05 && Now64.Second == 2)
            {
                Kernel.SendWorldMessage(new Message("Guild War now work will end at 21:00 Server time have Chance To Get [Title + 500kkk Cps -Gold] !", Color.White, Message.BroadcastMessage), Program.Values);
                foreach (var client in Program.Values)
                    client.MessageBox(" Guild War will end at 21:00 Server time?",
                    p => { p.Entity.Teleport(1002, 224, 237); }, null, 60);
            }
            #endregion
            #region Saveing MODE
            if (DateTime.Now.Minute == 10)
            {
                Program.Save();
            }
            #endregion Saveing Mode Mr.khled ////dont Change
            #region Elite PK Tournament
            if (((Now64.Hour == ElitePK.EventTime) && Now64.Minute >= 55) && !ElitePKTournament.TimersRegistered)
            {
                ElitePKTournament.RegisterTimers();
                ElitePKBrackets brackets = new ElitePKBrackets(true, 0);
                brackets.Type = ElitePKBrackets.EPK_State;
                brackets.OnGoing = true;
                foreach (var client in Program.Values)
                {
                    client.Send(brackets);
                    foreach (Client.GameState Client in Kernel.GamePool.Values)
                    {
                        if (client.Map.BaseID != 6001 && client.Map.BaseID != 6000 && !client.Entity.Dead)
                        {
                            client.ClaimedElitePk = 0;
                            EventAlert alert = new EventAlert
                            {
                                StrResID = 10533,
                                Countdown = 60,
                                UK12 = 1
                            };
                            client.Entity.StrResID = 10533;
                            client.Send(alert);
                        }
                    }
                }
            }
            if ((((Now64.Hour == ElitePK.EventTime + 1)) && Now64.Minute >= 10) && ElitePKTournament.TimersRegistered)
            {
                bool done = true;
                foreach (var epk in ElitePKTournament.Tournaments)
                    if (epk.Players.Count != 0)
                        done = false;
                if (done)
                {
                    ElitePKTournament.TimersRegistered = false;
                    ElitePKBrackets brackets = new ElitePKBrackets(true, 0);
                    brackets.Type = ElitePKBrackets.EPK_State;
                    brackets.OnGoing = false;
                    foreach (var client in Program.Values)
                        client.Send(brackets);
                }
            }
            #endregion
            #region SkillTeamPk . TeamTournament
            if ((Now64.Hour == SkillPk.EventTime) && Now64.Minute == 46 && !Game.Features.Tournaments.SkillPk.SkillTournament.Opened)
            {
                Game.Features.Tournaments.SkillPk.SkillTournament.Open();
                foreach (Client.GameState client in Kernel.GamePool.Values)
                {
                    if (client.Map.BaseID != 6001 && client.Map.BaseID != 6000 && !client.Entity.Dead)
                    {
                        EventAlert alert = new EventAlert
                        {
                            StrResID = 10541,
                            Countdown = 60,
                            UK12 = 1
                        };
                        client.Entity.StrResID = 10541;
                        client.Send(alert);
                    }
                }
            }
            if ((Now64.Hour == TeamPk.EventTime) && Now64.Minute == 46 && !Game.Features.Tournaments.TeamPk.TeamTournament.Opened)
            {
                Game.Features.Tournaments.TeamPk.TeamTournament.Open();
                foreach (Client.GameState client in Kernel.GamePool.Values)
                {
                    if (client.Map.BaseID != 6001 && client.Map.BaseID != 6000 && !client.Entity.Dead)
                    {

                        EventAlert alert = new EventAlert
                        {
                            StrResID = 10543,
                            Countdown = 60,
                            UK12 = 1
                        };
                        client.Entity.StrResID = 10543;
                        client.Send(alert);
                    }
                }
            }
            #endregion
            #region TreasureBox
            if ((Now64.Minute == 32) && (Now64.Second == 01))
            {
                TreasureBox.OnGoing = true;
                for (int i = 0; i < 10; i++)
                    Game.TreasureBox.Generate();
                Kernel.SendWorldMessage(new Message("The Lost TreasureBox event began!", Color.Red, Message.Center));

                foreach (var client in Program.Values)
                    client.MessageBox("Lost treasure box event has started! Would you like to join? [Prize: 5kk or 1 kk  CPs or more]",
                        (p) => { p.Entity.Teleport(1002, 300, 229); }, null);
            }
            if (TreasureBox.OnGoing)
            {
                Game.TreasureBox.Generate();
            }
            if ((Now64.Minute == 37) && TreasureBox.OnGoing)
            {
                TreasureBox.OnGoing = false;
                foreach (var client in Program.Values)
                    if (client.Entity.MapID == 3820)
                        client.Entity.Teleport(1002, 302, 286);
                Kernel.SendWorldMessage(new Message("The Lost TreasureBox event ended!", Color.Red, Message.Center));
            }
        }
            #endregion
        private void ServerFunctions(int time)
        {
            #region Weather[Snow]
            Network.GamePackets.Weather weather;
            {
                foreach (GameState state in Kernel.GamePool.Values)
                {
                    Program.WeatherType = Network.GamePackets.Weather.AutumnLeaves;
                    weather = new Network.GamePackets.Weather(true)
                    {
                        WeatherType = (uint)Program.WeatherType,
                        Intensity = 50,
                        Appearence = 0,
                        Direction = 0
                    };
                    state.Send(weather);
                }
            }
            #endregion
            if (DateTime.Now >= LastPerfectionSort.AddMinutes(5))
            {
                #region Auto Clear Nulled Items
                Database.ConquerItemTable.ClearNulledItems();
                #endregion
            }
            var kvpArray = Kernel.GamePool.ToArray();
            foreach (var kvp in kvpArray)
                if (kvp.Value == null || kvp.Value.Entity == null)
                    Kernel.GamePool.Remove(kvp.Key);
            Program.Values = Kernel.GamePool.Values.ToArray();

            Console.Title = Constants.ServerName + " -- KhaledMohamed online: " + Kernel.GamePool.Count + "/" + Program.PlayerCap;

            if (Kernel.GamePool.Count > Program.MaxOn)
            {
                Program.MaxOn = Kernel.GamePool.Count;
            }
            Console.Title = Constants.ServerName + " -- KhaledMohamed online: " + Kernel.GamePool.Count + " / Max online: " + Program.MaxOn + "";
            new Database.MySqlCommand(Database.MySqlCommandType.UPDATE).Update("configuration").Set("GuildID", Game.ConquerStructures.Society.Guild.GuildCounter.Now).Set("MaxOnline", Program.MaxOn).Set("ItemUID", ConquerItem.ItemUID.Now).Where("Server", Constants.ServerName).Execute();
            Database.EntityVariableTable.Save(0, Program.Vars);
            if (Kernel.BlackSpoted.Values.Count > 0)
            {
                foreach (var spot in Kernel.BlackSpoted.Values)
                {
                    if (Time32.Now >= spot.BlackSpotStamp.AddSeconds(spot.BlackSpotStepSecs))
                    {
                        if (spot.Dead && spot.EntityFlag == EntityFlag.Entity)
                        {
                            foreach (var h in Program.Values)
                            {
                                h.Send(Program.BlackSpotPacket.ToArray(false, spot.UID));
                            }
                            Kernel.BlackSpoted.Remove(spot.UID);
                            continue;
                        }
                        foreach (var h in Program.Values)
                        {
                            h.Send(Program.BlackSpotPacket.ToArray(false, spot.UID));
                        }
                        spot.IsBlackSpotted = false;
                        Kernel.BlackSpoted.Remove(spot.UID);
                    }
                }
            }
            DateTime Now = DateTime.Now;

            if (Now > Game.ConquerStructures.Broadcast.LastBroadcast.AddMinutes(1))
            {
                if (Game.ConquerStructures.Broadcast.Broadcasts.Count > 0)
                {
                    Game.ConquerStructures.Broadcast.CurrentBroadcast = Game.ConquerStructures.Broadcast.Broadcasts[0];
                    Game.ConquerStructures.Broadcast.Broadcasts.Remove(Game.ConquerStructures.Broadcast.CurrentBroadcast);
                    Game.ConquerStructures.Broadcast.LastBroadcast = Now;
                    Kernel.SendWorldMessage(new Network.GamePackets.Message(Game.ConquerStructures.Broadcast.CurrentBroadcast.Message, "ALLUSERS", Game.ConquerStructures.Broadcast.CurrentBroadcast.EntityName, System.Drawing.Color.Red, Network.GamePackets.Message.BroadcastMessage), Program.Values);
                }
                else
                    Game.ConquerStructures.Broadcast.CurrentBroadcast.EntityID = 1;
            }


            if (Now > Program.LastRandomReset.AddMinutes(30))
            {
                Program.LastRandomReset = Now;
                Kernel.Random = new FastRandom(Program.RandomSeed);
            }
            Program.Today = Now.DayOfWeek;
        }
        DateTime LastPerfectionSort = DateTime.Now;
        private void ArenaFunctions(int time)
        {
            Game.Arena.EngagePlayers();
            Game.Arena.CheckGroups();
            Game.Arena.VerifyAwaitingPeople();
            Game.Arena.Reset();
        }
        #region Funcs
        public static void Execute(Action<int> action, int timeOut = 0, ThreadPriority priority = ThreadPriority.Normal)
        {
            GenericThreadPool.Subscribe(new LazyDelegate(action, timeOut, priority));
        }
        public static void Execute<T>(Action<T, int> action, T param, int timeOut = 0, ThreadPriority priority = ThreadPriority.Normal)
        {
            GenericThreadPool.Subscribe<T>(new LazyDelegate<T>(action, timeOut, priority), param);
        }
        public static IDisposable Subscribe(Action<int> action, int period = 1, ThreadPriority priority = ThreadPriority.Normal)
        {
            return GenericThreadPool.Subscribe(new TimerRule(action, period, priority));
        }
        public static IDisposable Subscribe<T>(Action<T, int> action, T param, int timeOut = 0, ThreadPriority priority = ThreadPriority.Normal)
        {
            return GenericThreadPool.Subscribe<T>(new TimerRule<T>(action, timeOut, priority), param);
        }
        public static IDisposable Subscribe<T>(TimerRule<T> rule, T param, StandalonePool pool)
        {
            return pool.Subscribe<T>(rule, param);
        }
        public static IDisposable Subscribe<T>(TimerRule<T> rule, T param, StaticPool pool)
        {
            return pool.Subscribe<T>(rule, param);
        }
        public static IDisposable Subscribe<T>(TimerRule<T> rule, T param)
        {
            return GenericThreadPool.Subscribe<T>(rule, param);
        }
        #endregion

        internal void SendServerMessaj(string p)
        {
            Kernel.SendWorldMessage(new Message(p, System.Drawing.Color.Red, Message.TopLeft), Program.Values);
        }
    }
}