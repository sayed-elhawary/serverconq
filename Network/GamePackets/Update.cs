using System;
using System.Collections.Generic;
using KhaledMohamed.Game;

namespace KhaledMohamed.Network.GamePackets
{
    public class Update : Writer, Interfaces.IPacket
    {
        public struct UpdateStruct
        {
            public uint Type;
            public ulong Value1;
            public ulong Value2;
        }
        public enum CountryID : uint
        {
            Default = 0,
            Australia = 1,
            Brazil = 2,
            Canada = 3,
            Conquer = 4,
            Naruto = 5,
            France = 6,
            Macedonia = 7,
            Germany = 8,
            SaudiArabia = 9,
            Malaysia = 10,
            Mexico = 11,
            Nederlands = 12,
            Philippines = 13,
            Poland = 14,
            Portugal = 15,
            Romania = 16,
            Singapore = 17,
            Sweden = 18,
            Turkey = 19,
            UK = 20,
            USA = 21,
            Vietnam = 22
        }

        public class Flags
        {

            public const ulong
                  FreezeSmall = 1UL << 54,
                  Stun = 1UL << 58,
            ChaosCycle = 1UL << 60,
                Cursed = 1UL << 32,
                Normal = 0x0,
                FlashingName = 0x1,
                Poisoned = 0x2,
                Invisible = 0x4,
                XPList = 0x10,
                Dead = 0x20,
                TeamLeader = 0x40,
                StarOfAccuracy = 0x80,
                MagicShield = 0x100,
                Stigma = 0x200,
                Ghost = 0x400,
                FadeAway = 0x800,
                RedName = 0x4000,
                BlackName = 0x8000,
                ReflectMelee = 0x20000,
                Superman = 0x40000,
                Ball = 0x80000,
                Ball2 = 0x100000,
                Invisibility = 0x400000,
                Cyclone = 0x800000,
                Dodge = 0x4000000,
                Fly = 0x8000000,
                Intensify = 0x10000000,
                CastPray = 0x40000000,
                Praying = 0x80000000,
                HeavenBlessing = 0x200000000,
                TopGuildLeader = 0x400000000,
                TopDeputyLeader = 0x800000000,
                MonthlyPKChampion = 0x1000000000,
                WeeklyPKChampion = 0x2000000000,
                TopWarrior = 0x4000000000,
                TopTrojan = 0x8000000000,
                TopArcher = 0x10000000000,
                TopWaterTaoist = 0x20000000000,
                TopFireTaoist = 0x40000000000,
                TopNinja = 0x80000000000,
                ShurikenVortex = 0x400000000000,
                FatalStrike = 0x800000000000,
                Flashy = 0x1000000000000,
                Ride = 0x4000000000000,
               TopSpouse = 1UL << 51,
            OrangeSparkles = 1UL << 52,
            PurpleSparkles = 1UL << 53,
            Frightened = 1UL << 54,
            SpeedIncreased = 1UL << 55,
            MoveSpeedRecovered = 1UL << 56,
            GodlyShield = 1UL << 57,
            Dizzy = 1UL << 58,
            Freeze = 1UL << 59,
            Confused = 1UL << 60;
        }
        public class Flags2
        {

            public const ulong
            #region Projectx
 WeeklyTop8Pk = 1UL << 0,
        WeeklyTop2PkGold = 1UL << 1,
        WeeklyTop2PkBlue = 1UL << 2,
        MonthlyTop8Pk = 1UL << 3,
        MontlyTop2Pk = 1UL << 4,
        MontlyTop3Pk = 1UL << 5,
        Top8Fire = 1UL << 6,
        Top2Fire = 1UL << 7,
        Top3Fire = 1UL << 8,
        Top8Water = 1UL << 9,
        Top2Water = 1UL << 10,
        Top3Water = 1UL << 11,
        Top8Ninja = 1UL << 12,
        Top2Ninja = 1UL << 13,
        Top3Ninja = 1UL << 14,
        Top8Warrior = 1UL << 15,
        Top2Warrior = 1UL << 16,
        Top3Warrior = 1UL << 17,
        Top8Trojan = 1UL << 18,
        Top2Trojan = 1UL << 19,
        Top3Trojan = 1UL << 20,
        Top8Archer = 1UL << 21,
        Top2Archer = 1UL << 22,
        Top3Archer = 1UL << 23,
        Top3SpouseBlue = 1UL << 24,
        Top2SpouseBlue = 1UL << 25,
        Top3SpouseYellow = 1UL << 26,
        Top8Monk = 1UL << 51,
        Top2Monk = 1UL << 52,
        Top3Monk = 1UL << 53,
        Toppirate8 = 1UL << 59,
        Toppirate2 = 1UL << 60,
        Toppirate3 = 1UL << 61,
        DefensiveStance = 1UL << 126,

