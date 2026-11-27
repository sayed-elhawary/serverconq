using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KhaledMohamed.Network.GamePackets
{
    public class SkillPkSetTeamName : Writer
    {
        byte[] packet;
        public byte[] ToArray() { return packet; }
        public const byte Apprend = 0, SuccessfulName = 1, RenameWasSuccessfulName = 2, Remove = 3;
        public SkillPkSetTeamName()
        {
            packet = new byte[56];
            WriteUInt16(48, 0, packet);

            WriteUInt16(2260, 2, packet);

        }

        public uint Type { get { return BitConverter.ToUInt32(packet, 4); } set { WriteUInt32(value, 4, packet); } }
        public uint TeamID { get { return BitConverter.ToUInt32(packet, 8); } set { WriteUInt32(value, 8, packet); } }
        public string TeamName //BastA`s.team
        {
            get { return PacketHandler.ReadString(packet, 12, 32); }
            set { WriteString(value, 12, packet); }
        }
    }
}
