



namespace KhaledMohamed.Network.GamePackets
{
    public unsafe class MsgMagicCoat
    {
        public static void Process(Client.GameState client, Game.Entity attacked, ushort SkillID)
        {
            var spell = client.Spells[SkillID];
            if (spell != null && attacked != null)
            {
                if (spell.LevelHu2 != 0)
                {
                    byte[] Packet = new byte[20];
                    fixed (byte* ptr = Packet)
                    {
                        *(ushort*)(ptr + (Packet.Length - 8)) = 0;
                        *((ushort*)(ptr + 2)) = (ushort)MsgTypes.MsgMagicCoat;
                        *((uint*)(ptr + 4)) = spell.ID;
                    }
                    client.SendScreen(Packet, true);
                }
            }
        }
    }
}