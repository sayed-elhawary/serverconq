using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KhaledMohamed.Network.GamePackets;
using KhaledMohamed;
namespace KhaledMohamed.Game
{
    public class JiangClient
    {
        public uint Inner_Strength { get; set; }
        public Random Random = new Random();
        public bool GetRate(byte val)
        {
            return (Random.Next() % 100) < val;
        }
        public void GetKill(Client.GameState attacker, JiangClient attacked)
        {
            if (attacked != null)
            {
                //if (attacked.FreeCourse <= FreeCourse && attacked.FreeCourse != 0)
                {
                    // uint getCource = attacked.FreeCourse % 10000;
                    // if (getCource != 0)
                    {
                        // uint damage = (uint)(getCource * 30 / 100);
                        // attacked.FreeCourse -= damage;
                        //uint oldCourse = FreeCourse;
                        //FreeCourse = (uint)Math.Min(1000000, FreeCourse + damage);
                        //if (Random.Next(1, 100) > 40)
                        {

                            if (GetRate(35))
                            {

                                //attacked.Talent = (byte)Math.Min(1, Talent - 1);
                                Talent = (byte)Math.Min(5, Talent + 1);
                                attacker.Entity.JiangTalent = Talent;
                                SendInfo(attacker, Network.GamePackets.JiangHuwa.UpdateTalent, attacker.Entity.UID.ToString(), Talent.ToString());
                            }
                        }
                        /*  if (!SameCourseStage(oldCourse, FreeCourse))
                          {
                              uint RemovePlus = FreeCourse % 10000;
                              FreeCourse = (uint)(RemovePlus - RemovePlus);
                              GetReward(attacker);
                          }*/
                    }
                }
            }
        }
        public GetNewStar MyNewStart = null;
        public class GetNewStar
        {
            public byte Stage;
            public byte PositionStar;
            public JiangStages.Star Star;
        }
        public JiangStages[] Stagers;
        public class JiangStages
        {
            public class Star
            {
                public AtributesType Typ;
                public byte Level;
                public ushort UID;
                public bool Activate = false;

