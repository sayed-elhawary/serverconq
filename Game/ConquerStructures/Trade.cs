// * Created by Eslam Abdella
// * Copyright © 2010-2014
// * Emulator- Project

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KhaledMohamed.Network.GamePackets;

namespace KhaledMohamed.Game.ConquerStructures
{
    public unsafe class Trade
    {
        public uint Money, ConquerPoints, TraderUID;
        public List<ConquerItem> Items;
        public bool Accepted, InTrade;
        public Trade()
        {
            InTrade = Accepted = false;
            ConquerPoints = Money = TraderUID = 0;
            Items = new List<ConquerItem>();
        }
    }
}
