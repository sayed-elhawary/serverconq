using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KhaledMohamed.Network.GamePackets
{
    public class TeamPkTop : Writer
    {
        byte[] packet;
        public byte[] ToArray()
        {
            return packet;
        }
        public const byte Top3 = 2, Top8 = 0;
        public TeamPkTop()
        {
            packet = new byte[464];//Old 452
            WriteUInt16((ushort)(packet.Length - 8), 0, packet);

            WriteUInt16(2233, 2, packet);
        }


        public uint Type { get { return BitConverter.ToUInt32(packet, 4); } set { WriteUInt32(value, 4, packet); } }//top 3, top 8
        public uint Group { get { return BitConverter.ToUInt32(packet, 8); } set { WriteUInt32(value, 8, packet); } }//8
        public uint GroupStatus { get { return BitConverter.ToUInt32(packet, 12); } set { WriteUInt32(value, 12, packet); } }
        public uint Count { get { return BitConverter.ToUInt32(packet, 16); } set { WriteUInt32(value, 16, packet); } }
        public uint ClientUID { get { return BitConverter.ToUInt32(packet, 20); } set { WriteUInt32(value, 20, packet); } }

        private int Index = 0;
        public void Appendxx(Game.Features.Tournaments.TeamPk.FighterStats stats, int rank)
        {
            ushort offset = (ushort)(20 + Index * 44); Index++;
            WriteUInt32(stats.LeaderUID, offset, packet); offset += 4;
            WriteUInt32((uint)rank, offset, packet); offset += 4;
            WriteString(stats.Name, offset, packet); offset += 32;
            WriteUInt32(stats.LeaderMesh, offset, packet); offset += 4;
        }
        public void AppendTeamPK(Game.Features.Tournaments.TeamPk.FighterStats stats, int rank)
        {
            rank += 1;
            ushort offset = (ushort)(24 + Index * 48); Index++;
            WriteUInt32(stats.LeaderUID, offset, packet); offset += 4;
            WriteUInt32((uint)rank, offset, packet); offset += 4;
            WriteString(stats.Name, offset, packet); offset += 32;
            WriteUInt32(stats.LeaderMesh, offset, packet); offset += 4;
        }
    }
}
