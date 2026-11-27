using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KhaledMohamed.Network.GamePackets
{
    public class GenericRanking : Writer, Interfaces.IPacket
    {
        public const byte
        Ranking = 1,
        QueryCount = 2,
        InformationRequest = 5;
        public const uint
        RoseFairy = 30000002,
        LilyFairy = 30000102,
        OrchidFairy = 30000202,
        InnerPower = 70000000,
        TulipFairy = 30000302,
        Kiss = 30000402,
        Love = 30000502,
        Tins = 30000602,
        Jade = 30000702,
        Chi = 60000000,
        DragonChi = 60000001,
        PhoenixChi = 60000002,
        TigerChi = 60000003,
        TurtleChi = 60000004;

        private byte[] Buffer;
        private int current;

        public GenericRanking(bool Create, uint entries = 1)
        {
            if (Create)
            {
                Buffer = new byte[904 + 8];
                WriteUInt16((ushort)(904), 0, Buffer);
                WriteUInt16((ushort)MsgTypes.MsgRank, 2, Buffer);
            }
        }

        public uint Mode
        {
            get { return BitConverter.ToUInt32(Buffer, 4); }
            set { Write(value, 4, Buffer); }
        }

        public uint RankingType
        {
            get { return BitConverter.ToUInt32(Buffer, 8); }
            set { Write(value, 8, Buffer); }
        }

        public ushort RegisteredCount
        {
            get { return BitConverter.ToUInt16(Buffer, 12); }
            set { Writer.Write(value, 12, Buffer); }
        }

        public ushort Page
        {
            get { return BitConverter.ToUInt16(Buffer, 14); }
            set { Writer.Write(value, 14, Buffer); }
        }

        public uint Count
        {
            get { return BitConverter.ToUInt32(Buffer, 16); }
            set { Write(value, 16, Buffer); }
        }

        public void Append(uint rank, uint amount, uint uid, string name)
        {
            int offset = current * 80 + 24;
            if (offset + 80 <= Buffer.Length)
            {
                current++;
                Count = (uint)current;
                Write(rank, offset, Buffer);
                offset += 8;
                Write(amount, offset, Buffer);
                offset += 8;
                Write(uid, offset, Buffer);
                offset += 4;
                Write(uid, offset, Buffer);
                offset += 4;
                Writer.Write(name, offset, Buffer);
                offset += 16;
                Writer.Write(name, offset, Buffer);
                offset += 16;
            }
        }
        public void Append3(uint rank, uint amount, uint uid, string name, byte level = 0, byte Class = 0, uint mesh = 0, bool toper = false)
        {
            if (!toper)
            {
                int offset = current * 80 + 24;
                if (offset + 80 <= Buffer.Length)
                {
                    current++;
                    Count = (uint)current;
                    WriteUInt32(rank, offset, Buffer); offset += 8;
                    WriteUInt32(amount, offset, Buffer); offset += 8;
                    WriteUInt32(uid, offset, Buffer); offset += 4;
                    WriteUInt32(uid, offset, Buffer); offset += 4;
                    WriteString(name, offset, Buffer); offset += 16;
                    WriteString(name, offset, Buffer); offset += 16;
                    WriteUInt32(level, offset, Buffer); offset += 4;
                    WriteUInt32(Class, offset, Buffer); offset += 4 + 8;
                    WriteUInt64(mesh, offset, Buffer); offset += 8;
                }
            }
            else
            {
                int offset = 24;
                WriteUInt32(1, offset, Buffer); offset += 8;
                WriteUInt32(amount, offset, Buffer); offset += 8;
                WriteUInt32(80000000, offset, Buffer); offset += 4;
                WriteUInt32(uid, offset, Buffer); offset += 4;
                Writer.WriteString(name, offset, Buffer);
                offset += 16;
                Writer.WriteString(name, offset, Buffer);
                offset += 16;
                WriteUInt32(level, offset, Buffer); offset += 4;
                WriteUInt32(Class, offset, Buffer); offset += 4 + 8;
                WriteUInt64(mesh, offset, Buffer); offset += 8;
            }
        }
        public void Append2(uint rank, uint amount, uint uid, string name, byte level, ushort Class, uint mesh, bool Main = false)
        {
            int offset = current * 80 + 24;
            if (offset + 80 <= Buffer.Length)
            {
                current++;
                Count = (uint)current;
                Write(rank, offset, Buffer);
                offset += 8;
                Write(amount, offset, Buffer);
                offset += 8;
                if (Main)
                    Write((80000000 + rank) - 1, offset, Buffer);
                else
                    Write(uid, offset, Buffer);
                offset += 4;
                Write(uid, offset, Buffer);
                offset += 4;
                Writer.Write(name, offset, Buffer);
                offset += 16;
                Writer.Write(name, offset, Buffer);
                offset += 16;
                Writer.Write(level, offset, Buffer);
                offset += 4;
                Writer.Write(Class, offset, Buffer);
                offset += 4;
                Writer.Write(mesh, offset, Buffer);
                offset += 8;
            }
        }
        public void Reset()
        {
            current = 0;
        }

        public void Send(Client.GameState client)
        {
            client.Send(Buffer);
        }

        public byte[] ToArray()
        {
            return Buffer;
        }

        public void Deserialize(byte[] _buffer)
        {
            Buffer = _buffer;
            if (Count == 0)
            {
                byte[] buffer = new byte[904 + 8];
                Buffer.CopyTo(buffer, 0);
                Writer.Write(904, 0, buffer);
                Writer.Write(1151, 2, buffer);
                Buffer = buffer;
            }
        }

    }
}