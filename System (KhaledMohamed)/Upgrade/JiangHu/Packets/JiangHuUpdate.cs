
using KhaledMohamed;
using KhaledMohamed.Network;
using System;
namespace KhaledMohamed.Network.GamePackets
{
    public class JiangHuUpdate : KhaledMohamed.Network.Writer
    {
        private byte[] packet = new byte[28];

        public JiangHuUpdate()
        {
            KhaledMohamed.Network.Writer.WriteUInt16(20, 0, this.packet);
            KhaledMohamed.Network.Writer.WriteUInt16(0xa8e, 2, this.packet);
        }

        public byte[] ToArray()
        {
            return this.packet;
        }

        public ushort Atribute
        {
            get
            {
                return KhaledMohamed.BitConverter.ToUInt16(this.packet, 13);
            }
            set
            {
                KhaledMohamed.Network.Writer.WriteUInt16(value, 13, this.packet);
            }
        }

        public uint FreeCourse
        {
            get
            {
                return KhaledMohamed.BitConverter.ToUInt32(this.packet, 4);
            }
            set
            {
                KhaledMohamed.Network.Writer.WriteUInt32(value, 4, this.packet);
            }
        }

        public byte FreeTimeTodeyUsed
        {
            get
            {
                return this.packet[15];
            }
            set
            {
                KhaledMohamed.Network.Writer.WriteByte(value, 15, this.packet);
            }
        }

        public uint RoundBuyPoints
        {
            get
            {
                return KhaledMohamed.BitConverter.ToUInt32(this.packet, 16);
            }
            set
            {
                KhaledMohamed.Network.Writer.WriteUInt32(value, 16, this.packet);
            }
        }

        public byte Stage
        {
            get
            {
                return this.packet[11];
            }
            set
            {
                KhaledMohamed.Network.Writer.WriteByte(value, 11, this.packet);
            }
        }

        public byte Star
        {
            get
            {
                return this.packet[10];
            }
            set
            {
                KhaledMohamed.Network.Writer.WriteByte(value, 10, this.packet);
            }
        }
    }
}

