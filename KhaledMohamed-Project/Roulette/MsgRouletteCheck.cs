using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Runtime.InteropServices;

namespace KhaledMohamed.Copra.Roulette
{   
    public struct MsgRouletteCheck
    {
        public struct Item
        {
            public byte Number;
            public uint BetPrice;
        }        
        public static void Poroces(Client.GameState user, byte[] stream)
        {
            byte Count = stream[4];

            if (stream.Length >= Count * 5 && user.PlayRouletteUID != 0)
            {
                Database.Roulettes.RouletteTable Table;
                if (Database.Roulettes.RoulettesPoll.TryGetValue(user.PlayRouletteUID, out Table))
                {
                    Database.Roulettes.RouletteTable.Member Entity;
                    if (Table.RegistredEntitys.TryGetValue(user.Entity.UID, out Entity))
                    {
                        if (Entity.MyLuckNumber.Count != 0)
                            return;
                        if (Entity.MyLuckExtra.Count != 0)
                            return;
                        for (int x = 0; x < Count; x++)
                        {
                            var element = new Item();
                            element.Number = stream[5 + (x * 5)];
                            element.BetPrice = BitConverter.ReadUint(stream, 5 + (x * 5) + 1);

                            if (element.Number >= 0 && element.Number <= 37)
                            {
                                if (!Entity.MyLuckNumber.ContainsKey(element.Number))
                                {
                                    Entity.MyLuckNumber.TryAdd(element.Number, element);
                                }
                            }
                            else
                            {
                                if (!Entity.MyLuckExtra.ContainsKey(element.Number))
                                {
                                    Entity.MyLuckExtra.TryAdd(element.Number, element);
                                }
                            }
                        }

                        Entity.ShareBetting(Table);
                    }
                }
            }
        }
    }
}


