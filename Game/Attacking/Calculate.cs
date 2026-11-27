using System;
using KhaledMohamed.Network.GamePackets;
using System.Runtime.InteropServices;
using KhaledMohamed.Interfaces;
using KhaledMohamed.Game.ConquerStructures;
using System.Collections.Generic;
using KhaledMohamed;

namespace KhaledMohamed.Game.Attacking
{
    public class Calculate
    {
        public static uint Percent(Entity attacked, float percent)
        {
            return (uint)(attacked.Hitpoints * percent);
        }
        public static uint Percent(SobNpcSpawn attacked, float percent)
        {
            return (uint)(attacked.Hitpoints * percent);
        }
        public static uint Percent(int target, float percent)
        {
            return (uint)(target * percent);
        }
        public static bool RateStatus(byte value)
        {
            return (Kernel.Random.Next() % 100) < value;
        }
        public static bool GetRefinery()
        {
            return RateStatus(30);
        }
        public static ulong CalculateExpBonus(ushort Level, ushort MonsterLevel, ulong Experience)
        {
            int leveldiff = (2 + Level - MonsterLevel);
            if (leveldiff < -5)
                Experience = (ulong)(Experience * 1.3);
            else if (leveldiff < -1)
                Experience = (ulong)(Experience * 1.2);
            else if (leveldiff == 4)
                Experience = (ulong)(Experience * 0.8);
            else if (leveldiff == 5)
                Experience = (ulong)(Experience * 0.3);
            else if (leveldiff > 5)
                Experience = (ulong)(Experience * 0.1);
            return Experience;
        }

        internal static uint CalculateBossDamage(Entity attacker, Entity attacked, ushort SpellID)
        {
            int Damage = 0;
            Damage = MyMath.GetDamageMonster2Entity(attacker, attacked, SpellID, 0);
            Attack a = new Attack(true);
            CheckDamage(attacker, attacked, ref Damage, ref a, true);
            return (uint)Damage;
        }

        internal static uint Magic(Entity attacker, Entity attacked, Database.SpellInformation spell, ref Attack attack, byte p = 0)
        {
            int Damage = 0;
            if (attacked.EntityFlag == EntityFlag.Monster)
                Damage = MyMath.GetDamageEntity2Monster(attacker, attacked, spell.ID, spell.Level, ref attack);
            else
                Damage = MyMath.GetDamageEntity2Entity(attacker, attacked, spell.ID, spell.Level, ref attack);
            CheckDamage(attacker, attacked, ref Damage, ref attack, true);
            return (uint)Damage;
        }

        internal static uint Melee(Entity attacker, SobNpcSpawn attackedSobNpc, ref Attack attack)
        {
            return (uint)MyMath.GetDamageEntity2Environment(attacker, attackedSobNpc, (byte)Attack.Melee, ref attack);
        }

        internal static uint Melee(Entity attacker, Entity attacked, Database.SpellInformation spell, ref Attack attack, byte p = 0)
        {
            int Damage = 0;
            if (attacked.EntityFlag == EntityFlag.Monster)
                Damage = MyMath.GetDamageEntity2Monster(attacker, attacked, spell.ID, spell.Level, ref attack);
            else
                Damage = MyMath.GetDamageEntity2Entity(attacker, attacked, spell.ID, spell.Level, ref attack);
            CheckDamage(attacker, attacked, ref Damage, ref attack, false);
            return (uint)Damage;
        }

        internal static uint MonsterDamage(Entity attacker, Entity attacked, ref Attack attack, bool p)
        {
            int Damage = 0;
            Damage = MyMath.GetDamageMonster2Entity(attacker, attacked, !p ? Attack.Melee : Attack.Magic);
            Attack a = new Attack(true);
            CheckDamage(attacker, attacked, ref Damage, ref a, p);
            return (uint)Damage;
        }

        internal static uint MonsterDamage(Entity attacker, Entity attacked, ushort spellid)
        {
            int Damage = 0;
            Damage = MyMath.GetDamageMonster2Entity(attacker, attacked, spellid, 0);
            Attack a = new Attack(true);
            CheckDamage(attacker, attacked, ref Damage, ref a, false);
            return (uint)Damage;
        }

        internal static uint Ranged(Entity attacker, Entity attacked, ref Attack attack, byte p = 0)
        {
            int Damage = 0;
            if (attacked.EntityFlag == EntityFlag.Monster)
                Damage = MyMath.GetDamageEntity2Monster(attacker, attacked, Attack.Ranged, ref attack);
            else
                Damage = MyMath.GetDamageEntity2Entity(attacker, attacked, Attack.Ranged, ref attack);
            CheckDamage(attacker, attacked, ref Damage, ref attack, false);
            return (uint)Damage;
        }

        internal static uint Melee(Entity attacker, Entity attacked, ref Attack attack, byte p = 0)
        {
            int Damage = 0;
            if (attacked.EntityFlag == EntityFlag.Monster)
                Damage = MyMath.GetDamageEntity2Monster(attacker, attacked, Attack.Melee, ref attack);
            else
                Damage = MyMath.GetDamageEntity2Entity(attacker, attacked, Attack.Melee, ref attack);
            CheckDamage(attacker, attacked, ref Damage, ref attack, false);
            return (uint)Damage;
        }
        internal static uint MeleeBurntforst(Entity attacker, Entity attacked, ref Attack attack, byte p = 0)
        {
            int Damage = 0;
            if (attacker.EntityFlag == EntityFlag.Monster)
                if (attacker.MapID == 5542)
                    return 1;
            if (attacked.EntityFlag == EntityFlag.Monster)
                Damage = MyMath.GetDamageEntity2Monster(attacker, attacked, Attack.Melee, ref attack);
            else
                Damage = MyMath.GetDamageEntity2Entity(attacker, attacked, Attack.Melee, ref attack, true);
            CheckDamage(attacker, attacked, ref Damage, ref attack, false);
            return (uint)Damage;
        }
        internal static uint Magic(Entity attacker, Entity attacked, ref Attack attack, byte p = 0)
        {
            int Damage = 0;
            if (attacked.EntityFlag == EntityFlag.Monster)
                Damage = MyMath.GetDamageEntity2Monster(attacker, attacked, Attack.Magic, ref attack);
            else
                Damage = MyMath.GetDamageEntity2Entity(attacker, attacked, Attack.Magic, ref attack);
            CheckDamage(attacker, attacked, ref Damage, ref attack, false);
            return (uint)Damage;
        }

        internal static uint Ranged(Entity attacker, SobNpcSpawn attackedsob, ref Attack attack)
        {
            return (uint)MyMath.GetDamageEntity2Environment(attacker, attackedsob, Attack.Ranged, ref attack) / 24;
        }

        internal static uint Magic(Entity attacker, SobNpcSpawn attackedsob, Database.SpellInformation spell, ref Attack attack)
        {
            return (uint)MyMath.GetDamageEntity2Environment(attacker, attackedsob, spell.ID, spell.Level, ref attack);
        }

