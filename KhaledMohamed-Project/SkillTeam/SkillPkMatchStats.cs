using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KhaledMohamed.Client;
using KhaledMohamed.Game;
using KhaledMohamed.Game.Features.Tournaments;

namespace KhaledMohamed.Network.GamePackets
{
    public class SkillPkMatchStats : Writer, Interfaces.IPacket
    {
        byte[] Buffer;
        public SkillPkMatchStats()
        {
            Buffer = new byte[128 + 8];
            WriteUInt16(128, 0, Buffer);
            WriteUshort((ushort)2251, 2, Buffer);
        }
        public void Append(SkillPk.Match match)
        {
            ushort offset = 4;
            var array = match.MatchStats.Where(p => p.Fighting).ToArray();
            AppendPlayer(array[0], offset);
            offset = 64;//60
            if (array.Length > 1)
                AppendPlayer(array[1], offset);
        }
        public uint val1 = 1;
        public uint val2 = 0;
        public uint val3 = 0;//120
        public uint val4 = 0;
        private void AppendPlayer(SkillPk.FighterStats team, ushort offset)
        {
            WriteUint(team.LeaderUID, offset, Buffer); offset += 4; // 16+16+32 64
            WriteUint(team.Team.UID, offset, Buffer); offset += 4;
            WriteString(team.Team.Lider.Entity.Name, offset, Buffer); offset += 16;//???
            WriteString(team.Name, offset, Buffer); offset += 32;
            WriteUint(team.Points, offset, Buffer); offset += 4;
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
