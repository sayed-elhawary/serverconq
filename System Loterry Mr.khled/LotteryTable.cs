



using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;

namespace KhaledMohamed.Database
{
    public unsafe class LotteryTable
    {
        public struct LotteryItem
        {
            public int Rank, Chance;
            public string Name;
            public uint ID;
            public byte Color;
            public byte Sockets;
            public byte Plus;
        }
        public static List<LotteryItem> LotteryItems = new List<LotteryItem>();
        public static void Load()
        {
            Console.WriteLine("------------------------------------------", ConsoleColor.Green);
            Console.WriteLine("Lottery System information loaded 100 By Mr.khled % ");
            using (var cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("lottery"))
            using (var reader = cmd.CreateReader())
            {
                while (reader.Read())
                {
                    LotteryItem item = new LotteryItem();
                    item.Rank = reader.ReadInt32("Rank");
                    item.Chance = reader.ReadInt32("Chance");
                    item.Name = reader.ReadString("Name");
                    item.ID = reader.ReadUInt32("ItemID");
                    item.Color = reader.ReadByte("Color");
                    item.Sockets = reader.ReadByte("Socket");
                    item.Plus = reader.ReadByte("Plus");
                    LotteryItems.Add(item);
                }
            }
        }
    }
}