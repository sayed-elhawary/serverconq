
using System.IO;
using System.Linq;
using System.Text;
using KhaledMohamed;
using System.Collections.Generic;
using KhaledMohamed.Client;
using KhaledMohamed.Game;
using KhaledMohamed.Network;
using KhaledMohamed.Network.GamePackets;
using System;
namespace KhaledMohamed.Database
{
    public static class JiangHuTable
    {
        public static Dictionary<ushort, Atribut> Atributes = new Dictionary<ushort, Atribut>();
        public static ushort[] Aligmentpower = new ushort[] { 0, 0, 10, 13, 15, 18, 21, 25, 30, 50 };
        private static ushort[] GetPoints = new ushort[] { 100, 120, 150, 200, 300, 500 };
        public static Dictionary<byte, List<byte>> CultivateStatus = new Dictionary<byte, List<byte>>();
        public static void InsertNewClient(GameState ce)
        {
            try
            {
                MySqlCommand c = new MySqlCommand(MySqlCommandType.INSERT);
                c.Insert("jianghu").Insert("EntityID", ce.Entity.UID).Insert("JiangName", ce.Entity.MyJiang.JiangName).Insert("Name", ce.Entity.MyJiang.Name).Insert("FreeTimes", ce.Entity.MyJiang.FreeTimeTodey).Insert("FreeCours", ce.Entity.MyJiang.FreeCours).Insert("Level", ce.Entity.Level).Execute();
            }
            catch (Exception e)
            {
                KhaledMohamed.Console.WriteLine(e);
            }
        }
        public static ushort GetStatusPoints(byte Level)
        {
            if (Level == 0)
            {
                Level = 1;
            }
            return GetPoints[Math.Min(5, Level - 1)];
        }
        public static bool IsTaken(string name)
        {
            MySqlCommand command = new MySqlCommand(MySqlCommandType.SELECT);
            command.Select("jianghu").Where("Name", name);
            MySqlReader reader = new MySqlReader(command);
            return reader.Read();
        }