        internal static uint Ranged(Entity attacker, Entity attacked, Database.SpellInformation spell, ref Attack attack, byte p = 0)
        {
            int Damage = 0;
            if (attacked.EntityFlag == EntityFlag.Monster)
                Damage = MyMath.GetDamageEntity2Monster(attacker, attacked, spell.ID, spell.Level, ref attack);
            else
                Damage = MyMath.GetDamageEntity2Entity(attacker, attacked, spell.ID, spell.Level, ref attack);
            CheckDamage(attacker, attacked, ref Damage, ref attack, false);
            return (uint)Damage;
        }
        public static int CalculateSkillCStrike(Entity AttackerClient, Entity AttackedClient, int damage)
        {
            if (AttackerClient.SkillCStrike == AttackedClient.Immunity)
                return damage;
            if (AttackerClient.SkillCStrike > AttackedClient.Immunity)
            {
                int Power = (int)(AttackerClient.SkillCStrike - AttackedClient.Immunity);
                damage = (int)((double)damage * 1.100);
            }
            return damage;
        }
        public static int CalculateCriticalStrike(Entity AttackerClient, Entity AttackedClient, int damage)
        {
            if (AttackerClient.CriticalStrike == AttackedClient.Immunity)
                return damage;
            if (AttackerClient.CriticalStrike > AttackedClient.Immunity)
                damage = (int)((double)damage * 1.100);
            return damage;
        }
        public static int CalculateBreaktrough(Entity AttackerClient, Entity AttackedClient, int damage)
        {
            if ((AttackerClient.Breaktrough == AttackedClient.Counteraction) || AttackerClient.Class >= 130 && AttackerClient.Class <= 135)
                return damage;
            if (AttackerClient.Breaktrough > AttackedClient.Counteraction)
            {
                int Power = (int)(AttackerClient.Breaktrough - AttackedClient.Counteraction);
                damage = (int)((double)damage * 1.300);
            }
            return damage;
        }
        private static void AutoRespone(Entity attacker, Entity attacked, ref int Damage)
        {
            try
            {
                if (attacker.EntityFlag == EntityFlag.Entity)
                {
                    if (attacker.Owner.Spells.ContainsKey(11120))
                    {
                        var s = attacker.Owner.Spells[11120];
                        var spell = Database.SpellTable.SpellInformations[s.ID][s.Level];
                        if (spell != null)
                        {
                            if (Kernel.Rate(spell.Percent))
                            {
                                var ent = attacked as Entity;
                                if (!ent.IsBlackSpotted)
                                {
                                    ent.IsBlackSpotted = true;
                                    ent.BlackSpotStamp = Time32.Now;
                                    ent.BlackSpotStepSecs = spell.Duration;
                                    Kernel.BlackSpoted.TryAdd(ent.UID, ent);
                                    BlackSpotPacket bsp = new BlackSpotPacket();
                                    foreach (var h in Program.GamePool)
                                        h.Send(bsp.ToArray(true, ent.UID));
                                }
                            }
                        }
                    }
                }
                if (attacked.EntityFlag == EntityFlag.Entity)
                {
                    if (attacked.Owner.Spells.ContainsKey(11130) && attacked.Owner.Entity.IsEagleEyeShooted)
                    {
                        var s = attacked.Owner.Spells[11130];
                        var spell = Database.SpellTable.SpellInformations[s.ID][s.Level];
                        if (spell != null)
                        {
                            if (Kernel.Rate(spell.Percent))
                            {
                                attacked.Owner.Entity.IsEagleEyeShooted = false;
                                SpellUse ssuse = new SpellUse(true);
                                ssuse.Attacker = attacked.UID;
                                ssuse.SpellID = spell.ID;
                                ssuse.SpellLevel = spell.Level;
                                ssuse.AddTarget(attacked.Owner.Entity, new SpellUse.DamageClass().Damage = 11030, null);
                                if (attacked.EntityFlag == EntityFlag.Entity)
                                    attacked.Owner.SendScreen(ssuse, true);
                            }
                        }
                    }
                    if (attacked.CounterKillSwitch && Kernel.Rate(30) && !attacker.ContainsFlag((ulong)Update.Flags.Fly) && Time32.Now > attacked.CounterKillStamp.AddSeconds(15))
                    {
                        attacked.CounterKillStamp = Time32.Now;
                        Network.GamePackets.Attack attack = new KhaledMohamed.Network.GamePackets.Attack(true);
                        attack.Effect1 = Attack.AttackEffects1.None;
                        uint damage = Melee(attacked, attacker, ref attack);
                        damage = damage / 3;
                        attack.Attacked = attacker.UID;
                        attack.Attacker = attacked.UID;
                        attack.AttackType = Network.GamePackets.Attack.Scapegoat;
                        attack.Damage = 0;
                        attack.ResponseDamage = damage;
                        attack.X = attacked.X;
                        attack.Y = attacked.Y;
                        if (attacker.Hitpoints <= damage)
                        {
                            if (attacker.EntityFlag == EntityFlag.Entity)
                            {
                                attacked.Owner.UpdateQualifier(damage);
                                attacker.Owner.SendScreen(attack, true);
                                attacked.AttackPacket = null;
                            }
                            else
                                attacker.MonsterInfo.SendScreen(attack);
                            attacker.Die(attacked);
                        }
                        else
                        {
                            attacker.Hitpoints -= damage;
                            if (attacker.EntityFlag == EntityFlag.Entity)
                            {
                                attacked.Owner.UpdateQualifier(attacker.Hitpoints);
                                attacker.Owner.SendScreen(attack, true);
                            }
                            else
                                attacker.MonsterInfo.SendScreen(attack);
                        }
                        Damage = 0;
                    }
                    else if (attacked.Owner.Spells.ContainsKey(3060) && Kernel.Rate(15))
                    {
                        uint damage = (uint)(Damage / 10);
                        if (damage <= 0) damage = 1;
                        if (damage > 10000) damage = 10000;
                        Network.GamePackets.Attack attack = new KhaledMohamed.Network.GamePackets.Attack(true);
                        attack.Attacked = attacker.UID;
                        attack.Attacker = attacked.UID;
                        attack.AttackType = Network.GamePackets.Attack.Reflect;
                        attack.Damage = damage;
                        attack.ResponseDamage = damage;
                        attack.X = attacked.X;
                        attack.Y = attacked.Y;
                        if (attacker.Hitpoints <= damage)
                        {
                            if (attacker.EntityFlag == EntityFlag.Entity)
                            {
                                attacked.Owner.UpdateQualifier(damage);
                                attacker.Owner.SendScreen(attack, true);
                                attacked.AttackPacket = null;
                            }
                            else
                                attacker.MonsterInfo.SendScreen(attack);
                            attacker.Die(attacked);
                        }
                        else
                        {
                            attacker.Hitpoints -= damage;
                            if (attacker.EntityFlag == EntityFlag.Entity)
                            {
                                attacked.Owner.UpdateQualifier(damage);
                                attacker.Owner.SendScreen(attack, true);
                            }
                            else
                                attacker.MonsterInfo.SendScreen(attack);
                        }
                        Damage = 0;
                    }
                }
            }
            catch (Exception e) { Program.SaveException(e); }
        }
        private static bool IsWaterTaoist(Entity entity)
        {
            return entity != null && entity.Class >= 130 && entity.Class <= 135;
        }