            #endregion


 Contestant = 0x8000000,
            ChainBoltActive = 0x10000000,
            AzureShield = 0x20000000,
            AzureShieldFade = 0x40000000,
            TyrantAura = 0x400000000,
            TyrantAura2 = 0x600000000,
            FendAura = 0x1000000000,
             FendAura2 = 0x1800000000,
            MetalAura = 0x4000000000,
           MetalAura2 = 0x6000000000,
            WoodAura = 0x10000000000,
             WoodAura2 = 0x18000000000,
            WaterAura = 0x40000000000,
            WaterAura2 = 0x60000000000,
            FireAura = 17592186044416,
             FireAura2 = 0x180000000000,
            EarthAura = 0x400000000000,
            EarthAura2 = 0x600000000000,
            SoulShackle = 140737488355328,
            Oblivion = 0x1000000000000,

            LionShield = 0x200000000000000,
            OrangeHaloGlow = 1125899906842624,
            LowVigorUnableToJump = 1125899906842624,
            TopSpouse = 2251799813685248,
            GoldSparkle = 4503599627370496,
            VioletSparkle = 9007199254740992,
            Dazed = 18014398509481984,//no movement
            BlueRestoreAura = 36028797018963968,
            MoveSpeedRecovered = 72057594037927936,
            SuperShieldHalo = 144115188075855872,
            HUGEDazed = 288230376151711744,//no movement
            IceBlock = 576460752303423488, //no movement
            Confused = 1152921504606846976,//reverses movement

            CannonBarrage = 1UL << 120,
            BlackbeardsRage = 1UL << 121,
            Fatigue = 1UL << 126,
            TopMonk = 0x4000000000000L,
            TopPirate = 1UL << 58;
            public const ulong Congelado = 0x400000000000000,
                Aturdido = 1152921504606846976,
                // CarryingFlag = 18014398509481984;
                 EffectBall = 1UL << 119,
              CarryingFlag = 1UL << 118;

        }
        public class Flags3
        {
            public const ulong
                 MagicShiled = 1UL << 55,
            ManiacDance = 1UL << 53,
            MRConquerHost = 1UL << 166,
            MSConquerHostess = 1UL << 167,
            ConuqerSuperYellow = (ulong)1UL << 23, //GL flag 
            ConuqerSuperBlue = (ulong)1UL << 24, //DL flag 
            ConuqerSuperUnderBlue = (ulong)1UL << 25, // Memeber Flag  
            MagicDefender = 1UL << 128,
            RemoveName = 1UL << 129,
            Champion_130 = 1UL << 184,
            PurpleBall = 1UL << 131,
            skull = (uint)1UL << 4,
            GoldBrickNormal = 1UL << 161,
            GoldBrickRefined = 1UL << 162,
            GoldBrickUnique = 1UL << 163,
            GoldBrickElite = 1UL << 164,
            GoldBrickSuper = 1UL << 165,
             FlameLayer = 1UL << 168,
            FlameLayer2 = 1UL << 169,
            FlameLayer3 = 1UL << 170,
            FlameLayer4 = 1UL << 171,
            ninja = (uint)1UL << 3,
            BlueBall = 1UL << 132,
            Flame1 = 1UL << 168,
            Flame2 = 1UL << 169,
            Flame3 = 1UL << 170,
            Flame4 = 1UL << 171,
            Assassin = 1UL << 145,
            BladeFlurry = 1UL << 146,
            KineticSpark = 1UL << 147,
            PathOfShadow = 1UL << 145,
            DragonFlow = 1UL << 148,
            SuperCyclone = 1UL << 150,
            rygh_hglx = 1UL << 174,
            rygh_syzs = 1UL << 175,
            _2ndPlace_130 = 1UL << 185,
            _3rdPlace_130 = 1UL << 186,
            _4thPlace_130 = 1UL << 187,
            Champion_120 = 1UL << 188,
            _2ndPlace_120 = 1UL << 189,
            _3rdPlace_120 = 1UL << 190,
            _4thPlace_120 = 1UL << 191,
            DragonWarriorTop = 1UL << 154,
            DragonWarriorTop2 = (uint)1UL << 26,
            AutoHunting = 1UL << 155,
            DragonFury = 1UL << 158,
            ShieldBreak = 1UL << 176,
            DivineGuard = 1UL << 177,
            DragonCyclone = 1UL << 159,
            DragonSwing = 1UL << 160,
            AuroraLotus = 1UL << 172,
            FlameLotus = 1UL << 173,
            lianhuaran01 = 1UL << 168,
            lianhuaran02 = 1UL << 169,
            lianhuaran03 = 1UL << 170,
            lianhuaran04 = 1UL << 171,
            BackFire = 1UL << 179,
            WaniacDance = 1UL << 181,
            WarriorEpicShield = 1UL << 55;
        }
        public class Flags4
        {
            public const ulong
    Omnipotence = 1UL << 192,
    JusticeChant = 1UL << 194,
    BlockFrostGaze = 1UL << 195,
    HealingSnow = 1UL << 196,
    ChillingSnow = 1UL << 197,
    xChillingSnow = 1UL << 198,
    FreezingPelter = 1UL << 200,
    xFreezingPelter = 1UL << 201,
    RevengeTaill = 1UL << 202,
    WindwalkerTop = 1UL << 203,
    ShadowofChaser = 1UL << 204;
        }
        public enum DataType : uint
        {
            Hitpoints = 0,
            WingColor = 83,
            MaxHitpoints = 1,
            Mana = 2,
            MaxMana = 3,
            Money = 4,
            Experience = 5,
            PKPoints = 6,
            Class = 7,
            Stamina = 8,
            WHMoney = 9,
            Atributes = 10,
            Mesh = 11,
            Level = 12,
            Spirit = 13,
            Vitality = 14,
            Strength = 15,
            Agility = 16,
            HeavensBlessing = 17,
            DoubleExpTimer = 18,
            CursedTimer = 20,
            Reborn = 22,
            StatusFlag = 25,
            HairStyle = 26,
            XPCircle = 27,
            LuckyTimeTimer = 28,
            ConquerPoints = 29,
            OnlineTraining = 31,
            ExtraBattlePower = 36,
            ArsenalBattlepower = 37,
            Merchant = 38,
            VIPLevel = 39,
            QuizPoints = 40,
            EnlightPoints = 41,
            ClanBattlepower = 42,
            GuildBattlepower = 44,
            BoundConquerPoints = 45,
            RaceShopPoints = 47,
            Contestant = 48,
            AzureShield = 49,
            SecondRebornClass = 50,
            FirsRebornClass = 51,
            Team = 52,
            SoulShackle = 54,
            Fatigue = 55,
            DefensiveStance = 56,
            IncreasePStrike = 59,
            IncreaseMStrike = 60,
            IncreaseImunity = 61,
            IncreaseBreack = 62,
            IncreaseAntiBreack = 63,
            IncreaseMaxHp = 64,
            