        public static void Load(Entity Client)
        {
            try
            {
                MySqlCommand command = new MySqlCommand(MySqlCommandType.SELECT);
                command.Select("jianghu").Where("EntityID", Client.UID);
                MySqlReader reader = new MySqlReader(command);
                if (reader.Read())
                {
                    Client.MyJiang = new JiangClient(Client, reader.ReadString("Name"), Client.UID, reader.ReadString("JiangName"), reader.ReadByte("JiangLevel"), reader.ReadByte("Level"));
                    Client.MyJiang.SecondsEnd = reader.ReadUInt16("SecondsLeft");
                    Client.MyJiang.FreeCours = reader.ReadUInt32("FreeCours");
                    Client.MyJiang.FreeTimeTodey = reader.ReadByte("FreeTimes");
                    if (Client.NewDay)
                    {
                        Client.MyJiang.FreeCours += 10000;
                    }
                    Client.MyJiang.LastStageLevel = reader.ReadByte("LastStage");                    
                    Client.MyJiang.EndTimer = new DateTime();
                    Client.MyJiang.StartTimer = new DateTime();
                    Client.MyJiang.TimerStamp = new DateTime();
                    Client.MyJiang.TimerStamp = DateTime.Now;
                    Client.MyJiang.EndTimer = DateTime.Now;
                    Client.MyJiang.StartTimer = DateTime.Now.AddSeconds(reader.ReadUInt32("ProducingTime"));
                    byte key = 1;
                    var jiang = Client.MyJiang;
                    var stages = reader.ReadByte("StagesCount");
                    for (int i = 1; i < stages; i++)
                    {
                        jiang.Stages[i].Activate = true;
                    }
                    for (int i = 0; i < 9; i++)
                    {
                        foreach (var stars in jiang.Stages[i].Stars)
                        {
                            stars.Type = (Game.JiangClient.AtributesType)reader.ReadByte("Star" + key);
                            stars.Level = reader.ReadByte("StarLevel" + key);
                            if (stars.Level != 0)
                            {
                                stars.UID = (ushort)(stars.Type + (stars.Level * 256));
                            }
                            key++;
                        }
                    }


                    key = 1;
                    for (int i = 0; i < 9; i++)
                    {
                        if (jiang.Stages[i].Activate)
                        {
                            jiang.Stages[i].Score = reader.ReadUInt32("StageScore" + key);
                        }
                    }
                    JiangHuRanking.UpdateRank(jiang);
                }
                reader.Close();
            }
            catch (Exception pr)
            {
                KhaledMohamed.Console.WriteLine(pr);
            }
        }
        public static void LoadStatus()
        {
            try
            {
                Database.Read read;
                uint count;
                uint num2;
                string[] strArray;
                using (Read r = new Read(@"database/JingHuCultivateStatus.txt"))
                {
                    if (r.Reader())
                    {
                        count = (uint)r.Count;
                        for (uint x = 0; x < count; x++)
                        {
                            string line = r.ReadString("");
                            string[] data = line.Split(' ');
                            byte stage = byte.Parse(data[0]);
                            byte count_status = byte.Parse(data[1]);
                            List<byte> StatusAllows = new List<byte>();
                            for (byte i = 0; i < count_status; i++)
                                StatusAllows.Add(byte.Parse(data[2 + i]));

                            CultivateStatus.Add(stage, StatusAllows);
                        }
                    }
                }
                using (read = new Database.Read(@"database/JianghuAttributes.txt"))
                {
                    //System.Console.Write("\b{0}", System.Collections.Generic.Loading.NextChar());
                    if (read.Reader(true))
                    {
                        count = (uint)read.Count;
                        for (num2 = 0; num2 < count; num2++)
                        {
                            strArray = read.ReadString("").Split(new char[] { ' ' });
                            Atribut atribut = new Atribut
                            {
                                Type = byte.Parse(strArray[1]),
                                Level = byte.Parse(strArray[2]),
                                Power = ushort.Parse(strArray[3])
                            };
                            if (((atribut.Type == 10) || (atribut.Type == 11)) || (atribut.Type == 12))
                            {
                                atribut.Power = (ushort)(atribut.Power * 10);
                            }
                            ushort key = ValueToRoll(atribut.Type, atribut.Level);
                            Atributes.Add(key, atribut);
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                KhaledMohamed.Console.WriteLine(exception.ToString());
            }
        }
        public static ushort ValueToRoll(byte typ, byte level)
        {
            return (ushort)(typ + (level * 0x100));
        }
        public static void LoadRanks()
        {
            MySqlCommand command = new MySqlCommand(MySqlCommandType.SELECT).Select("jianghu");
            MySqlReader reader = new MySqlReader(command);
            while (reader.Read())
            {
                JiangClient jiang = new JiangClient(null, null, 0, null, 0, 0);
                jiang.Name = reader.ReadString("Name");
                jiang.JiangName = reader.ReadString("JiangName");
                jiang.Inner_Strength = reader.ReadUInt32("TotelScore");
                jiang.Level = reader.ReadByte("Level");
                jiang.UID = reader.ReadUInt32("EntityID");
                if (!JiangHuRanking.TopRank.ContainsKey(jiang.UID))
                {
                    JiangHuRanking.TopRank.Add(jiang.UID, jiang);
                }
            }
            JiangHuRanking.CalculateRanks();
        }
        public static void FullSave(GameState e)
        {
            try
            {
                using (var command = new MySqlCommand(MySqlCommandType.UPDATE))
                {
                    if (e.Entity.MyJiang != null)
                    {
                        if (e.Entity.MyJiang.StartTimer.Ticks > e.Entity.MyJiang.EndTimer.Ticks)
                        {
                            e.Entity.MyJiang.CreateTime();
                        }
                        uint num = (uint)((e.Entity.MyJiang.EndTimer.Ticks - e.Entity.MyJiang.StartTimer.Ticks) / 0x989680L);
                        command.Update("JiangHu").Set("JiangName", e.Entity.MyJiang.JiangName).Set("Name", e.Entity.MyJiang.Name).Set("ProducingTime", num).Set("Level", e.Entity.Level).Set("FreeCours", e.Entity.MyJiang.FreeCours).Set("SecondsLeft", e.Entity.MyJiang.SecondsEnd).Set("StarsCount", e.Entity.MyJiang.StarsCount).Set("StagesCount", e.Entity.MyJiang.StagesCount).Set("JiangLevel", e.Entity.MyJiang.Talent).Set("FreeTimes", e.Entity.MyJiang.FreeTimeTodey).Set("TotelScore", e.Entity.MyJiang.Inner_Strength).Where("EntityID", e.Entity.UID).Execute();
                        SaveStagesScore(e);
                        SaveStars(e);
                    }
                }
            }
            catch (Exception v)
            {
                KhaledMohamed.Console.WriteLine(v);
            }
        }
        public static void SaveStagesScore(GameState client)
        {
            var command = new MySqlCommand(MySqlCommandType.UPDATE);
            {
                for (int i = 1; i < 10; i++)
                {
                    if (client.Entity.MyJiang.Stages[i - 1].Activate)
                    {
                        command.Update("JiangHu").Set("StageScore" + i, client.Entity.MyJiang.Stages[i - 1].Score).Where("EntityID", client.Entity.UID).Execute();
                        command = new MySqlCommand(MySqlCommandType.UPDATE);
                    }
                }
            }
        }
        public static void SaveShutDown(GameState client)
        {
            new Database.MySqlCommand(Database.MySqlCommandType.UPDATE).Update("jianghu").Set("SecondsLeft", client.Entity.MyJiang.SecondsEnd).Where("EntityID", client.Entity.UID).Execute();
        }
        public static void SaveStars(GameState client)
        {
            MySqlCommand command = new MySqlCommand(MySqlCommandType.UPDATE);
            {
                byte index = 1;
                for (int i = 0; i < 9; i++)
                {
                    if (client.Entity.MyJiang.Stages[i].Activate)
                    {
                        foreach (var stars in client.Entity.MyJiang.Stages[i].Stars)
                        {
                            if (stars.UID != 0)
                            {
                                command.Update("JiangHu").Set("Star" + index, (byte)stars.Type).Set("StarLevel" + index, stars.Level).Where("EntityID", client.Entity.UID).Execute();
                                command = null;
                                command = new MySqlCommand(MySqlCommandType.UPDATE);
                                index++;
                            }
                        }
                    }
                }
            }
        }
        private static double[] MinutesInCastle = new double[] { 31.25, 31.25, 32.0, 32.2, 30.0 };
        private static ushort[] MinutesOnTalent = new ushort[] { 0x3e8, 500, 0x180, 0x142, 0xc0 };
        private static byte[] FreeCourse = new byte[] { 10, 20, 0x1a, 0x1f, 0x34 };
        private static ushort[] FreeCourseInCastle = new ushort[] { 0x126, 0x271, 0x341, 0x3e8, 0x61a };
        public static ushort GetFreeCourse(byte Talent)
        {
            if (Talent == 0)
            {
                Talent = 1;
            }
            return FreeCourse[Math.Min(4, Talent - 1)];
        }
        public static ushort GetMinutesOnTalent(byte Talent)
        {
            if (Talent == 0)
            {
                Talent = 1;
            }
            return MinutesOnTalent[Math.Min(4, Talent - 1)];
        }
        public static ushort GetFreeCourseInCastle(byte Talent)
        {
            if (Talent == 0)
            {
                Talent = 1;
            }
            return FreeCourseInCastle[Math.Min(4, Talent - 1)];
        }
        public static double GetMinutesInCastle(byte Talent)
        {
            if (Talent == 0)
            {
                Talent = 1;
            }
            return MinutesInCastle[Math.Min(4, Talent - 1)];
        }
        public class Atribut
        {
            public byte Level;
            public ushort Power;
            public byte Type;
        }
    }
}

//