                public override string ToString()
                {
                    StringBuilder build = new StringBuilder();
                    build.Append((byte)(Activate ? 1 : 0) + "#" + UID + "#");
                    return build.ToString();
                }
            }//3/11//3//3//11/3/3   
            public enum AtributesType
            {
                None = 0,
                MaxLife,//1
                PAttack,//2
                MAttack,//3
                PDefense,//4
                Mdefense,//5
                FinalAttack,//6
                FinalMagicAttack,//7
                FinalDefense,//8
                FinalMagicDefense,//9
                CriticalStrike,//10
                SkillCriticalStrike,//11
                Immunity,//12
                Breakthrough,//13
                Counteraction,//14
                MaxMana//15
            }
            public Star[] Stars;
            public Star[] ArrayStars;
            public bool Activate = false;
            public JiangStages()
            {
                Stars = new Star[9];
                for (byte x = 0; x < 9; x++)
                    Stars[x] = new Star();
            }
            public bool ContainAtribut(AtributesType typ)
            {
                foreach (var atr in Stars)
                    if (atr.Typ == typ)
                        return true;
                return false;
            }
            public override string ToString()
            {

                StringBuilder build = new StringBuilder();
                build.Append((byte)(Activate ? 1 : 0) + "#");
                foreach (var obj in Stars)
                    build.Append(obj.ToString());
                return build.ToString();
            }
        }
        public byte Stage2 { get; set; }
        public byte Star2 { get; set; }
        public void ApplayNewStar(Client.GameState client)
        {
            if (MyNewStart == null)
                return;
            JiangStages n_stage = Stagers[MyNewStart.Stage - 1];
            if (!n_stage.Activate) return;

            JiangStages.Star n_star = n_stage.Stars[MyNewStart.PositionStar - 1];
            if (!n_star.Activate)
            {
                Star2++;
                n_star.Activate = true;
            }
            n_star.Level = MyNewStart.Star.Level;
            n_star.Typ = MyNewStart.Star.Typ;
            n_star.UID = MyNewStart.Star.UID;

            client.LoadItemStats();
            if (MyNewStart.Stage < 9)
            {
                if (MyNewStart.PositionStar == 9 && !Stagers[MyNewStart.Stage].Activate)
                {
                    Stage2++;
                    Stagers[MyNewStart.Stage].Activate = true;
                    SendInfo(client, Network.GamePackets.JiangHuwa.OpenStage, Stage2.ToString());
                }
            }
            //JiangHuRanking.UpdateRank(this);
            MyNewStart = null;
        }
        string CustomizedName { get; set; }
        public void SendStatus(Client.GameState client, Client.GameState Attacked)
        {
            try
            {
                var dictionary = Stagers.Where(p => p.Activate);
                Network.GamePackets.JiangHuStatus stat = new Network.GamePackets.JiangHuStatus((byte)dictionary.Count());
                stat.Name = CustomizedName;
                stat.FreeTimeTodey = 10;//FreeTimeTodey;
                stat.Talent = Talent;
                stat.Stage = Stage2;
                stat.RoundBuyPoints = RoundBuyPoints;
                stat.FreeTimeTodeyUsed = (byte)FreeTimeTodeyUsed;
                stat.StudyPoints = Attacked.Entity.SubClasses.StudyPoints;
                if (client.Entity.UID != Attacked.Entity.UID)
                    stat.Timer = 13751297;
                else
                    stat.Timer = 15500800;
                stat.Apprend(dictionary.ToArray());
                client.Send(stat.ToArray());
            }
            catch (Exception e) { Console.WriteLine(e.ToString()); }
        }
        public object sync = new object();
        public void SendInfo(Client.GameState client, byte mode = 1, params string[] data)
        {
            lock (sync)
            {
                try
                {
                    Network.GamePackets.JiangHuwa jinag = new Network.GamePackets.JiangHuwa();
                    jinag.Mode = mode;
                    jinag.Texts = new List<string>(data);
                    jinag.CreateArray();
                    jinag.Send(client);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                }
            }
        }
        public ushort ValueToRoll(JiangStages.AtributesType status, byte level)
        {
            return (ushort)((ushort)status + level * 256);
        }
        public class Stage
        {
            public struct Aligment
            {
                public List<Star> Stars;
                public int count
                {
                    get { return Stars.Count; }
                }
                public ushort getpower()
                {
                    return Database.JiangHuTable.Aligmentpower[count];
                }
            }
            public List<Aligment> Aligments = new List<Aligment>();
            public bool Activate = false;
            public Star[] Stars;
            public uint Score;
            public Stage()
            {
                Stars = new Star[9];
                for (byte x = 0; x < 9; x++)
                    Stars[x] = new Star();
            }
            public byte AvailableStar()
            {
                byte count = 0;
                foreach (var stars in Stars)
                {
                    if (stars.UID != 0)
                    {
                        count += 1;
                    }
                }
                return count;
            }
            public override string ToString()
            {
                StringBuilder builder = new StringBuilder();
                builder.Append((this.Activate ? ((byte)1) : ((byte)0)) + "#");
                foreach (Star star in this.Stars)
                {
                    builder.Append(star.ToString());
                }
                return builder.ToString();
            }
            public class Star
            {
                public AtributesType Typ;
                public bool Activate = false;
                public byte Level;
                public JiangClient.AtributesType Type;
                public JiangClient.AtributesType FakeType;
                public byte FakeLevel;
                public ushort UID;
                public ushort bounes;
                public byte OldLevel;
                public JiangClient.AtributesType OldType;
            }
        }
        public byte StarsCount
        {
            get
            {
                byte count = 0;
                for (int i = 0; i < 9; i++)
                {
                    if (Stages[i].Activate)
                    {
                        foreach (var star in Stages[i].Stars)
                        {
                            if (star.UID != 0)
                            {
                                count += 1;
                            }
                        }
                    }
                }
                return count;
            }
        }
        public byte[][] TrainableAttributes = new byte[][]
        {
            new byte[] {3, 5, 7, 11, 13, 14, 15 },
            new byte[] {5, 8, 9, 11,12, 14, 15 },
            new byte[] {2, 3, 6, 7, 11, 14, 15 },
            new byte[] {3, 6, 7, 10, 11, 13, 14, 15},
            new byte[] {1, 4, 5, 8, 9, 11, 14, 15 },
            new byte[] {5, 8, 9, 11, 12, 14, 15 },
            new byte[] {2, 3, 6, 7, 11, 14, 15},
            new byte[] {3, 6, 7, 10, 11, 13, 14, 15},
            new byte[] {1, 4, 5, 8, 9,11, 14, 15}
        
        };
        public enum AtributesType
        {
            HP = 1,
            PAttack = 2,
            MAttack = 3,
            PDefense = 4,
            MDefense = 5,
            FinalAttack = 6,
            FinalMagicAttack = 7,
            FinalDefense = 8,
            FinalMagicDefense = 9,
            CriticalStrike = 10,
            SkillCriticalStrike = 11,
            Immunity = 12,
            Breakthrough = 13,
            Counteraction = 14,
            MaxMana = 15
        }
        public Stage[] Stages;
        public uint UID;
        public byte Talent;
        public byte ActiveStage;
        public byte ActiveStar;
        public ushort SecondsEnd;        
        public byte Rank;
        public Time32 StartJiang;
        public byte UsedToday;
        public uint Produce;
        public bool OnShutDown;
        