        private static bool IsWarriorClass(Entity entity)
        {
            return entity != null && entity.Class >= 20 && entity.Class <= 25;
        }

        // الووتر والووريور مستثنيين من تعديل King <-> Prince (بيفضلوا على القاعدة القديمة)
        private static bool IsKingPrinceExempt(Entity attacker, Entity attacked)
        {
            return IsWaterTaoist(attacker) || IsWaterTaoist(attacked)
                || IsWarriorClass(attacker) || IsWarriorClass(attacked);
        }

        private static int GetNobilityOrder(ConquerStructures.NobilityRank rank)
        {
            switch (rank)
            {
                case ConquerStructures.NobilityRank.King: return 0;
                case ConquerStructures.NobilityRank.Prince: return 1;
                case ConquerStructures.NobilityRank.Duke: return 2;
                case ConquerStructures.NobilityRank.Earl: return 3;
                case ConquerStructures.NobilityRank.Baron: return 4;
                case ConquerStructures.NobilityRank.Knight: return 5;
                case ConquerStructures.NobilityRank.Serf: return 6;
                default: return -1;
            }
        }

        private static ConquerStructures.NobilityRank GetRankFromBoard(Entity entity)
        {
            if (entity == null) return ConquerStructures.NobilityRank.Serf;

            try
            {
                ConquerStructures.NobilityInformation info;
                if (ConquerStructures.Nobility.Board.TryGetValue(entity.UID, out info) && info != null)
                {
                    if (info.Rank != ConquerStructures.NobilityRank.Serf)
                        return info.Rank;
                }
            }
            catch { }

            return entity.NobilityRank;
        }

        private static bool HasStigma(Entity entity)
        {
            if (entity == null) return false;
            try
            {
                return entity.ContainsFlag(Network.GamePackets.Update.Flags.Stigma);
            }
            catch
            {
                return false;
            }
        }

        private static bool IsNobilityMatchup(Entity attacker, Entity attacked)
        {
            if (attacker == null || attacked == null) return false;
            var aRank = GetRankFromBoard(attacker);
            var dRank = GetRankFromBoard(attacked);
            int aOrder = GetNobilityOrder(aRank);
            int dOrder = GetNobilityOrder(dRank);
            if (aOrder < 0 || dOrder < 0) return false;

            if (aOrder < dOrder) return true;

            if (aRank == ConquerStructures.NobilityRank.Prince &&
                dRank == ConquerStructures.NobilityRank.King)
                return true;

            return false;
        }

        private static int GetRequiredHitCount(Entity attacker, Entity attacked)
        {
            if (IsWaterTaoist(attacked)) return 3;
            if (IsWaterTaoist(attacker)) return 5;

            if (IsNobilityMatchup(attacker, attacked))
                return 0;

            int attackerRank = GetNobilityOrder(GetRankFromBoard(attacker));
            int attackedRank = GetNobilityOrder(GetRankFromBoard(attacked));

            if (attackerRank < 0 || attackedRank < 0)
                return 0;

            if (attackerRank >= attackedRank)
                return 2 + (attackerRank - attackedRank);

            return Math.Max(1, 2 - (attackedRank - attackerRank));
        }

        // ============================================================
        // الرنك يحدد نسبة الضربة الأساسية وعدد الضربات.
        // بعد ذلك تضرب النسبة في عوامل HP وAttack وGear BP وStigma.
        // استثناء الموت الفوري الصريح: King مع Stigma ضد Prince بدون Stigma.
        // ============================================================

        // عدد الضربات المطلوبة للقتل (النسبة من MaxHP، متقربة لفوق عشان تضمن القتل)
        private const double Hits2 = 0.518; // ≈ 29500 على دم 56944 (كان 0.50 = 28472)
        private const double Hits3 = 0.34;
        private const double Hits4 = 0.26;
        // King بيضرب Prince: 90% من MaxHP البرنس في الضربة (يموت بس لو King معاه Stigma والبرنس لأ)
        private const double KingVsPrinceHit = 0.90;
        // Prince بيضرب King: 3 ضربات (0.36 × 3 = 1.08) — لو البرنس معاه Stigma والكينج لأ → Hits2
        private const double PrinceVsKingHit = 0.36;
        // النسبة الأساسية للرتب التانية
        private static readonly double[] HighHitsLowBase = new double[] { 0, 0.90, 1.00, 1.00, 1.00, 1.00 };
        private static readonly double[] LowHitsHighBase = new double[] { 0, 0.33, 0.20, 0.15, 0.10, 0.10 };

        // ===== معاملات نظام الضرر الجديد =====
        // HP: فرق دم الضارب والهدف يؤثر بحد أقصى +/- 20%.
        private const double HPWeight = 0.20;
        private const double MaxHPEffect = 0.20;

        // Attack: مقارنة متوسط الضربة الفيزيائية مع الماجيك (الأعلى منهما).
        private const double AttackWeight = 1.00;
        private const double MaxAttackEffect = 0.20;

        // Gear BP فقط: كل نقطة فرق = 1%، بحد أقصى +/- 25%.
        private const double GearPercentPerBP = 0.01;
        private const double MaxGearEffect = 0.25;

        // Stigma مضاعف مستقل عن الرنك.
        private const double StigmaAttackerOnly = 1.20;
        private const double StigmaTargetOnly = 0.80;
        private const double StigmaBoth = 0.96;

        private const int ScoreCacheSeconds = 5;
        private const double MaxNonKillHit = 0.95;

        // قواعد King / Prince الخاصة القديمة.
        private const double KingNoStigmaVsPrince = 0.60;
        private const double KingNoStigmaVsPrinceStigma = 0.45;

        private const uint GoldPrizeExtraHP = 8000;

        private static double GetVipBonus(Entity e)
        {
            if (e == null) return 0;
            if (e.VIPLevel == 7) return 0.10;
            if (e.VIPLevel == 6) return 0.06;
            return 0;
        }

        private static double GetGoldBonus(Entity e)
        {
            return (e != null && e.WearsGoldPrize) ? 0.10 : 0;
        }

        // BP الاسطفة فقط (من غير لفل / رنك / ريبورن / VIP).
        // اللاعب غير المرتدي لمعدات تكون قيمة Gear BP لديه صفر.
        public static int GetGearBP(Entity e)
        {
            try
            {
                if (e == null || e.EntityFlag != EntityFlag.Entity || e.Owner == null) return 0;
                int gear = (int)e.BattlePower
                         - (int)e.Level
                         - (int)e.ExtraBattlePower
                         - (int)(byte)e.NobilityRank
                         - (int)(byte)(e.Reborn * 5);
                return gear < 0 ? 0 : gear;
            }
            catch { return 0; }
        }

