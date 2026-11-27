using System;

namespace KhaledMohamed.Network.GamePackets
{
    public class Attack : Interfaces.IPacket
    {
        public bool weaponspell = false;
        public const uint Melee = 2,
            MarriageRequest = 8,
            MarriageAccept = 9,
            Kill = 14,
            Magic = 24,
            Reflect = 26,
            Dash = 27,
            Ranged = 28,
            MonkMelee = 34,
            MerchantAccept = 40,
            MerchantRefuse = 41,
            MerchantProgress = 42,
            Scapegoat = 43,
            CounterKillSwitch = 44,
            FatalStrike = 45,
            ShowUseSpell = 52,
            InteractionRequest = 46,
            InteractionAccept = 47,
            InteractionRefuse = 48,
            InteractionEffect = 49,
            InteractionStopEffect = 50,
            SkillMove = 53;


        private byte[] Buffer;

        public Attack(bool Create)
        {
            if (Create)
            {
                Buffer = new byte[52];
                Writer.Write(Buffer.Length - 8, 0, Buffer);
                Writer.Write(1022, 2, Buffer);
                Writer.Write((uint)Time32.timeGetTime().GetHashCode(), 4, Buffer);
            }
        }

        public int TimeSpam
        {
            get { return BitConverter.ToInt32(Buffer, 4); }
            set { Writer.Write(value, 4, Buffer); }
        }
        public int TimeSpam2
        {
            get { return BitConverter.ToInt32(Buffer, 8); }
            set { Writer.Write(value, 8, Buffer); }
        }

        public uint Attacker
        {
            get { return BitConverter.ToUInt32(Buffer, 12); }
            set { Writer.Write(value, 12, Buffer); }
        }
        public uint Attacked
        {
            get { return BitConverter.ToUInt32(Buffer, 16); }
            set { Writer.Write(value, 16, Buffer); }
        }

        public ushort X
        {
            get { return BitConverter.ToUInt16(Buffer, 20); }
            set { Writer.Write(value, 20, Buffer); }
        }

        public ushort Y
        {
            get { return BitConverter.ToUInt16(Buffer, 22); }
            set { Writer.Write(value, 22, Buffer); }
        }

        public uint AttackType
        {
            get { return BitConverter.ToUInt32(Buffer, 24); }
            set { Writer.Write(value, 24, Buffer); }
        }

        public uint Damage
        {
            get { return BitConverter.ToUInt32(Buffer, 28); }
            set { Writer.Write(value, 28, Buffer); }
        }
        public ushort SpellID
        {
            get { return BitConverter.ToUInt16(Buffer, 28); }
            set { Writer.Write(value, 28, Buffer); }
        }
        public ushort MagicType
        {
            get { return (ushort)Damage; }
            set { Damage = (uint)((MagicLevel << 16) | value); }
        }
        public ushort MagicLevel
        {
            get { return (ushort)(Damage >> 16); }
            set { Damage = (uint)((value << 16) | MagicType); }
        }

        public ushort KOCount
        {
            get { return BitConverter.ToUInt16(Buffer, 30); }
            set { Writer.Write(value, 30, Buffer); }
        }

        public uint ResponseDamage
        {
            get { return BitConverter.ToUInt32(Buffer, 32); }
            set { Writer.Write(value, 32, Buffer); }
        }

        public AttackEffects1 Effect1
        {
            get { return (AttackEffects1)Buffer[36]; }
            set { Buffer[36] = (Byte)value; }
        }

        public AttackEffects2 Effect2
        {
            get { return (AttackEffects2)Buffer[37]; }
            set { Buffer[37] = (Byte)value; }
        }

        [Flags]
        public enum AttackEffects1 : ulong
        {
            None = 0,
            Block = 1UL << 0,
            Penetration = 1UL << 1,
            CriticalStrike = 1UL << 2,
            Immu = 1UL << 3,
            MetalResist = 1UL << 4,
            Break = 0x0A,
            WoodResist = 1UL << 5,
            WaterResist = 1UL << 6,
            FireResist = 1UL << 7,
            EarthResist = 1UL << 8,
            StudyPoints = 1UL << 9,
            LuckyStrike = 1UL << 10,
        }
        [Flags]
        public enum AttackEffects2 : byte
        {
            None = 0x0,
            EarthResist = 0x1,
            StudyPoints = 0x2,
        }

        public bool Decoded = false;
        public bool CheakWeponSpell = false;

        public void Deserialize(byte[] buffer)
        {
            this.Buffer = buffer;
        }

        public byte[] ToArray()
        {
            return Buffer;
        }

        public void Send(Client.GameState client)
        {
            client.Send(Buffer);
        }

        public uint dwParam
        {
            get { return BitConverter.ToUInt32(Buffer, 28); }
            set { Writer.Write(value, 28, Buffer); }
        }
        public static uint Shield { get; set; }

        public ushort SkillName { get; set; }
    }
}