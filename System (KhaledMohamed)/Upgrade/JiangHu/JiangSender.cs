namespace KhaledMohamed.Network.GamePackets
{
    using KhaledMohamed.Client;
    using KhaledMohamed.Interfaces;
    using KhaledMohamed.Network;
    using System;

    internal class JiangSender : Writer, IPacket
    {
        private byte[] Buffer = new byte[28];
        public const byte creat = 12;
        public const byte load = 7;

        public JiangSender(uint Create)
        {
            Writer.WriteUInt16(20, 0, this.Buffer);
            Writer.WriteUInt16(2702, 2, this.Buffer);
            this.Buffer[15] = 2;
            Writer.WriteUInt32(Create, 4, this.Buffer);
        }

        public void Deserialize(byte[] buffer)
        {
            this.Buffer = buffer;
        }

        public void Send(GameState client)
        {
            client.Send(this.Buffer);
        }

        public byte[] ToArray()
        {
            return this.Buffer;
        }

        public byte NewPower
        {
            get
            {
                return this.Buffer[14];
            }
            set
            {
                this.Buffer[14] = value;
            }
        }

        public byte NewStaer
        {
            get
            {
                return this.Buffer[13];
            }
            set
            {
                this.Buffer[13] = value;
            }
        }

        public byte Stagenom
        {
            get
            {
                return this.Buffer[11];
            }
            set
            {
                this.Buffer[11] = value;
            }
        }

        public byte Starnom
        {
            get
            {
                return this.Buffer[10];
            }
            set
            {
                this.Buffer[10] = value;
            }
        }
    }
}

