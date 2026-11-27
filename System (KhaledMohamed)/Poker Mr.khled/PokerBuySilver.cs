using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ProtoBuf;

namespace KhaledMohamed
{
    [ProtoContract]
    public class PokerBuySilver
    {
        [ProtoMember(1, IsRequired = true)]
        public uint Time;
        [ProtoMember(2, IsRequired = true)]
        public List<ulong> Silver;
    }
}
