using System;
using System.IO;
using System.Text;

using System.Collections.Generic;
using KhaledMohamed.Network.GamePackets;
using System.Collections.Concurrent;
using KhaledMohamed.Game;
using KhaledMohamed.Client;
namespace KhaledMohamed.Database
{
    public static class EntityTable
    {

        public static bool LoadEntity(Client.GameState client, uint uid = 0)
        {
            if (uid == 0)
                uid = client.Account.EntityID;
            using (var cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("entities").Where("UID", uid))
            using (var reader = new MySqlReader(cmd))
            {
                if (reader.Read())
                {
                    try
                    {
                    client.WarehousePW = reader.ReadUInt32("WarehousePW");
                    client.Entity = new Game.Entity(Game.EntityFlag.Entity, false);
                    client.Entity.Name = reader.ReadString("Name").Remove("").Remove("guard").Remove("owner").Remove("PurpleBanshee").Remove("SnowBanshee").Remove("NemesisTyrant").Remove("TeratoDragon").Remove("GoldenOctopus").Remove("SilverOctopus").Remove("kosom").Remove("kosm").Remove("mtnak").Remove("kos").Remove("dick").Remove("mother").Remove("fuck").Remove("ass").Remove("pussy").Remove("bitch").Remove("omk").Remove("sharmot").Remove("sharmoot").Remove("5wl").Remove("5owl").Remove("5awl").Remove("zanya").Remove("zania").Remove("3rs").Remove("kosomen").Remove("mayteen").Remove("mayten").Remove("a7a").Remove("a7eh");
                    foreach (var c in Kernel.Insults)
                    {
                        if (client.Entity.Name.Contains(c))
                            client.Entity.Name.Remove(c);
                    }
                    client.Entity.lacb = reader.ReadUInt32("lacb");
                    client.Entity.haveallTitles = reader.ReadBoolean("HaveAllTitles");
                    client.Entity.DailySignVIPChances = reader.ReadByte("DailySignVIPChances");
                    client.Entity.DailySignRewards = reader.ReadByte("DailySignRewards");

                    client.Entity.DailySignDays = new byte[31];
                    var dailys = reader.ReadString("DailySignedDays").Split('#');
                    if (dailys.Length >= 30)
                    {
                        for (byte x = 0; x < client.Entity.DailySignDays.Length; x++)
                        {
                            client.Entity.DailySignDays[x] = byte.Parse(dailys[x]);
                        }
                    }
                    client.Entity.NobalityDonation = reader.ReadUInt64("Donation");
                    if (client.Entity.Name.Length > 15)
                        client.Entity.Name = client.Entity.Name.Substring(0, 15);
                    client.HeadgearClaim = reader.ReadBoolean("HeadgearClaim");
                    client.Entity.Spouse = reader.ReadString("Spouse");
                    client.Entity.Owner = client;
                    if (reader.ReadUInt32("UnionID") > 0)
                    {
                        client.Entity.Owner.Union = Kernel.Unions[reader.ReadUInt32("UnionID")];
                        client.Offical = reader.ReadUInt16("Offical");
                        client.Harem = reader.ReadUInt16("Harem");
                        client.Guards = reader.ReadUInt16("Guards");
                        client.UnionExploits = reader.ReadUInt32("UnionExploits");
                    }
                    client.Voted = reader.ReadBoolean("VotePoint");
                    client.Entity.KingdomDeed = reader.ReadUInt32("KingdomDeed");
                    client.Entity.MonstersPoints = reader.ReadUInt32("MonstersPoints");
                    client.Entity.DarkPoints = reader.ReadUInt32("DarkPoints");
                    client.Entity.lacbPointStamp = Time32.Now;
                    client.Entity.CpsPointStamp = Time32.Now;
                    client.Entity.AddFlower = reader.ReadUInt32("Flower");
                    client.MoneySave = reader.ReadUInt32("MoneySave");
                    client.Entity.Naruto = reader.ReadUInt32("Naruto");//
                    client.Entity.Experience = reader.ReadUInt64("Experience");

                    client.Entity.ExtraInventory = reader.ReadByte("ExtraInventory");
                    client.Entity.Money = reader.ReadUInt64("Money");
                    client.Entity.ConquerPoints = reader.ReadUInt32("ConquerPoints");
                    client.Entity.BoundCps = reader.ReadUInt32("boundcps");
                    client.Entity.TreasuerPoints = reader.ReadUInt32("TreasuerPoints");
                    client.Entity.UID = reader.ReadUInt32("UID");
                    client.Entity.MyAchievement = new Game.Achievement(client.Entity);
                    client.Entity.MyAchievement.Load(reader.ReadString("Achievement"));
                    client.Entity.Hitpoints = reader.ReadUInt32("Hitpoints");
                    client.Entity.GoldCoin = reader.ReadUInt32("GoldCoin");
                    Int64 rTime = reader.ReadInt64("DonateTime");
                    client.Entity.DonationTime = DateTime.FromBinary(rTime);
                    client.Entity.DonationType = reader.ReadByte("DonationType");
                    client.Entity.SilverCoin = reader.ReadUInt32("SilverCoin");
                    client.Entity.CopperCoin = reader.ReadUInt32("CopperCoin");
                    client.Entity.QuizPoints = reader.ReadUInt32("QuizPoints");
                    client.Entity.Body = reader.ReadUInt16("Body");

                    client.Entity.kingDay = reader.ReadByte("kingDay");
                    client.Entity.King = DateTime.FromBinary(reader.ReadInt64("King"));

                    client.Entity.Face = reader.ReadUInt16("Face");
                    client.Entity.KillerTime = DateTime.FromBinary(reader.ReadInt64("KillerTime"));
                    client.Entity.KillerCps = reader.ReadUInt32("KillerCps");
                    client.Entity.inkillmode = reader.ReadUInt32("inkillmode");
                    client.Entity.Strength = reader.ReadUInt16("Strength");
                    client.Entity.Titles = new ConcurrentDictionary<TitlePacket.Titles, DateTime>();
                    client.Entity.MyTitle1 = (TitlePacket.Titles)reader.ReadUInt32("My_Title");
                    client.Entity.Agility = reader.ReadUInt16("Agility");
                    client.Entity.Spirit = reader.ReadUInt16("Spirit");
                    client.Entity.Vitality = reader.ReadUInt16("Vitality");
                    client.Entity.Atributes = reader.ReadUInt16("Atributes");
                    client.ElitePKStats = new ElitePK.FighterStats(client.Entity.UID, client.Entity.Name, client.Entity.Mesh);
                    client.Entity.SubClass = reader.ReadByte("SubClass");
                    client.Entity.SubClassLevel = reader.ReadByte("SubClassLevel");
                    client.Entity.SubClasses.Active = client.Entity.SubClass;
                    client.Entity.SubClassesActive = client.Entity.SubClass;
                    client.Entity.SubClasses.StudyPoints = reader.ReadUInt16("StudyPoints");
                    client.VirtuePoints = (uint)reader.ReadUInt32("VirtuePoints");
                    client.Entity.Mana = reader.ReadUInt16("Mana");
                    client.Entity.HairStyle = reader.ReadUInt16("HairStyle");
                    client.Entity.OnlinePoints = reader.ReadUInt32("OnlinePoints");
                    client.Entity.killerpoints = reader.ReadUInt32("killerpoints");
                    client.Entity.lacbPointStamp = Time32.Now;
                    client.Entity.CpsPointStamp = Time32.Now;
                    if (DMaps.LoadMap(reader.ReadUInt16("MapID")))
                        client.Entity.MapID = reader.ReadUInt16("MapID");
                    else
                    {
                        client.Entity.MapID = 1002;
                        client.Entity.X = 300;
                        client.Entity.Y = 278;
                    }
                    client.VendingDisguise = reader.ReadUInt16("VendingDisguise");
                    // client.SpiritBeadQ.CanAccept = !Convert.ToBoolean(reader.ReadUInt32("CanAcceptSpiritBead"));
                    // client.SpiritBeadQ.Bead = (uint)reader.ReadUInt32("SpiritQuestBead");
                    //client.SpiritBeadQ.CollectedSpirits = (uint)reader.ReadUInt32("CollectedSpirits");
                    client.Entity.CountryID = (Game.Enums.CountryID)reader.ReadUInt32("CountryID");
                    if (client.VendingDisguise == 0)
                        client.VendingDisguise = 223;
                    client.Entity.BankCps = reader.ReadUInt32("BankCps");
                    client.Entity.X = reader.ReadUInt16("X");
                    client.Entity.Jail = reader.ReadUInt16("Jail");
                    client.Entity.Y = reader.ReadUInt16("Y");
                    client.NecklaceClaim = reader.ReadBoolean("NecklaceClaim");
                    client.ArmorClaim = reader.ReadBoolean("ArmorClaim");
                    client.WeaponClaim = reader.ReadBoolean("WeaponClaim");
                    client.RingClaim = reader.ReadBoolean("RingClaim");
                    client.BootsClaim = reader.ReadBoolean("BootsClaim");
                    client.FanClaim = reader.ReadBoolean("FanClaim");
                    client.TowerClaim = reader.ReadBoolean("TowerClaim");
                    client.HeadgearClaim = reader.ReadBoolean("HeadgearClaim");
                    client.InLottery = reader.ReadBoolean("InLottery");
                    client.LotteryEntries = reader.ReadByte("LotteryEntries");
                    client.LastLotteryEntry = DateTime.FromBinary(reader.ReadInt64("LastLotteryEntry"));
                    client.Entity.PreviousMapID = reader.ReadUInt16("PreviousMapID");
                    client.Entity.PKPoints = reader.ReadUInt16("PKPoints");
                    client.Entity.Class = reader.ReadByte("Class");
                    client.Entity.Reborn = reader.ReadByte("Reborn");
                    client.Entity.Level = reader.ReadByte("Level");
                    client.Entity.FirstRebornClass = reader.ReadByte("FirstRebornClass");
                    client.Entity.SecondRebornClass = reader.ReadByte("SecondRebornClass");
                    client.Entity.FirstRebornLevel = reader.ReadByte("FirstRebornLevel");
                    client.Entity.SecondRebornLevel = reader.ReadByte("SecondRebornLevel");
                    client.LastDragonBallUse = DateTime.FromBinary(reader.ReadInt64("LastDragonBallUse"));
                    client.LastResetTime = DateTime.FromBinary(reader.ReadInt64("LastResetTime"));

                    client.Entity.Windwalker = reader.ReadByte("Windwalker");
                    client.Entity.EnlightenPoints = reader.ReadUInt16("EnlightenPoints");
                    client.Entity.EnlightmentTime = reader.ReadUInt16("EnlightmentWait");
                    if (client.Entity.EnlightmentTime > 0)
                    {
                        if (client.Entity.EnlightmentTime % 20 > 0)
                        {
                            client.Entity.EnlightmentTime -= (ushort)(client.Entity.EnlightmentTime % 20);
                            client.Entity.EnlightmentTime += 20;
                        }
                    }
                    client.Entity.ReceivedEnlightenPoints = reader.ReadByte("EnlightsReceived");
                    client.Entity.DoubleExperienceTime = reader.ReadUInt16("DoubleExpTime");
                    client.DoubleExpToday = reader.ReadBoolean("DoubleExpToday");
                    client.Entity.HeavenBlessing = reader.ReadUInt32("HeavenBlessingTime");
                    client.Entity.VIPLevel = reader.ReadByte("VIPLevel");
                    client.Entity.PrevX = reader.ReadUInt16("PreviousX");
                    client.Entity.PrevY = reader.ReadUInt16("PreviousY");
                    client.ExpBalls = reader.ReadByte("ExpBalls");
                    client.Entity.BlackList = new System.Collections.Generic.List<string>();

                    var BlackList = reader.ReadString("BlackList").Split(new string[] { "@@" }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var person in BlackList)
                    {
                        if (person != null && person != "" && person != "@@")
                            client.Entity.BlackList.Add(person);
                    }
                    client.Entity.ClanId = reader.ReadUInt32("ClanId");
                    client.Entity.ClanRank = (Clan.Ranks)reader.ReadUInt32("ClanRank");

                    UInt64 lastLoginInt = reader.ReadUInt32("LastLogin");
                    if (lastLoginInt != 0)
                        client.Entity.LastLogin = Kernel.FromDateTimeInt(lastLoginInt);
                    else
                        client.Entity.LastLogin = DateTime.Now;



                    if (client.Entity.MapID == 601)
                        client.OfflineTGEnterTime = DateTime.FromBinary(reader.ReadInt64("OfflineTGEnterTime"));


                    if (Kernel.Guilds.ContainsKey(reader.ReadUInt32("GuildID")))
                    {
                        client.Guild = Kernel.Guilds[reader.ReadUInt32("GuildID")];
                        if (client.Guild.Members.ContainsKey(client.Entity.UID))
                        {
                            client.AsMember = client.Guild.Members[client.Entity.UID];
                            client.AsMember.ArsenalDonation = client.GetArsenalDonation();
                            client.AsMember.LastLogin = reader.ReadUInt32("GuildLastLogin");
                            if (client.AsMember.GuildID == 0)
                            {
                                client.AsMember = null;
                                client.Guild = null;
                            }
                            else
                            {
                                client.Entity.GuildID = (ushort)client.Guild.ID;
                                client.Entity.GuildRank = (ushort)client.AsMember.Rank;
                            }
                        }
                        else
                            client.Guild = null;
                    }
                    if (!Game.ConquerStructures.Nobility.Board.TryGetValue(client.Entity.UID, out client.NobilityInformation))
                    {
                        client.NobilityInformation = new KhaledMohamed.Game.ConquerStructures.NobilityInformation();
                        client.NobilityInformation.EntityUID = client.Entity.UID;
                        client.NobilityInformation.Name = client.Entity.Name;
                        client.NobilityInformation.Donation = 0;
                        client.NobilityInformation.Rank = KhaledMohamed.Game.ConquerStructures.NobilityRank.Serf;
                        client.NobilityInformation.Position = -1;
                        client.NobilityInformation.Gender = 1;
                        client.NobilityInformation.Mesh = client.Entity.Mesh;
                        if (client.Entity.Body % 10 >= 6)
                            client.NobilityInformation.Gender = 0;
                    }
                    client.Entity.NobilityRank = client.NobilityInformation.Rank;

                    if (DateTime.Now.DayOfYear != client.LastResetTime.DayOfYear)
                    {
                        client.Entity.NewDay = true;
                        client.ChiPoints += 500;
                        if (client.ChiPoints > 4000) client.ChiPoints = 4000;
                        if (client.Entity.Level >= 90)
                        {
                            client.Entity.EnlightenPoints = 100;
                            if (client.Entity.NobilityRank == KhaledMohamed.Game.ConquerStructures.NobilityRank.Knight ||
                                client.Entity.NobilityRank == KhaledMohamed.Game.ConquerStructures.NobilityRank.Baron)
                                client.Entity.EnlightenPoints += 100;
                            else if (client.Entity.NobilityRank == KhaledMohamed.Game.ConquerStructures.NobilityRank.Earl ||
                                client.Entity.NobilityRank == KhaledMohamed.Game.ConquerStructures.NobilityRank.Duke)
                                client.Entity.EnlightenPoints += 200;
                            else if (client.Entity.NobilityRank == KhaledMohamed.Game.ConquerStructures.NobilityRank.Prince)
                                client.Entity.EnlightenPoints += 300;
                            else if (client.Entity.NobilityRank == KhaledMohamed.Game.ConquerStructures.NobilityRank.King)
                                client.Entity.EnlightenPoints += 400;
                            if (client.Entity.VIPLevel != 0)
                            {
                                if (client.Entity.VIPLevel <= 3)
                                    client.Entity.EnlightenPoints += 100;
                                else if (client.Entity.VIPLevel <= 5)
                                    client.Entity.EnlightenPoints += 200;
                                else if (client.Entity.VIPLevel == 6)
                                    client.Entity.EnlightenPoints += 300;
                            }
                        }
                        client.Entity.ReceivedEnlightenPoints = 0;
                        client.DoubleExpToday = false;
                        client.ExpBalls = 0;
                        client.LotteryEntries = 0;
                        client.Entity.KingdomDeed = 0;
                        //  client.SpiritBeadQ.Reset(false, true);
                        client.LastResetTime = DateTime.Now;
                        ResetExpball(client);
                        ResetLottery(client);
                    }
                    #region Team Arena
                    Game.TeamArena.ArenaStatistics.TryGetValue(client.Entity.UID, out client.TeamArenaStatistic);
                    if (client.TeamArenaStatistic == null)
                    {
                        client.TeamArenaStatistic = new KhaledMohamed.Network.GamePackets.TeamArenaStatistic(true);
                        client.TeamArenaStatistic.EntityID = client.Entity.UID;
                        client.TeamArenaStatistic.Name = client.Entity.Name;
                        client.TeamArenaStatistic.Level = client.Entity.Level;
                        client.TeamArenaStatistic.Class = client.Entity.Class;
                        client.TeamArenaStatistic.Model = client.Entity.Mesh;
                        TeamArenaTable.InsertArenaStatistic(client);
                        client.TeamArenaStatistic.Status = Network.GamePackets.TeamArenaStatistic.NotSignedUp;
                        if (Game.TeamArena.ArenaStatistics.ContainsKey(client.Entity.UID))
                            Game.TeamArena.ArenaStatistics.Remove(client.Entity.UID);
                        Game.TeamArena.ArenaStatistics.Add(client.Entity.UID, client.TeamArenaStatistic);
                    }
                    else if (client.TeamArenaStatistic.EntityID == 0)
                    {
                        client.TeamArenaStatistic = new KhaledMohamed.Network.GamePackets.TeamArenaStatistic(true);
                        client.TeamArenaStatistic.EntityID = client.Entity.UID;
                        client.TeamArenaStatistic.Name = client.Entity.Name;
                        client.TeamArenaStatistic.Level = client.Entity.Level;
                        client.TeamArenaStatistic.Class = client.Entity.Class;
                        client.TeamArenaStatistic.Model = client.Entity.Mesh;
                        TeamArenaTable.InsertArenaStatistic(client);
                        client.TeamArenaStatistic.Status = Network.GamePackets.TeamArenaStatistic.NotSignedUp;
                        if (Game.TeamArena.ArenaStatistics.ContainsKey(client.Entity.UID))
                            Game.TeamArena.ArenaStatistics.Remove(client.Entity.UID);
                        Game.TeamArena.ArenaStatistics.Add(client.Entity.UID, client.TeamArenaStatistic);
                    }
                    else
                    {
                        client.TeamArenaStatistic.Level = client.Entity.Level;
                        client.TeamArenaStatistic.Class = client.Entity.Class;
                        client.TeamArenaStatistic.Model = client.Entity.Mesh;
                        client.TeamArenaStatistic.Name = client.Entity.Name;
                    }
                    Game.TeamArena.Clear(client);
                    #endregion
                    #region Arena
                    Game.Arena.ArenaStatistics.TryGetValue(client.Entity.UID, out client.ArenaStatistic);
                    if (client.ArenaStatistic == null)
                    {
                        client.ArenaStatistic = new KhaledMohamed.Network.GamePackets.ArenaStatistic(true);
                        client.ArenaStatistic.EntityID = client.Entity.UID;
                        client.ArenaStatistic.Name = client.Entity.Name;
                        client.ArenaStatistic.Level = client.Entity.Level;
                        client.ArenaStatistic.Class = client.Entity.Class;
                        client.ArenaStatistic.Model = client.Entity.Mesh;
                        client.ArenaPoints = ArenaTable.ArenaPointFill(client.Entity.Level);
                        client.ArenaStatistic.LastArenaPointFill = DateTime.Now;
                        ArenaTable.InsertArenaStatistic(client);
                        client.ArenaStatistic.Status = Network.GamePackets.ArenaStatistic.NotSignedUp;
                        if (Game.Arena.ArenaStatistics.ContainsKey(client.Entity.UID))
                            Game.Arena.ArenaStatistics.Remove(client.Entity.UID);
                        Game.Arena.ArenaStatistics.Add(client.Entity.UID, client.ArenaStatistic);
                    }
                    else if (client.ArenaStatistic.EntityID == 0)
                    {
                        client.ArenaStatistic = new KhaledMohamed.Network.GamePackets.ArenaStatistic(true);
                        client.ArenaStatistic.EntityID = client.Entity.UID;
                        client.ArenaStatistic.Name = client.Entity.Name;
                        client.ArenaStatistic.Level = client.Entity.Level;
                        client.ArenaStatistic.Class = client.Entity.Class;
                        client.ArenaStatistic.Model = client.Entity.Mesh;
                        client.ArenaPoints = ArenaTable.ArenaPointFill(client.Entity.Level);
                        client.ArenaStatistic.LastArenaPointFill = DateTime.Now;
                        ArenaTable.InsertArenaStatistic(client);
                        client.ArenaStatistic.Status = Network.GamePackets.ArenaStatistic.NotSignedUp;
                        if (Game.Arena.ArenaStatistics.ContainsKey(client.Entity.UID))
                            Game.Arena.ArenaStatistics.Remove(client.Entity.UID);
                        Game.Arena.ArenaStatistics.Add(client.Entity.UID, client.ArenaStatistic);
                    }
                    else
                    {
                        client.ArenaStatistic.Level = client.Entity.Level;
                        client.ArenaStatistic.Class = client.Entity.Class;
                        client.ArenaStatistic.Model = client.Entity.Mesh;
                        client.ArenaStatistic.Name = client.Entity.Name;
                    }
                    client.ArenaPoints = client.ArenaStatistic.ArenaPoints;
                    client.CurrentHonor = client.ArenaStatistic.CurrentHonor;
                    client.HistoryHonor = client.ArenaStatistic.HistoryHonor;
                    Game.Arena.Clear(client);
                    #endregion
                    client.Entity.LoadTopStatus();
                    client.VIPDays.Load(client);
                    client.Entity.FullyLoaded = true;
                    Database.JiangHuTable.Load(client.Entity);
                    SetFlowers(client);
                    if (client.JustCreated)
                        client.Inventory.Add(3000550, 0, 1);

                    client.Entity.FullyLoaded = true;
                    return true;
                          }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.ToString());
                        return false;
                    }
                }
                else
                    return false;
            }
        }
        public static bool IsGirl(uint mesh)
        {
            if ((int)mesh != 1005)
                return (int)mesh == 2005;
            else
                return true;
        }
        public static void SetFlowers(Client.GameState client)
        {
            if (EntityTable.IsGirl((uint)client.Entity.Body))
            {
                if (!Game.Features.Flowers.Flowers_Poll.ContainsKey(client.Entity.UID))
                {
                    client.Entity.MyFlowers = new Game.Features.Flowers(client.Entity.UID, client.Entity.Name);
                    Game.Features.Flowers.Flowers_Poll.TryAdd(client.Entity.UID, client.Entity.MyFlowers);
                }
                else
                    client.Entity.MyFlowers = Game.Features.Flowers.Flowers_Poll[client.Entity.UID];
            }
            else if (!Game.Features.Flowers.BoyFlowers.ContainsKey(client.Entity.UID))
            {
                client.Entity.MyFlowers = new Game.Features.Flowers(client.Entity.UID, client.Entity.Name);
                Game.Features.Flowers.BoyFlowers.TryAdd(client.Entity.UID, client.Entity.MyFlowers);
            }
            else
            {
                client.Entity.MyFlowers = Game.Features.Flowers.BoyFlowers[client.Entity.UID];
            }
        }
        public static void TryReset(Client.GameState client)
        {
            if (DateTime.Now >= client.LastResetTime.AddDays(1))
            {
                DailyQuestTable.Reset(client);
                ActivenessTable.Reset(client);
                if (client.ChiPoints < 4000)
                    client.ChiPoints += (uint)Math.Min(500, 4000 - client.ChiPoints);
                #region EnlightenmentPoints
                if (client.Entity.Level >= 90)
                {
                    client.Entity.EnlightenPoints = 1;
                    if (client.Entity.NobilityRank == KhaledMohamed.Game.ConquerStructures.NobilityRank.Knight ||
                        client.Entity.NobilityRank == KhaledMohamed.Game.ConquerStructures.NobilityRank.Baron)
                        client.Entity.EnlightenPoints += 1;
                    else if (client.Entity.NobilityRank == KhaledMohamed.Game.ConquerStructures.NobilityRank.Earl ||
                        client.Entity.NobilityRank == KhaledMohamed.Game.ConquerStructures.NobilityRank.Duke)
                        client.Entity.EnlightenPoints += 2;
                    else if (client.Entity.NobilityRank == KhaledMohamed.Game.ConquerStructures.NobilityRank.Prince)
                        client.Entity.EnlightenPoints += 3;
                    else if (client.Entity.NobilityRank == KhaledMohamed.Game.ConquerStructures.NobilityRank.King)
                        client.Entity.EnlightenPoints += 4;
                    if (client.Entity.VIPLevel != 0)
                    {
                        if (client.Entity.VIPLevel <= 3)
                            client.Entity.EnlightenPoints += 1;
                        else if (client.Entity.VIPLevel <= 5)
                            client.Entity.EnlightenPoints += 2;
                        else if (client.Entity.VIPLevel == 6)
                            client.Entity.EnlightenPoints += 3;
                    }
                }
                client.Entity.ReceivedEnlightenPoints = 0;
                #endregion
                client.DoubleExpToday = false;
                client.ExpBalls = 0;
                client.LotteryEntries = 0;
                ResetExpball(client);
                ResetLottery(client);
                client.LastResetTime = DateTime.Now;
                client.Entity.AnsweredKingdomQuiz = false;
                client.Quests.Reset(client, false);
                client.Entity.TodayStrikePoints = 0;
                client.Entity.KingdomDeed = 0;
            }
        }
        public static void UpdateData(Client.GameState client, string column, object value)
        {
            if (client.TransferedEntity) return;
            UpdateData(client.Entity.UID, column, value);
        }
        public static void UpdateData(uint UID, string column, object value)
        {
            try
            {
                if (value is Boolean)
                {
                    using (var cmd = new MySqlCommand(MySqlCommandType.UPDATE))
                        cmd.Update("entities").Set(column, (Boolean)value).Where("UID", UID)
                            .Execute();
                }
                else
                {
                    using (var cmd = new MySqlCommand(MySqlCommandType.UPDATE))
                        cmd.Update("entities").Set(column, value.ToString()).Where("UID", UID)
                            .Execute();
                }
            }
            catch (Exception)
            {
            }
        }
        public static void UpdateGuildRank(uint UID, KhaledMohamed.Game.Enums.GuildMemberRank rank)
        {
            UpdateData(UID, "GuildRank", (int)rank);
        }
        public static void UpdateOnlineStatus(Client.GameState client, bool online)
        {
            if (online || (!online && client.DoSetOffline))
            {
                UpdateData(client, "Online", online);
            }
        }
        public static void LoginNow(Client.GameState client)
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.UPDATE);
            cmd.Update("entities").Set("GuildLastLogin", Network.PacketHandler.UnixTimestamp).Where("UID", client.Entity.UID).Execute();
        }
        public static void KillerTime(Client.GameState client)
        {
            MySqlCommand command = new MySqlCommand(MySqlCommandType.UPDATE);
            command.Update("entities").Set("KillerTime", 0).Where("UID", (long)client.Entity.UID).Execute();
        }
        public static void UpdateCps(Client.GameState client)
        {

            UpdateData(client, "ConquerPoints", client.Entity.ConquerPoints);
        }
        public static void UpdatebCps(Client.GameState client)
        {
            UpdateData(client, "boundcps", client.Entity.BoundCps);
        }
        public static void UpdateMoney(Client.GameState client)
        {
            UpdateData(client, "Money", client.Entity.Money);
        }
        public static void UpdateLevel(Client.GameState client)
        {
            UpdateData(client, "Level", client.Entity.Level);
        }
        public static void UpdateGuildID(Client.GameState client)
        {
            UpdateData(client, "guildid", client.Entity.GuildID);
        }
        public static void UpdateClanID(Client.GameState client)
        {
            UpdateData(client, "ClanId", client.Entity.ClanId);
        }
        public static void RemoveClan(Client.GameState client)
        {
            using (var cmd = new MySqlCommand(MySqlCommandType.UPDATE))
                cmd.Update("entities").Set("ClanId", 0).Set("ClanDonation", 0).Set("ClanRank", 0)
                    .Where("ClanId", client.Entity.ClanId).Execute();
        }
        public static void RemoveClanMember(string name)
        {
            using (var cmd = new MySqlCommand(MySqlCommandType.UPDATE))
                cmd.Update("entities").Set("ClanId", 0).Set("ClanDonation", 0).Set("ClanRank", 0).Where("Name", name).Execute();
        }
        public static ushort GetClass(string Name)
        {
            using (var cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("entities").Where("Name", Name))
            using (var reader = new MySqlReader(cmd))
            {
                if (reader.Read())
                {
                    return reader.ReadUInt16("Class");
                }
            }
            return 0;
        }
        public static void UpdateClanRank(Client.GameState client)
        {
            UpdateData(client, "ClanRank", (uint)client.Entity.ClanRank);
        }
        public static void UpdateClanRank(uint UID, uint rank)
        {
            UpdateData(UID, "ClanRank", rank);
        }

        public static void UpdateClanDonation(Client.GameState client)
        {
            UpdateData(client, "clandonation", (uint)client.Entity.ClanRank);
        }
        public static void UpdateGuildRank(Client.GameState client)
        {
            UpdateData(client, "GuildRank", client.Entity.GuildRank);
        }
        public static void SaveGuildR(Client.GameState client, Game.Enums.GuildMemberRank ID)
        {
            UpdateData(client, "GuildRank", (ushort)ID);
        }
        public static void SaveGuildID(Client.GameState client, uint ID)
        {
            UpdateData(client, "GuildID", ID);
        }
        public static void SaveUnionID(Client.GameState client, uint ID)
        {
            UpdateData(client, "UnionID", ID);
        }
        public static void SaveUnionR(Client.GameState client, Game.Enums.GuildMemberRank ID)
        {
            UpdateData(client, "UnionRank", (ushort)ID);
        }
        public static void UpdateSkillExp(Client.GameState client, uint spellid, uint exp)
        {
            using (var cmd = new MySqlCommand(MySqlCommandType.UPDATE))
                cmd.Update("skills").Set("Experience", exp).Where("EntityID", client.Entity.UID).And("ID", spellid).Execute();
        }
        public static void ResetLottery(Client.GameState client)
        {
            UpdateData(client, "LotteryEntries", 0);
        }
        public static void ResetExpball(Client.GameState client)
        {
            UpdateData(client, "ExpBalls", 0);
        }
        public static bool SaveEntity(Client.GameState c)
        {
            try
            {
                if (c.Fake) return true;
                if (c.TransferedEntity) return true;
                Game.Entity e = c.Entity;
                if (e.JustCreated) return true;

                #region BlackList
                string Persons = "";
                if (e.BlackList.Count > 0)
                {
                    foreach (var person in e.BlackList)
                    {
                        Persons += person + "@@";
                    }
                }
                #endregion
                #region DailySign

                string DailySign = "";
                if (e.DailySignDays != null)
                {
                    foreach (var index in e.DailySignDays)
                    {
                        DailySign += index.ToString() + "#";
                    }
                }

                #endregion DailySign
                #region Wardrobe

                string wardrobe = "";
                if (e.NowEquippedWing.Count > 0)
                {
                    wardrobe += e.NowEquippedWing[0].Split('~')[0] + "-" + e.NowEquippedWing[0].Split('~')[1] + "~";
                }
                else
                {
                    wardrobe += "0-0~";
                }
                if (e.NowEquippedTitle.Count > 0)
                {
                    wardrobe += e.NowEquippedTitle[0].Split('~')[0] + "-" + e.NowEquippedTitle[0].Split('~')[1];
                }
                else
                {
                    wardrobe += "0-0";
                }

                #endregion Wardrobe
                using (var cmd = new MySqlCommand(MySqlCommandType.UPDATE).Update("entities"))
                {
                    cmd.Set("WarehousePW", c.WarehousePW)
                        .Set("OnlinePoints", e.OnlinePoints)
                       .Set("DailySignRewards", e.DailySignRewards)
                       .Set("DailySignVIPChances", e.DailySignVIPChances)
                       .Set("DailySignedDays", DailySign)
                        .Set("killerpoints", e.killerpoints)
                        .Set("ExtraInventory", c.Entity.ExtraInventory)
                        .Set("Spouse", e.Spouse)
                        .Set("Money", e.Money)
                        .Set("Naruto", e.Naruto)
                         .Set("BlackList", Persons)
                        .Set("lotterypoints", e.lotterypoints)
                        .Set("Experience", e.Experience)
                        .Set("ConquerPoints", e.ConquerPoints)
                        .Set("TotalPerfectionScore", e.TotalPerfectionScore)
                        .Set("kingDay", e.kingDay)
                        .Set("King", e.King)
                        .Set("HaveAllTitles", e.haveallTitles)
                        .Set("Wardrobe", wardrobe)
                        .Set("boundcps", e.BoundCps)
                        .Set("MonstersPoints", e.MonstersPoints)
                        .Set("DarkPoints", e.DarkPoints)
                        .Set("Donation", e.NobalityDonation)
                        .Set("Body", e.Body)
                        .Set("Face", e.Face)
                        .Set("Class", e.Class)
                        .Set("Reborn", e.Reborn)
                        .Set("Level", e.Level)
                        .Set("Status", e.Status)
                        .Set("Status2", e.Status2)
                        .Set("Status3", e.Status3)
                        .Set("Status4", e.Status4)
                        .Set("My_Title", (byte)e.MyTitle)
                        .Set("lacb", e.lacb)
                        .Set("StudyPoints", e.SubClasses.StudyPoints)
                        .Set("HairStyle", e.HairStyle)
                        .Set("EnlightsReceived", e.ReceivedEnlightenPoints)
                        .Set("PKPoints", e.PKPoints)
                        .Set("QuizPoints", e.QuizPoints)
                        .Set("ExpBalls", c.ExpBalls)
                        .Set("MoneySave", c.MoneySave)
                        .Set("Hitpoints", e.Hitpoints)
                        .Set("LastDragonBallUse", c.LastDragonBallUse.Ticks)
                        .Set("Strength", e.Strength)
                        .Set("Agility", e.Agility)
                        .Set("Spirit", e.Spirit)
                        .Set("GoldCoin", e.GoldCoin)
                        .Set("SilverCoin", e.SilverCoin)
                        .Set("CopperCoin", e.CopperCoin)
                        .Set("Vitality", e.Vitality)
                       .Set("KingdomDeed", e.KingdomDeed)
                        .Set("PreviousX", e.PrevX)
                        .Set("PreviousY", e.PrevY)
                        .Set("Atributes", e.Atributes)
                        .Set("Mana", e.Mana)
                        .Set("VIPLevel", e.VIPLevel)
                        .Set("MapID", e.MapID)
                        .Set("BankCps", e.BankCps)
                        .Set("X", e.X)
                        .Set("Windwalker", e.Windwalker)
                        .Set("Jail", e.Jail)
                        .Set("Y", e.Y)
                        .Set("VirtuePoints", c.VirtuePoints)
                        .Set("PreviousY", e.PreviousMapID)
                        .Set("EnlightenPoints", e.EnlightenPoints)
                        .Set("LastResetTime", c.LastResetTime.Ticks)
                        .Set("DoubleExpTime", e.DoubleExperienceTime)
                        .Set("DoubleExpToday", c.DoubleExpToday)
                        .Set("HeavenBlessingTime", e.HeavenBlessing)
                        .Set("InLottery", c.InLottery)
                        .Set("LotteryEntries", c.LotteryEntries)
                        .Set("LastLotteryEntry", c.LastLotteryEntry.Ticks)
                        .Set("HeadgearClaim", c.HeadgearClaim)
                        .Set("NecklaceClaim", c.NecklaceClaim)
                        .Set("ArmorClaim", c.ArmorClaim)
                        .Set("WeaponClaim", c.WeaponClaim)
                        .Set("RingClaim", c.RingClaim)
                        .Set("Flower", c.Entity.AddFlower)
                        .Set("BootsClaim", c.BootsClaim)
                        .Set("TowerClaim", c.TowerClaim)
                        .Set("FanClaim", c.FanClaim)
                        .Set("ChatBanTime", c.ChatBanTime.Ticks)
                        .Set("ChatBanLasts", c.ChatBanLasts)
                        .Set("ChatBanned", c.ChatBanned)
                        .Set("BlessTime", c.BlessTime)
                        .Set("FirstRebornClass", e.FirstRebornClass)
                        .Set("SecondRebornClass", e.SecondRebornClass)
                        .Set("FirstRebornLevel", e.FirstRebornLevel)
                        .Set("SecondRebornLevel", e.SecondRebornLevel)
                        .Set("EnlightmentWait", e.EnlightmentTime)
                        .Set("LastLogin", e.LastLogin.Ticks)
                        .Set("CountryID", (ushort)e.CountryID)
                        .Set("Achievement", e.MyAchievement.ToString())
                        .Set("ClanId", (uint)e.ClanId)
                        .Set("ClanRank", (uint)e.ClanRank);
                    if (e.MapID == 601)
                        cmd.Set("OfflineTGEnterTime", c.OfflineTGEnterTime.Ticks);
                    else
                        cmd.Set("OfflineTGEnterTime", "0");

                    e.LastLogin = DateTime.Now;

                    if (c.AsMember != null)
                    {
                        cmd.Set("GuildID", c.AsMember.GuildID)
                        .Set("GuildRank", (ushort)c.AsMember.Rank)
                        .Set("GuildSilverDonation", c.AsMember.SilverDonation)
                        .Set("GuildConquerPointDonation", c.AsMember.ConquerPointDonation)
                        .Set("GuildLilies", c.AsMember.Lilies)
                        .Set("GuildRouses", c.AsMember.Rouses)
                        .Set("GuildOrchids", c.AsMember.Orchids)
                        .Set("GuildTulips", c.AsMember.Tulips)
                        .Set("Exploits", c.AsMember.Exploits)
                        .Set("GuildPkDonation", c.AsMember.PkDonation)
                              .Set("CTFCpsReward", c.AsMember.CTFCpsReward)
                                    .Set("CTFSilverReward", c.AsMember.CTFSilverReward)
                        .Set("GuildLastlod", (ulong)DateTime.Now.Ticks);
                        c.AsMember.LastLogin = (ulong)DateTime.Now.Ticks;
                    }
                    else
                    {
                        cmd.Set("GuildID", 0)
                        .Set("GuildRank", (ushort)0)
                        .Set("GuildSilverDonation", 0)
                        .Set("GuildConquerPointDonation", 0);
                    }
                    cmd.Where("UID", e.UID);
                    cmd.Execute();
                }
                return true;
            }
            catch (Exception) { return false; }
        }
        static bool InvalidCharacters(string Name)
        {
            foreach (char c in Name)
            {
                if (Kernel.InvalidCharacters.Contains(c) || (byte)c < 48)
                {
                    return true;
                }
            }
            return false;
        }
        public static bool CreateEntity(ref Client.GameState client)
        {
            using (var rdr = new MySqlReader(new MySqlCommand(MySqlCommandType.SELECT).Select("entities").Where("name", client.Entity.Name)))
            {
                if (rdr.Read())
                {
                    client.Entity.Name = client.Entity.Name + "+ Z";
                }
            }
            while (true)
            {
                using (var cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("entities").Where("uid", client.Entity.UID))
                using (var reader = cmd.CreateReader())
                {
                    if (reader.Read())
                        client.Entity.UID = Program.EntityUID.Next;
                    else
                        break;
                }
            }
            while (true)
            {
                try
                {
                    using (var cmd = new MySqlCommand(MySqlCommandType.INSERT))
                        cmd.Insert("entities").Insert("Name", client.Entity.Name).Insert("Owner", client.Account.Username).Insert("Class", client.Entity.Class).Insert("UID", client.Entity.UID)
                            .Insert("Hitpoints", client.Entity.Hitpoints).Insert("Mana", client.Entity.Mana).Insert("Body", client.Entity.Body)
                            .Insert("Face", client.Entity.Face).Insert("HairStyle", client.Entity.HairStyle).Insert("Strength", client.Entity.Strength)
                            .Insert("WarehousePW", "").Insert("Agility", client.Entity.Agility).Insert("Vitality", client.Entity.Vitality).Insert("Spirit", client.Entity.Spirit)
                            .Execute();
                    break;
                }
                catch
                {
                    client.Entity.UID = Program.EntityUID.Next;
                }
            }

            using (var cmd = new MySqlCommand(MySqlCommandType.UPDATE).Update("configuration").Set("EntityID", client.Entity.UID).Where("Server", Constants.ServerName))
                cmd.Execute();
            client.Account.EntityID = client.Entity.UID;
            return true;
        }
        public static bool CreateEntity(Network.GamePackets.EnitityCreate eC, Client.GameState client, ref string message)
        {
            if (eC.Name.Length > 16)
                eC.Name = eC.Name.Substring(0, 16);
            if (eC.Name == "")
                return false;
            if (eC.Name == "ChestDemon") // Golden Secret
            {
                message = "Invalid characters inside the name.";
                return false;
            }
            if (InvalidCharacters(eC.Name))
            {
                message = "Invalid characters inside the name.";
                return false;
            }
            using (var rdr = new MySqlReader(new MySqlCommand(MySqlCommandType.SELECT).Select("entities").Where("name", eC.Name)))
            {
                if (rdr.Read())
                {
                    message = "The chosen name is already in use.";
                    return false;
                }
            }
            client.Entity = new Game.Entity(Game.EntityFlag.Entity, false);
            client.Entity.Name = eC.Name;
            switch (eC.Class)
            {
                case 6:
                case 7: client.Entity.Class = 20; break;
                case 8:
                case 9: client.Entity.Class = 50; break;
                case 10:
                case 11: client.Entity.Class = 60; break;
                case 14:
                case 15: client.Entity.Class = 80; break;
                #region WindWalker
                case 16:
                case 17: client.Entity.Class = 160; client.Entity.Windwalker = 0; break;
                case 18:
                case 19: client.Entity.Class = 160; client.Entity.Windwalker = 8; break;
                #endregion
                case 2:
                case 3: client.Entity.Class = 10; break;
                case 12:
                case 13: client.Entity.Class = 70; break;
                case 4:
                case 5: client.Entity.Class = 40; break;
                case 0:
                case 1: client.Entity.Class = 100; break;
                default: Console.WriteLine("New UnHandled EC Class <" + eC.Class + ">"); break;
            }
            DataHolder.GetStats(client.Entity.Class, 1, client);
            client.CalculateStatBonus();
            client.CalculateHPBonus();
            client.Entity.Hitpoints = client.Entity.MaxHitpoints;
            client.Entity.Mana = (ushort)(client.Entity.Spirit * 5);
            client.Entity.Body = eC.Body;
            if (eC.Body == 1003 || eC.Body == 1004)
                client.Entity.Face = (ushort)Kernel.Random.Next(1, 50);
            else
                client.Entity.Face = (ushort)Kernel.Random.Next(201, 250);
            byte Color = (byte)Kernel.Random.Next(4, 8);
            client.Entity.HairStyle = (ushort)(Color * 100 + 10 + (byte)Kernel.Random.Next(4, 9));
            client.Entity.UID = Program.EntityUID.Next;
            client.Entity.JustCreated = true;

            while (true)
            {
                using (var cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("entities").Where("uid", client.Entity.UID))
                using (var reader = cmd.CreateReader())
                {
                    if (reader.Read())
                        client.Entity.UID = Program.EntityUID.Next;
                    else
                        break;
                }
            }
            while (true)
            {
                try
                {
                    using (var cmd = new MySqlCommand(MySqlCommandType.INSERT))
                        cmd.Insert("entities").Insert("Name", eC.Name).Insert("Owner", client.Account.Username).Insert("Class", client.Entity.Class).Insert("UID", client.Entity.UID)
                            .Insert("Hitpoints", client.Entity.Hitpoints).Insert("Mana", client.Entity.Mana).Insert("Body", client.Entity.Body)
                            .Insert("Face", client.Entity.Face).Insert("HairStyle", client.Entity.HairStyle).Insert("Strength", client.Entity.Strength)
                            .Insert("WarehousePW", "").Insert("Agility", client.Entity.Agility).Insert("Vitality", client.Entity.Vitality).Insert("Spirit", client.Entity.Spirit)
                            .Insert("Windwalker", client.Entity.Windwalker)
                            .Execute();

                    message = "ANSWER_OK";
                    break;
                }
                catch
                {
                    client.Entity.UID = Program.EntityUID.Next;
                }
            }

            using (var cmd = new MySqlCommand(MySqlCommandType.UPDATE).Update("configuration").Set("EntityID", client.Entity.UID).Where("Server", Constants.ServerName))
                cmd.Execute();
            client.Account.EntityID = client.Entity.UID;
            client.Account.Save();

            return true;
        }

        public static void UpdateCps(uint uid, uint value)
        {
            using (var cmd2 = new MySqlCommand(MySqlCommandType.SELECT).Select("entities").Where("UID", uid))
            using (var reader = new MySqlReader(cmd2))
            {
                if (reader.Read())
                {
                    value += reader.ReadUInt32("ConquerPoints");
                }
                reader.Close();
            }
            using (var cmd = new MySqlCommand(MySqlCommandType.UPDATE).Update("entities"))
            {
                cmd.Set("ConquerPoints", value).Where("UID", uid).Execute();
            }
        }
        public static void UpdateVipMonestor(Client.GameState gameState)
        {
            UpdateData(gameState, "VipMonsterPoints", gameState.Entity.VipMonsterPoints);
        } // quest vip 

        public static void UpdateVipPoints(Client.GameState gameState)
        {
            UpdateData(gameState, "VipPoints", gameState.Entity.VipPoints);
        } // quest vip
        public static void UpdateMoney(uint uid, uint value)
        {
            using (var cmd2 = new MySqlCommand(MySqlCommandType.SELECT).Select("entities").Where("UID", uid))
            using (var reader = new MySqlReader(cmd2))
            {
                if (reader.Read())
                {
                    value += reader.ReadUInt32("Money");
                }
                reader.Close();
            }
            using (var cmd = new MySqlCommand(MySqlCommandType.UPDATE).Update("entities"))
            {
                cmd.Set("Money", value).Where("UID", uid).Execute();
            }
        }
        public static void UpdateTreasuerPoints(Client.GameState gameState)
        {
            UpdateData(gameState, "TreasuerPoints", gameState.Entity.TreasuerPoints);
        }
        public static void UpdateBankCps(Client.GameState client)
        {
            UpdateData(client, "BankCps", client.Entity.BankCps);
        }
        public static void UpdateLocation(Client.GameState client)
        {
            UpdateData(client, "MapID", client.Entity.MapID);
            UpdateData(client, "X", client.Entity.X);
            UpdateData(client, "Y", client.Entity.Y);
        }

    }
}