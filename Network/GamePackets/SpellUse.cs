using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;

namespace KhaledMohamed.Network.GamePackets
{
    public class Attacked { public ushort X, Y; public KhaledMohamed.Game.Enums.ConquerAngle Facing;}
    public unsafe class TryTrip : Interfaces.IPacket
    {
        public class DamageClass
        {
            public uint Damage;
            public bool Hit;
            public Attack.AttackEffects1 Eff1;
            public Attack.AttackEffects2 Eff2;
            public static implicit operator uint(DamageClass dmg)
            {
                return dmg.Damage;
            }
            public static implicit operator DamageClass(uint dmg)
            {
                return new DamageClass()
                {
                    Damage = dmg,
                    Hit = true
                };
            }
        }
        byte[] Buffer;
        internal TryTrip AddTarget(uint uid, DamageClass damage, Attack attack)
        {
            if (attack != null)
            {
                damage.Eff1 = attack.Effect1;
                damage.Eff2 = attack.Effect2;
            }
            Targets.Add(uid, damage);
            return this;
        }
        public Attack.AttackEffects1 Effect1
        {
            get;
            set;
        }
        public Attack.AttackEffects2 Effect2
        {
            get;
            set;
        }
        public TryTrip(bool Create)
        {
            if (Create)
            {
                Buffer = new byte[8 + 152];
                Writer.Write(152, 0, Buffer);
                Writer.Write((ushort)1105, 2, Buffer);
            }
        }
        public uint Attacker
        {
            get { return BitConverter.ToUInt32(Buffer, 4); }
            set { Writer.Write(value, 4, Buffer); }
        }
        public uint Attacked
        {
            get { return BitConverter.ToUInt32(Buffer, 8); }
            set { Writer.Write(value, 8, Buffer); }
        }
        public ushort SpellID
        {
            get { return BitConverter.ToUInt16(Buffer, 12); }
            set { Writer.Write(value, 12, Buffer); }
        }
        public ushort SpellLevel
        {
            get { return BitConverter.ToUInt16(Buffer, 14); }
            set { Writer.Write(value, 14, Buffer); }
        }
        public SafeDictionary<uint, DamageClass> Targets = new SafeDictionary<uint, DamageClass>();
        public void Deserialize(byte[] buffer)
        {
            this.Buffer = buffer;
        }
        public uint Damage = 0;
        public byte[] ToArray()
        {
            Writer.Write(3, 19, Buffer);
            ushort offset = 24;
            for (int x = 0; x < 3; x++)
            {
                Writer.Write(Attacked, offset, Buffer); offset += 4;
                Writer.Write(Damage / 3, offset, Buffer); offset += 4;
                Writer.Write((ulong)0, offset, Buffer); offset += 8;
                offset += 16;
            }


            return Buffer;
        }
        public void Send(Client.GameState client)
        {
            client.Send(Buffer);
        }
    }
    public class SpellUse : Interfaces.IPacket
    {
        public class DamageClass
        {
            public uint Damage;
            public bool Hit;
            public ushort newX, newY;
            public Attack.AttackEffects1 Eff1;
            public Attack.AttackEffects2 Eff2;

            public static implicit operator uint(SpellUse.DamageClass dmg)
            {
                return dmg.Damage;
            }

            public static implicit operator SpellUse.DamageClass(uint dmg)
            {
                return new SpellUse.DamageClass { Damage = dmg, Hit = true };
            }
        }
        byte[] Buffer;

        public SpellUse(bool Create)
        {
            if (Create)
            {
                Buffer = new byte[28];
                Writer.Write(20, 0, Buffer);
                Writer.Write(1105, 2, Buffer);
            }
        }
        public byte SoulLevel
        {
            get { return Buffer[20]; }
            set { Writer.Write(value, 20, Buffer); }
        }
        public byte SoulType
        {
            get { return Buffer[21]; }
            set { Writer.Write(value, 21, Buffer); }
        }
        public uint Attacker
        {
            get { return BitConverter.ToUInt32(Buffer, 4); }
            set { Writer.Write(value, 4, Buffer); }
        }
        public uint Attacker1
        {
            get { return BitConverter.ToUInt32(Buffer, 8); }
            set { Writer.Write(value, 8, Buffer); }
        }

        public ushort X
        {
            get { return BitConverter.ToUInt16(Buffer, 8); }
            set { Writer.Write(value, 8, Buffer); }
        }

        public ushort Y
        {
            get { return BitConverter.ToUInt16(Buffer, 10); }
            set { Writer.Write(value, 10, Buffer); }
        }
        public ushort SpellID
        {
            get { return BitConverter.ToUInt16(Buffer, 12); }
            set { Writer.Write(value, 12, Buffer); }
        }

