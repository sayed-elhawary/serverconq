using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KhaledMohamed.Game;
using KhaledMohamed.Client;

namespace KhaledMohamed.Network.GamePackets
{
    public class ElitePKWatch : Writer, Interfaces.IPacket
    {
        public const byte
            RequestView = 0,
            Watchers = 2,
            Leave = 3,
            Fighters = 4;

        byte[] Buffer;
        public byte Typ;
        public ElitePKWatch(bool create, int watchers = 0)
        {
            if (create)
            {
                Buffer = new byte[30 + watchers * 36 + 8];
                WriteUInt16((ushort)(Buffer.Length - 8), 0, Buffer);
                WriteUInt16(2211, 2, Buffer);
                WatcherCount = (uint)watchers;
            }
        }

        public byte Type
        {
            get { return Buffer[4]; }
            set { Buffer[4] = value; }
        }

        public uint dwParam
        {
            get { return BitConverter.ToUInt32(Buffer, 6); }
            set { WriteUInt32(value, 6, Buffer); }
        }

        public uint ID
        {
            get { return BitConverter.ToUInt32(Buffer, 10); }
            set { WriteUInt32(value, 10, Buffer); }
        }

        public uint WatcherCount
        {
            get { return BitConverter.ToUInt32(Buffer, 14); }
            set { WriteUInt32(value, 14, Buffer); }
        }

        public uint dwCheers1
        {
            get { return BitConverter.ToUInt32(Buffer, 18); }
            set { WriteUInt32(value, 18, Buffer); }
        }

        public uint dwCheers2
        {
            get { return BitConverter.ToUInt32(Buffer, 22); }
            set { WriteUInt32(value, 22, Buffer); }
        }

        int index = 0;
        public void Append(string name)
        {
            int offset = 34 + index * 32;
            WriteString(name, offset, Buffer);
            index++;
        }
        public void Append(uint mesh, string name)
        {
            int offset = 26 + index * 36;
            //if (Typ == 1)
            // {
            //     offset = 18 + index * 36;
            // }           
            WriteUInt32(mesh, offset, Buffer);
            offset += 4;
            WriteString(name, offset, Buffer);
            index++;
        }
        public void Send(GameState client)
        {
            client.Send(Buffer);
        }

        public byte[] ToArray()
        {
            return Buffer;
        }

        public void Deserialize(byte[] buffer)
        {
            Buffer = buffer;
        }
    }
}