        public uint FreeCours;
        public byte Level;
        public byte RoundBytePoints;
        public string Name;
        public string JiangName;
        public byte StagesCount
        {
            get
            {
                byte count = 0;
                for (int i = 0; i < 9; i++)
                {
                    if (Stages[i].Activate)
                    {
                        count += 1;
                    }
                }
                return count;
            }
        }
        public byte JiangSetting;
        public byte FreeTimeTodey;
        public ushort RoundBuyPoints { get; set; }
        public uint FreeTimeTodeyUsed { get; set; }
        public DateTime StartTimer;
        public DateTime EndTimer;
        public DateTime TimerStamp;
        public Entity Client;
        public void TheadTime(Client.GameState client)
        {
            try
            {
                if (client != null && client.Entity != null && client.Entity.FullyLoaded && DateTime.Now > this.TimerStamp.AddMinutes(1))
                {
                    if (this.FreeCours < 0x989680 && this.UsedToday < 10)
                    {
                        if (this.InSideCastle(client.Entity))
                        {
                            this.StartTimer = this.StartTimer.AddMinutes(Database.JiangHuTable.GetMinutesInCastle(this.Talent));
                            this.FreeCours += Database.JiangHuTable.GetFreeCourseInCastle(this.Talent);
                        }
                        else
                        {
                            this.FreeCours += Database.JiangHuTable.GetFreeCourse(this.Talent);
                            this.StartTimer = this.StartTimer.AddMinutes(1.0);
                        }
                        if (this.StartTimer > this.EndTimer)
                        {
                            this.GetReward(client);
                        }
                        SendTimerinfo(client);
                        if ((this.FreeCours % 0x2710) == 0)
                        {
                            this.GetReward(client);
                        }
                    }
                    else
                    {
                        this.FreeCours = 0x989680;
                    }
                    Database.JiangHuTable.FullSave(client);
                    this.TimerStamp = DateTime.Now;
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.ToString());
            }
        }
        public void SendTimerinfo(Client.GameState c)
        {
            TalentStatus tal = new TalentStatus();
            var data = new string[] { FreeCours.ToString(), Time.ToString() };
            tal.DoIt();
            tal.Texts = new List<string>(data);
            tal.Type = 13;
            tal.Send(c);
        }
        public void IncreaseStatus(Entity client, AtributesType status, ushort Power)
        {
            switch (status)
            {
                case AtributesType.HP:
                    client.ItemHP += Power;
                    break;

                case AtributesType.PAttack:
                    client.BaseMaxAttack += Power;
                    client.BaseMinAttack += Power;
                    break;

                case AtributesType.MAttack:
                    client.BaseMagicAttack += Power;
                    break;

                case AtributesType.PDefense:
                    client.BaseDefence = (ushort)(client.BaseDefence + Power);
                    break;

                case AtributesType.MDefense:
                    client.BaseMagicDefence = (ushort)(client.BaseMagicDefence + Power);
                    break;

                case AtributesType.FinalAttack:
                    client.PhysicalDamageIncrease = (ushort)(client.PhysicalDamageIncrease + Power);
                    break;

                case AtributesType.FinalMagicAttack:
                    client.MagicDamageIncrease = (ushort)(client.MagicDamageIncrease + Power);
                    break;

                case AtributesType.FinalDefense:
                    client.PhysicalDamageDecrease = (ushort)(client.PhysicalDamageDecrease + Power);
                    break;

                case AtributesType.FinalMagicDefense:
                    client.MagicDamageDecrease = (ushort)(client.MagicDamageDecrease + Power);
                    break;

                case AtributesType.CriticalStrike:
                    client.CriticalStrike += Power;
                    break;

                case AtributesType.SkillCriticalStrike:
                    client.SkillCStrike += Power;
                    break;

                case AtributesType.Immunity:
                    client.Immunity += Power;
                    break;

                case AtributesType.Breakthrough:
                    client.Breaktrough = (ushort)(client.Breaktrough + Power);
                    break;

                case AtributesType.Counteraction:
                    client.Counteraction = (ushort)(client.Counteraction + Power);
                    break;

                case AtributesType.MaxMana:
                    client.ItemMP = (ushort)(client.ItemMP + Power);
                    break;
            }
        }
        public void CreateStatusAtributes(Entity client)
        {
            try
            {
                Inner_Strength = 0;
                foreach (Stage stages in Stages)
                {
                    if (stages.Activate)
                    {
                        stages.Aligments = new List<Stage.Aligment>();
                        for (int i = 0; i < stages.Stars.Length; i++)
                        {
                            var star = stages.Stars[i];
                            if (star == null) continue;
                            if (star.UID == 0) continue;
                            bool broken = false;
                            var aligment = new Stage.Aligment();
                            aligment.Stars = new List<Stage.Star>();
                            for (int x = i + 1; x < stages.Stars.Length; x++)
                            {
                                var nextstar = stages.Stars[x];
                                if (nextstar == null) continue;
                                if (nextstar.UID == 0) continue;
                                if (!broken)
                                {
                                    if (star.Type == nextstar.Type)
                                    {
                                        if (!aligment.Stars.Contains(star))
                                            aligment.Stars.Add(star);
                                        aligment.Stars.Add(nextstar);
                                    }
                                    else
                                        broken = true;
                                }
                            }
                            stages.Aligments.Add(aligment);
                            i += aligment.count;
                        }
                    }
                }
                foreach (Stage stages in Stages)
                {
                    if (stages.Activate)
                    {
                        stages.Score = 0;
                        foreach (Game.JiangClient.Stage.Star star in stages.Stars)
                        {
                            if (star.UID != 0)
                            {
                                Database.JiangHuTable.Atribut atribut = Database.JiangHuTable.Atributes[star.UID];
                                Inner_Strength += Database.JiangHuTable.GetStatusPoints(star.Level);
                                stages.Score += Database.JiangHuTable.GetStatusPoints(star.Level);
                                IncreaseStatus(client, (AtributesType)atribut.Type, atribut.Power);
                            }
                        }
                        foreach (var aligment in stages.Aligments)
                        {
                            ushort score = 0;
                            foreach (var star in aligment.Stars)
                            {
                                Database.JiangHuTable.Atribut atribut = Database.JiangHuTable.Atributes[star.UID];
                                ushort power = (ushort)Math.Floor((double)(atribut.Power * aligment.getpower() / 100));
                                IncreaseStatus(client, (AtributesType)atribut.Type, power);
                                score = (ushort)(score + Database.JiangHuTable.GetStatusPoints(star.Level));
                            }
                            Inner_Strength += (ushort)(score * (GetPercentALignment(aligment.count) * 10) / 100);
                            stages.Score += (ushort)(score * (GetPercentALignment(aligment.count) * 10) / 100);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
        internal byte GetPercentALignment(int count)
        {
            if (count < 8)
                return (byte)(count - 1);
            if (count == 8)
                return (byte)count;
            else
                return (byte)(count + 1);
        }
        public byte test;
        public void GetReward(KhaledMohamed.Client.GameState client)
        {
            do
            {
                this.FreeCours++;
            }
            while ((this.FreeCours % 0x3e8) != 0);
            SendTimerinfo(client);
            this.CreateTime();
        }
        public void CreateTime()
        {
            this.StartTimer = DateTime.Now;
            this.EndTimer = DateTime.Now.AddMinutes((double)Database.JiangHuTable.GetMinutesOnTalent(this.Talent));
        }
        public bool InSideCastle(Game.Entity c)
        {
            //var x = c.X;
            //var y = c.Y;
            //if (c.MapID != 1002)
            //{
            //    return false;
            //}
            return false;
            //return (((((x <= 0x1e5) && (x >= 0x177)) && (y <= 0x195)) && (y >= 210)) || (((((x >= 0x1e7) && (x <= 0x1f3)) && (y <= 370)) && (y >= 0x14c)) || (((((x >= 0x197) && (x <= 0x1ce)) && (y >= 0x194)) && (y <= 0x1a8)) || ((((x >= 0x15d) && (x <= 0x177)) && (y >= 0x138)) && (y <= 0x17d)))));
        }
        public uint Time
        {
            get
            {
                DateTime time = new DateTime(0x7b2, 1, 1);
                TimeSpan span = (TimeSpan)(this.EndTimer - time.ToLocalTime());
                return (uint)span.TotalSeconds;
            }
        }
        public JiangClient(Entity client, string name, uint uid, string jiangname, byte talent, byte level)
        {
            UID = uid;
            Name = name;
            Talent = talent;
            JiangName = jiangname;
            Client = client;
            Level = level;
            Stages = new Stage[9];
            for (int i = 0; i < 9; i++)
            {
                Stages[i] = new Stage();
            }
            Stages[0].Activate = true;
        }
        public void ArrayStudyResponse(Client.GameState c)
        {
            SendArrayTalent(c);
        }
        public void SendArrayTalent(Client.GameState c)
        {
            if (c.Entity.JiangActive)
            {
                c.Entity.JiangTalent = Talent;
                c.SendScreen(Client.SpawnPacket, false);
            }
            TalentStatus talent = new TalentStatus(UID);
            talent.Mode = Talent.ToString();
            if (c.Entity.JiangActive)
            {
                talent.JiangActive = "1";
            }
            else
            {
                talent.JiangActive = "2";
            }
            talent.Type = 7;
            c.Send(talent);
        }
        public void SendToArray(Client.GameState c, bool on)
        {
            if (on)
            {
                SecondsEnd = 60;
                Database.JiangHuTable.SaveShutDown(c);
                OnShutDown = false;
                c.Entity.JiangTalent = Talent;
                c.Entity.JiangActive = on;
                Network.GamePackets.TalentStatus statu = new Network.GamePackets.TalentStatus(UID);
                statu.Mode = Talent.ToString();
                statu.JiangActive = "1";
                statu.Type = 7;
                c.Send(statu);
                c.SendScreen(Client.SpawnPacket, false);
            }
            else
            {
                OnShutDown = false;
                c.Entity.JiangTalent = 0;
                c.Entity.JiangActive = on;
                TalentStatus talent = new TalentStatus(UID);
                talent.Mode = Talent.ToString();
                talent.JiangActive = "2";
                talent.Type = 7;
                c.Send(talent);
                c.SendScreen(Client.SpawnPacket, false);
            }
        }
        public byte[][] StageTrainableAttri1 = new[]
        {
            new byte[]{ 3},
            new byte[]{ 5},
            new byte[]{ 7},
            new byte[]{ 11},
            new byte[]{ 13},
            new byte[]{ 14},
            new byte[]{ 15}
        };
        public byte[][] StageTrainableAttri2 = new[]
        {
            new byte[]{ 5},
            new byte[]{ 8},
            new byte[]{ 9},
            new byte[]{ 11},
            new byte[]{ 12},
            new byte[]{ 14},
            new byte[]{ 15}
        };
        public byte[][] StageTrainableAttri3 = new[]
        {
            new byte[]{ 2},
            new byte[]{ 3},
            new byte[]{ 6},
            new byte[]{ 7},
            new byte[]{ 11},
            new byte[]{ 14},
            new byte[]{ 15}
        };
        public byte[][] StageTrainableAttri4 = new[]
        {
            new byte[]{ 3},
            new byte[]{ 6},
            new byte[]{ 7},
            new byte[]{ 10},
            new byte[]{ 11},
            new byte[]{ 13},
            new byte[]{ 14},
            new byte[]{ 15}
        };
        public byte[][] StageTrainableAttri5 = new[]
        {
            new byte[]{ 1},
            new byte[]{ 4},
            new byte[]{ 5},
            new byte[]{ 8},
            new byte[]{ 9},
            new byte[]{ 11},
            new byte[]{ 14},
            new byte[]{ 15}
        };
        public byte[][] StageTrainableAttri6 = new[]
        {
            new byte[]{ 5},
            new byte[]{ 8},
            new byte[]{ 9},
            new byte[]{ 11},
            new byte[]{ 12},
            new byte[]{ 14},
            new byte[]{ 15}          
        };
        public byte[][] StageTrainableAttri7 = new[]
        {
            new byte[]{ 2},
            new byte[]{ 3},
            new byte[]{ 6},
            new byte[]{ 7},
            new byte[]{ 11},            
            new byte[]{ 14},
            new byte[]{ 15}
        };
        public byte[][] StageTrainableAttri8 = new[]
        {
            new byte[]{ 3},
            new byte[]{ 6},
            new byte[]{ 7},
            new byte[]{ 10},
            new byte[]{ 11},
            new byte[]{ 13},
            new byte[]{ 14},
            new byte[]{ 15}
        };
        public byte[][] StageTrainableAttri9 = new[]
        {           
            new byte[]{ 4},
            new byte[]{ 5},
            new byte[]{ 8},
            new byte[]{ 9},
            new byte[]{ 11},
            new byte[]{ 14},
            new byte[]{ 15}
        };
        public byte GetTypeForJiang(byte stage)
        {
            byte type = 0;
            byte rand = 0;
            switch (stage)
            {
                case 1:
                    {
                        rand = (byte)Kernel.Rand.Next(StageTrainableAttri1.Length);
                        type = StageTrainableAttri1[rand][0];
                        break;
                    }
                case 2:
                    {
                        rand = (byte)Kernel.Rand.Next(StageTrainableAttri2.Length);
                        type = StageTrainableAttri2[rand][0];
                        break;
                    }
                case 3:
                    {
                        rand = (byte)Kernel.Rand.Next(StageTrainableAttri3.Length);
                        type = StageTrainableAttri3[rand][0];
                        break;
                    }
                case 4:
                    {
                        rand = (byte)Kernel.Rand.Next(StageTrainableAttri4.Length);
                        type = StageTrainableAttri4[rand][0];
                        break;
                    }
                case 5:
                    {
                        rand = (byte)Kernel.Rand.Next(StageTrainableAttri5.Length);
                        type = StageTrainableAttri5[rand][0];
                        break;
                    }
                case 6:
                    {
                        rand = (byte)Kernel.Rand.Next(StageTrainableAttri6.Length);
                        type = StageTrainableAttri6[rand][0];
                        break;
                    }
                case 7:
                    {
                        rand = (byte)Kernel.Rand.Next(StageTrainableAttri7.Length);
                        type = StageTrainableAttri7[rand][0];
                        break;
                    }
                case 8:
                    {
                        rand = (byte)Kernel.Rand.Next(StageTrainableAttri8.Length);
                        type = StageTrainableAttri8[rand][0];
                        break;
                    }
                case 9:
                    {
                        rand = (byte)Kernel.Rand.Next(StageTrainableAttri9.Length);
                        type = StageTrainableAttri9[rand][0];
                        break;
                    }
            }
            return type;
        }
        public byte GetJiangLevelValue(byte oldvalue, byte Extra)
        {
            byte num = (byte)Kernel.Rand.Next(1, 5);
            #region Num6And5 Get Hard !
            if (KhaledMohamed.Kernel.Rate(10))
            {
                num = 5;
            }
          /*  else if (SomailProject.Kernel.Rate(4))
            {
                num = 6;
            }*/
            #endregion
            if (num < 1)
            {
                num = 1;
            }
            #region Packet Extra // kamlen bs fe 7mer by3mloha fa btb2a bayza..
            if (Extra == 1)
            {
                if (Client.Owner.Inventory.Contains(3003125, 2))
                {
                    Client.Owner.Inventory.Remove(3003125, 2);
                    num = (byte)Kernel.Rand.Next(2, 4);
                }
                else if (Client.Owner.Entity.ConquerPoints >= 20)
                {
                    Client.Owner.Entity.ConquerPoints -= 20;
                    num = (byte)Kernel.Rand.Next(2, 4);
                }
                if (KhaledMohamed.Kernel.Rate(17))
                {
                    num = 5;
                }
               /* else if (SomailProject.Kernel.Rate(4))
                {
                    num = 6;
                }*/
            }
            else if (Extra == 2)
            {
                if (Client.Owner.Inventory.Contains(3003126, 2))
                {
                    Client.Owner.Inventory.Remove(3003126, 2);
                    if (Kernel.Rate(20))
                    {
                        num = 5;
                    }
                    else
                    {
                        num = (byte)Kernel.Rand.Next(2, 5);
                    }
                }
                else if (Client.Owner.Entity.ConquerPoints >= 50)
                {
                    Client.Owner.Entity.ConquerPoints -= 50;
                    if (Kernel.Rate(20))
                    {
                        num = 5;
                    }
                    else
                    {
                        num = (byte)Kernel.Rand.Next(2, 5);
                    }

                }
                if (KhaledMohamed.Kernel.Rate(30))
                {
                    num = 5;
                }
              /*  else if (SomailProject.Kernel.Rate(5))
                {
                    num = 6;
                }*/
            }
            #endregion
            return num;
        }
        public void FakeStudy(Client.GameState c, byte stage, byte star, byte extra)
        {
            byte Type = GetTypeForJiang(stage);
            var Stage = Stages[stage - 1];
            var Star = Stage.Stars[star - 1];
            byte Value = GetJiangLevelValue(Star.Level, extra);
            Star.OldLevel = Star.Level;
            Star.OldType = Star.Type;
            ActiveStage = stage;
            ActiveStar = star;
            JiangSender ji = new JiangSender(FreeCours);
            ji.Stagenom = stage;
            ji.Starnom = star;
            ji.NewPower = Value;
            ji.NewStaer = Type;
            c.Send(ji);
            Star.FakeLevel = Value;
            Star.FakeType = (AtributesType)Type;
            ArrayStudy(c, Type, Value);
        }
        public void Study(Client.GameState c, byte stage, byte star, byte Extra)
        {
            try
            {
                byte Type = GetTypeForJiang(stage);
                byte Value = 0;
                var Stage = Stages[stage - 1];
                var Star = Stage.Stars[star - 1];
                if (Star.UID == 0)
                {
                    Value = GetJiangLevelValue(0, Extra);
                }
                else
                {
                    Value = GetJiangLevelValue(Star.Level, Extra);
                }
                if (Star.UID == 0)
                {
                    Star.UID = (ushort)(Type + (Value * 256));
                }
                else
                {
                    Star.UID = (ushort)(Type + (Value * 256));
                    Star.OldLevel = Star.Level;
                    Star.OldType = Star.Type;
                }
                JiangSender ji = new JiangSender(FreeCours);
                ji.Stagenom = stage;
                ji.Starnom = star;
                ji.NewPower = Value;
                ji.NewStaer = Type;
                Client.Owner.Send(ji);
                ActiveStage = stage;
                ActiveStar = star;
                Star.Type = (AtributesType)Type;
                Star.Level = Value;
                Stages[stage - 1] = Stage;
                Stage.Stars[star - 1] = Star;
                ArrayStudy(c, Type, Value);
                FixedStage((byte)(stage - 1));
                if (Value == 6)
                    Kernel.SendWorldMessage(new Message("Wow," + Name + " went down the Chaotic Path and improved the attribute to Epic!", System.Drawing.Color.Bisque, Message.jiang));
                MessageAnalyser();
                Network.JiangHuRanking.UpdateRank(this);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
        public byte LastStageLevel;
        public void MessageAnalyser()
        {
            byte com = 0;
            byte refin = 0;
            byte uinq = 0;
            byte elite = 0;
            byte super = 0;
            byte epic = 0;
            for (int i = 0; i < 9; i++)
            {
                if (Stages[i].Activate)
                {
                    foreach (var lists in Stages[i].Stars)
                    {
                        if (lists.Level == 1)
                        {
                            com += 1;
                        }
                        else if (lists.Level == 2)
                        {
                            refin += 1;
                        }
                        else if (lists.Level == 3)
                        {
                            uinq += 1;
                        }
                        else if (lists.Level == 4)
                        {
                            elite += 1;
                        }
                        else if (lists.Level == 5)
                        {
                            super += 1;
                        }
                        else if (lists.Level == 6)
                        {
                            epic += 1;
                        }
                    }
                }
            }
            if (StarsCount == 81)
            {
                byte stage = 10;
                if (com == 0)
                    stage = 11;
                if (refin == 0)
                    stage = 12;
                if (uinq == 0)
                    stage = 13;
                if (elite == 0)
                    stage = 14;
                if (super == 0)
                    stage = 15;
                if (LastStageLevel == 0 || stage > LastStageLevel)
                {
                    LastStageLevel = stage;
                    new Database.MySqlCommand(Database.MySqlCommandType.UPDATE).Update("jianghu").Set("LastStage", LastStageLevel).Where("EntityID", UID).Execute();
                    Kernel.SendWorldMessage(new Message(Name + " increased Score Level to " + stage + "!", System.Drawing.Color.Bisque, Message.jiang));
                }

            }
        }
        public bool AbleToLearnSkillSoul()
        {
            byte com = 0;
            byte refin = 0;
            byte uinq = 0;
            byte elite = 0;
            byte super = 0;
            byte epic = 0;
            for (int i = 0; i < 9; i++)
            {
                if (Stages[i].Activate)
                {
                    foreach (var lists in Stages[i].Stars)
                    {
                        if (lists.Level == 1)
                        {
                            com += 1;
                        }
                        else if (lists.Level == 2)
                        {
                            refin += 1;
                        }
                        else if (lists.Level == 3)
                        {
                            uinq += 1;
                        }
                        else if (lists.Level == 4)
                        {
                            elite += 1;
                        }
                        else if (lists.Level == 5)
                        {
                            super += 1;
                        }
                        else if (lists.Level == 6)
                        {
                            epic += 1;
                        }
                    }
                }
            }
            if (StarsCount == 81)
            {
                byte stage = 10;
                if (com == 0)
                    stage = 11;
                if (refin == 0)
                    stage = 12;
                if (uinq == 0)
                    stage = 13;
                if (elite == 0)
                    stage = 14;
                if (super == 0)
                    stage = 15;
                if (stage == 15 || stage == 14)
                    return true;

            }
            return false;
        }
        public void AllToArray(Client.GameState c)
        {
            Network.GamePackets.JiangHu.AttributesToArray(c);
            SendArrayTalent(c);
            SendTimerinfo(c);
        }
        private object Sync = new object();
        public bool FixedStage(byte stage)
        {//
            try
            {
                lock (Sync)
                {
                    byte count = 0;
                    foreach (var stars in Stages[stage].Stars)
                    {
                        if (stars.UID != 0)
                        {
                            count += 1;
                        }
                    }
                    if (count == 9)
                    {
                        if (Stages[stage].Score >= 1350)
                        {
                            if (StagesCount < 9 && !Stages[stage + 1].Activate)
                            {
                                Stages[stage + 1].Activate = true;
                                TalentStatus ji = new TalentStatus(UID);
                                ji.Mode = StagesCount.ToString();
                                ji.Type = 12;
                                Client.Owner.Send(ji);
                                return true;
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return false;
        }
        public void ArrayStudy(Client.GameState c, byte type, byte power)
        {
            TalentStatus statu = new TalentStatus(UID);
            statu.Type = 11;
            statu.Mode = ActiveStar.ToString();
            statu.JiangActive = ActiveStage.ToString();
            c.Send(statu);
            ArrayStudyResponse(c);
        }
        public void NullRestore()
        {
            Stages[ActiveStage - 1].Stars[ActiveStar - 1].OldLevel = 0;
            Stages[ActiveStage - 1].Stars[ActiveStar - 1].OldType = 0;
        }
        public void RestoreStar()
        {
            Stages[ActiveStage - 1].Stars[ActiveStar - 1].Type = Stages[ActiveStage - 1].Stars[ActiveStar - 1].OldType;
            Stages[ActiveStage - 1].Stars[ActiveStar - 1].Level = Stages[ActiveStage - 1].Stars[ActiveStar - 1].OldLevel;
            NullRestore();
        }
        public void SendOnline(Client.GameState c, bool online)
        {
            SendToArray(c, online);
        }
        internal byte GetGrade()
        {
            int Grade = Stages.Where(p => p.Activate == true).Count();
            if (Grade >= 9)
            {
                if (Stages.Where(p => p.Stars.Where(c => c.Level >= 1).Count() == 9).Count() == 9)
                    Grade++;
                if (Stages.Where(p => p.Stars.Where(c => c.Level >= 2).Count() == 9).Count() == 9)
                    Grade++;
                if (Stages.Where(p => p.Stars.Where(c => c.Level >= 3).Count() == 9).Count() == 9)
                    Grade++;
                if (Stages.Where(p => p.Stars.Where(c => c.Level >= 4).Count() == 9).Count() == 9)
                    Grade++;
                if (Stages.Where(p => p.Stars.Where(c => c.Level >= 5).Count() == 9).Count() == 9)
                    Grade++;
                if (Stages.Where(p => p.Stars.Where(c => c.Level >= 6).Count() == 9).Count() == 9)
                    Grade++;
            }
            return (byte)Grade;
        }
    }
}
