using KhaledMohamed.Client;
using KhaledMohamed.Network.GamePackets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KhaledMohamed.Copra
{
    public struct Auras
    {
        public GameState TeamAuraOwner;
        public ulong TeamAuraStatusFlag;
        public uint TeamAuraPower;
        public uint TeamAuraLevel;
        public Update.AuraType aura;
    }
}
