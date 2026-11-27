// * Created By Eslam Abdalla
// * CopyRight From ZaHraN © 2015-2016
// * ZaHraN - Project

using System;
using System.Linq;
using System.Text;
using KhaledMohamed.Network;
using KhaledMohamed.Game.Features;
using System.Collections.Generic;

namespace KhaledMohamed.Network.GamePackets
{
    public class SendFlower : Writer
    {
        public const uint FlowerSender = 2;
        public const uint Flower = 3;
        private byte[] Packet;
        public SendFlower()
        {
            Packet = new byte[68];
            Writer.Write(60, 0, Packet);
            Writer.Write(1150, 2, Packet);
        }

        public uint Typing
        {
            get { return BitConverter.ToUInt32(Packet, 4); }
            set { Writer.Write(value, 4, Packet); }
        }
        public string SenderName
        {
            get { return Encoding.ASCII.GetString(Packet, 16, 16); }
            set { Writer.Write(value, 16, Packet); }
        }
        public string ReceiverName
        {
            get { return Encoding.ASCII.GetString(Packet, 32, 16); }
            set { Writer.Write(value, 32, Packet); }
        }
        public uint Amount
        {
            get { return BitConverter.ToUInt32(Packet, 48); }
            set { Writer.Write(value, 48, Packet); }
        }
        public uint FType
        {
            get { return BitConverter.ToUInt32(Packet, 52); }
            set { Writer.Write(value, 52, Packet); }
        }
        public uint Effect
        {
            get { return BitConverter.ToUInt32(Packet, 56); }
            set { Writer.Write(value, 56, Packet); }
        }
        public byte[] ToArray()
        {
            return Packet;
        }
    }
}