        private static string GearBreakdown(Entity e)
        {
            try
            {
                if (e == null || e.EntityFlag != EntityFlag.Entity || e.Owner == null) return "-";
                string r = "";
                foreach (ConquerItem i in e.Owner.Equipment.Objects)
                {
                    if (i == null) continue;
                    r += "[pos" + i.Position + " id" + i.ID + " +" + i.Plus + (i.IsWorn ? " W" : " NOTWORN") + "]";
                }
                var w = e.Owner.Weapons;
                r += " weapons=" + (w.Item1 != null ? w.Item1.ID.ToString() : "-") + "/" + (w.Item2 != null ? w.Item2.ID.ToString() : "-");
                return r;
            }
            catch { return "?"; }
        }

        // ===== نظام الصول (P6 / P7) =====
        // الصول بيتخزن في item.Purification (PurificationItemID = رقم الصول، PurificationLevel = الـ P).
        // كل قطعة لابسها اللاعب عليها صول بتدي نقاط: P6 = 1 نقطة، P7 = 2 نقطة (المستوى - 5).
        // فرق النقاط بين الضارب والمضروب بيتحول لمضاعف على الضرر (وعلى عدد الضربات).
        // الستف فيه 7 قطع بس عليها صول. كل قطعة P7 قدام قطعة P6 = +7% للضارب أو -7% للمضروب،
        // يعني ستف P7 كامل (7 قطع) ضد ستف P6 كامل = +49% للضارب و -49% للمضروب (الحد الأقصى 50%).
        private const double SoulPercentPerPoint = 0.07;
        private const double MaxSoulEffect = 0.50;

        private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, KeyValuePair<DateTime, int>> SoulCache
            = new System.Collections.Concurrent.ConcurrentDictionary<uint, KeyValuePair<DateTime, int>>();

        // مستوى الصول (الـ P) على القطعة: 0 لو مفيش صول
        private static int GetItemSoulLevel(ConquerItem item)
        {
            try
            {
                object boxed = item.Purification;
                if (boxed == null) return 0;
                var pur = item.Purification;
                if (Convert.ToUInt32(pur.PurificationItemID) == 0) return 0;
                return (int)Convert.ToUInt32(pur.PurificationLevel);
            }
            catch { return 0; }
        }

        // مجموع نقاط الصول لكل القطع اللابسها (P6 = 1، P7 = 2، وهكذا)
        public static int GetSoulPoints(Entity e)
        {
            try
            {
                if (e == null || e.EntityFlag != EntityFlag.Entity || e.Owner == null) return 0;
                KeyValuePair<DateTime, int> c;
                if (SoulCache.TryGetValue(e.UID, out c) && (DateTime.Now - c.Key).TotalSeconds < ScoreCacheSeconds)
                    return c.Value;
                int points = 0;
                foreach (ConquerItem i in e.Owner.Equipment.Objects)
                {
                    if (i == null || !i.IsWorn) continue;
                    int lvl = GetItemSoulLevel(i);
                    if (lvl > 5) points += lvl - 5;
                }
                SoulCache[e.UID] = new KeyValuePair<DateTime, int>(DateTime.Now, points);
                return points;
            }
            catch { return 0; }
        }

        // مضاعف الصول: >1 لو الضارب صوله أعلى، <1 لو صول المضروب أعلى، 1 لو متساويين
        public static double GetSoulFactor(Entity attacker, Entity attacked)
        {
            int a = GetSoulPoints(attacker);
            int t = GetSoulPoints(attacked);
            return 1.0 + Clamp((a - t) * SoulPercentPerPoint, -MaxSoulEffect, MaxSoulEffect);
        }

        [ThreadStatic]
        private static string LastPowerDetail;

        private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, KeyValuePair<DateTime, double>> ScoreCache
            = new System.Collections.Concurrent.ConcurrentDictionary<uint, KeyValuePair<DateTime, double>>();

        private static double GetPowerScore(Entity e)
        {
            try
            {
                if (e == null || e.EntityFlag != EntityFlag.Entity || e.Owner == null) return 0;
                KeyValuePair<DateTime, double> c;
                if (ScoreCache.TryGetValue(e.UID, out c) && (DateTime.Now - c.Key).TotalSeconds < ScoreCacheSeconds)
                    return c.Value;
                double score = (double)e.TotalPerfectionScore - (double)((byte)e.NobilityRank) * 1000.0;
                if (score < 0) score = 0;
                ScoreCache[e.UID] = new KeyValuePair<DateTime, double>(DateTime.Now, score);
                return score;
            }
            catch { return 0; }
        }

        private static double GetAttackScore(Entity e)
        {
            try
            {
                if (e == null || e.EntityFlag != EntityFlag.Entity) return 0;
                double phys = ((double)e.MinAttack + (double)e.MaxAttack) / 2.0;
                double mag = (double)e.MagicAttack;
                return Math.Max(phys, mag);
            }
            catch { return 0; }
        }

        // فرق نسبي بين -1 و +1.
        private static double RelDiff(double a, double t)
        {
            double m = Math.Max(a, t);
            if (m <= 0) return 0;
            return (a - t) / m;
        }

        private static double GetStigmaMultiplier(bool attackerStigma, bool targetStigma)
        {
            if (attackerStigma && targetStigma) return StigmaBoth;
            if (attackerStigma) return StigmaAttackerOnly;
            if (targetStigma) return StigmaTargetOnly;
            return 1.0;
        }

        // حاصل ضرب عوامل HP + Attack + Gear BP + Stigma.
        private static double GetPowerAdjust(Entity attacker, Entity attacked, bool aStigma, bool tStigma)
        {
            double hpA = attacker != null ? attacker.MaxHitpoints : 0;
            double hpT = attacked != null ? attacked.MaxHitpoints : 0;
            double hpFactor = 1.0 + Clamp(RelDiff(hpA, hpT) * HPWeight, -MaxHPEffect, MaxHPEffect);

            double aA = GetAttackScore(attacker);
            double aT = GetAttackScore(attacked);
            double attackFactor = 1.0 + Clamp(RelDiff(aA, aT) * AttackWeight, -MaxAttackEffect, MaxAttackEffect);

            int gA = GetGearBP(attacker);
            int gT = GetGearBP(attacked);
            double gearFactor = 1.0 + Clamp((gA - gT) * GearPercentPerBP, -MaxGearEffect, MaxGearEffect);

            double stigmaFactor = GetStigmaMultiplier(aStigma, tStigma);

            // HP / Attack / Gear BP: بيزودوا الضرر بس مابيقللوش عن النسبة الأساسية.
            // ده اللي بيمنع إن كلاس يجيب 2 هت وكلاس تاني 3 هت لنفس الرتبة.
            double statsFactor = hpFactor * attackFactor * gearFactor;
            if (statsFactor < 1.0) statsFactor = 1.0;

            // الصول (P6 / P7): هو اللي بيفرق فعلاً في عدد الضربات والضرر.
            double soulFactor = GetSoulFactor(attacker, attacked);

            double totalFactor = statsFactor * soulFactor * stigmaFactor;

            LastPowerDetail = "HPx" + hpFactor.ToString("0.000")
                            + " Attackx" + attackFactor.ToString("0.000")
                            + " GearBPx" + gearFactor.ToString("0.000") + "(" + gA + "v" + gT + ")"
                            + " Statsx" + statsFactor.ToString("0.000")
                            + " Soulx" + soulFactor.ToString("0.000") + "(" + GetSoulPoints(attacker) + "v" + GetSoulPoints(attacked) + ")"
                            + " Stigmax" + stigmaFactor.ToString("0.00")
                            + " Totalx" + totalFactor.ToString("0.000");
            return totalFactor;
        }