            IncreaseMAttack = 66,
            IncreaseFinalPDamage = 67,
            IncreaseFinalMDamage = 68,
            IncreaseFinalPAttack = 69,
            IncreaseFinalMAttack = 70,
            FirstCreditGift = 71,
            ExpProtection = 73,
            DragonFury = 74,
            DragonSwing = 75,
            InnerPowerPotency = 77,
            Sash = 79,
            AvailableSlots = 80,
            UnionMember = 81,
            MilitaryRank = 82,
            UnionRank = 83,
            MilitaryExploits = 84,
            ExtraInventory,
        }

        public const byte
                Hitpoints = 0,
                MaxHitpoints = 1,
                Mana = 2,
                MaxMana = 3,
                Money = 4,
                Experience = 5,
                PKPoints = 6,
                Class = 7,
                Stamina = 8,
                WHMoney = 9,
                Atributes = 10,
                Mesh = 11,
                Level = 12,
                Spirit = 13,
                Vitality = 14,
                Strength = 15,
                Agility = 16,
                HeavensBlessing = 17,
                DoubleExpTimer = 18,
                CursedTimer = 20,
                Reborn = 22,
                StatusFlag = 25,
                HairStyle = 26,
                XPCircle = 27,
                LuckyTimeTimer = 28,
                ConquerPoints = 29,
                OnlineTraining = 31,
                MentorBattlePower = 36,
                Merchant = 38,
                VIPLevel = 39,
                QuizPoints = 40,
                EnlightPoints = 41,
                HonorPoints = 42,
                GuildBattlepower = 44,
                BoundConquerPoints = 45,
                RaceShopPoints = 47,
                MagicDefenderIcone = 49,
                SoulShackle = 54,
                InnerPowerPotency = 77,
                FirsRebornClass = 51,
                SecondRebornClass = 50,
                DefensiveStance = 56,
                DragonSwing = 75,
                Lotus = 78,
                Sash = 79,
                AvailableSlots = 80,
                AuroraLotus = 172,
                FlameLotus = 173,
                lianhuaran01 = 168,
                lianhuaran02 = 169,
                lianhuaran03 = 170,
                mantos = 82,
                mantos1 = 1,
                mantos2 = 2,
                mantos3 = 3,
                mantos4 = 4,
                mantos5 = 5,
                mantos6 = 6,
                mantos7 = 7,
                mantos8 = 8,
                mantos9 = 9,
                mantos10 = 10,
                mantos11 = 11,
                mantos12 = 12,
                mantos13 = 13,
                IncreaseFinalMAttack = 70,
                IncreaseFinalPDamage = 67,
            IncreaseFinalMDamage = 68,
            IncreaseFinalPAttack = 69,
                IncreaseImunity = 61,
                IncreaseAntiBreack = 63,
               IncreasePAttack = 65,
               IncreaseMAttack = 66,
               IncreaseBreack = 62,
               IncreasePStrike = 59,
               IncreaseMStrike = 60,
                lianhuaran04 = 171;
        public const byte ClanShareBp = 42;
        public static byte ExtraInventory;

