using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using KhaledMohamed.Game;

namespace KhaledMohamed.Network.GamePackets
{
    public unsafe class AutoInvite
    {
        public enum Mode : uint
        {
            PlunderWar = 10573,
            GuildWar = 10515
        }
        byte[] Packet;
        public AutoInvite()
        {
            Packet = new byte[28];
            fixed (byte* ptr = Packet)
            {
                *(ushort*)(ptr + (Packet.Length - 8)) = 0;
                *((ushort*)(ptr + 2)) = PacketID.AutoInvite;
            }
        }
        public uint StrResID
        {
            get { return BitConverter.ToUInt32(Packet, 8); }
            set { fixed (byte* Pack = Packet) *((uint*)(Pack + 8)) = value; }
        }
        public uint InviteID
        {
            get { return BitConverter.ToUInt32(Packet, 8); }
            set { fixed (byte* Pack = Packet) *((uint*)(Pack + 8)) = value; }
        }
        public byte Action
        {
            get { return (byte)Packet[12]; }
            set { fixed (byte* Pack = Packet) *((byte*)(Pack + 12)) = value; }
        }
        public uint Countdown
        {
            get { return BitConverter.ToUInt32(Packet, 16); }
            set { fixed (byte* Pack = Packet) *((uint*)(Pack + 16)) = value; }
        }
        public byte[] ToArray()
        {
            fixed (void* buff = Packet)
                return Packet;
        }
        public void Deserialize(byte[] Pack)
        {
            Packet = Pack;
        }
        public static void Process(byte[] Packet, Client.GameState client)
        {
            AutoInvite Auto = new AutoInvite();
            Auto.Deserialize(Packet);
            switch (client.Entity.StrResID)
            {
                case (uint)AutoInvite.Mode.PlunderWar:
                    {
                        if (client.Union == null) return;
                        if (client.Entity.Dead) return;
                        client.Entity.PKMode = Game.Enums.PKMode.Union;
                        client.Send(new Data(true)
                        {
                            UID = client.Entity.UID,
                            ID = Data.ChangePKMode,
                            dwParam = (uint)client.Entity.PKMode
                        });
                        var Map = client.Map.RandomCoordinates();
                        client.Entity.Teleport(1002, Map.Item1, Map.Item2);
                        client.Entity.InviteID = 0;
                        client.Entity.PlanderP = 0;
                        client.Entity.OnUnionWar = true;
                        break;
                    }
            }
        }
    }
}