using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using KhaledMohamed.Network.GamePackets;

namespace KhaledMohamed.Database
{
    public class PerfectionTable
    {
        public static void AddPerfection(ConquerItem item)
        {
            using (var cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("perfection").Where("ItemUID", item.UID))
            using (var reader = cmd.CreateReader())
            {
                if (reader.Read())
                {
                    using (var cmd1 = new MySqlCommand(MySqlCommandType.UPDATE))
                        cmd1.Select("perfection")
                            .Set("PerfectionLevel", item.PerfectionLevel).Set("PerfectionOwnerUID", item.PerfectionOwnerUID)
                            .Set("PerfectionProgress", item.PerfectionProgress).Set("PerfectionOwnerName", item.PerfectionOwnerName)
                            .Set("Signature", item.Signature).Where("ItemUID", item.UID)
                            .Execute();
                }
                else
                {
                    using (var cmd2 = new MySqlCommand(MySqlCommandType.INSERT))
                        cmd2.Insert("perfection").Insert("ItemUID", item.UID)
                            .Insert("PerfectionLevel", item.PerfectionLevel).Insert("PerfectionOwnerUID", item.PerfectionOwnerUID)
                            .Insert("PerfectionProgress", item.PerfectionProgress).Insert("PerfectionOwnerName", item.PerfectionOwnerName)
                            .Insert("Signature", item.Signature)
                            .Execute();
                }
            }

        }
        public class PerfectionPower
        {
            public class PeStats
            {
                public int Level;
                public int PAttack;
                public int PDefense;
                public int MAttack;
                public int MDefense;
                public int ToxinEraserLevel;
                public int StrikeLockLevel;
                public int LuckyStrike;
                public int CalmWind;
                public int DrainingTouch;
                public int BloodSpawn;
                public int LightOfStamina;
                public int ShiledBreak;
                public int KillingFlash;
                public int MirrorOfSin;
                public int DivineGuard;
                public int CoreStrike;
                public int InvisableArrow;
                public int FreeSoul;
                public int StraightLife;
                public int AbsoluteLuck;
            }
            public static Dictionary<int, PeStats> Stats = new Dictionary<int, PeStats>();
        }
        #region ItemRefineAttribute

        public static Dictionary<ushort, ItemRefineAttribute> AttributeList = new Dictionary<ushort, ItemRefineAttribute>();

        public class ItemRefineAttribute
        {
            public ushort ID;
            public Game.Enums.PerfectionEffect Type;
            public byte Level;
            public uint dwParam;
            public uint dwParam2;
            public ushort Chance;
        }

        public static void LoadItemRefineAttribute()
        {
            if (File.Exists(Constants.DataHolderPath + "item_refine_attr.txt"))
            {
                string[] Lines = File.ReadAllLines((Constants.DataHolderPath + "item_refine_attr.txt"));
                foreach (var line in Lines)
                {
                    var spilitline = line.Split(new string[] { "@@", " " }, StringSplitOptions.RemoveEmptyEntries);
                    ItemRefineAttribute iru = new ItemRefineAttribute();
                    iru.ID = Convert.ToUInt16(spilitline[0]);
                    iru.Type = (Game.Enums.PerfectionEffect)Convert.ToByte(spilitline[1]);
                    iru.Level = Convert.ToByte(spilitline[2]);
                    iru.dwParam = Convert.ToUInt16(spilitline[3]);
                    iru.dwParam2 = Convert.ToUInt16(spilitline[4]);
                    iru.Chance = Convert.ToUInt16(spilitline[5]);
                    AttributeList.Add(iru.ID, iru);
                }
            }
        }

        #endregion ItemRefineAttribute
        #region ItemRefineEffectEX

        public static Dictionary<uint, EffectEX> EffectsEX = new Dictionary<uint, EffectEX>();

        public class EffectEX
        {
            public uint ID;
            public uint ItemID;
            public uint StarReq;
            public uint AttributeNum;
            public uint Value;
        }

        public static void LoadItemRefineEffectEX()
        {
            if (File.Exists(Constants.DataHolderPath + "item_refine_effect_ex.txt"))
            {
                string[] Lines = File.ReadAllLines((Constants.DataHolderPath + "item_refine_effect_ex.txt"));
                foreach (var line in Lines)
                {
                    var spilitline = line.Split(new string[] { "@@", " " }, StringSplitOptions.RemoveEmptyEntries);
                    EffectEX iru = new EffectEX();
                    iru.ID = Convert.ToUInt16(spilitline[0]);
                    iru.ItemID = Convert.ToUInt32(spilitline[1]);
                    iru.StarReq = Convert.ToUInt32(spilitline[2]);
                    iru.AttributeNum = Convert.ToUInt32(spilitline[3]);
                    iru.Value = Convert.ToUInt32(spilitline[4]);
                    EffectsEX.Add(iru.ID, iru);
                }
            }
        }

        public static void GetStats(Client.GameState client)
        {
            foreach (var val in Database.PerfectionTable.EffectsEX.Values)
            {
                if (client.Equipment.IsWearingItemID(val.ItemID))
                {
                    if (client.Equipment.TotalStars >= val.StarReq)
                    {
                        if (val.AttributeNum == 18)
                        {
                            client.Entity.BaseMinAttack += val.Value;
                            client.Entity.BaseMaxAttack += val.Value;
                        }
                        if (val.AttributeNum == 19)
                        {
                            client.Entity.BaseDefence += (ushort)val.Value;
                        }
                        if (val.AttributeNum == 22)
                        {
                            client.Entity.ItemHP += val.Value;
                        }
                    }
                }
            }
        }

        #endregion ItemRefineEffectEX
        #region ItemRefineEffect

        public static Dictionary<ushort, Effect> Effects = new Dictionary<ushort, Effect>();

        public class Effect
        {
            public ushort Stars;
            public uint PAttack;
            public uint MAttack;
            public uint PDefense;
            public uint MDefense;
            public List<uint> Effects;
        }

        public static void LoadItemRefineEffect()
        {
            if (File.Exists(Constants.DataHolderPath + "item_refine_effect.txt"))
            {
                string[] Lines = File.ReadAllLines((Constants.DataHolderPath + "item_refine_effect.txt"));
                foreach (var line in Lines)
                {
                    var spilitline = line.Split(new string[] { "@@", " " }, StringSplitOptions.RemoveEmptyEntries);
                    Effect iru = new Effect();
                    iru.Stars = Convert.ToUInt16(spilitline[0]);
                    iru.PAttack = Convert.ToUInt32(spilitline[1]);
                    iru.MAttack = Convert.ToUInt32(spilitline[2]);
                    iru.PDefense = Convert.ToUInt32(spilitline[3]);
                    iru.MDefense = Convert.ToUInt32(spilitline[4]);
                    iru.Effects = new List<uint>();
                    for (int x = 5; x < spilitline.Length; x++)
                    {
                        uint effect = uint.Parse(spilitline[x]);
                        if (effect != 0)
                            iru.Effects.Add(effect);
                    }
                    Effects.Add(iru.Stars, iru);
                }
            }
        }

        #endregion ItemRefineEffect
    }
}