        byte[] Buffer;
        #region Update
        const byte minBufferSize = 44 + 4;
        public Update(bool Create)
        {
            if (Create)
            {
                Buffer = new byte[minBufferSize + 8];
                WriteUInt16(minBufferSize, 0, Buffer);
                WriteUInt16(10017, 2, Buffer);
                WriteUInt32((uint)Time32.timeGetTime().GetHashCode(), 4, Buffer);
            }
        }

        public uint UID
        {
            get { return BitConverter.ToUInt32(Buffer, 8); }
            set { WriteUInt32(value, 8, Buffer); }
        }
        public uint self
        {
            get { return BitConverter.ToUInt32(Buffer, 12); }
            set { WriteUInt32(value, 12, Buffer); }
        }
        public uint UpdateCount
        {
            get { return BitConverter.ToUInt32(Buffer, 12); }
            set
            {
                byte[] buffer = new byte[minBufferSize + 8 + 20 * value];
                Buffer.CopyTo(buffer, 0);
                WriteUInt16((ushort)(minBufferSize + 20 * value), 0, buffer);
                Buffer = buffer;
                WriteUInt32(value, 12, Buffer);
            }
        }
        public void Append(byte type, double value)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(16 + ((UpdateCount - 1) * 28));
            Writer.WriteUInt32(type, offset, Buffer);
            Writer.WriteUInt64((ulong)(value * 100), offset + 4, Buffer);

        }
        public void Append(byte type, byte value)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(16 + ((UpdateCount - 1) * 2));
            WriteUInt32(type, offset, Buffer);
            WriteUInt64(value, offset + 4, Buffer);
        }
        public void Append(byte type, ushort value)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(16 + ((UpdateCount - 1) * 20));
            WriteUInt32(type, offset, Buffer);
            WriteUInt64(value, offset + 4, Buffer);
        }

        public void AppendFull(byte type, ulong val1, ulong val2, ulong val3, ulong val4)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(16 + ((UpdateCount - 1) * 28));
            WriteUInt32(type, offset, Buffer);
            WriteUInt64(val1, offset + 4, Buffer);
            WriteUInt64(val2, offset + 12, Buffer);
            WriteUInt64(val3, offset + 20, Buffer);
            WriteUInt64(val4, offset + 28, Buffer);
        }
        #region System Activeness
        public static void UpdateActivenessTask(Client.GameState client, byte Task, byte value)
        {
            byte[] Buffer = new byte[12 + 8];
            Writer.Write(12, 0, Buffer);
            Writer.Write(2820, 2, Buffer);//Length
            Writer.Write(3, 4, Buffer);//Unknown
            Writer.Write(1, 5, Buffer);//AmountTasksWillUpdate
            Writer.Write(Task, 6, Buffer);//type
            Writer.Write(0, 10, Buffer);//Completed
            Writer.Write(value, 11, Buffer);//value
            client.Send(Buffer);
        }
        #endregion
        public void PoPAppend(byte type, ulong val1, ulong val2)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(16 + ((UpdateCount - 1) * 20));
            WriteUInt32(type, offset, Buffer);
            WriteUInt64(val1, offset + 8, Buffer);
            WriteUInt64(val2, offset + 16, Buffer);
        }
        public void Append(byte type, uint value)
        {
            UpdateCount++;
            ushort offset = (ushort)(16 + ((UpdateCount - 1) * 32));
            WriteUInt32(type, offset, Buffer);
            WriteUInt64((ulong)value, offset + 4, Buffer);
        }
        public void Append3(byte type, uint value)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(16 + ((UpdateCount - 1) * 20));
            WriteUInt32(type, offset, Buffer);
            WriteUInt64(value, offset + 8, Buffer);
        }
        public void Append4(byte type, uint value)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(16 + ((UpdateCount - 1) * 24));
            WriteUInt32(type, offset, Buffer);
            WriteUInt64(value, offset + 4, Buffer);
        }

        public void Append(byte type, ulong value)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(16 + ((UpdateCount - 1) * 20));
            WriteUInt32(type, offset, Buffer);
            WriteUInt64(value, offset + 4, Buffer);
        }
        public void Append2(byte type, byte value)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(16 + ((UpdateCount - 1) * 20));
            WriteUInt32(type, offset, Buffer);
            WriteUInt64(value, offset + 12, Buffer);
        }
        public void Append2(byte type, ushort value)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(16 + ((UpdateCount - 1) * 20));
            WriteUInt32(type, offset, Buffer);
            WriteUInt64(value, offset + 12, Buffer);
        }
        public void Append2(byte type, uint value)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(16 + ((UpdateCount - 1) * 20));
            WriteUInt32(type, offset, Buffer);
            WriteUInt64(value, offset + 12, Buffer);
        }

        public void Append2(byte type, ulong value)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(16 + ((UpdateCount - 1) * 20));
            WriteUInt32(type, offset, Buffer);
            WriteUInt64(value, offset + 12, Buffer);
        }

        public void Clear()
        {
            byte[] buffer = new byte[minBufferSize + 8];
            Writer.Write(minBufferSize, 0, Buffer);
            Writer.Write(10017, 2, Buffer);
            Write(UID, 8, buffer);
            Write((uint)Time32.timeGetTime().GetHashCode(), 4, Buffer);
            Buffer = buffer;
        }

        public List<UpdateStruct> Updates
        {
            get
            {
                List<UpdateStruct> structs = new List<UpdateStruct>();
                ushort offset = 16;
                if (UpdateCount > 0)
                {
                    for (int c = 0; c < UpdateCount; c++)
                    {
                        UpdateStruct st = new UpdateStruct();
                        st.Type = BitConverter.ToUInt32(Buffer, offset); offset += 4;
                        st.Value1 = BitConverter.ToUInt64(Buffer, offset); offset += 8;
                        st.Value2 = BitConverter.ToUInt64(Buffer, offset); offset += 8;
                        structs.Add(st);
                    }
                }
                return structs;
            }
        }

        public byte[] ToArray()
        {
            return Buffer;
        }

        public void Deserialize(byte[] buffer)
        {
            Buffer = buffer;
        }

        public void Send(Client.GameState client)
        {
            client.Send(Buffer);
        }
        public uint Energy
        {
            get { return BitConverter.ToUInt32(Buffer, 56); }
            set
            {
                Write(value, 56, Buffer);
            }
        }
        public void Append(byte type, byte value, byte second, byte second2, byte second3, byte second4, byte second5, byte second6, byte second7)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(UpdateCount * 16);//12
            WriteUInt32(type, offset, Buffer);
            WriteUInt64(value, offset + 4, Buffer);
            WriteByte(second, offset + 12, Buffer);
            WriteByte(second2, offset + 13, Buffer);
            WriteByte(second3, offset + 14, Buffer);
            WriteByte(second4, offset + 15, Buffer);
            WriteByte(second5, offset + 16, Buffer);
            WriteByte(second6, offset + 17, Buffer);
            WriteByte(second7, offset + 18, Buffer);
        }
        public void SwitchWindwalker(uint type, byte value)
        {
            UpdateCount = UpdateCount + 0;
            ushort offset = 16;
            Write(type, offset, Buffer);
            Writer.Write(value, offset + 4, Buffer);
        }
        public void Append(ulong val1, ulong val2, ulong val3, uint val4, uint val5, uint val6, uint val7)
        {
            WriteUInt32(val4, 24, Buffer);
            WriteUInt32(val6, 32, Buffer);
        }
        public void Append(byte type, uint[] value)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(16 + (UpdateCount - 1) * 20);
            WriteUInt32(type, offset, Buffer);
            for (byte x = 0; x < value.Length; x++)
                WriteUInt32(value[x], (ushort)((offset + 4) + x * 4), Buffer);
        }
        public byte[] PStrike(Entity attacker)//Done
        {
            byte[] buffer = new byte[96];
            Writer.WriteUInt16(88, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(attacker.UID, 8, buffer);
            Writer.WriteUInt32(2, 12, buffer);
            Writer.WriteInt32(25, 16, buffer);
            Writer.WriteInt32(2, 37, buffer);
            Writer.WriteInt32(59, 40, buffer);
            Writer.WriteInt32(137, 44, buffer);
            Writer.WriteInt32(80, 48, buffer);
            Writer.WriteInt32(150, 52, buffer);
            return buffer;
        }
        public byte[] MStrike(Entity attacker)//Done
        {
            byte[] buffer = new byte[96];
            Writer.WriteUInt16(88, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(attacker.UID, 8, buffer);
            Writer.WriteUInt32(2, 12, buffer);
            Writer.WriteInt32(25, 16, buffer);
            Writer.WriteInt32(2, 37, buffer);
            Writer.WriteInt32(60, 40, buffer);
            Writer.WriteInt32(137, 44, buffer);
            Writer.WriteInt32(80, 48, buffer);
            Writer.WriteInt32(150, 52, buffer);
            return buffer;
        }
        public byte[] Immunity(Entity attacker)//Done
        {
            byte[] buffer = new byte[96];
            Writer.WriteUInt16(88, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(attacker.UID, 8, buffer);
            Writer.WriteUInt32(2, 12, buffer);
            Writer.WriteInt32(25, 16, buffer);
            Writer.WriteInt32(2, 37, buffer);
            Writer.WriteInt32(61, 40, buffer);
            Writer.WriteInt32(137, 44, buffer);
            Writer.WriteInt32(80, 48, buffer);
            Writer.WriteInt32(150, 52, buffer);
            return buffer;
        }
        public byte[] Break(Entity attacker)//Done
        {
            byte[] buffer = new byte[96];
            Writer.WriteUInt16(88, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(attacker.UID, 8, buffer);
            Writer.WriteUInt32(2, 12, buffer);
            Writer.WriteInt32(25, 16, buffer);
            Writer.WriteInt32(2, 37, buffer);
            Writer.WriteInt32(62, 40, buffer);
            Writer.WriteInt32(137, 44, buffer);
            Writer.WriteInt32(80, 48, buffer);
            Writer.WriteInt32(150, 52, buffer);
            return buffer;
        }
        public byte[] Antibreak(Entity attacker)//Done
        {
            byte[] buffer = new byte[96];
            Writer.WriteUInt16(88, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(attacker.UID, 8, buffer);
            Writer.WriteUInt32(2, 12, buffer);
            Writer.WriteInt32(25, 16, buffer);
            Writer.WriteInt32(2, 37, buffer);
            Writer.WriteInt32(63, 40, buffer);
            Writer.WriteInt32(137, 44, buffer);
            Writer.WriteInt32(80, 48, buffer);
            Writer.WriteInt32(150, 52, buffer);
            return buffer;
        }
        public byte[] MaxHP(Entity attacker)//Unknown
        {
            byte[] buffer = new byte[96];
            Writer.WriteUInt16(88, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(attacker.UID, 8, buffer);
            Writer.WriteUInt32(2, 12, buffer);
            Writer.WriteInt32(25, 16, buffer);
            Writer.WriteInt32(2, 37, buffer);
            Writer.WriteInt32(64, 40, buffer);
            Writer.WriteInt32(137, 44, buffer);
            Writer.WriteInt32(80, 48, buffer);
            Writer.WriteInt32(3000, 52, buffer);
            return buffer;
        }
        public byte[] immunizecontrol(Entity attacker)//Done
        {
            byte[] buffer = new byte[96];
            Writer.WriteUInt16(88, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(attacker.UID, 8, buffer);
            Writer.WriteUInt32(2, 12, buffer);
            Writer.WriteInt32(25, 16, buffer);
            Writer.WriteInt32(2, 37, buffer);
            Writer.WriteInt32(65, 40, buffer);
            Writer.WriteInt32(137, 44, buffer);
            Writer.WriteInt32(80, 48, buffer);
            Writer.WriteInt32(3000, 52, buffer);
            return buffer;
        }
        public byte[] immunizeall(Entity attacker)//Done
        {
            byte[] buffer = new byte[96];
            Writer.WriteUInt16(88, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(attacker.UID, 8, buffer);
            Writer.WriteUInt32(2, 12, buffer);
            Writer.WriteInt32(25, 16, buffer);
            Writer.WriteInt32(2, 37, buffer);
            Writer.WriteInt32(66, 40, buffer);
            Writer.WriteInt32(137, 44, buffer);
            Writer.WriteInt32(80, 48, buffer);
            Writer.WriteInt32(3000, 52, buffer);
            return buffer;
        }
        public byte[] FinalPDamage(Entity attacker)//Done
        {
            byte[] buffer = new byte[96];
            Writer.WriteUInt16(88, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(attacker.UID, 8, buffer);
            Writer.WriteUInt32(2, 12, buffer);
            Writer.WriteInt32(25, 16, buffer);
            Writer.WriteInt32(2, 37, buffer);
            Writer.WriteInt32(67, 40, buffer);
            Writer.WriteInt32(137, 44, buffer);
            Writer.WriteInt32(80, 48, buffer);
            Writer.WriteInt32(3000, 52, buffer);
            return buffer;
        }
        public byte[] FinalMDamage(Entity attacker)//Done
        {
            byte[] buffer = new byte[96];
            Writer.WriteUInt16(88, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(attacker.UID, 8, buffer);
            Writer.WriteUInt32(2, 12, buffer);
            Writer.WriteInt32(25, 16, buffer);
            Writer.WriteInt32(2, 37, buffer);
            Writer.WriteInt32(68, 40, buffer);
            Writer.WriteInt32(137, 44, buffer);
            Writer.WriteInt32(80, 48, buffer);
            Writer.WriteInt32(3000, 52, buffer);
            return buffer;
        }
        public byte[] FinalPAttack(Entity attacker)//Done
        {
            byte[] buffer = new byte[96];
            Writer.WriteUInt16(88, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(attacker.UID, 8, buffer);
            Writer.WriteUInt32(2, 12, buffer);
            Writer.WriteInt32(25, 16, buffer);
            Writer.WriteInt32(2, 37, buffer);
            Writer.WriteInt32(69, 40, buffer);
            Writer.WriteInt32(137, 44, buffer);
            Writer.WriteInt32(80, 48, buffer);
            Writer.WriteInt32(3000, 52, buffer);
            return buffer;
        }
        public byte[] FinalMAttack(Entity attacker)//Done
        {
            byte[] buffer = new byte[96];
            Writer.WriteUInt16(88, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(attacker.UID, 8, buffer);
            Writer.WriteUInt32(2, 12, buffer);
            Writer.WriteInt32(25, 16, buffer);
            Writer.WriteInt32(2, 37, buffer);
            Writer.WriteInt32(70, 40, buffer);
            Writer.WriteInt32(137, 44, buffer);
            Writer.WriteInt32(80, 48, buffer);
            Writer.WriteInt32(3000, 52, buffer);
            return buffer;
        }
        public void Append(byte type, uint Flag, uint Time, uint Dmg, uint Level)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(16 + (UpdateCount - 1) * 28);
            WriteUInt32(type, offset, Buffer);
            WriteUInt32(Flag, (ushort)(offset + 4), Buffer);
            WriteUInt32(Time, (ushort)(offset + 8), Buffer);
            WriteUInt32(Dmg, (ushort)(offset + 12), Buffer);
            WriteUInt32(Level, (ushort)(offset + 16), Buffer);
        }
        public void xAzureShield(Entity Entity, int Dmg, byte SpellLevel, byte Time_)
        {
            /*byte[] buffer = new byte[84 + 4 + 8];
            Writer.WriteUInt16(84 + 4, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(Entity.UID, 4 + 4, buffer);
            Writer.WriteUInt32(2, 8 + 4, buffer);
            Writer.WriteInt32(25, 12 + 4, buffer);
            Writer.WriteUInt16(2, 20 + 4, buffer);
            Writer.WriteByte(0x20, 27 + 4, buffer);
            Writer.WriteUInt64(Entity.StatusFlag, 16 + 4, buffer);
            Writer.WriteUInt64(Entity.StatusFlag2, 16 + 4 + 8, buffer);
            Writer.WriteUInt32(0x31, 36 + 4, buffer);
            Writer.WriteUInt32(93, 40 + 4, buffer);
            Writer.WriteInt32(Time_, 44 + 4, buffer);
            Writer.WriteInt32(Dmg, 48 + 4, buffer);
            Writer.WriteUInt32(SpellLevel, 52 + 4, buffer);*/
            byte[] buffer = new byte[84 + 4 + 8];
            Writer.WriteUInt16(84 + 4, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(Entity.UID, 4 + 4, buffer);
            Writer.WriteUInt32(2, 8 + 4, buffer);
            Writer.WriteInt32(25, 12 + 4, buffer);
            Writer.WriteUInt16(2, 20 + 4, buffer);
            Writer.WriteByte(0x20, 27 + 4, buffer);
            Writer.WriteUInt64(Entity.StatusFlag, 16 + 4, buffer);
            Writer.WriteUInt64(Entity.StatusFlag2, 16 + 4 + 8, buffer);
            Writer.WriteUInt32(0x31, 36 + 4, buffer);
            Writer.WriteUInt32(93, 40 + 4, buffer);
            Writer.WriteInt32(Time_, 44 + 4, buffer);
            Writer.WriteInt32(Dmg, 48 + 4, buffer);
            Writer.WriteUInt32(SpellLevel, 52 + 4, buffer);
            if (Kernel.GamePool.ContainsKey(Entity.UID))
            {
                Kernel.GamePool[Entity.UID].Send(buffer);
            }
        }
        public void xSoulShackle(Entity Entity, int Dmg, byte SpellLevel, byte Time_)
        {
            /*byte[] buffer = new byte[84 + 4 + 8];
            Writer.WriteUInt16(84 + 4, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(Entity.UID, 4 + 4, buffer);
            Writer.WriteUInt32(2, 8 + 4, buffer);
            Writer.WriteInt32(25, 12 + 4, buffer);
            Writer.WriteUInt64(Entity.StatusFlag, 16 + 4, buffer);
            Writer.WriteUInt64(Entity.StatusFlag2, 16 + 4 + 8, buffer);
            Writer.WriteUInt32(0x80, 29 + 4, buffer);
            Writer.WriteUInt32(54, 36 + 4, buffer);
            Writer.WriteUInt32(111, 40 + 4, buffer);
            Writer.WriteInt32(Time_, 44 + 4, buffer);
            //     Writer.WriteUInt32((uint)Dmg, 44, buffer);//10
            Writer.WriteUInt64(SpellLevel, 48 + 4, buffer);*/
            byte[] buffer = new byte[84 + 4 + 8];
            Writer.WriteUInt16(84 + 4, 0, buffer);
            Writer.WriteUInt16(10017, 2, buffer);
            Writer.WriteUInt32(Entity.UID, 4 + 4, buffer);
            Writer.WriteUInt32(2, 8 + 4, buffer);
            Writer.WriteInt32(25, 12 + 4, buffer);
            Writer.WriteUInt64(Entity.StatusFlag, 16 + 4, buffer);
            Writer.WriteUInt64(Entity.StatusFlag2, 16 + 4 + 8, buffer);
            Writer.WriteUInt32(0x80, 29 + 4, buffer);
            Writer.WriteUInt32(54, 36 + 4, buffer);
            Writer.WriteUInt32(111, 40 + 4, buffer);
            Writer.WriteInt32(Time_, 44 + 4, buffer);
            //     Writer.WriteUInt32((uint)Dmg, 44, buffer);//10
            if (Kernel.GamePool.ContainsKey(Entity.UID))
            {
                Kernel.GamePool[Entity.UID].Send(buffer);
            }
        }

        public enum AuraDataTypes
        {
            Add = 3,
            Remove = 2
        }
        public enum AuraType
        {
            EarthAura = 7,
            FendAura = 2,
            FireAura = 6,
            MagicDefender = 8,
            MetalAura = 3,
            TyrantAura = 1,
            WaterAura = 5,
            WoodAura = 4
        }
        public void Aura(Entity Entity, AuraDataTypes state, AuraType AuraType, Database.SpellInformation spell)
        {
            Aura(Entity, state, AuraType, spell.Level, spell.Power);
        }
        public void Aura(Entity Entity, AuraDataTypes state, AuraType AuraType, uint Level, uint Power)
        {
            //Update update = new Update(true);
            //update.UID = Entity.UID;
            //update.Append(52, 1320);
            //Entity.Owner.Send(update);

            byte[] buffer = new byte[40];
            Writer.WriteUInt16(32, 0, buffer);
            Writer.WriteUInt16(2410, 2, buffer);
            Writer.WriteUInt32((uint)state, 8, buffer);
            Writer.WriteUInt32(Entity.UID, 12, buffer);
            Writer.WriteUInt32((uint)AuraType, 16, buffer);
            Writer.WriteUInt32(Level, 20, buffer);
            Writer.WriteUInt32(Power, 24, buffer);
            Writer.WriteUInt32(Power, 28, buffer);

            if (Kernel.GamePool.ContainsKey(Entity.UID))
            {
                Kernel.GamePool[Entity.UID].Send(buffer);
            }
        }

        public void Append(uint type, uint Flag, uint Time, uint Dmg, uint Level)
        {
            UpdateCount = UpdateCount + 1;
            ushort offset = (ushort)(16 + (UpdateCount - 1) * 28);
            WriteUInt32(type, offset, Buffer);//12
            WriteUInt32(Flag, (ushort)(offset + 4), Buffer);//16
            WriteUInt32(Time, (ushort)(offset + 8), Buffer);
            WriteUInt32(Dmg, (ushort)(offset + 12), Buffer);
            WriteUInt32(Level, (ushort)(offset + 16), Buffer);
        }
        #endregion
    }
}
