using System;
using System.Collections.Generic;
using System.Linq;

namespace KhaledMohamed.Database
{
    public class WardrobeTable
    {
        public class StorageItem
        {
            public uint ID;
            public uint Points;
            public uint Stars;
            public byte Type;
        }

        public class StorageAttribute
        {
            public uint ID;
            public uint Type;
            public ushort CountReq;
            public Dictionary<byte, uint> Attributes;
        }

        public class Title
        {
            public ushort Type;
            public ushort ID;
            public string Name;
            public ushort Points;
        }

        public static Dictionary<uint, StorageAttribute> StorageAttributes = new Dictionary<uint, StorageAttribute>();
        public static Dictionary<uint, Title> Titles = new Dictionary<uint, Title>();
        public static Dictionary<uint, StorageItem> Garments = new Dictionary<uint, StorageItem>();
        public static Dictionary<uint, StorageItem> Mounts = new Dictionary<uint, StorageItem>();

        public static void LoadCoat()
        {
            string[] baseText = System.IO.File.ReadAllLines((Constants.DataHolderPath + "coat_storage_type.txt"));
            foreach (var bas_line in baseText)
            {
                var line = bas_line.Split(new string[] { "@@" }, StringSplitOptions.RemoveEmptyEntries);
                StorageItem item = new StorageItem();
                item.ID = uint.Parse(line[0]);
                item.Points = uint.Parse(line[1]);
                item.Stars = uint.Parse(line[7]);
                item.Type = byte.Parse(line[2]);
                if (item.Type == 1)
                    Garments.Add(item.ID, item);
                else
                    Mounts.Add(item.ID, item);
            }
            baseText = System.IO.File.ReadAllLines((Constants.DataHolderPath + "coat_storage_attr.txt"));
            foreach (var bas_line in baseText)
            {
                var line = bas_line.Split(new string[] { "@@" }, StringSplitOptions.RemoveEmptyEntries);
                StorageAttribute item = new StorageAttribute();
                item.ID = uint.Parse(line[0]);
                item.Type = uint.Parse(line[1]);
                item.CountReq = ushort.Parse(line[7]);
                item.Type = byte.Parse(line[2]);
                item.Attributes = new Dictionary<byte, uint>();
                for (int x = 3; x < line.Length; )
                {
                    byte y = byte.Parse(line[x++]);
                    uint u = uint.Parse(line[x++]);
                    if (y != 0)
                        item.Attributes.Add(y, u);
                }
                StorageAttributes.Add(item.ID, item);
            }
        }

        public static void GetAttributes(Client.GameState client)
        {
            if (client != null && client.Entity != null && client.Entity.StorageItems != null)
            {
                int GarmentsCount = client.Entity.StorageItems.Values.Where(i => Network.PacketHandler.GetPositionFromID(i.ID) == Network.PacketHandler.Positions.Garment).Count();
                int SteedArmorsCount = client.Entity.StorageItems.Values.Where(i => Network.PacketHandler.GetPositionFromID(i.ID) == Network.PacketHandler.Positions.SteedArmor).Count();
                foreach (var item in StorageAttributes.Values.Reverse().Where(i => i.Type == 1 && i.CountReq <= GarmentsCount || i.Type == 2 && i.CountReq <= SteedArmorsCount))
                {
                    foreach (var attr in item.Attributes)
                    {
                        if (attr.Key == 2) { client.Entity.BaseMinAttack += attr.Value; client.Entity.BaseMaxAttack += attr.Value; }
                        else if (attr.Key == 3) client.Entity.BaseMagicAttack += attr.Value;
                        else if (attr.Key == 4) client.Entity.BaseDefence += (ushort)attr.Value;
                        else if (attr.Key == 5) client.Entity.BaseMagicDefence += attr.Value;
                    }
                }
            }
        }

        public static void LoadTitle()
        {
            string[] baseText = System.IO.File.ReadAllLines((Constants.DataHolderPath + "title_type.txt"));
            foreach (var bas_line in baseText)
            {
                var line = bas_line.Split(new string[] { "@@" }, StringSplitOptions.RemoveEmptyEntries);
                Title item = new Title();
                item.Type = ushort.Parse(line[0]);
                item.ID = ushort.Parse(line[1]);
                item.Name = line[2];
                item.Points = ushort.Parse(line[7]);
                Titles.Add(item.Type, item);
            }
        }

        public static void Load()
        {
            LoadCoat();
            LoadTitle();
        }
        public static uint PerfectionPoints(Client.GameState client, bool Garment)
        {
            uint Count = 0;
            if (client == null || client.Entity == null || client.Entity.StorageItems == null) return 0;
            foreach (var item2 in client.Entity.StorageItems.Values)
            {
                StorageItem item;
                if (Garment)
                {
                    if (Garments.TryGetValue(item2.ID, out item))
                    {
                        if (item.Type != 1)
                            continue;
                        /* if (item.Points == 1)
                             Count += 50;
                         else if (item.Points >= 2 && item.Points <= 10)
                             Count += 100;
                         else if (item.Points >= 11 && item.Points <= 50)
                             Count += 200;
                         else if (item.Points >= 51 && item.Points <= 100)
                             Count += 300;
                         else if (item.Points >= 100 && item.Points <= 200)
                             Count += 500;*/
                        Count += 50;
                    }
                }
                else
                {
                    if (Mounts.TryGetValue(item2.ID, out item))
                    {
                        if (item.Type != 2)
                            continue;
                        /* if (item.Points == 1)
                             Count += 50;
                         else if (item.Points >= 2 && item.Points <= 10)
                             Count += 100;
                         else if (item.Points >= 11 && item.Points <= 50)
                             Count += 200;
                         else if (item.Points >= 51 && item.Points <= 100)
                             Count += 300;
                         else if (item.Points >= 100 && item.Points <= 200)
                             Count += 500;*/
                        Count += 50;
                    }
                }
            }
            return Count;
        }
        public static uint AmountStarGarments(Client.GameState client, byte Star)
        {
            uint Count = 0;
            if (client == null || client.Entity == null || client.Entity.StorageItems == null) return 0;
            foreach (var Garment in client.Entity.StorageItems.Values)
            {
                StorageItem item;
                if (Garments.TryGetValue(Garment.ID, out item))
                {
                    if (item.Type != 1)
                        continue;
                    if (item.Stars >= Star)
                        Count++;
                }
            }
            return Count;
        }
        public static uint AmountStarMounts(Client.GameState client, byte Star)
        {
            uint Count = 0;
            if (client == null || client.Entity == null || client.Entity.StorageItems == null) return 0;
            foreach (var Mount in client.Entity.StorageItems.Values)
            {
                StorageItem item;
                if (Mounts.TryGetValue(Mount.ID, out item))
                {
                    if (item.Type != 2)
                        continue;
                    if (item.Stars >= Star)
                        Count++;
                }
            }
            return Count;
        }
    }
}