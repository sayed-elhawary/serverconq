// * Created by CptSky
// * Copyright © 2011
// * COPS v6 Emulator - Project

using System;
using CO2_CORE_DLL.IO;
using KhaledMohamed.Game;
using KhaledMohamed.Network.GamePackets;
using KhaledMohamed;
using KhaledMohamed.Database;
using KhaledMohamed.Game.Attacking;
using KhaledMohamed.Game.ConquerStructures;
using System.Collections.Generic;

namespace KhaledMohamed
{
    public partial class MyMath
    {
        // ============================================================
        // GetDamageEntity2Entity — Melee / Ranged / Magic (AtkType)
        // ============================================================
        public static Int32 GetDamageEntity2Entity(Entity Attacker, Entity Target, uint AtkType, ref Attack Packet, bool isburntforst = false)//melee
        {
            Double Damage = 0;

            Double Reborn = 1.00;
            if (Target.Reborn == 1)
                Reborn -= 0.30; //30%
            else if (Target.Reborn >= 2)
                Reborn -= 0.50; //50%

            Double Dodge = 1.00;
            Dodge -= (Double)Target.Dodge / 1000;
            Dodge += (Double)Target.Weight / 100;

            switch (AtkType)
            {
                case Attack.Melee:
                    {
                        if (!Attacker.Transformed)
                            Damage += MyMath.Generate(Attacker.MinAttack, Attacker.MaxAttack);
                        else
                            Damage = MyMath.Generate(Attacker.TransformationMinAttack, Attacker.TransformationMaxAttack);
                        KhaledMohamed.Game.Attacking.Calculate.Refinary(Attacker, Target, ref Damage, ref Packet, false, isburntforst);


                        Damage = Attacker.AdjustAttackEntity((int)Damage);

                        if (!Attacker.Transformed)
                            Damage -= Target.AdjustDefense(Target.Defence);
                        else
                            Damage -= Target.AdjustDefense(Target.TransformationDefence);

                        var bonus = Attacker.Gems[GemTypes.Dragon];
                        if (bonus > 0)
                            Damage += MathHelper.MulDiv((int)Damage, bonus, 100);

                        break;
                    }
                case Attack.Magic:
                    {


                        Damage = Attacker.MagicAttack;
                        KhaledMohamed.Game.Attacking.Calculate.Refinary(Attacker, Target, ref Damage, ref Packet, true);

                        Damage -= Target.MagicDefence;
                        Damage -= Target.Block;

                        var effect = Attacker.Gems[GemTypes.Phoenix];
                        Damage += Damage * effect / 100;
                        if (effect >= 180)
                            Damage += Damage / 20;

                        break;
                    }
                case Attack.Ranged:
                    {
                        Damage = MyMath.Generate(Attacker.MinAttack, Attacker.MaxAttack);
                        KhaledMohamed.Game.Attacking.Calculate.Refinary(Attacker, Target, ref Damage, ref Packet, false);

                        var bonus = Attacker.Gems[GemTypes.Dragon];
                        if (bonus > 0)
                            Damage += MathHelper.MulDiv((int)Damage, bonus, 100);

                        Damage = Attacker.AdjustAttackEntity((int)Damage);

                        Damage -= Target.AdjustBowDefense(Target.Defence);
                        Damage *= Dodge;
                        break;
                    }
            }

            if (AtkType != Attack.Magic)
            {
                if (Attacker.Gems[GemTypes.Dragon] >= 210)
                    Damage += Damage * 50 / 100;
            }

            Damage *= Reborn;
            Damage *= Target.ItemBless;
            double torist = (double)(Target.Gems[GemTypes.Tortoise] / 100d);
            torist = (double)(1 - torist);
            torist = Math.Max(torist, 0.6);
            Damage *= torist;

            Double BattlePower = Attacker.BattlePower - Target.BattlePower;
            BattlePower = Math.Pow(2, BattlePower / 8.0);
            BattlePower = Math.Min(BattlePower, 35.0);

            Damage += Attacker.getFan(AtkType == Attack.Magic);
            if (Target.EntityFlag == EntityFlag.Entity)
                Damage -= Target.getTower(AtkType == Attack.Magic);
            if (Damage < 1)
                Damage = 1;



            if (Attacker.EntityFlag == EntityFlag.Entity)
            {
                if (Attacker.Owner.BlessTime > 0 && MyMath.Success(1))
                {
                    Damage *= 2;
                    _String str = new _String(true);
                    str.UID = Attacker.UID;
                    str.TextsCount = 1;
                    str.Type = _String.Effect;
                    str.Texts.Add("LuckyGuy");
                    Attacker.Owner.SendScreen(str, true);
                }
            }
            if (Target.EntityFlag == EntityFlag.Entity)
            {
                if (Target.Owner.BlessTime > 0 && MyMath.Success(1))
                {
                    Damage = 1;
                    _String str = new _String(true);
                    str.UID = Target.UID;
                    str.TextsCount = 1;
                    str.Type = _String.Effect;
                    str.Texts.Add("LuckyGuy");
                    Target.Owner.SendScreen(str, true);
                }
            }

            // ✅ ملاحظة: ApplyNobilityDamage اتنقلت لـ Calculate.cs
            // عشان تتطبق بعد BattlePower + GetRequiredHitCount

            return (Int32)Math.Round(Damage, 0);
        }