        private static bool IsNoble(int order)
        {
            return order >= 0 && order <= 5;
        }

        // true لو الاتنين لاعبين نبلاء (King..Knight) → نظام النبلاء هو اللي بيحدد الضرر
        // بيستخدمه Handle.cs عشان مايطبقش مضاعفات الرتب (0.88 وغيرها) فوق ضرر النبلاء
        public static bool IsNobleDuel(Entity attacker, Entity attacked)
        {
            if (attacker == null || attacked == null) return false;
            if (attacker.EntityFlag != EntityFlag.Entity || attacked.EntityFlag != EntityFlag.Entity) return false;
            return IsNoble(GetNobilityOrder(GetRankFromBoard(attacker)))
                && IsNoble(GetNobilityOrder(GetRankFromBoard(attacked)));
        }

        private static double Clamp(double v, double min, double max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        private static double GetRankDamagePercent(Entity attacker, Entity attacked, int aOrder, int tOrder, int rawDamage, bool aStigma, bool tStigma, out bool useTargetHP)
        {
            double p = GetBaseRankPercent(attacker, attacked, aOrder, tOrder, rawDamage, aStigma, tStigma, out useTargetHP);

            // -1 = مفيش قاعدة / >= 0.995 = موت فوري صريح → من غير تعديل
            if (p < 0 || p >= 0.995) return p;

            // المعادلة النهائية: نسبة الرنك × عوامل HP وAttack وGear BP وStigma.
            double factor = GetPowerAdjust(attacker, attacked, aStigma, tStigma);
            p = p * factor;
            return Clamp(p, 0.01, MaxNonKillHit);
        }

        private static double GetBaseRankPercent(Entity attacker, Entity attacked, int aOrder, int tOrder, int rawDamage, bool aStigma, bool tStigma, out bool useTargetHP)
        {
            // true = الضربة بتتحسب من MaxHP الهدف (مش الضارب)
            useTargetHP = false;
            bool attackerIsHigher = aOrder < tOrder;
            int gap = Math.Abs(aOrder - tOrder);
            int idx = Math.Min(gap, 5);

            double percent;

            // 1) نفس الرتبة
            if (aOrder == tOrder)
            {
                return Hits2; // الاستجما بيتحسب كمضاعف مستقل بعد تحديد نسبة الرنك
            }

            // 2) King / Prince / Duke
            if (aOrder <= 2 && tOrder <= 2)
            {
                // ===== King <-> Prince (كل الشخصيات ما عدا Water و Warrior) =====
                if (!IsKingPrinceExempt(attacker, attacked))
                {
                    // King → Prince: الاستجما هي اللي بتفرق مش الرتبة لوحدها
                    //   King Stigma + Prince لأ   → موت فوري (الحالة الوحيدة)
                    //   الاتنين Stigma             → 90%
                    //   Prince بس معاه Stigma      → 45%
                    //   الاتنين مفيش Stigma        → 60%
                    //   King بس معاه Stigma هو الـ "موت فوري" فوق
                    if (aOrder == 0 && tOrder == 1)
                    {
                        useTargetHP = true;
                        if (aStigma && !tStigma) return 1.00;
                        return KingVsPrinceHit;
                    }
                    // Prince → King: 3 ضربات. لو البرنس معاه Stigma والكينج لأ → 2 ضربة
                    if (aOrder == 1 && tOrder == 0)
                    {
                        useTargetHP = true;
                        return PrinceVsKingHit;
                    }
                }

                bool lowerHasStigma = attackerIsHigher ? tStigma : aStigma;
                bool higherHasStigma = attackerIsHigher ? aStigma : tStigma;

                // الأقل معاه Stigma والأعلى لأ → الاتنين 2 ضربة
                if (lowerHasStigma && !higherHasStigma)
                    return Hits2;

                if (!attackerIsHigher)
                {
                    if (tOrder == 0 && aOrder == 1) return Hits3; // Prince → King
                    if (tOrder == 0 && aOrder == 2) return Hits4; // Duke → King
                    if (tOrder == 1 && aOrder == 2) return Hits3; // Duke → Prince
                }
                else if (aOrder == 1 && tOrder == 2)
                {
                    return 0.80; // Prince أعلى من Duke؛ Stigma يطبق كمضاعف مستقل
                }
                // King → Prince / King → Duke: يكمل على القاعدة العامة
            }

            // باقي الرتب — القاعدة القديمة
            percent = attackerIsHigher ? HighHitsLowBase[idx] : LowHitsHighBase[idx];

            // الاستجما لا يغير نسبة الرنك الأساسية؛ يتم تطبيقه كمضاعف مستقل.

            if (attackerIsHigher)
                percent = Clamp(percent, 0.05, 1.00);
            else
                percent = Clamp(percent, 0.05, 0.75);

            return percent;
        }

        // أقصى زيادة في الدم في الهيلة الواحدة (غيّر الرقم زي ما تحب)
        public const uint MaxHealPerTick = 5000;

        private static int KillDamage(uint hp, uint maxHp)
        {
            long overkill = Math.Max(1L, (long)maxHp); // هامش = الماكس كله، عشان حتى لو الهدف اتعالج لدم كامل وقت التطبيق يموت
            long total = (long)hp + overkill;
            return (int)Math.Min(total, (long)int.MaxValue);
        }

        // للتشخيص: بيرجّع اسم الدالتين اللي نادوا CheckDamage (عشان نعرف كل كلاس بيضرب من أنهي مسار)
        public static string CallerInfo(int skip = 2)
        {
            try
            {
                var st = new System.Diagnostics.StackTrace(false);
                string r = "";
                for (int i = skip; i <= skip + 3 && i < st.FrameCount; i++)
                {
                    var m = st.GetFrame(i).GetMethod();
                    if (m == null) continue;
                    r += (r.Length > 0 ? " <- " : "") + (m.DeclaringType != null ? m.DeclaringType.Name : "?") + "." + m.Name;
                }
                return r;
            }
            catch { return "?"; }
        }

        private static void ApplyNobilityDamage(Entity attacker, Entity attacked, ref int Damage)
        {
            if (attacker == null || attacked == null) return;
            if (attacker.EntityFlag != EntityFlag.Entity) return;
            if (attacked.EntityFlag != EntityFlag.Entity) return;

            int damageBefore = Damage;
            double usedPercent = -1;

            // الضربة اتتفادت / اتلغت (0) → ماتتحولش لضربة كاملة
            if (Damage <= 0) return;

            try
            {
                var attackerRank = GetRankFromBoard(attacker);
                var targetRank = GetRankFromBoard(attacked);

                int aOrder = GetNobilityOrder(attackerRank);
                int tOrder = GetNobilityOrder(targetRank);

                if (aOrder < 0 || tOrder < 0) return;
                if (aOrder == tOrder && !IsNoble(aOrder)) return;

                uint targetHP = attacked.Hitpoints;
                uint targetMaxHP = attacked.MaxHitpoints;
                if (targetMaxHP <= 0) return;

                bool aStigma = HasStigma(attacker);
                bool tStigma = HasStigma(attacked);

                if (IsNoble(aOrder) && IsNoble(tOrder))
                {
                    bool useTargetHP;
                    usedPercent = GetRankDamagePercent(attacker, attacked, aOrder, tOrder,
                                                       damageBefore, aStigma, tStigma, out useTargetHP);

                    // -1 = مفيش قاعدة خاصة → ضرر عادي
                    if (usedPercent < 0) return;

                    if (usedPercent >= 0.995)
                    {
                        Damage = KillDamage(targetHP, targetMaxHP);
                        return;
                    }

                    // أساس الضرر هو MaxHP الهدف، ثم تطبق عوامل المقارنة بين الطرفين.
                    // لا نخصم دم الكاس من الهدف؛ HP factor يحسب فرق الدم صراحةً.
                    uint baseHP = targetMaxHP;
                    if (baseHP == 0) baseHP = targetHP;
                    uint hit = (uint)Math.Ceiling(baseHP * usedPercent);
                    if (hit < 1) hit = 1;

                    // لو الضربة أكبر من أو تساوي الدم الحالي → يقتل (حتى لو الدم زاد بين الضربات)
                    if (hit >= targetHP)
                        Damage = KillDamage(targetHP, targetMaxHP);
                    else
                        Damage = (int)hit;
                    return;
                }

                // لو واحد فيهم Serf (لاعب عادي) → المنطق القديم
                if (aOrder >= tOrder) return;

                if (aStigma && !tStigma)
                {
                    Damage = KillDamage(targetHP, targetMaxHP);
                    return;
                }

                if (!aStigma && tStigma)
                {
                    uint reduced = (uint)(Damage * 0.75);
                    uint cap75 = (uint)(targetMaxHP * 0.75);
                    uint finalDamage = Math.Min(reduced, cap75);
                    if (finalDamage >= targetHP)
                        finalDamage = targetHP > 1 ? targetHP - 1 : 0;
                    Damage = (int)finalDamage;
                    return;
                }

                uint oneAndHalf = (uint)(Damage * 1.5);
                uint cap = (uint)(targetMaxHP * 0.75);
                uint result = Math.Min(oneAndHalf, cap);
                if (result >= targetHP)
                    result = targetHP > 1 ? targetHP - 1 : 0;
                Damage = (int)result;
            }
            finally
            {
                Console.WriteLine("[NOBILITY] Atk=" + attacker.Name +
                    " BoardRank=" + GetRankFromBoard(attacker) +
                    " BP=" + attacker.BattlePower +
                    " | Target=" + attacked.Name +
                    " BoardRank=" + GetRankFromBoard(attacked) +
                    " BP=" + attacked.BattlePower +
                    " | Before=" + damageBefore +
                    " After=" + Damage +
                    " Percent=" + (usedPercent < 0 ? "n/a" : usedPercent.ToString("0.00")) +
                    " | HP=" + attacked.Hitpoints +
                    " MaxHP=" + attacked.MaxHitpoints +
                    " | AtkStigma=" + HasStigma(attacker) +
                    " TargetStigma=" + HasStigma(attacked) +
                    " | Power: " + LastPowerDetail + " | GearBP Atk=" + GetGearBP(attacker) + " Tgt=" + GetGearBP(attacked) +
                    " VIP Atk=" + attacker.VIPLevel + " Tgt=" + attacked.VIPLevel +
                    " Gold Atk=" + attacker.WearsGoldPrize + " Tgt=" + attacked.WearsGoldPrize +
                    " | AtkItems=" + GearBreakdown(attacker) + " TgtItems=" + GearBreakdown(attacked) +
                    " | AtkClass=" + attacker.Class + " TargetClass=" + attacked.Class +
                    " | Path=" + CallerInfo());
            }
        }

        public static void CheckDamage(Entity attacker, Entity attacked, ref int Damage, ref Attack Packet, bool magic = false)
        {
            if (attacked.EntityFlag == EntityFlag.Monster)
            {
                if (!attacker.Assassin() && !attacker.IsChaser1())
                {
                    if (attacked.MonsterInfo.Boss || attacked.Boss == 1)
                    {
                        if (magic) Damage = (int)Damage * 10;
                        else Damage = (int)Damage * 4;
                        return;
                    }
                }
            }
            if (attacker.EntityFlag == EntityFlag.Entity)
            {
                BlessEffect.Effect(attacker);
            }
            Calculate.AutoRespone(attacker, attacked, ref Damage);
            if (attacked.ContainsFlag2(Network.GamePackets.Update.Flags2.AzureShield))
            {
                if (Damage > attacked.AzureShieldDefence)
                {
                    Damage -= attacked.AzureShieldDefence;
                    CreateAzureDMG(attacked.AzureShieldDefence, attacker, attacked);
                    attacked.RemoveFlag2(Network.GamePackets.Update.Flags2.AzureShield);
                }
                else
                {
                    CreateAzureDMG((uint)Damage, attacker, attacked);
                    attacked.AzureShieldDefence -= (ushort)Damage;
                    attacked.AzureShieldPacket();
                    Damage = 1;
                }
            }
            #region Nobility Damage
            if (attacked.EntityFlag == EntityFlag.Entity && (attacker.BattlePower < attacked.BattlePower))
            {
                if (attacked.Owner.Challenge == null)
                {
                    if (attacker.EntityFlag == EntityFlag.Monster) return;
                    int sub = attacked.BattlePower - attacker.BattlePower;
                    if (sub > 41)
                    {
                        if (attacker.EntityFlag == EntityFlag.Monster) return;
                        Damage = 1;
                    }
                    else
                    {
                        if (attacker.EntityFlag == EntityFlag.Monster) return;
                        Damage = (Int32)Math.Floor((float)Damage * (.75 - (sub * 0.01)));
                    }
                }
            }
            if (attacked.EntityFlag == EntityFlag.Entity && (attacker.BattlePower > attacked.BattlePower))
            {
                if (attacked.Owner.Challenge == null)
                {
                    if (attacker.EntityFlag == EntityFlag.Monster) return;
                    int dmg = attacked.BattlePower - attacker.BattlePower;
                    if (dmg > 50)
                    {
                        if (attacker.EntityFlag == EntityFlag.Monster) return;
                        Damage = Damage * 2;
                    }
                    else
                        if (attacker.EntityFlag == EntityFlag.Monster) return;
                    Damage = (Int32)Math.Floor((float)Damage * (1.10 - (dmg * 0.01)));
                }
            }
            #endregion
            #region DragonSwing
            if (MyMath.Success(20))
            {
                if (attacked.ContainsFlag3((ulong)Update.Flags3.DragonSwing))
                {
                    _String str = new _String(true);
                    str.UID = attacked.UID;
                    str.TextsCount = 1;
                    str.Type = _String.Effect;
                    str.Texts.Add("poisonmiss");
                    if (attacked.EntityFlag == EntityFlag.Entity)
                        attacked.Owner.SendScreen(str, true);
                    Damage = 0;
                }
            }
            #endregion
            // VIP7 = 10% / VIP6 = 6% / كاس جولد = 10% (زيادة للضارب ونقص عند المضروب)
            // ملحوظة: بين النبلاء التأثير ده بيتحسب جوه ApplyNobilityDamage (GetPowerAdjust)
            {
                double atkBonus = GetVipBonus(attacker) + GetGoldBonus(attacker);
                double defBonus = GetVipBonus(attacked) + GetGoldBonus(attacked);
                if (atkBonus > 0) Damage += (int)(Damage * atkBonus);
                if (defBonus > 0) Damage -= (int)(Damage * defBonus);
            }

            if (attacker.EntityFlag == EntityFlag.Entity &&
                attacked.EntityFlag == EntityFlag.Entity &&
                Damage > 0)
            {
                // ⭐ للنبلاء: منعشلش rankMultiplier لأن ApplyNobilityDamage هي اللي بتحدد الضرر
                bool bothNoble = IsNoble(GetNobilityOrder(GetRankFromBoard(attacker)))
                              && IsNoble(GetNobilityOrder(GetRankFromBoard(attacked)));

                if (!bothNoble)
                {
                    // الصول P6/P7 على اللاعبين العاديين (غير النبلاء)
                    double soulMul = GetSoulFactor(attacker, attacked);
                    if (soulMul != 1.0)
                    {
                        Damage = (int)Math.Round(Damage * soulMul, MidpointRounding.AwayFromZero);
                        if (Damage < 1) Damage = 1;
                    }
                    int requiredHits = GetRequiredHitCount(attacker, attacked);
                    if (requiredHits > 0)
                    {
                        double rankMultiplier = 2.0 / requiredHits;
                        Damage = (int)Math.Round(Damage * rankMultiplier, MidpointRounding.AwayFromZero);
                        if (Damage < 1) Damage = 1;
                    }
                }
            }

            ApplyNobilityDamage(attacker, attacked, ref Damage);

            if (attacked.ContainsFlag(Network.GamePackets.Update.Flags.ShurikenVortex))
                Damage = 1;
            if (Constants.Damage1Map.Contains(attacked.MapID))
                Damage = 1;
        }
        public static void CreateAzureDMG(uint dmg, Entity attacker, Entity attacked)
        {
            Network.GamePackets.Attack attac = new Attack(true);
            attac.Attacker = attacker.UID;
            attac.Attacked = attacked.UID;
            attac.X = attacked.X;
            attac.Y = attacked.Y;
            attac.AttackType = 55;
            attac.Damage = dmg;
            attacked.Owner.SendScreen(attac, true);
        }
        public static Int64 GetAgilityWeapons(Entity Attacker)
        {
            double result = 0;
            if (Attacker.Transformed)
            {
                result = Attacker.TransformationHitRate * 100.0f;
            }
            else
            {
                int Values = 0;
                int Junk = 0;
                for (uint i = 0; i < 10; i++)
                {
                    if (i != 5)
                    {
                        ConquerItem item = Attacker.Owner.Equipment.TryGetItem(i);
                        Database.ConquerItemInformation CII = new Database.ConquerItemInformation(item.ID, item.Plus);
                        if (item.Durability != 0)
                            if (item != null && item.ID != 0)
                            {
                                int now = (CII.BaseInformation.Agility + Attacker.Gems[2]) + Attacker.Gems[2] + Values;
                                Values = now + CII.PlusInformation.Agility;
                                Junk += Attacker.Gems[2];
                            }
                    }
                    else
                        continue;
                }
                result = ((Attacker.Agility) * ((double)Values + 100.0f) * 0.0099999998f * 100.0f);
            }
            return (Int64)result;
        }
        public static bool isDodged(Entity Attacker, Entity Attacked)
        {
            int result = 0;
            double percent = 0;
            if (Attacker != null && Attacked != null)
            {
                if (!Attacker.Transformed)
                {
                    result = (Attacker.Agility >> 1) - Attacked.Dodge + 100;
                    if (Attacker.Agility != 0)
                        percent = (double)((GetAgilityWeapons(Attacker) / Attacker.Agility) - 100.0f) * 0.01f + 1.0f;
                    else
                        percent = 1.0f;
                    result = (int)(percent * result);
                    if (Attacker.Owner.Entity.IsBow() && Attacker.Owner.Entity.IsShield())
                        result = result * 12 / 100;
                    result = Math.Max(10, Math.Min(90, result));
                    if (Attacker.EntityFlag == EntityFlag.Entity)
                    {
                        if (Attacked.EntityFlag == EntityFlag.Monster)
                        {
                            int AntiMonsterPercent = Attacker.Level - Attacked.Level;
                            if (AntiMonsterPercent > 0)
                                result += 10 * (AntiMonsterPercent / 5);
                            if (Attacker.ContainsFlag(Update.Flags.Cyclone))
                                result = 100;
                        }
                    }
                }
            }
            else
                return true;
            return Kernel.RandGet(100) >= result;
        }
        public static void Immu(Entity Attacked)
        {
            if (Attacked.EntityFlag == EntityFlag.Entity)
            {
                _String str = new _String(true);
                str.UID = Attacked.UID;
                str.TextsCount = 1;
                str.Type = _String.Effect;
                str.Texts.Add("bossimmunity");
                Attacked.Owner.SendScreen(str, true);
            }
        }
        public static void Refinary(Entity attacker, Entity attacked, ref double Damage, ref Attack Packet, bool magic = false, bool isburntforst = false)
        {
            if (attacker.Name == "Thundercloud") return;
            if (attacker.EntityFlag == EntityFlag.Entity)
            {
                if (!magic)
                {
                    if (attacker.CriticalStrike > 0)
                    {
                        if (attacker.CriticalStrike > attacked.Immunity)
                        {
                            double Power = (double)(attacker.CriticalStrike - attacked.Immunity);
                            Power = (double)(Power / 70);
                            if (MyMath.Success(Power))
                            {
                                Damage += Damage * 4 / 100;
                                if (isburntforst)
                                    Damage -= Damage * 1 / 1;
                                Packet.Effect1 |= Attack.AttackEffects1.CriticalStrike;
                            }
                            else
                                Immu(attacked);
                        }
                        else
                            Immu(attacked);
                    }
                }
                else
                {
                    if (attacker.Penetration > 0)
                    {
                        double Power = (double)(attacker.Penetration / 100);
                        if (MyMath.Success(Power))
                        {
                            Damage += Damage * 50 / 100;
                            Packet.Effect1 |= Attack.AttackEffects1.Penetration;
                        }
                        else if (attacker.SkillCStrike > 0)
                        {
                            if (attacker.SkillCStrike >= attacked.Immunity)
                            {
                                Power = (double)(attacker.SkillCStrike - attacked.Immunity);
                                Power = (double)(Power / 70);
                                if (MyMath.Success(Power))
                                {
                                    Damage += Damage * 4 / 100;
                                    Packet.Effect1 |= Attack.AttackEffects1.CriticalStrike;
                                }
                                else
                                    Immu(attacked);
                            }
                        }
                        else
                            Immu(attacked);
                    }
                    else if (attacker.SkillCStrike > 0)
                    {
                        if (attacker.SkillCStrike >= attacked.Immunity)
                        {
                            double Power = (double)(attacker.SkillCStrike - attacked.Immunity);
                            Power = (double)(Power / 100);
                            if (MyMath.Success(Power))
                            {
                                Damage += Damage * 4 / 100;
                                Packet.Effect1 |= Attack.AttackEffects1.CriticalStrike;
                            }
                            else
                                Immu(attacked);
                        }
                    }
                    else
                        Immu(attacked);
                }
            }
            if (attacked.EntityFlag == EntityFlag.Entity)
            {
                if (RateStatus(25))
                {
                    if (attacked.Block > 0)
                    {
                        double Power = (double)(attacked.Block / 100);
                        if (MyMath.Success(Power))
                        {
                            Damage = Damage / 2;
                            Packet.Effect1 |= Attack.AttackEffects1.Block;
                        }
                    }
                    if (attacked.IsShieldBlock)
                    {
                        if (MyMath.Success(attacked.ShieldBlockPercent))
                        {
                            Damage = Damage / 2;
                            Packet.Effect1 |= Attack.AttackEffects1.Block;
                        }
                    }
                }
            }
        }
        public static void Refinary(Entity attacker, SobNpcSpawn attacked, ref double Damage, ref Attack Packet, bool magic = false)
        {
            if (attacker.EntityFlag == EntityFlag.Entity)
            {
                if (RateStatus(10))
                {
                    if (!magic)
                    {
                        if (attacker.CriticalStrike > 0)
                        {
                            double Power = (double)(attacker.CriticalStrike);
                            Power = (double)(Power / 70);
                            if (MyMath.Success(Power))
                            {
                                Damage += Damage * 4 / 100;
                                Packet.Effect1 |= Attack.AttackEffects1.CriticalStrike;
                            }
                        }
                    }
                    else
                    {
                        if (attacker.Penetration > 0)
                        {
                            double Power = (double)(attacker.Penetration / 100);
                            if (MyMath.Success(Power))
                            {
                                Damage = Damage * 50 / 100;
                                Packet.Effect1 |= Attack.AttackEffects1.Penetration;
                            }
                        }
                        if (attacker.SkillCStrike > 0)
                        {
                            double Power = (double)(attacker.SkillCStrike);
                            Power = (double)(Power / 70);
                            if (MyMath.Success(Power))
                            {
                                Damage += Damage * 4 / 100;
                                Packet.Effect1 |= Attack.AttackEffects1.CriticalStrike;
                            }
                        }
                    }
                }
            }
        }
    }
}
namespace KhaledMohamed
{
    public class StatusConstants
    {
        public const int AdjustSet = -30000,
                         AdjustFull = -32768,
                         AdjustPercent = 30000;
    }
    public class MathHelper
    {
        public static int BitFold32(int lower16, int higher16)
        {
            return (lower16) | (higher16 << 16);
        }
        public static void BitUnfold32(int bits32, out int lower16, out int upper16)
        {
            lower16 = (int)(bits32 & UInt16.MaxValue);
            upper16 = (int)(bits32 >> 16);
        }
        public static void BitUnfold64(ulong bits64, out int lower32, out int upper32)
        {
            lower32 = (int)(bits64 & UInt32.MaxValue);
            upper32 = (int)(bits64 >> 32);
        }
        public static int RoughDistance(int x1, int y1, int x2, int y2)
        {
            return Math.Max(Math.Abs(x1 - x2), Math.Abs(y1 - y2));
        }
        public static int ConquerDirection(int x1, int y1, int x2, int y2)
        {
            double angle = Math.Atan2(y2 - y1, x2 - x1);
            angle -= Math.PI / 2;
            if (angle < 0) angle += 2 * Math.PI;
            angle *= 8 / (2 * Math.PI);
            return (int)angle;
        }
        public static int MulDiv(int number, int numerator, int denominator)
        {
            return (number * numerator + denominator / 2) / denominator;
        }
        public static bool OverflowAdd(ref int acc, int add)
        {
            if (int.MaxValue - acc < add)
                return true;
            acc = Math.Max(acc + add, 0);
            return false;
        }
        public static int AdjustDataEx(int data, int adjust, int maxData = 0)
        {
            if (adjust >= StatusConstants.AdjustPercent)
                return MulDiv(data, adjust - StatusConstants.AdjustPercent, 100);
            if (adjust <= StatusConstants.AdjustSet)
                return -1 * adjust + StatusConstants.AdjustSet;
            if (adjust == StatusConstants.AdjustFull)
                return maxData;
            return data + adjust;
        }
    }
    public class GemTypes
    {
        public const int
            Phoenix = 0,
            Dragon = 1,
            Fury = 2,
            Rainbow = 3,
            Kylin = 4,
            Violet = 5,
            Moon = 6,
            Tortoise = 7,
            Thunder = 10,
            Glory = 12,
            First = Phoenix,
            Last = Glory + 1;

        public static readonly string[] Animation = new string[]
        {
            "phoenix",
            "goldendragon",
            "fastflash",
            "rainbow",
            "goldenkylin",
            "purpleray",
            "moon",
            "recovery"
        };

        public static readonly int[][] Effects = new[]
        {
            new[] { 0, 5, 10, 15 },
            new[] { 0, 5, 10, 15 },
            new[] { 0, 5, 10, 15 },
            new[] { 0, 10, 15, 25 },
            new[] { 0, 50, 100, 200 },
            new[] { 0, 30, 50, 100 },
            new[] { 0, 15, 30, 50 },
            new[] { 0, 2, 4, 6 },
            new[] { 0, 0, 0, 0 },
            new[] { 0, 0, 0, 0 },
            new[] { 0, 100, 300, 500 },
            new[] { 0, 0, 0, 0 },
            new[] { 0, 100, 300, 500 }
        };
    }
}