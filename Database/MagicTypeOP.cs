using KhaledMohamed.Client;
using System;
using System.Collections.Generic;

namespace KhaledMohamed.Database
{
    public class MagicTypeOP
    {
        public static void AnalayzeSkills(GameState client, byte level = 0)
        {
            #region Auto~Promotion

            if (level != 0)
            {
                byte[] levels = new byte[] { 15, 40, 70, 100, 110 };
                for (int i = 0; i < levels.Length; i++)
                {
                    int b = i + 1;
                    if ((level >= levels[i] && client.Entity.Level < levels[i]) || (client.Entity.Class % 10 < b && level >= levels[i]))
                    {
                        if (client.Entity.Class == 101) break;//Taoist
                        if (client.Entity.Class % 10 < 5)
                            client.Entity.Class++;
                    }
                }
            }

            #endregion Auto~Promotion

            #region MagicTypeOP~Auto~Skill

            foreach (var info in Database.MagicTypeOP.Skills.Values)
            {
                if (info.Reborn == 0 && info.MyClass == 0 && info.RebornClass == GetClass(client.Entity.Class) && info.Type == Type.AllClassSpells)
                {
                    foreach (var spellid in info.Spells)
                    {
                        if (spellid == 0) continue;
                        if (!StaticSpells.Contains(spellid))
                        {
                            if (!client.Spells.ContainsKey(spellid))
                            {
                                if (Database.SpellTable.SpellInformations.ContainsKey(spellid))
                                {
                                    if (client.Entity.Reborn == 0 && client.Entity.RebornSpell(spellid)) continue;
                                    if (client.Entity.Level >= Database.SpellTable.GetSpell(spellid, 0).NeedLevel)
                                    {
                                        var spell = Npcs.LearnableSpell(spellid);
                                        client.AddSpell(spell);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            #endregion MagicTypeOP~Auto~Skill
        }

        public static List<ushort> StaticSpells = new List<ushort>()
        {
            1040, 3060, 1045, 1046, 1105, 1250, 1260, 1270, 1280, 1290, 1300, 1320, 1350, 1360, 1380, 1385, 1390, 1395, 1400, 1405, 1410, 1415,
            1416, 1417, 1418, 1419, 1420, 1421, 1422, 1423, 3324, 5010, 5020, 5030, 5040, 5050, 7000, 7001, 7002, 7003, 7010, 7020, 7030,
            7040, 11000, 11005, 11190, 13190, 30000
           
        };

        public enum Type : byte
        {
            Delete = 0,
            Downgrade = 2,
            AllClassSpells = 4,
            PureSpell = 5,
            Add = 6,
            AddRebornSpells = 7
        }

        public class Skill
        {
            public byte Reborn, MyClass, RebornClass;
            public Type Type;
            public List<ushort> Spells;
        }

        public static Dictionary<ushort, Skill> Skills = new Dictionary<ushort, Skill>();

        public static void Load()
        {
            string[] baseplusText = System.IO.File.ReadAllLines((Constants.DataHolderPath + "magictypeop.txt"));
            foreach (string line in baseplusText)
            {
                string[] data = line.Split(',');
                var skill = new Skill();
                skill.Reborn = byte.Parse(data[1]);
                skill.MyClass = byte.Parse(data[2]);
                skill.RebornClass = byte.Parse(data[3]);
                skill.Type = (Type)byte.Parse(data[4]);
                skill.Spells = new List<ushort>();
                for (int x = 5; x < data.Length; x++)
                {
                    ushort ID = ushort.Parse(data[x]);
                    if (ID != 0)
                        skill.Spells.Add(ID);
                }
                Skills.Add(ushort.Parse(data[0]), skill);
            }
        }

        public static void RemoveSpell(Client.GameState client, Interfaces.ISkill spell)
        {
            List<ushort> NonRemoveableSkills = new List<ushort>() { 9876, 7001, 7002, 7003 };//Except Riding Skills And Bless Skill!
            byte cls = 0;
            if (client.Entity.Reborn == 1) cls = client.Entity.FirstRebornClass;//Second
            if (client.Entity.Reborn == 2) cls = client.Entity.SecondRebornClass;//Reincarnation

            #region FillSpells

            if (cls != 0)
            {
                foreach (var info in Database.MagicTypeOP.Skills.Values)
                {
                    if (info.MyClass == GetClass(cls) && info.RebornClass == GetClass(client.Entity.Class) && (info.Type == Database.MagicTypeOP.Type.AddRebornSpells || info.Type == Database.MagicTypeOP.Type.Add || info.Type == Type.PureSpell))
                    {
                        foreach (var spellid in info.Spells)
                        {
                            if (spellid == 0) continue;
                            if (!NonRemoveableSkills.Contains(spellid))
                            {
                                NonRemoveableSkills.Add(spellid);
                            }
                        }
                    }
                }
                if (!NonRemoveableSkills.Contains(spell.ID))
                    client.RemoveSpell(spell);
            }

            #endregion FillSpells

            else
            {
                client.RemoveSpell(spell);
            }

        }

        public static void RebornAction(GameState client, Skill info, bool remove = false)
        {
            if (info.Reborn == 1 && info.MyClass == client.Entity.SecondRebornClass && info.RebornClass == GetClass(client.Entity.Class) && (info.Type == Type.AddRebornSpells || info.Type == Type.Add || info.Type == Type.PureSpell || info.Type == Type.Add))
                return;
            switch (info.Type)
            {
                case Type.AllClassSpells:
                    {
                        if (remove)
                        {
                            foreach (var spellid in info.Spells)
                            {
                                if (spellid == 0) continue;
                                if (!StaticSpells.Contains(spellid))
                                {
                                    if (client.Spells.ContainsKey(spellid))
                                    {
                                        var spell = client.Spells[spellid];
                                        RemoveSpell(client, spell);
                                    }
                                }
                            }
                        }
                        else
                        {
                            foreach (var spellid in info.Spells)
                            {
                                if (spellid == 0) continue;
                                if (!StaticSpells.Contains(spellid))
                                {
                                    var spell = Npcs.LearnableSpell(spellid);
                                    client.AddSpell(spell);
                                }
                            }
                        }
                        break;
                    }
                case Type.PureSpell:
                    {
                        if (remove)
                        {
                            foreach (var spellid in info.Spells)
                            {
                                if (spellid == 0) continue;
                                if (client.Spells.ContainsKey(spellid))
                                {
                                    var spell = client.Spells[spellid];
                                    RemoveSpell(client, spell);
                                }
                            }
                        }
                        else
                        {
                            foreach (var spellid in info.Spells)
                            {
                                if (spellid == 0) continue;
                                var spell = Npcs.LearnableSpell(spellid);
                                client.AddSpell(spell);
                            }
                        }
                        break;
                    }
                case Type.AddRebornSpells:
                case Type.Add:
                    {
                        foreach (var spellid in info.Spells)
                        {
                            if (spellid == 0) continue;
                            var spell = Npcs.LearnableSpell(spellid);
                            client.AddSpell(spell);
                        }
                        break;
                    }
                case Type.Delete:
                    {
                        foreach (var spellid in info.Spells)
                        {
                            if (spellid == 0) continue;
                            if (client.Spells.ContainsKey(spellid))
                            {
                                var spell = client.Spells[spellid];
                                RemoveSpell(client, spell);
                            }
                        }
                        break;
                    }
                case Type.Downgrade:
                    {
                        foreach (var spellid in info.Spells)
                        {
                            if (spellid == 0) continue;
                            if (client.Spells.ContainsKey(spellid))
                            {
                                var spell = client.Spells[spellid];
                                if (spell.Level != 0)
                                {
                                    spell.Level = 0;
                                    spell.Experience = 0;
                                    if (spell.ID != (ushort)Game.Enums.SkillIDs.Reflect)
                                        spell.Send(client);
                                }
                            }
                        }
                        break;
                    }
            }
        }

        public static byte GetClass(byte Class)
        {
            if (Class != 0)
            {
                if (Class >= 10 && Class <= 15)
                    Class = 11;
                if (Class >= 20 && Class <= 25)
                    Class = 21;
                if (Class >= 40 && Class <= 45)
                    Class = 41;
                if (Class >= 50 && Class <= 55)
                    Class = 51;
                if (Class >= 60 && Class <= 65)
                    Class = 61;
                if (Class >= 70 && Class <= 75)
                    Class = 71;
                if (Class >= 80 && Class <= 85)
                    Class = 81;
                if (Class >= 130 && Class <= 135)
                    Class = 132;
                if (Class >= 140 && Class <= 145)
                    Class = 142;
                if (Class >= 160 && Class <= 165)
                    Class = 161;
            }
            return Class;
        }

        public static void Reborn(GameState client, byte RebornClass)
        {
            try
            {
                var Class = GetClass(client.Entity.Class);
                var Class1 = GetClass(client.Entity.FirstRebornClass);
                var Class2 = GetClass(client.Entity.SecondRebornClass);

                if (RebornClass % 10 == 1 || RebornClass == 132 || RebornClass == 142)
                {
                    switch (client.Entity.Reborn)
                    {
                        case 0://Non-Reborn
                            {
                                foreach (var info in Skills.Values)
                                {
                                    if (info.Reborn == 1 && info.MyClass == client.Entity.Class && info.RebornClass == RebornClass)
                                        RebornAction(client, info);
                                }
                                break;
                            }
                        case 1://Reborn
                            {
                                foreach (var info in Skills.Values)
                                {
                                    if (info.Reborn == 1 && info.MyClass == client.Entity.FirstRebornClass && info.RebornClass == Class)
                                        RebornAction(client, info);
                                    if (info.Reborn == 2 && info.MyClass == client.Entity.Class && info.RebornClass == RebornClass)
                                        RebornAction(client, info);
                                    else if (info.Reborn == 0 && info.MyClass == Class1 && info.MyClass == Class && info.RebornClass == RebornClass)
                                        RebornAction(client, info);
                                }
                                break;
                            }
                        case 2://Reincarnation
                            {
                                foreach (var spellid in StaticSpells)
                                {
                                    if (client.Spells.ContainsKey(spellid))
                                    {
                                        var spell = client.Spells[spellid];
                                        client.RemoveSpell(spell);
                                    }
                                }
                                foreach (var info in Skills.Values)
                                {
                                    if (info.Reborn == 1 && info.MyClass == client.Entity.SecondRebornClass && info.RebornClass == Class)
                                        RebornAction(client, info);
                                    if (info.Reborn == 2 && info.MyClass == client.Entity.Class && info.RebornClass == RebornClass)
                                        RebornAction(client, info);
                                    if (info.Reborn == 0 && info.MyClass == Class2 && info.MyClass == Class && info.RebornClass == RebornClass)
                                        RebornAction(client, info);
                                    if (info.Reborn == 0 && info.MyClass == Class1 && info.MyClass == Class2 && info.MyClass == Class2 && info.MyClass != RebornClass)
                                        RebornAction(client, info, true);
                                    if (info.Reborn == 0 && info.MyClass == 0 && info.RebornClass == Class1)
                                        RebornAction(client, info, true);
                                    if (info.Reborn == 0 && info.MyClass == 0 && info.RebornClass == RebornClass)
                                        RebornAction(client, info);
                                }
                                break;
                            }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            foreach (var spell in client.Spells.Values)
                if (spell.ID != 3060)
                    spell.Send(client);
        }
    }
}