using SomailProject.Client;
using SomailProject.Network.GamePackets;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomailProject.Database
{
    class StorageTable
    {
        public static void Load(Client.GameState client)
        {
            using (var cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("storage").Where("UID", client.Entity.UID))
            using (var reader = cmd.CreateReader())
            {
                while (reader.Read())
                {
                    client.Entity.superman = reader.ReadBoolean("superman");
                    client.Entity.scholar = reader.ReadBoolean("scholar");
                    client.Entity.violetcloundwings = reader.ReadBoolean("violetcloundwings");
                    client.Entity.violetlightningwings = reader.ReadBoolean("violetlightningwings");
                    client.Entity.overlord = reader.ReadBoolean("overlord");
                    client.Entity.grandmaster = reader.ReadBoolean("grandmaster");
                    client.Entity.risingstar = reader.ReadBoolean("risingstar");
                    client.Entity.talents = reader.ReadBoolean("talents");
                    client.Entity.fashionist = reader.ReadBoolean("fashionist");
                    client.Entity.swiftchaser = reader.ReadBoolean("swiftchaser");
                    client.Entity.wingsofsolardragon = reader.ReadBoolean("wingsofsolardragon");
                    client.Entity.wingsofinfernalbeast = reader.ReadBoolean("wingsofinfernalbeast");
                    client.Entity.starlightwings = reader.ReadBoolean("starlightwings");
                    client.Entity.moonlightwings = reader.ReadBoolean("moonlightwings");
                    client.Entity.earthknight = reader.ReadBoolean("earthknight");
                    client.Entity.gloryknight = reader.ReadBoolean("gloryknight");
                    client.Entity.skyknight = reader.ReadBoolean("skyknight");
                    client.Entity.paladin = reader.ReadBoolean("paladin");
                    client.Entity.saintrider = reader.ReadBoolean("saintrider");
                    client.Entity.lunarrider = reader.ReadBoolean("lunarrider");
                    client.Entity.solarrider = reader.ReadBoolean("solarrider");
                    client.Entity.monkeyrider = reader.ReadBoolean("monkeyrider");
                    client.Entity.invincible = reader.ReadBoolean("invincible");
                    client.Entity.supreme = reader.ReadBoolean("supreme");
                    client.Entity.monkeypoints = reader.ReadByte("monkeypoints");
                    client.Entity.europoints = reader.ReadByte("europoints");
                    client.Entity.eurocollector = reader.ReadBoolean("eurocollector");
                    client.Entity.bigfan = reader.ReadBoolean("bigfan");
                    client.Entity.euromount = reader.ReadBoolean("euromount");
                    client.Entity.eurorarewings = reader.ReadBoolean("eurorarewings");
                    client.Entity.mrconquer = reader.ReadBoolean("mrconquer");
                    client.Entity.msconquer = reader.ReadBoolean("msconquer");
                    client.Entity.winnerctf = reader.ReadBoolean("winnerctf");
                    client.Entity.ctf = reader.ReadBoolean("ctf");
                    return;
                }
                Insert(client);
            }
        }
        private static bool Exists(uint UID)
        {
            using (var cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("storage").Where("UID", UID))
            using (var reader = new MySqlReader(cmd))
            {
                while (reader.Read())
                {
                    reader.Close();
                    reader.Dispose();
                    return true;
                }
                return false;
            }
        }
        public static void Insert(Client.GameState client)
        {
            if (!Exists(client.Entity.UID))
            {
                using (var cmd = new MySqlCommand(MySqlCommandType.INSERT).Insert("storage"))
                    cmd.Insert("UID", client.Entity.UID)
                        .Execute();
            }
        }
        public static void Save(Client.GameState client)
        {
            using (var cmd = new MySqlCommand(MySqlCommandType.UPDATE).Update("storage"))
                cmd
                    .Set("superman", client.Entity.superman)
                    .Set("scholar", client.Entity.scholar)
                    .Set("violetcloundwings", client.Entity.violetcloundwings)
                    .Set("violetlightningwings", client.Entity.violetlightningwings)
                    .Set("overlord", client.Entity.overlord)
                    .Set("grandmaster", client.Entity.grandmaster)
                    .Set("risingstar", client.Entity.risingstar)
                    .Set("talents", client.Entity.talents)
                    .Set("fashionist", client.Entity.fashionist)
                    .Set("swiftchaser", client.Entity.swiftchaser)
                    .Set("wingsofsolardragon", client.Entity.wingsofsolardragon)
                    .Set("wingsofinfernalbeast", client.Entity.wingsofinfernalbeast)
                    .Set("starlightwings", client.Entity.starlightwings)
                    .Set("moonlightwings", client.Entity.moonlightwings)
                    .Set("gloryknight", client.Entity.gloryknight)
                    .Set("earthknight", client.Entity.earthknight)
                    .Set("paladin", client.Entity.paladin)
                    .Set("skyknight", client.Entity.skyknight)
                    .Set("saintrider", client.Entity.saintrider)
                    .Set("lunarrider", client.Entity.lunarrider)
                    .Set("solarrider", client.Entity.solarrider)
                    .Set("monkeyrider", client.Entity.monkeyrider)
                    .Set("invincible", client.Entity.invincible)
                    .Set("supreme", client.Entity.supreme)
                    .Set("monkeypoints", client.Entity.monkeypoints)
                    .Set("europoints", client.Entity.europoints)
                    .Set("eurocollector", client.Entity.eurocollector)
                    .Set("bigfan", client.Entity.bigfan)
                    .Set("euromount", client.Entity.euromount)
                    .Set("eurorarewings", client.Entity.eurorarewings)
                    .Set("msconquer", client.Entity.msconquer)
                    .Set("mrconquer", client.Entity.mrconquer)
                    .Set("winnerctf", client.Entity.winnerctf)
                    .Set("ctf", client.Entity.ctf)
                    .Where("UID", client.Entity.UID)
            .Execute();
        }
        public static void UpdateStorage(Client.GameState client)
        {
            using (MySqlCommand command = new MySqlCommand(MySqlCommandType.UPDATE))
            {
                command.Update("storage")
                      .Set("superman", client.Entity.superman)
                    .Set("scholar", client.Entity.scholar)
                    .Set("violetcloundwings", client.Entity.violetcloundwings)
                    .Set("violetlightningwings", client.Entity.violetlightningwings)
                    .Set("overlord", client.Entity.overlord)
                    .Set("grandmaster", client.Entity.grandmaster)
                    .Set("risingstar", client.Entity.risingstar)
                    .Set("talents", client.Entity.talents)
                    .Set("fashionist", client.Entity.fashionist)
                    .Set("swiftchaser", client.Entity.swiftchaser)
                    .Set("wingsofsolardragon", client.Entity.wingsofsolardragon)
                    .Set("wingsofinfernalbeast", client.Entity.wingsofinfernalbeast)
                    .Set("starlightwings", client.Entity.starlightwings)
                    .Set("moonlightwings", client.Entity.moonlightwings)
                    .Set("gloryknight", client.Entity.gloryknight)
                    .Set("earthknight", client.Entity.earthknight)
                    .Set("paladin", client.Entity.paladin)
                    .Set("skyknight", client.Entity.skyknight)
                    .Set("saintrider", client.Entity.saintrider)
                    .Set("lunarrider", client.Entity.lunarrider)
                    .Set("solarrider", client.Entity.solarrider)
                    .Set("monkeyrider", client.Entity.monkeyrider)
                    .Set("invincible", client.Entity.invincible)
                    .Set("supreme", client.Entity.supreme)
                    .Set("monkeypoints", client.Entity.monkeypoints)
                    .Set("europoints", client.Entity.europoints)
                    .Set("eurocollector", client.Entity.eurocollector)
                    .Set("bigfan", client.Entity.bigfan)
                    .Set("euromount", client.Entity.euromount)
                    .Set("eurorarewings", client.Entity.eurorarewings)
                    .Set("msconquer", client.Entity.msconquer)
                    .Set("mrconquer", client.Entity.mrconquer)
                     .Set("winnerctf", client.Entity.winnerctf)
                    .Set("ctf", client.Entity.ctf)
                    .Where("UID", client.Entity.UID)
                    .Execute();
            }
        }
        public static void CheckTitles(GameState client)
        {
            if (client.Entity.WTitles != null)
            {
                #region Titles + Wings
                #region Prestige Score reaches 600,000
                if (client.Entity.TotalPerfectionScore >= 600000 && !client.Entity.superman)
                {
                    new TitleStorage().AddTitle(client, 2026, 2026, false);
                    client.Send(new Message("Prestige~Score~reaches~600,000~points~So~You~Got~Title~SuperMan", Color.Red, Message.Talk));
                    client.Entity.superman = true;
                    Database.StorageTable.UpdateStorage(client);
                }
                if (client.Entity.TotalPerfectionScore < 600000 && client.Entity.superman)
                {
                    new TitleStorage().RemoveTitle(client, 2026, 2026, false);
                    client.Send(new Message("Sorry you have lost the title because your Prestige~Score lower than 600,000~points", Color.Red, Message.Talk));
                    client.Entity.superman = false;
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region Prestige Score reaches 400,000
                if (client.Entity.TotalPerfectionScore >= 400000 && !client.Entity.scholar)
                {
                    new TitleStorage().AddTitle(client, 2027, 2027, false);
                    client.Send(new Message("Prestige~Score~reaches~400,000~points~So~You~Got~Title~Scholar", Color.Red, Message.Talk));
                    client.Entity.scholar = true;
                    Database.StorageTable.UpdateStorage(client);
                }
                if (client.Entity.TotalPerfectionScore < 400000 && client.Entity.scholar)
                {
                    new TitleStorage().RemoveTitle(client, 2027, 2027, false);
                    client.Send(new Message("Sorry you have lost the title because your Prestige~Score lower than 400,000~points", Color.Red, Message.Talk));
                    client.Entity.scholar = false;
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region Stars Score reaches 324
                if (client.Equipment.TotalPerfectionLevel >= 324 && !client.Entity.violetcloundwings)
                {
                    new TitleStorage().AddTitle(client, 6007, 6007, false);
                    client.Send(new Message("Perfection~Level~of~all~the~equipped~gears~reaches~Level~324~So~You~Got~Title~VioletCloundWings", Color.Red, Message.Talk));
                    client.Entity.violetcloundwings = true;
                    Database.StorageTable.UpdateStorage(client);
                }
                if (client.Equipment.TotalPerfectionLevel < 324 && client.Entity.violetcloundwings)
                {
                    new TitleStorage().RemoveTitle(client, 6007, 6007, false);
                    client.Send(new Message("Sorry you have lost the title because your Pefection~Level~of~all~the~equipped~gears~lower~than~Level~324", Color.Red, Message.Talk));
                    client.Entity.violetcloundwings = false;
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region Stars Score reaches 216
                if (client.Equipment.TotalPerfectionLevel >= 216 && !client.Entity.violetlightningwings)
                {
                    new TitleStorage().AddTitle(client, 6008, 6008, false);
                    client.Send(new Message("Perfection~Level~of~all~the~equipped~gears~reaches~Level~324~So~You~Got~Title~VioletCloundWings", Color.Red, Message.Talk));
                    client.Entity.violetlightningwings = true;
                    Database.StorageTable.UpdateStorage(client);
                }
                if (client.Equipment.TotalPerfectionLevel < 216 && client.Entity.violetlightningwings)
                {
                    new TitleStorage().RemoveTitle(client, 6008, 6008, false);
                    client.Send(new Message("Sorry you have lost the title because your Pefection~Level~of~all~the~equipped~gears~lower~than~Level~324", Color.Red, Message.Talk));
                    client.Entity.violetlightningwings = false;
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region OverLord Union Emperor
                if (client.Union != null && client.Union.IsKingdom() && client.Union.IsLeader(client.Entity.UID) && !client.Entity.overlord)
                {
                    new TitleStorage().AddTitle(client, 1, 1000, false);
                    client.Send(new Message("You~Are~Empepor~And~Your~Union~Is~King~Dom~So~You~Got~Title~OverLord", Color.Red, Message.Talk));
                    client.Entity.overlord = true;
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region The Total Score of Chi Study Reaches 1.600 Points
                var pts = client.ChiData.DragonPoints + client.ChiData.PhoenixPoints + client.ChiData.TigerPoints + client.ChiData.TurtlePoints;
                if (client.ChiData != null && pts >= 1600 && !client.Entity.grandmaster)
                {
                    new TitleStorage().AddTitle(client, 2018, 1, false);
                    client.Send(new Message("The Total Score of Chi Study Reaches 1.600 Points~So~You~Got~Title~GrandMaster", Color.Red, Message.Talk));
                    client.Entity.grandmaster = true;
                    Database.StorageTable.UpdateStorage(client);
                }
                if (pts < 1600 && client.Entity.grandmaster)
                {
                    new TitleStorage().RemoveTitle(client, 2018, 1, false);
                    client.Send(new Message("The Total Score of Chi Study Doesn`t Reach 1.600 Points~So~You~lost~Title~GrandMaster", Color.Red, Message.Talk));
                    client.Entity.grandmaster = false;
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region ActivenessPoints Doesn`t Have Remove cause it`s only Once Day
                if (client.ActivenessPoints >= 320 && !client.Entity.risingstar)
                {
                    client.Send(new Message("The Total Score of ActiveNess Points Reaches 320 Points~So~You~Got~Title~RisingStar", Color.Red, Message.Talk));
                    new TitleStorage().AddTitle(client, 2001, 2, false);
                    client.Entity.risingstar = true;
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region The Total Score Of Jiang hu training reaches 81,000 points(Title)
                if (client.Entity.MyJiang != null && client.Entity.MyJiang.Inner_Strength >= 81000 && !client.Entity.talents)
                {
                    client.Send(new Message("The Total Score Of Jiang hu training reaches 81,000 points~So~You~Got~Title~Talent", Color.Red, Message.Talk));
                    new TitleStorage().AddTitle(client, 2004, 5, false);
                    client.Entity.talents = true;
                    Database.StorageTable.UpdateStorage(client);
                }
                if (client.Entity.MyJiang != null && client.Entity.MyJiang.Inner_Strength < 81000 && client.Entity.talents)
                {
                    client.Send(new Message("The Total Score Of Jiang hu training  Doesn`t reache 81,000 points~So~You~Lost~Title~Talent", Color.Red, Message.Talk));
                    new TitleStorage().RemoveTitle(client, 2004, 5, false);
                    client.Entity.talents = false;
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region Exclusive wings for the Emperor Union Emperor
                if (client.Union != null && client.Union.IsKingdom() && client.Union.IsLeader(client.Entity.UID) && !client.Entity.wingsofsolardragon)
                {
                    new TitleStorage().AddTitle(client, 4001, 1000, false);
                    client.Send(new Message("You~Are~Empepor~And~Your~Union~Is~King~Dom~So~You~Got~Title~WingsOfSolarDragon", Color.Red, Message.Talk));
                    client.Entity.wingsofsolardragon = true;
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region The Champion Of Elite Pk Tournament
                if (client.Entity.Titles.ContainsKey(TitlePacket.Titles.ElitePKChamption_High) && !client.Entity.wingsofinfernalbeast)
                {
                    new TitleStorage().AddTitle(client, 6001, 20, false);
                    client.Send(new Message("You~Are~ElitePKChamption~So~You~Got~Title~WingsOfInfernalBeast", Color.Red, Message.Talk));
                    client.Entity.wingsofinfernalbeast = true;
                    Database.StorageTable.UpdateStorage(client);
                }
                if (!client.Entity.Titles.ContainsKey(TitlePacket.Titles.ElitePKChamption_High) && client.Entity.wingsofinfernalbeast)
                {
                    new TitleStorage().RemoveTitle(client, 6001, 20, false);
                    client.Send(new Message("Your Wings of Infernal Beast (for the Champion of Elite PK Tournament) has expired.", Color.Red, Message.Talk));
                    client.Entity.wingsofinfernalbeast = false;
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region VIP 1
                if (client.Entity.VIPLevel >= 1 & !client.Entity.earthknight)
                {
                    client.Send(new Message("You~Got~Title~EarthKnight Becuase Your Vip is Level 1 Or More", Color.Red, Message.Talk));
                    new TitleStorage().AddTitle(client, 2028, 2028, false);
                    client.Entity.earthknight = true;
                    Database.StorageTable.UpdateStorage(client);
                }
                if (client.Entity.VIPLevel < 1 && client.Entity.earthknight)
                {
                    client.Send(new Message("You~Lost~Title~EarthKnight Becuase Your Vip isn`t Level 1 Or More", Color.Red, Message.Talk));
                    new TitleStorage().RemoveTitle(client, 2028, 2028, false);
                    client.Entity.earthknight = false;
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region VIP 1-4
                if (client.Entity.VIPLevel >= 4 && !client.Entity.skyknight)
                {
                    client.Send(new Message("You~Got~Title~SkyKnight Becuase Your Vip is Level 4 Or More", Color.Red, Message.Talk));
                    client.Entity.skyknight = true;
                    new TitleStorage().AddTitle(client, 2030, 2030, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                if (client.Entity.VIPLevel < 4 && client.Entity.skyknight)
                {
                    client.Send(new Message("You~Lost~Title~SkyKnight Becuase Your Vip isn`t Level 4 Or More", Color.Red, Message.Talk));
                    client.Entity.skyknight = false;
                    new TitleStorage().RemoveTitle(client, 2030, 2030, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region VIP 5
                if (client.Entity.VIPLevel >= 5 && !client.Entity.gloryknight)
                {
                    client.Send(new Message("You~Got~Title~GloryKnight Becuase Your Vip is Level 5 Or More", Color.Red, Message.Talk));
                    new TitleStorage().AddTitle(client, 2029, 2029, false);
                    client.Entity.gloryknight = true;
                    Database.StorageTable.UpdateStorage(client);
                }
                if (client.Entity.VIPLevel < 5 && client.Entity.gloryknight)
                {
                    client.Send(new Message("You~Lost~Title~GloryKnight Becuase Your Vip isn`t Level 5 Or More", Color.Red, Message.Talk));
                    new TitleStorage().RemoveTitle(client, 2029, 2029, false);
                    client.Entity.gloryknight = false;
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region VIP 6
                if (client.Entity.VIPLevel >= 6 && !client.Entity.paladin)
                {
                    client.Send(new Message("You~Got~Title~Paladin Becuase Your Vip is Level 6 Or More", Color.Red, Message.Talk));
                    client.Entity.paladin = true;
                    new TitleStorage().AddTitle(client, 2031, 2031, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                if (client.Entity.VIPLevel < 6 && client.Entity.paladin)
                {
                    client.Send(new Message("You~Lost~Title~Paladin Becuase Your Vip isn`t Level 6 Or More", Color.Red, Message.Talk));
                    client.Entity.paladin = false;
                    new TitleStorage().RemoveTitle(client, 2031, 2031, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region Collect 8 kinds of permanent saint monkeys
                if (client.Entity.monkeypoints == 8 && !client.Entity.saintrider)
                {
                    client.Send(new Message("You~Got~Title~Saint Rider Becuase You Collect 8 kinds of permanent saint monkeys", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.saintrider = true;
                    new TitleStorage().AddTitle(client, 2016, 17, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                if (client.Entity.monkeypoints != 8 && client.Entity.saintrider)
                {
                    client.Send(new Message("You lost the title of `Saint Rider` since you don`t have 8 different saint monkeys now.", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.saintrider = false;
                    new TitleStorage().RemoveTitle(client, 2016, 17, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region Collect a random kind of permanent monkey
                if (client.Entity.monkeypoints >= 1 && !client.Entity.monkeyrider)
                {
                    client.Send(new Message("You~Got~Title~Monkey Rider  Becuase You Collect 1 kind of permanent saint monkeys", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.monkeyrider = true;
                    new TitleStorage().AddTitle(client, 2013, 14, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                if (client.Entity.monkeypoints < 1 && client.Entity.monkeyrider)
                {
                    client.Send(new Message("You lost the title of `Monkey Rider` since you don`t have any saint monkey now.", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.monkeyrider = false;
                    new TitleStorage().RemoveTitle(client, 2013, 14, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region Own~6~Euro~Jerseys
                if (client.Entity.europoints == 6 && !client.Entity.eurocollector)
                {
                    client.Send(new Message("You~Got~Title~Euro Collector  Becuase You Own~6~Euro~Jerseys", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.eurocollector = true;
                    new TitleStorage().AddTitle(client, 2033, 2033, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                if (client.Entity.europoints != 6 && client.Entity.eurocollector)
                {
                    client.Send(new Message("You lost the title of `Euro Collector` since you don`t have 6 different Euro~Jerseys now.", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.eurocollector = false;
                    new TitleStorage().RemoveTitle(client, 2033, 2033, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region Own~1~set~of~Euro~Jerseys~and~1~Euro~Mount~Armor
                if (client.Entity.europoints >= 1 && !client.Entity.bigfan && client.Entity.euromount)
                {
                    client.Send(new Message("You~Got~Title~Big Fan  Becuase You  Own~1~set~of~Euro~Jerseys~and~1~Euro~Mount~Armor", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.bigfan = true;
                    new TitleStorage().AddTitle(client, 2032, 2032, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                if (!client.Entity.euromount && client.Entity.bigfan)
                {
                    client.Send(new Message("You lost the title of `Big Fan` since you don`t Own~1~set~of~Euro~Jerseys~or~1~Euro~Mount~Armor.", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.bigfan = false;
                    new TitleStorage().RemoveTitle(client, 2032, 2032, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                if (client.Entity.europoints < 1 && client.Entity.bigfan)
                {
                    client.Send(new Message("You lost the title of `Big Fan` since you don`t Own~1~set~of~Euro~Jerseys~or~1~Euro~Mount~Armor.", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.bigfan = false;
                    new TitleStorage().RemoveTitle(client, 2032, 2032, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region Rare~Wings~for~Euro~2016
                if (client.Entity.bigfan && client.Entity.eurocollector && !client.Entity.eurorarewings)
                {
                    client.Send(new Message("You~Got~Title~Rare~Wings~for~Euro~2016  Becuase You have All titles Of Euro", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.eurorarewings = true;
                    new TitleStorage().AddTitle(client, 6009, 6009, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                if (!client.Entity.bigfan && client.Entity.eurorarewings)
                {
                    client.Send(new Message("You lost the title of `Rare~Wings~for~Euro~2016` since you don`t have All titles Of Euro.", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.eurorarewings = false;
                    new TitleStorage().RemoveTitle(client, 6009, 6009, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                if (!client.Entity.eurocollector && client.Entity.eurorarewings)
                {
                    client.Send(new Message("You lost the title of `Rare~Wings~for~Euro~2016` since you don`t have All titles Of Euro.", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.eurorarewings = false;
                    new TitleStorage().RemoveTitle(client, 6009, 6009, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region Mr~Conquer
                if (client.Entity.ContainsFlag3(Update.Flags3.MRConquerHost) && !client.Entity.mrconquer)
                {
                    client.Send(new Message("You~Got~Title~Wing armor for 2016 Mr./Ms.Conquer of Tulip", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~Got~Title~for Mr.Conquer 2nd-8th Place", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~Got~Title for Mr. Conquer Champion", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~Got~Title for Wise.", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.mrconquer = true;
                    new TitleStorage().AddTitle(client, 6005, 6005, false);
                    new TitleStorage().AddTitle(client, 2024, 2024, false);
                    new TitleStorage().AddTitle(client, 2023, 2023, false);
                    new TitleStorage().AddTitle(client, 2025, 2025, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                if (!client.Entity.ContainsFlag3(Update.Flags3.MRConquerHost) && client.Entity.mrconquer)
                {
                    client.Send(new Message("You~lost~Title~Wing armor for 2016 Mr./Ms.Conquer of Tulip", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~lost~Title~for Mr.Conquer 2nd-8th Place", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~lost~Title for Mr. Conquer Champion", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~lost~Title for Wise.", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.mrconquer = false;
                    new TitleStorage().RemoveTitle(client, 6005, 6005, false);
                    new TitleStorage().RemoveTitle(client, 2024, 2024, false);
                    new TitleStorage().RemoveTitle(client, 2023, 2023, false);
                    new TitleStorage().RemoveTitle(client, 2025, 2025, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region Ms~Conquer
                if (client.Entity.ContainsFlag3(Update.Flags3.MSConquerHostess) && !client.Entity.msconquer)
                {
                    client.Send(new Message("You~Got~Title~Wing armor for 2016 Mr./Ms.Conquer of Tulip", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~Got~Title~for Beauty.", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~Got~Title for Ms.Conquer 2nd-8th Place.", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~Got~Title for Ms. Conquer Champion.", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~Got~Title for Wise.", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.msconquer = true;
                    new TitleStorage().AddTitle(client, 6005, 6005, false);
                    new TitleStorage().AddTitle(client, 2022, 2022, false);
                    new TitleStorage().AddTitle(client, 2021, 2021, false);
                    new TitleStorage().AddTitle(client, 2020, 2020, false);
                    new TitleStorage().AddTitle(client, 2025, 2025, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                if (!client.Entity.ContainsFlag3(Update.Flags3.MSConquerHostess) && client.Entity.msconquer)
                {
                    client.Send(new Message("You~lost~Title~Wing armor for 2016 Mr./Ms.Conquer of Tulip", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~lost~Title~for Beauty.", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~lost~Title for Ms.Conquer 2nd-8th Place.", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~lost~Title for Ms. Conquer Champion.", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~lost~Title for Wise.", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.msconquer = false;
                    new TitleStorage().RemoveTitle(client, 6005, 6005, false);
                    new TitleStorage().RemoveTitle(client, 2022, 2022, false);
                    new TitleStorage().RemoveTitle(client, 2021, 2021, false);
                    new TitleStorage().RemoveTitle(client, 2020, 2020, false);
                    new TitleStorage().RemoveTitle(client, 2025, 2025, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #region ctf winner
                if (client.Entity.winnerctf && !client.Entity.ctf)
                {
                    client.Send(new Message("You~Got~Title Exclusive for the Champion Guild Leader in CTF.", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~Got~Title Exclusive for the Champion Guild Leader in CS-CTF.", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You~Got~Title Exclusive wings for the Champion Guild Leader in CS-CTF.", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.ctf = true;
                    new TitleStorage().AddTitle(client, 2002, 3, false);
                    new TitleStorage().AddTitle(client, 2003, 4, false);
                    new TitleStorage().AddTitle(client, 6002, 21, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                if (!client.Entity.winnerctf && client.Entity.ctf)
                {
                    client.Send(new Message("You`re not the winning Guild Leader in Capture the Flag, and the title is crowned by a new leader.", System.Drawing.Color.Red, Message.Talk));
                    client.Send(new Message("You lost the Radiant Wings and the title of `Conqueror` since you`re not the winning Guild Leader in CS-CTF.", System.Drawing.Color.Red, Message.Talk));
                    client.Entity.ctf = false;
                    new TitleStorage().RemoveTitle(client, 2002, 3, false);
                    new TitleStorage().RemoveTitle(client, 2003, 4, false);
                    new TitleStorage().RemoveTitle(client, 6002, 21, false);
                    Database.StorageTable.UpdateStorage(client);
                }
                #endregion
                #endregion
            }
        }
    }
}
