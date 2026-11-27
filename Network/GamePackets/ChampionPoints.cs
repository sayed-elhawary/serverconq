using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using YuGi.Client;

namespace YuGi.Network.GamePackets
{
    public class ChampionPoints : Writer, Interfaces.IPacket
    {
        byte[] Buffer;
        public ChampionPoints()
        {
            Buffer = new byte[7 + 8];
            WriteUInt16(7, 0, Buffer);
            WriteUInt16(2600, 2, Buffer);
        }
        public uint TodayPoints;
        public DateTime LastChampionPointFill
        {
            get;
            set;
        }
        public uint Points;
        public void Send(Client.GameState client)
        {
            client.Send(ToArray());
        }
        public byte[] ToArray()
        {
            byte[] ptr = CreateProtocolBuffer(Points);
            byte[] Buffer = new byte[11 + ptr.Length];
            WriteUInt16((ushort)(Buffer.Length - 8), 0, Buffer);
            WriteUInt16(2600, 2, Buffer);
            WriteUInt32(8, 4, Buffer);
            Array.Copy(ptr, 0, Buffer, 4, ptr.Length);
            return Buffer;
        }
        public static byte[] CreateProtocolBuffer(params uint[] values)
        {
            List<byte> ptr = new List<byte>();
            ptr.Add(8);
            for (int x = 0; x < values.Length; x++)
            {
                uint value = values[x];
                while (value > 0x7F)
                {
                    ptr.Add((byte)((value & 0x7F) | 0x80));
                    value >>= 7;
                }
                ptr.Add((byte)(value & 0x7F));
                ptr.Add((byte)(8 * (x + 2)));
                if (x + 1 == values.Length)
                    break;
            }
            return ptr.ToArray();
        }
        public void Deserialize(byte[] buffer)
        {
            Buffer = buffer;
        }
        public uint EntityID
        {
            get;
            set;
        }
    }
}