        public ushort SpellLevel
        {
            get { return BitConverter.ToUInt16(Buffer, 14); }
            set { Writer.Write(value, 14, Buffer); }
        }
        public ushort SpellEffect
        {
            get { return BitConverter.ToUInt16(Buffer, 20); }
            set { Writer.Write(value, 20, Buffer); }
        }
        public byte LevelHu
        {
            get { return Buffer[18]; }
            set
            {
                Buffer[18] = value;
            }
        }
        public byte SpecialEffect
        {
            get { return Buffer[20]; }
            set
            {

                Buffer[20] = value;
            }
        }
        public Attack.AttackEffects1 Effect1
        {
            get;
            set;
        }
        public Attack.AttackEffects2 Effect2
        {
            get;
            set;
        }
        public SafeDictionary<uint, DamageClass> Targets = new SafeDictionary<uint, DamageClass>();
        public void Deserialize(byte[] buffer)
        {
            this.Buffer = buffer;
        }
        const int TargetLimit = 30;
        public byte[] ToArray()
        {
            if (Targets.Count <= TargetLimit)
            {
                byte[] buffer = new byte[64 + Targets.Count * 32];
                Writer.Write((ushort)(buffer.Length - 8), 0, buffer);
                Writer.Write(1105, 2, buffer);
                Writer.Write(Attacker, 4, buffer);
                Writer.Write(X, 8, buffer);
                Writer.Write(Y, 10, buffer);
                Writer.Write(SpellID, 12, buffer);
                Writer.Write(SpellLevel, 14, buffer);

                if (Kernel.GamePool.ContainsKey(Attacker))
                    if (Kernel.GamePool[Attacker].Spells != null)
                        if (Kernel.GamePool[Attacker].Spells[SpellID] != null)
                            LevelHu = Kernel.GamePool[Attacker].Spells[SpellID].LevelHu2;
                Writer.Write(LevelHu, 18, buffer);


                Writer.Write((uint)(Targets.Count), 19, buffer);
                Writer.Write(SpellEffect, 20, buffer);

                ushort offset = 24;
                foreach (KeyValuePair<uint, DamageClass> target in Targets)
                {
                    Writer.Write(target.Key, offset, buffer); offset += 4;
                    Writer.Write(target.Value.Damage, offset, buffer); offset += 4;
                    Writer.Write(target.Value.Hit, offset, buffer); offset += 4;
                    Writer.Write((Byte)target.Value.Eff1, offset, buffer); offset += 1;
                    Writer.Write((Byte)target.Value.Eff2, offset, buffer); offset += 1;
                    offset += 6;
                    Writer.Write(target.Value.newX, offset, buffer); offset += 4;
                    Writer.Write(target.Value.newY, offset, buffer); offset += 8;
                }
                return buffer;
            }
            else
            {
                using (MemoryStream stream = new MemoryStream())
                using (BinaryWriter writer = new BinaryWriter(stream))
                {
                    var array = Targets.ToArray();
                    for (int i = 0; i < array.Length; i += TargetLimit)
                    {
                        int targets = array.Length - i;
                        if (targets > TargetLimit) targets = TargetLimit;

                        byte[] buffer = new byte[61 + targets * 32];
                        Writer.Write((ushort)(buffer.Length - 8), 0, buffer);
                        Writer.Write(1105, 2, buffer);
                        Writer.Write(Attacker, 4, buffer);
                        Writer.Write(X, 8, buffer);
                        Writer.Write(Y, 10, buffer);
                        Writer.Write(SpellID, 12, buffer);
                        Writer.Write(SpellLevel, 14, buffer);

                        if (Kernel.GamePool.ContainsKey(Attacker))
                            if (Kernel.GamePool[Attacker].Spells != null)
                                if (Kernel.GamePool[Attacker].Spells[SpellID] != null)
                                    LevelHu = Kernel.GamePool[Attacker].Spells[SpellID].LevelHu2;
                        Writer.Write(LevelHu, 18, buffer);



                        Writer.Write((uint)(targets), 19, buffer);
                        ushort offset = 24;
                        for (int j = 0; j < targets; j++)
                        {
                            KeyValuePair<uint, DamageClass> target = array[i + j];
                            Writer.Write(target.Key, offset, buffer); offset += 4;
                            Writer.Write(target.Value.Damage, offset, buffer); offset += 4;
                            Writer.Write(target.Value.Hit, offset, buffer); offset += 4;
                            Writer.Write((Byte)target.Value.Eff1, offset, buffer); offset += 1;
                            Writer.Write((Byte)target.Value.Eff2, offset, buffer); offset += 1;
                            offset += 6;
                            Writer.Write(target.Value.newX, offset, buffer); offset += 4;
                            Writer.Write(target.Value.newY, offset, buffer); offset += 8;
                        }
                        Writer.Write("TQServer", buffer.Length - 8, buffer);
                        writer.Write(buffer, 0, buffer.Length);
                    }
                    return stream.ToArray();
                }
            }
        }
        public void Send(Client.GameState client)
        {
            client.Send(Buffer);
        }
        internal SpellUse AddTarget(uint UID, DamageClass damage, Attack attack)
        {
            if (attack != null)
            {
                damage.Eff1 = attack.Effect1;
                damage.Eff2 = attack.Effect2;
            }
            Targets.Add(UID, damage);
            return this;
        }
        internal SpellUse AddTarget(Interfaces.IMapObject obj, DamageClass damage, Attack attack)
        {
            if (attack != null)
            {
                damage.Eff1 = attack.Effect1;
                damage.Eff2 = attack.Effect2;
            }
            if (obj.MapObjType == Game.MapObjectType.SobNpc)
            {
                var attacked = obj as SobNpcSpawn;
                Targets.Add(attacked.UID, damage);
            }
            else if (obj.MapObjType == Game.MapObjectType.Entity || obj.MapObjType == Game.MapObjectType.Monster)
            {
                var attacked = obj as Game.Entity;
                Targets.Add(attacked.UID, damage);
            }
            return this;
        }
    }
}