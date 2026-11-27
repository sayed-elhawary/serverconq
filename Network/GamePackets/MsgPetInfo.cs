using System;

namespace KhaledMohamed.Network.GamePackets
{
    public class MsgPetInfo : Writer, Interfaces.IPacket
    {
        byte[] Buffer;
        public MsgPetInfo()
        {
            Buffer = new byte[68 + 8];
            Write(Buffer.Length - 8, 0, Buffer);
            Write(2035, 2, Buffer);
        }
        public uint UID
        {
            get { return BitConverter.ToUInt32(Buffer, 4); }
            set { Write(value, 4, Buffer); }
        }
        public uint PetID
        {
            get { return BitConverter.ToUInt32(Buffer, 8); }
            set { Write(value, 8, Buffer); }
        }
        public byte PetType
        {
            get { return Buffer[12]; }
            set { Write(value, 12, Buffer); }
        }
        public uint Mesh
        {
            get { return BitConverter.ToUInt32(Buffer, 16); }
            set { Write(value, 16, Buffer); }
        }
        public byte AttackRange
        {
            get { return Buffer[24]; }
            set { Write(value, 24, Buffer); }
        }
        public ushort X
        {
            get { return BitConverter.ToUInt16(Buffer, 26); }
            set { Write(value, 26, Buffer); }
        }
        public ushort Y
        {
            get { return BitConverter.ToUInt16(Buffer, 28); }
            set { Write(value, 28, Buffer); }
        }
        public string Name
        {
            get { return System.BitConverter.ToString(Buffer, 30); }
            set { Write(value, 30, Buffer); }
        }
        public void Deserialize(byte[] buffer)
        {
            Buffer = buffer;
        }
        public byte[] ToArray()
        {
            return Buffer;
        }
        public void Send(Client.GameState client)
        {
            client.Send(ToArray());
        }
    }
}