        // ============================================================
        // GetDamageEntity2Entity — Spells (MagicType)
        // ============================================================
        public static Int32 GetDamageEntity2Entity(Entity Attacker, Entity Target, ushort MagicType, Byte MagicLevel, ref Attack Packet)
        {
            var Info = SpellTable.GetSpell(MagicType, MagicLevel);


            Double Damage = 0;

            Double Reborn = 1.00;
            if (Target.Reborn == 1)
                Reborn -= 0.30; //30%
            else if (Target.Reborn >= 2)
                Reborn -= 0.50; //50%

            Double Dodge = 1.00;
            Dodge -= (Double)Target.Dodge / 1000;
            Dodge += (Double)Target.Weight / 100;

            List<ushort> spells = new List<ushort>()
            {
                11190,
                11070,
                11030,
                1115,
                6010,
                10315
            };
            bool magic = false;
            if ((spells.Contains(Info.ID) || (Info.WeaponSubtype.Count > 0)) && !Info.WeaponSubtype.Contains(500) && !Info.WeaponSubtype.Contains(613) && !Attacker.IsChaser1())
            {
                Damage = MyMath.Generate(Attacker.MinAttack, Attacker.MaxAttack);
                KhaledMohamed.Game.Attacking.Calculate.Refinary(Attacker, Target, ref Damage, ref Packet, false);
                double bonus = Attacker.Gems[GemTypes.Dragon];
                if (bonus > 0)
                    Damage += MathHelper.MulDiv((int)Damage, (int)bonus, 100);
                Damage = Attacker.AdjustAttack((int)Damage);

                if (Info.Power > 30000 && MagicType != 12570 && MagicType != 6000 && MagicType != 12980 && MagicType != 12990 && MagicType != 13000 && MagicType != 12670)
                    Damage *= (Double)(Info.Power - 30000) / 145;
                else if (MagicType != 12570 && MagicType != 6000 && MagicType != 12980 && MagicType != 12990 && MagicType != 13000 && MagicType != 12670)
                    Damage += Info.Power;

                Damage -= Target.AdjustDefense(Target.Defence);

                if (Attacker.Gems[GemTypes.Dragon] >= 210)
                    Damage += Damage * 50 / 100;

            }
            else if (Info.WeaponSubtype.Contains(500) || Info.WeaponSubtype.Contains(613) || Attacker.IsChaser1())
            {
                Damage = MyMath.Generate(Attacker.MinAttack, Attacker.MaxAttack);
                KhaledMohamed.Game.Attacking.Calculate.Refinary(Attacker, Target, ref Damage, ref Packet, false);

                if (Info.Power > 30000 && MagicType != 12570 && MagicType != 6000 && MagicType != 12980 && MagicType != 12990 && MagicType != 13000 && MagicType != 12670)
                    Damage *= (Double)(Info.Power - 30000) / 100;
                else if (MagicType != 12570 && MagicType != 6000 && MagicType != 12980 && MagicType != 12990 && MagicType != 13000 && MagicType != 12670)
                    Damage += Info.Power;

                Damage *= Dodge;
                Damage *= 0.10;

                Damage = Attacker.AdjustAttack((int)Damage);
                var bonus = Attacker.Gems[GemTypes.Dragon];
                if (bonus > 0)
                    Damage += MathHelper.MulDiv((int)Damage, bonus, 100);

                if (Attacker.Gems[GemTypes.Dragon] >= 210)
                    Damage += Damage * 50 / 100;
            }
            else
            {
                magic = true;
                Damage = Attacker.MagicAttack;
                KhaledMohamed.Game.Attacking.Calculate.Refinary(Attacker, Target, ref Damage, ref Packet, true);

                var effect = Attacker.Gems[GemTypes.Phoenix];
                Damage += Damage * effect / 100;

                if (Info.Power > 30000 && MagicType != 12570 && MagicType != 6000 && MagicType != 12980 && MagicType != 12990 && MagicType != 13000 && MagicType != 12670)
                    Damage *= (Double)(Info.Power - 30000) / 100;
                else if (MagicType != 12570 && MagicType != 6000 && MagicType != 12980 && MagicType != 12990 && MagicType != 13000 && MagicType != 12670)
                    Damage += Info.Power;

                Damage -= Target.MagicDefence;
                Damage -= Target.Block;
                Damage *= 0.65;

                if (effect >= 180)
                    Damage += Damage / 20;
            }

            Damage *= Reborn;
            Damage *= Target.ItemBless;
            double torist = (double)(Target.Gems[GemTypes.Tortoise] / 100d);
            torist = (double)(1 - torist);
            torist = Math.Max(torist, 0.5);
            Damage *= torist;

            Double BattlePower = Attacker.BattlePower - Target.BattlePower;
            BattlePower = Math.Pow(2, BattlePower / 12.0);
            BattlePower = Math.Min(BattlePower, 100.0);

            Damage += Attacker.getFan(magic);
            if (Target.EntityFlag == EntityFlag.Entity)
                Damage -= Target.getTower(magic);
            if (Damage < 1)
                Damage = 1;



            if (Attacker.EntityFlag == EntityFlag.Entity)
            {
                if (Attacker.Owner.BlessTime > 0 && MyMath.Success(1))
                {
                    Damage *= 2;
                    _String str = new _String(true);
                    str.UID = Attacker.UID;
                    str.TextsCount = 1;
                    str.Type = _String.Effect;
                    str.Texts.Add("LuckyGuy");
                    Attacker.Owner.SendScreen(str, true);
                }
            }
            if (Target.EntityFlag == EntityFlag.Entity)
            {
                if (Target.Owner.BlessTime > 0 && MyMath.Success(1))
                {
                    Damage = 1;
                    _String str = new _String(true);
                    str.UID = Target.UID;
                    str.TextsCount = 1;
                    str.Type = _String.Effect;
                    str.Texts.Add("LuckyGuy");
                    Target.Owner.SendScreen(str, true);
                }
            }

            // ✅ ملاحظة: ApplyNobilityDamage اتنقلت لـ Calculate.cs
            // عشان تتطبق بعد BattlePower + GetRequiredHitCount

            return (Int32)Math.Round(Damage, 0);
        }
    }
}