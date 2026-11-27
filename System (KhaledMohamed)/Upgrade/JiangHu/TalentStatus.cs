namespace KhaledMohamed.Network.GamePackets
{
    using KhaledMohamed.Client;
    using KhaledMohamed.Interfaces;
    using KhaledMohamed.Network;
    using System;
    using System.Runtime.InteropServices;
    using System.Text;

    internal class TalentStatus : Writer, IPacket
    {
        private byte[] Buffer;
        public const byte creat = 14;
        public const byte load = 7;
        public System.Collections.Generic.List<string> Texts = new System.Collections.Generic.List<string>();
        public TalentStatus()
        {

        }
        public TalentStatus(uint UID)
        {
            this.Buffer = new byte[30];
            Writer.WriteUInt16(22, 0, this.Buffer);
            Writer.WriteUInt16(2700, 2, this.Buffer);
            this.Buffer[5] = 3;
            this.Buffer[6] = 7;
            this.Buffer[0x10] = 1;
            //this.Buffer[0x11] = 0x31;
            this.Buffer[14] = 1;
            Writer.WriteString(UID.ToString(), 7, this.Buffer);
        }
        private uint Double(string[] dat)
        {
            uint num = 0;
            foreach (string str in dat)
            {
                num += (byte)str.Length;
            }
            return (num + ((uint)dat.Length));
        }
        public void DoIt()
        {
            this.Buffer = new byte[(this.Double(Texts.ToArray()) + 7) + 8];
            Writer.WriteUInt16((ushort)(Buffer.Length - 8), 0, this.Buffer);
            Writer.WriteUInt16(2700, 2, this.Buffer);
            KhaledMohamed.Network.Writer.WriteByte((byte)this.Texts.Count, 5, this.Buffer);
            ushort offset = 6;
            for (ushort i = 0; i < this.Texts.Count; i = (ushort)(i + 1))
            {
                string arg = this.Texts[i];
                KhaledMohamed.Network.Writer.WriteByte((byte)arg.Length, offset, this.Buffer);
                KhaledMohamed.Network.Writer.WriteString(arg, (ushort)(offset + 1), this.Buffer);
                offset = (ushort)(offset + ((ushort)(arg.Length + 1)));
            }
        }
        public string Mode
        {
            get
            {
                return Encoding.Default.GetString(this.Buffer, 1, this.Buffer[15]);
            }
            set
            {
                Writer.WriteString(value, 15, this.Buffer);
            }
        }
        public byte Type
        {
            get
            {
                return this.Buffer[4];
            }
            set
            {
                this.Buffer[4] = value;
            }
        }
        public byte Talent
        {
            get
            {
                return this.Buffer[15];
            }
            set
            {
                this.Buffer[15] = value;
            }
        }
        public string JiangActive
        {
            get
            {
                return Encoding.Default.GetString(this.Buffer, 1, this.Buffer[17]);
            }
            set
            {
                Writer.WriteString(value, 17, this.Buffer);
            }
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
    }
}

