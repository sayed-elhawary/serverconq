using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KhaledMohamed.Database
{
    public class vipLottery
    {
        public class aliLottery
        {
            public int item_rank; // Always [ 1 ] in Navicat Database
            public int item_chance; // chance to win item
            public string item_name; // item name in Lottery
            public uint item_id; // item ID in [ ItemType ]
            public byte item_quality;// quality of item [ 1 = normal ,2 = refiend ,3 = unique ,4 = elite ,5 = super
            public byte item_socket; // item sockets [ 1 or 2 ]
            public byte item_plus; // item plus [ 1 - 12 ]
        }
        public static List<aliLottery> mahmouditems = new List<aliLottery>();
        public static void Load()
        {
            using (var cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("viplottery"))
            using (var reader = cmd.CreateReader())
            {
                while (reader.Read())
                {
                    aliLottery item = new aliLottery();
                    item.item_rank = reader.ReadInt32("item_rank");
                    item.item_chance = reader.ReadInt32("item_chance");
                    item.item_name = reader.ReadString("item_name");
                    item.item_id = reader.ReadUInt32("item_id");
                    item.item_quality = reader.ReadByte("item_quality");
                    item.item_socket = reader.ReadByte("item_socket");
                    item.item_plus = reader.ReadByte("item_plus");
                    mahmouditems.Add(item);
                }
            }
            Console.WriteLine("Vip Lottery System loaded.");
        }
    }
}