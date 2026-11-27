using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using KhaledMohamed.Network.GamePackets;
using KhaledMohamed.Copra;
using KhaledMohamed.Game;
using KhaledMohamed.Network;
using System.Drawing;

namespace KhaledMohamed.Database
{
    public class MonsterInformation
    {
        #region Special Mobs Copra
        public uint Type;
        public Time32 Lastpop;
        #endregion
        private struct SpecialItemDrop
        {
            public int ItemID, Rate, Discriminant, Map;
        }
        private static List<SpecialItemDrop> SpecialItemDropList = new List<SpecialItemDrop>();
        public bool IsRespawnAble = true;
        public Game.Entity Owner;
        public uint ExcludeFromSend = 0;
        public bool Guard, Reviver;
        public uint ID;
        public uint Boss1;
        public ushort Mesh;
        public byte Level;
        public string Name;
        public string Name2;
        public uint Hitpoints;
        public ushort Defence;
        public ushort ViewRange;
        public ushort AttackRange;
        public int RespawnTime;
        public uint MinAttack, MaxAttack;
        public byte AttackType;
        public ushort SpellID;
        public uint InSight;
        public int OwnItemID, OwnItemRate;
        public bool ISLava = false;
        public bool Boss;
        public bool SuperBoss;
        public Time32 LastMove;
        public int MoveSpeed;
        public int RunSpeed;
        public int HPPotionID, MPPotionID;
        public int AttackSpeed;
        public int MinimumSpeed
        {
            get
            {
                int min = 10000000;
                if (min > MoveSpeed)
                    min = MoveSpeed;
                if (min > RunSpeed)
                    min = RunSpeed;
                if (min > AttackSpeed)
                    min = AttackSpeed;
                return min;
            }
        }
        public uint ExtraExperience;
        public uint MinMoneyDropAmount;
        public static SafeDictionary<string, bool> BigMonsters = new SafeDictionary<string, bool>();
        public uint MaxMoneyDropAmount;
        public ushort BoundX, BoundY;
        public ushort BoundCX,BoundCY;
        public void SendScreen(byte[] buffer)
        {
            foreach (Client.GameState client in Program.Values)
            {

                if (client != null)
                {
                    if (client.Entity != null)
                    {
                        if (client.Entity.UID != ExcludeFromSend)
                        {
                            if (Kernel.GetDistance(client.Entity.X, client.Entity.Y, Owner.X, Owner.Y) > 18)
                            {
                                continue;
                            }
                            client.Send(buffer);
                        }
                    }
                }
            }
        }
        public void SendScreen(Interfaces.IPacket buffer)
        {
            SendScreen(buffer.ToArray());
        }
        public void SendScreenSpawn(Interfaces.IMapObject _object)
        {
            foreach (Client.GameState client in Program.Values)
            {
                if (client != null)
                {
                    if (client.Entity != null)
                    {
                        if (client.Entity.UID != ExcludeFromSend)
                        {
                            if (client.Map.ID == Owner.MapID)
                            {
                                if (Kernel.GetDistance(client.Entity.X, client.Entity.Y, Owner.X, Owner.Y) > 25)
                                {
                                    continue;
                                }
                                _object.SendSpawn(client, false);
                            }
                        }
                    }
                }
            }
        }
        public Dictionary<Game.Entity, uint> Score = new Dictionary<Game.Entity, uint>(); 
        public static bool ItemsInInventory = false;
        #region Drop Items
        public byte GetItemBless()
        {
            if (Kernel.Rate(1))
                return 1;
            //else if (Kernel.Rate(1))
            //    return 3;
            return 0;
        }
        public byte GetItemPlus()
        {
            if (Kernel.Rate(1))
                return 1;
            else if (Kernel.Rate(1))
                return 2;
            return 0;
        }
        public uint GetItem()
        {
            try
            {
                int Normal = System.Convert.ToInt32(Constants.ItemDropQualityRates[0]);
                int Refined = System.Convert.ToInt32(Constants.ItemDropQualityRates[1]);
                int Unique = System.Convert.ToInt32(Constants.ItemDropQualityRates[2]);
                int Elite = System.Convert.ToInt32(Constants.ItemDropQualityRates[3]);
                int Super = System.Convert.ToInt32(Constants.ItemDropQualityRates[4]);
                int RRR = Kernel.Random.Next(1, 9);
                uint ItemIDD = 0;
                foreach (var item in Database.ConquerItemInformation.BaseInformations.Values)
                {
                    if (item == null || item.ID == 0)
                        continue;
                    #region Hat
                    if (RRR == 5)
                    {
                        if (PacketHandler.GetPositionFromID(item.ID) == PacketHandler.Positions.Head)
                        {
                            ItemIDD = (uint)Kernel.Random.Next(111000, 118999);
                            if (ItemIDD % 10 == 9)
                                if (!Kernel.Rate(Super))
                                    return 0;
                            if (ItemIDD % 10 == 8)
                                if (!Kernel.Rate(Elite))
                                    return 0;
                            if (ItemIDD % 10 == 7)
                                if (!Kernel.Rate(Unique))
                                    return 0;
                            if (Database.ConquerItemInformation.BaseInformations[ItemIDD].Level >= 120 && Kernel.Rate(99))
                                return 0;
                            return ItemIDD;
                        }
                    }
                    #endregion
                    #region Necklace
                    else if (RRR == 6)
                    {
                        if (PacketHandler.GetPositionFromID(item.ID) == PacketHandler.Positions.Necklace)
                        {
                            ItemIDD = (uint)Kernel.Random.Next(120000, 121000);
                            if (ItemIDD % 10 == 9)
                                if (!Kernel.Rate(Super))
                                    return 0;
                            if (ItemIDD % 10 == 8)
                                if (!Kernel.Rate(Elite))
                                    return 0;
                            if (ItemIDD % 10 == 7)
                                if (!Kernel.Rate(Unique))
                                    return 0;
                            if (Database.ConquerItemInformation.BaseInformations[ItemIDD].Level >= 120 && Kernel.Rate(99))
                                return 0;
                            return ItemIDD;
                        }
                    }
                    #endregion
                    #region Armor
                    else if (RRR == 2)
                    {
                        if (PacketHandler.GetPositionFromID(item.ID) == PacketHandler.Positions.Armor)
                        {
                            ItemIDD = (uint)Kernel.Random.Next(130000, 137000);
                            if (ItemIDD % 10 == 9)
                                if (!Kernel.Rate(Super))
                                    return 0;
                            if (ItemIDD % 10 == 8)
                                if (!Kernel.Rate(Elite))
                                    return 0;
                            if (ItemIDD % 10 == 7)
                                if (!Kernel.Rate(Unique))
                                    return 0;
                            if (Database.ConquerItemInformation.BaseInformations[ItemIDD].Level >= 120 && Kernel.Rate(99))
                                return 0;
                            return ItemIDD;
                        }
                    }
                    #endregion
                    #region Ring
                    else if (RRR == 8)
                    {
                        if (PacketHandler.GetPositionFromID(item.ID) == PacketHandler.Positions.Ring)
                        {
                            ItemIDD = (uint)Kernel.Random.Next(150000, 152000);
                            if (ItemIDD % 10 == 9)
                                if (!Kernel.Rate(Super))
                                    return 0;
                            if (ItemIDD % 10 == 8)
                                if (!Kernel.Rate(Elite))
                                    return 0;
                            if (ItemIDD % 10 == 7)
                                if (!Kernel.Rate(Unique))
                                    return 0;
                            if (Database.ConquerItemInformation.BaseInformations[ItemIDD].Level >= 120 && Kernel.Rate(99))
                                return 0;
                            return ItemIDD;
                        }
                    }
                    #endregion
                    #region Boots
                    else if (RRR == 3)
                    {
                        if (PacketHandler.GetPositionFromID(item.ID) == PacketHandler.Positions.Boots)
                        {
                            ItemIDD = (uint)Kernel.Random.Next(160013, 160249);
                            if (ItemIDD % 10 == 9)
                                if (!Kernel.Rate(Super))
                                    return 0;
                            if (ItemIDD % 10 == 8)
                                if (!Kernel.Rate(Elite))
                                    return 0;
                            if (ItemIDD % 10 == 7)
                                if (!Kernel.Rate(Unique))
                                    return 0;
                            if (Database.ConquerItemInformation.BaseInformations[ItemIDD].Level >= 120 && Kernel.Rate(99))
                                return 0;
                            return ItemIDD;
                        }
                    }
                    #endregion
                    #region Fan
                    else if (RRR == 9)
                    {
                        if (Kernel.Rate(1))
                        {
                            if (PacketHandler.GetPositionFromID(item.ID) == PacketHandler.Positions.AttackTalisman)
                            {
                                ItemIDD = (uint)Kernel.Random.Next(201001, 201009);
                                if (ItemIDD % 10 == 9)
                                    if (!Kernel.Rate(Super))
                                        return 0;
                                if (ItemIDD % 10 == 8)
                                    if (!Kernel.Rate(Elite))
                                        return 0;
                                if (ItemIDD % 10 == 7)
                                    if (!Kernel.Rate(Unique))
                                        return 0;
                                if (Database.ConquerItemInformation.BaseInformations[ItemIDD].Level >= 120 && Kernel.Rate(99))
                                    return 0;
                                return ItemIDD;
                            }
                        }
                    }
                    #endregion
                    #region Tower
                    else if (RRR == 4)
                    {
                        if (Kernel.Rate(1))
                        {
                            if (PacketHandler.GetPositionFromID(item.ID) == PacketHandler.Positions.DefenceTalisman)
                            {
                                ItemIDD = (uint)Kernel.Random.Next(202001, 202009);
                                if (ItemIDD % 10 == 9)
                                    if (!Kernel.Rate(Super))
                                        return 0;
                                if (ItemIDD % 10 == 8)
                                    if (!Kernel.Rate(Elite))
                                        return 0;
                                if (ItemIDD % 10 == 7)
                                    if (!Kernel.Rate(Unique))
                                        return 0;
                                if (Database.ConquerItemInformation.BaseInformations[ItemIDD].Level >= 120 && Kernel.Rate(99))
                                    return 0;
                                return ItemIDD;
                            }
                        }
                    }
                    #endregion
                    #region Crop
                    else if (RRR == 7)
                    {
                        if (Kernel.Rate(1))
                        {
                            if (PacketHandler.GetPositionFromID(item.ID) == PacketHandler.Positions.SteedTalisman)
                            {
                                ItemIDD = (uint)Kernel.Random.Next(203001, 203009);
                                if (ItemIDD % 10 == 9)
                                    if (!Kernel.Rate(Super))
                                        return 0;
                                if (ItemIDD % 10 == 8)
                                    if (!Kernel.Rate(Elite))
                                        return 0;
                                if (ItemIDD % 10 == 7)
                                    if (!Kernel.Rate(Unique))
                                        return 0;
                                if (Database.ConquerItemInformation.BaseInformations[ItemIDD].Level >= 120 && Kernel.Rate(99))
                                    return 0;
                                return ItemIDD;
                            }
                        }
                    }
                    #endregion
                    #region Wing
                    else if (RRR == 1)
                    {
                        if (Kernel.Rate(1))
                        {
                            if (PacketHandler.GetPositionFromID(item.ID) == PacketHandler.Positions.Wing)
                            {
                                ItemIDD = (uint)Kernel.Random.Next(204001, 204009);
                                if (ItemIDD % 10 == 9)
                                    if (!Kernel.Rate(Super))
                                        return 0;
                                if (ItemIDD % 10 == 8)
                                    if (!Kernel.Rate(Elite))
                                        return 0;
                                if (ItemIDD % 10 == 7)
                                    if (!Kernel.Rate(Unique))
                                        return 0;
                                if (Database.ConquerItemInformation.BaseInformations[ItemIDD].Level >= 120 && Kernel.Rate(99))
                                    return 0;
                                return ItemIDD;
                            }
                        }
                    }
                    #endregion
                }
                return ItemIDD;
            }
            catch (Exception)
            {

            }
            return 0;
        }
        #endregion
        public void Drop(Game.Entity killer)
        {// Server Mr.khled 2018-2019 01096023205 //
         #region Drop Cps All Monster
            //التحكم في دروب وحوش اللعبة كلها من الكود دة  
            {
                if (Kernel.Rate(500))
                {
                    if (killer.Name.Contains("Guard"))
                        return;
                    if (killer.VIPLevel >= 1 && killer.VIPLevel <= 1)
                    {
                        killer.ConquerPoints += CPanal.Vip1;
                        killer.Owner.Send(new Message("killed  " + Name + " and get [" + CPanal.Vip1 + "] Cps From Vip (1) #00", System.Drawing.Color.Azure, Message.TopLeft));
                    }
                    if (killer.VIPLevel >= 2 && killer.VIPLevel <= 2)
                    {
                        killer.ConquerPoints += CPanal.Vip2;
                        killer.Owner.Send(new Message("killed  " + Name + " and get [" + CPanal.Vip2 + "] Cps From Vip (2) #00", System.Drawing.Color.Azure, Message.TopLeft));
                    }
                    if (killer.VIPLevel >= 3 && killer.VIPLevel <= 3)
                    {
                        killer.ConquerPoints += CPanal.Vip3;
                        killer.Owner.Send(new Message("killed  " + Name + " and get [" + CPanal.Vip3 + "] Cps From Vip (3) #00", System.Drawing.Color.Azure, Message.TopLeft));
                    }
                    if (killer.VIPLevel >= 4 && killer.VIPLevel <= 4)
                    {
                        killer.ConquerPoints += CPanal.Vip4;
                        killer.Owner.Send(new Message("killed  " + Name + " and get [" + CPanal.Vip4 + "] Cps From Vip (4) #00", System.Drawing.Color.Azure, Message.TopLeft));
                    }
                    if (killer.VIPLevel >= 5 && killer.VIPLevel <= 5)
                    {
                        killer.ConquerPoints += CPanal.Vip5;
                        killer.Owner.Send(new Message("killed  " + Name + " and get [" + CPanal.Vip5 + "] Cps From Vip (5) #00", System.Drawing.Color.Azure, Message.TopLeft));
                    }
                    if (killer.VIPLevel >= 6 && killer.VIPLevel <= 6)
                    {
                        killer.ConquerPoints += CPanal.Vip6;
                        killer.Owner.Send(new Message("killed  " + Name + " and get [" + CPanal.Vip6 + "] Cps From Vip (6) #00", System.Drawing.Color.Azure, Message.TopLeft));
                    }
                    else
                        if (killer.VIPLevel >= 7 && killer.VIPLevel <= 7)
                        {
                            killer.ConquerPoints += CPanal.Vip7;
                            killer.Owner.Send(new Message("killed  " + Name + " and get [" + CPanal.Vip7 + "] Cps From Vip (7) #00", System.Drawing.Color.Azure, Message.TopLeft));
                        }
                }
            }
            #endregion      
         #region No Drob Monster
            if (killer.Name.Contains("Guard")) return;
            if (Owner.Name.Contains("Guard")) return;
            #endregion
            #region Big-Monsters
            if (Name == "Vampire")
                Program.Vampira = true;
            if (Name == "SnowBanshee")
                Program.SnowBa = true;
            if (Name == "NemesisTyrant")
                Program.Nemesis = true;
            if (Name == "Legendarywarrior")
                Program.Legendary = true;
            if (Name == "LostMan")
                Program.LostMan = true;
            if (Name == "DeadLady")
                Program.DeadLady = true;
            if (Name == "DeadMan")
                Program.DeadMan = true;
            if (Name == "Shanghi")
                Program.Shangi = true;
            if (Name == "SwordMaster")
                Program.SwordMaster = true;
            if (Name == "TeratoDragon")
                Program.TeratoDragon = true;
            if (Name == "destructive")
                Program.Destructive = true;
            if (Name == "SnowBansheeSoul")
                Program.SnowSoul = true;
            if (Name == "ThrillingSpook")
                Program.ThrillingSpook = true;
            #endregion
            #region TheBigMonster
            #region Boss[Stone]
            if (Name == "Vampire" || Name == "DeadLady" || Name == "Shanghi" || Name == "DeadMan" || Name == "SnowBansheeSoul" || Name == "destructive" || Name == "SwordMaster")
            {
                killer.Owner.Entity.ConquerPoints += ServerRates.BigMonster;
                killer.Owner.Entity.OnlinePoints += 20;
                if (killer.Owner.Team != null)
                {
                    foreach (Client.GameState tm in killer.Owner.Team.Teammates)
                    {
                        tm.Entity.SubClasses.StudyPoints += 150;

                    }
                }
                else
                    killer.SubClasses.StudyPoints += 150;

                for (int x = 0; x < 1; x++)
                {
                    var infoss = Database.ConquerItemInformation.BaseInformations[3004181];
                    ushort XX = Owner.X, YY = Owner.Y;
                    Game.Map MMap = Kernel.Maps[Owner.MapID];
                    if (MMap.SelectCoordonates(ref XX, ref YY))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (KhaledMohamed.Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = infoss.ID;
                        floorItem.Item.Plus = floorItem.Item.Plus;
                        floorItem.Item.MaximDurability = infoss.Durability;
                        floorItem.Item.Durability = infoss.Durability;
                        floorItem.Item.MobDropped = true;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.ItemID = infoss.ID;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = XX;
                        floorItem.Item.StackSize = 1;
                        floorItem.Item.MaxStackSize = infoss.StackSize;
                        floorItem.Y = YY;
                        floorItem.OwnerUID = killer.UID;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (MMap.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        MMap.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);

                    }
                }
                foreach (var client in Kernel.GamePool.Values)
                {
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message(" Congratulations " + killer.Name + " Has Killed " + Name + " and  Get " + ServerRates.BigMonster + " ConquerPoints And SavageBone And Online Points 1000 ", Message.Center));
                }
            }
            #endregion
            #region Boss[War]
            #region Legendarywarrior
            if (Name == "Legendarywarrior")
            {
                killer.Owner.Entity.ConquerPoints += 10000000;
                killer.Owner.Entity.OnlinePoints += 1000;
                if (killer.Owner.Team != null)
                {
                    foreach (Client.GameState tm in killer.Owner.Team.Teammates)
                    {
                        tm.Entity.SubClasses.StudyPoints += 150;
                    }
                }
                else
                    killer.SubClasses.StudyPoints += 150;
                for (int x = 0; x < 1; x++)
                {
                    var infoss = Database.ConquerItemInformation.BaseInformations[729692];
                    ushort XX = Owner.X, YY = Owner.Y;
                    Game.Map MMap = Kernel.Maps[Owner.MapID];
                    if (MMap.SelectCoordonates(ref XX, ref YY))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (KhaledMohamed.Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = infoss.ID;
                        floorItem.Item.Plus = floorItem.Item.Plus;
                        floorItem.Item.MaximDurability = infoss.Durability;
                        floorItem.Item.Durability = infoss.Durability;
                        floorItem.Item.MobDropped = true;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.ItemID = infoss.ID;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = XX;
                        floorItem.Item.StackSize = 1;
                        floorItem.Item.MaxStackSize = infoss.StackSize;
                        floorItem.Y = YY;
                        floorItem.OwnerUID = killer.UID;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (MMap.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        MMap.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                    }
                }
                for (int x = 0; x < 5; x++)
                {
                    var infoss = Database.ConquerItemInformation.BaseInformations[3004181];
                    ushort XX = Owner.X, YY = Owner.Y;
                    Game.Map MMap = Kernel.Maps[Owner.MapID];
                    if (MMap.SelectCoordonates(ref XX, ref YY))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (KhaledMohamed.Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = infoss.ID;
                        floorItem.Item.Plus = floorItem.Item.Plus;
                        floorItem.Item.MaximDurability = infoss.Durability;
                        floorItem.Item.Durability = infoss.Durability;
                        floorItem.Item.MobDropped = true;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.ItemID = infoss.ID;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = XX;
                        floorItem.Item.StackSize = 1;
                        floorItem.Item.MaxStackSize = infoss.StackSize;
                        floorItem.Y = YY;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (MMap.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        MMap.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                    }
                }
                for (int x = 0; x < 3; x++)
                {
                    var infoss = Database.ConquerItemInformation.BaseInformations[723723];
                    ushort XX = Owner.X, YY = Owner.Y;
                    Game.Map MMap = Kernel.Maps[Owner.MapID];
                    if (MMap.SelectCoordonates(ref XX, ref YY))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (KhaledMohamed.Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = infoss.ID;
                        floorItem.Item.Plus = floorItem.Item.Plus;
                        floorItem.Item.MaximDurability = infoss.Durability;
                        floorItem.Item.Durability = infoss.Durability;
                        floorItem.Item.MobDropped = true;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.ItemID = infoss.ID;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = XX;
                        floorItem.Item.StackSize = 1;
                        floorItem.Item.MaxStackSize = infoss.StackSize;
                        floorItem.Y = YY;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (MMap.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        MMap.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                    }
                }
                if (Kernel.Rate(30))
                {
                    uint ItemID = 0;
                    byte type1 = 27;
                    int xxx = Kernel.Random.Next(12, 12);
                    for (int i = 0; i < xxx; i++)
                    {
                        type1 = (byte)Kernel.Random.Next(12, 28);
                        switch (type1)
                        {
                            case 1:
                                ItemID = 729690;
                                break;
                            case 2:
                                ItemID = 729690;
                                break;
                            case 3:
                                ItemID = 729690;
                                break;
                            case 4:
                                ItemID = 729690;
                                break;
                            case 5:
                                ItemID = 729690;
                                break;
                            case 6:
                                ItemID = 729690;
                                break;
                            case 7:
                                ItemID = 729690;
                                break;
                            case 8:
                                ItemID = 729690;
                                break;
                            case 9:
                                ItemID = 729690;
                                break;
                            case 10:
                                ItemID = 729690;
                                break;
                        }
                        var infos = Database.ConquerItemInformation.BaseInformations[ItemID];
                        ushort X = Owner.X, Y = Owner.Y;
                        Game.Map Map = Kernel.Maps[Owner.MapID];
                        if (Map.SelectCoordonates(ref X, ref Y))
                        {
                            Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                            floorItem.Item = new Network.GamePackets.ConquerItem(true);
                            floorItem.Item.Color = (Game.Enums.Color)Kernel.Random.Next(4, 8);
                            floorItem.Item.ID = ItemID;
                            floorItem.Item.Plus = floorItem.Item.Plus;
                            floorItem.Item.MaximDurability = infos.Durability;
                            floorItem.Item.Durability = infos.Durability;
                            floorItem.Item.StackSize = 1;
                            floorItem.Item.MaxStackSize = infos.StackSize;
                            floorItem.Item.MobDropped = true;
                            floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                            floorItem.ItemID = ItemID;
                            floorItem.MapID = Owner.MapID;
                            floorItem.MapObjType = Game.MapObjectType.Item;
                            floorItem.X = X;
                            floorItem.Y = Y;
                            floorItem.Owner = killer.Owner;
                            floorItem.Type = Network.GamePackets.FloorItem.Drop;
                            floorItem.OnFloor = Time32.Now;
                            floorItem.ItemColor = floorItem.Item.Color;
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                            while (Map.Npcs.ContainsKey(floorItem.UID))

                                floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;

                            Map.AddFloorItem(floorItem);

                            SendScreenSpawn(floorItem);

                        }
                    }
                }
                foreach (var client in Kernel.GamePool.Values)
                {
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message(" Congratulations " + killer.Name + " Has Killed " + Name + " and  Get 1000000 ConquerPoints And OnlinePoints 1000 [5] SvageBone And Token Epic Jiang [1 Stage] And 1.500.000.000 Money ", Message.Center));
                }
            }
            #endregion
            #region LostMan
            if (Name == "LostMan")
            {
                killer.Owner.Entity.ConquerPoints += 10000000;
                killer.Owner.Entity.OnlinePoints += 1000;
                if (killer.Owner.Team != null)
                {
                    foreach (Client.GameState tm in killer.Owner.Team.Teammates)
                    {
                        tm.Entity.SubClasses.StudyPoints += 150;
                    }
                }
                else
                    killer.SubClasses.StudyPoints += 150;
                for (int x = 0; x < 1; x++)
                {
                    var infoss = Database.ConquerItemInformation.BaseInformations[729690];
                    ushort XX = Owner.X, YY = Owner.Y;
                    Game.Map MMap = Kernel.Maps[Owner.MapID];
                    if (MMap.SelectCoordonates(ref XX, ref YY))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (KhaledMohamed.Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = infoss.ID;
                        floorItem.Item.Plus = floorItem.Item.Plus;
                        floorItem.Item.MaximDurability = infoss.Durability;
                        floorItem.Item.Durability = infoss.Durability;
                        floorItem.Item.MobDropped = true;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.ItemID = infoss.ID;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = XX;
                        floorItem.Item.StackSize = 1;
                        floorItem.Item.MaxStackSize = infoss.StackSize;
                        floorItem.Y = YY;
                        floorItem.OwnerUID = killer.UID;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (MMap.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        MMap.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                    }
                }
                for (int x = 0; x < 5; x++)
                {
                    var infoss = Database.ConquerItemInformation.BaseInformations[3004181];
                    ushort XX = Owner.X, YY = Owner.Y;
                    Game.Map MMap = Kernel.Maps[Owner.MapID];
                    if (MMap.SelectCoordonates(ref XX, ref YY))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (KhaledMohamed.Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = infoss.ID;
                        floorItem.Item.Plus = floorItem.Item.Plus;
                        floorItem.Item.MaximDurability = infoss.Durability;
                        floorItem.Item.Durability = infoss.Durability;
                        floorItem.Item.MobDropped = true;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.ItemID = infoss.ID;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = XX;
                        floorItem.Item.StackSize = 1;
                        floorItem.Item.MaxStackSize = infoss.StackSize;
                        floorItem.Y = YY;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (MMap.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        MMap.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                    }
                }
                for (int x = 0; x < 3; x++)
                {
                    var infoss = Database.ConquerItemInformation.BaseInformations[723723];
                    ushort XX = Owner.X, YY = Owner.Y;
                    Game.Map MMap = Kernel.Maps[Owner.MapID];
                    if (MMap.SelectCoordonates(ref XX, ref YY))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (KhaledMohamed.Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = infoss.ID;
                        floorItem.Item.Plus = floorItem.Item.Plus;
                        floorItem.Item.MaximDurability = infoss.Durability;
                        floorItem.Item.Durability = infoss.Durability;
                        floorItem.Item.MobDropped = true;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.ItemID = infoss.ID;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = XX;
                        floorItem.Item.StackSize = 1;
                        floorItem.Item.MaxStackSize = infoss.StackSize;
                        floorItem.Y = YY;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (MMap.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        MMap.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                    }
                }
                if (Kernel.Rate(30))
                {
                    uint ItemID = 0;
                    byte type1 = 27;
                    int xxx = Kernel.Random.Next(12, 12);
                    for (int i = 0; i < xxx; i++)
                    {
                        type1 = (byte)Kernel.Random.Next(12, 28);
                        switch (type1)
                        {
                            case 1:
                                ItemID = 729690;
                                break;
                            case 2:
                                ItemID = 729690;
                                break;
                            case 3:
                                ItemID = 729690;
                                break;
                            case 4:
                                ItemID = 729690;
                                break;
                            case 5:
                                ItemID = 729690;
                                break;
                            case 6:
                                ItemID = 729690;
                                break;
                            case 7:
                                ItemID = 729690;
                                break;
                            case 8:
                                ItemID = 729690;
                                break;
                            case 9:
                                ItemID = 729690;
                                break;
                            case 10:
                                ItemID = 729690;
                                break;
                        }
                        var infos = Database.ConquerItemInformation.BaseInformations[ItemID];
                        ushort X = Owner.X, Y = Owner.Y;
                        Game.Map Map = Kernel.Maps[Owner.MapID];
                        if (Map.SelectCoordonates(ref X, ref Y))
                        {
                            Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                            floorItem.Item = new Network.GamePackets.ConquerItem(true);
                            floorItem.Item.Color = (Game.Enums.Color)Kernel.Random.Next(4, 8);
                            floorItem.Item.ID = ItemID;
                            floorItem.Item.Plus = floorItem.Item.Plus;
                            floorItem.Item.MaximDurability = infos.Durability;
                            floorItem.Item.Durability = infos.Durability;
                            floorItem.Item.StackSize = 1;
                            floorItem.Item.MaxStackSize = infos.StackSize;
                            floorItem.Item.MobDropped = true;
                            floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                            floorItem.ItemID = ItemID;
                            floorItem.MapID = Owner.MapID;
                            floorItem.MapObjType = Game.MapObjectType.Item;
                            floorItem.X = X;
                            floorItem.Y = Y;
                            floorItem.Owner = killer.Owner;
                            floorItem.Type = Network.GamePackets.FloorItem.Drop;
                            floorItem.OnFloor = Time32.Now;
                            floorItem.ItemColor = floorItem.Item.Color;
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                            while (Map.Npcs.ContainsKey(floorItem.UID))

                                floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;

                            Map.AddFloorItem(floorItem);

                            SendScreenSpawn(floorItem);

                        }
                    }
                }
                foreach (var client in Kernel.GamePool.Values)
                {
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message(" Congratulations " + killer.Name + " Has Killed " + Name + " and  Get 1000000 ConquerPoints And OnlinePoints 1000 And [5] SvageBone And Token Epic Jiang [1 Stage] And 1.500.000.000 Money ", Message.Center));
                }
            }
            #endregion
            #endregion
            #region Boss[DragonIsland]
            if (Name == "SnowBanshee" || Name == "ThrillingSpook" || Name == "NemesisTyrant" || Name == "TeratoDragon")
            {
                killer.Owner.Entity.ConquerPoints += ServerRates.BigMonster;
                killer.Owner.Entity.OnlinePoints += 20;
                if (killer.Owner.Team != null)
                {
                    foreach (Client.GameState tm in killer.Owner.Team.Teammates)
                    {
                        tm.Entity.SubClasses.StudyPoints += 150;
                    }
                }
                else
                    killer.SubClasses.StudyPoints += 150;
                for (int x = 0; x < 1; x++)
                {
                    var infoss = Database.ConquerItemInformation.BaseInformations[3004181];
                    ushort XX = Owner.X, YY = Owner.Y;
                    Game.Map MMap = Kernel.Maps[Owner.MapID];
                    if (MMap.SelectCoordonates(ref XX, ref YY))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (KhaledMohamed.Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = infoss.ID;
                        floorItem.Item.Plus = floorItem.Item.Plus;
                        floorItem.Item.MaximDurability = infoss.Durability;
                        floorItem.Item.Durability = infoss.Durability;
                        floorItem.Item.MobDropped = true;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.ItemID = infoss.ID;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = XX;
                        floorItem.Item.StackSize = 1;
                        floorItem.Item.MaxStackSize = infoss.StackSize;
                        floorItem.Y = YY;
                        floorItem.OwnerUID = killer.UID;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (MMap.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        MMap.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);

                    }
                }
                foreach (var client in Kernel.GamePool.Values)
                {
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message(" Congratulations " + killer.Name + " Has Killed " + Name + " and Get  " + ServerRates.BigMonster + " ConquerPoints And OnlinePoints 20 And SavageBone ", Message.Center));
                }
            }
            #endregion
            #endregion
         #region TombRush
            if (killer.MapID == 1819)
            {
                if (Name == "TombRaider")
                {
                    if (killer.JadeDragonPendant != 30 && killer.SupremeJade != 10)
                    {
                        if (Kernel.Rate(30, 1000))
                        {
                            if (killer.Owner.Inventory.Count != 40)
                            {
                                Random Nr = new Random();
                                int R = Nr.Next(0, 3);
                                if (R == 1)
                                {
                                    killer.Owner.Inventory.Add(3200541, 0, 1);
                                    killer.JadeDragonPendant++;
                                }
                                if (R == 2)
                                {
                                    killer.Owner.Inventory.Add(3200542, 0, 1);
                                    killer.SupremeJade++;
                                }
                            }
                            else
                            {
                                killer.Owner.Send("Your Inventory is full, make some rooms.");
                            }
                            return;
                        }
                    }
                }
                if (Name == "TombRaider")
                {
                    if (killer.JadeDragonPendant != 30 && killer.SupremeJade != 10)
                    {
                        if (Kernel.Rate(30, 1000))
                        {
                            if (killer.Owner.Inventory.Count != 40)
                            {
                                Random Nr = new Random();
                                int R = Nr.Next(0, 3);
                                if (R == 1)
                                {
                                    killer.Owner.Inventory.Add(3200541, 0, 1);
                                    killer.JadeDragonPendant++;
                                }
                                if (R == 2)
                                {
                                    killer.Owner.Inventory.Add(3200542, 0, 1);
                                    killer.SupremeJade++;
                                }
                            }
                            else
                            {
                                killer.Owner.Send("Your Inventory is full, make some rooms.");
                            }
                            return;
                        }
                    }
                }
            }
            #endregion
         #region SnowDemon Quest vip6/only
            if (Name == "SnowDemon")
            {
                if (killer.Name.Contains("SnowDemon"))
                {
                    return;
                }
                killer.ConquerPoints += 1;
                killer.BoundCps += 10000000;
                killer.OnlinePoints += 10;
                killer.SubClasses.StudyPoints += 40000;
                Network.GamePackets._String str = new _String(true);
                str.UID = killer.UID;
                str.TextsCount = 1;
                str.Type = _String.Effect;
                str.Texts.Add("accession2");
                killer.Owner.SendScreen(str, true);
                killer.Send(new Network.GamePackets.NpcReply(Network.GamePackets.NpcReply.MessageBox, "" + killer.Name + " Killed " + Name + " Monster TCWarder in Desert and Recievd 25.000.000 cps and (10) OnlinePoint"));
                Kernel.SendWorldMessage(new Message("Team " + killer.Name + " Killed Monster TCWarder in Desert and Recievd 500.000.000 cps and (100.000) OnlinePoint", System.Drawing.Color.Yellow, Network.GamePackets.Message.Guild), Program.Values);
            }
          #endregion 
         #region DragonIsland(AnniversaryStar)
            if (killer.MapID == 10137)
            {
                if (Kernel.Rate(3))
                {
                    var infoss = Database.ConquerItemInformation.BaseInformations[3303191];
                    ushort XX = Owner.X, YY = Owner.Y;
                    Game.Map MMap = Kernel.Maps[Owner.MapID];
                    if (MMap.SelectCoordonates(ref XX, ref YY))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = 3303191;
                        floorItem.Item.Plus = floorItem.Item.Plus;
                        floorItem.Item.MaximDurability = infoss.Durability;
                        floorItem.Item.Durability = infoss.Durability;
                        floorItem.Item.MobDropped = true;

                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.ItemID = 3303191;
                        floorItem.MapID = Owner.MapID;
                        floorItem.Item.StackSize = 1;
                        floorItem.Item.MaxStackSize = infoss.StackSize;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = XX;
                        floorItem.Owner = killer.Owner; floorItem.OwnerUID = killer.UID; floorItem.Y = YY;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (MMap.Npcs.ContainsKey(floorItem.UID))
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        MMap.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                    }
                }
            }
            #endregion
         #region RedDevilL117(helthwin)
            if (Name == "RedDevilL117")
            {
                uint Uid = 0;
                byte type = 2;
                for (int i = 0; i < 1; i++)
                {
                    type = (byte)Kernel.Random.Next(1, 70);
                    switch (type)
                    {
                        case 1:
                            Uid = 723030; //helthwin
                            break;

                    }

                    if (Uid != 0)
                    {
                        ushort X = Owner.X, Y = Owner.Y;
                        Game.Map Map = Kernel.Maps[Owner.MapID];
                        if (Map.SelectCoordonates(ref X, ref Y))
                        {
                            killer.Owner.Inventory.Add(Uid, 0, 1);
                            Kernel.Spawn4 = false;
                            killer.Send(new Network.GamePackets.NpcReply(Network.GamePackets.NpcReply.MessageBox, "You get 1 Helthwin"));
                            Network.GamePackets._String str = new _String(true);
                            str.UID = killer.UID;
                            str.TextsCount = 1;
                            str.Type = _String.Effect;
                            str.Texts.Add("cortege");
                            killer.Owner.SendScreen(str, true);
                        }
                    }
                }
            }
            #endregion
            #region GoldenOctopus
            if (Name == "GoldenOctopus")
            {
                uint ItemID = 0;
                byte type1 = 30;
                for (int i = 0; i < 12; i++)
                {
                    type1 = (byte)Kernel.Random.Next(1, 15);
                    switch (type1)
                    {
                        case 1:
                            ItemID = 723342;
                            break;
                        case 2:
                            ItemID = 723341;
                            break;
                        case 3:
                            ItemID = 3005365;
                            break;
                        case 4:
                            ItemID = 360144;
                            break;
                        case 5:
                            ItemID = 200538;
                            break;
                        case 6:
                            ItemID = 727317;
                            break;
                        case 7:
                            ItemID = 3005892;
                            break;
                        case 8:
                            ItemID = 3005891;
                            break;
                        case 9:
                            ItemID = 200540;
                            break;
                        case 10:
                            ItemID = 200481;
                            break;
                        case 11:
                            ItemID = 193445;
                            break;
                        case 12:
                            ItemID = 193525;
                            break;
                        case 13:
                            ItemID = 3004247;
                            break;
                        case 14:
                            ItemID = 3004249;
                            break;
                        case 15:
                            ItemID = 3004248;
                            break;
                    }
                    DropItem(killer, ItemID);
                }
                KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Congratulations! " + killer.Name + " Has Killed " + Name + "and dropped A Rare Items!", Message.TopLeft));
                return;
            }
            #endregion
            #region SilverOctopus
            if (Name == "SilverOctopus")
            {
                Random R = new Random();
                int Nr = R.Next(1, 1);
                if (Nr == 1)
                {
                    killer.Owner.Inventory.Add(711610, 0, 1);
                    killer.Owner.Send(new Message("You have get SilverCoin.", System.Drawing.Color.White, Message.Talk));
                }
            }
            #endregion
            #region CoinsStealer
            if (Name == "CoinsStealer")
            {
                Random randoms = new Random();
                int r = randoms.Next(1, 30);
                if (r == 5)
                {
                    killer.Owner.Inventory.Add(711609, 0, 1);
                    killer.Owner.Send(new Message("Congratulations! You have got 1 GoldCoin", Message.System));
                }
                else if (r == 10)
                {
                    killer.Owner.Inventory.Add(711610, 0, 1);
                    killer.Owner.Send(new Message("Congratulations! You have got 1 SilverCoin", Message.System));
                }
                else if (r == 15)
                {
                    killer.Owner.Inventory.Add(711611, 0, 1);
                    killer.Owner.Send(new Message("Congratulations! You have got 1 CopperCoin", Message.System));
                }
            }
            #endregion
            #region FrozenGrotto 5
            
            #region GrottoLady
            if (Name == "GrottoLady")
            {
                byte times = (byte)Kernel.Random.Next(1, 3);
                byte ref_times = (byte)Kernel.Random.Next(1, 2);
                for (byte i = 0; i < times; i++)
                {
                    uint Uid = 0;
                    byte type = (byte)Kernel.Random.Next(1, 20);
                    switch (type)
                    {
                        case 1: Uid = 721347; break;
                    }

                    if (Uid != 0)
                    {
                        DropItem(killer, Uid);
                    }
                }
            }
            #endregion
            #endregion
            #region EveryThingHas
            #region ApeSkin
            {
                if (Name == "ThunderApe" && Kernel.Rate(30))
                {

                    var infos = Database.ConquerItemInformation.BaseInformations[729088];
                    ushort X = Owner.X, Y = Owner.Y;
                    Game.Map Map = Kernel.Maps[Owner.MapID];
                    if (Map.SelectCoordonates(ref X, ref Y))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = 729088;
                        floorItem.Item.MobDropped = true;
                        floorItem.Item.MaximDurability = infos.Durability;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.Item.StackSize = 1;
                        floorItem.Item.MaxStackSize = infos.StackSize;
                        floorItem.ItemID = 729088;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = X;
                        floorItem.Y = Y;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (Map.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        Map.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                    }
                }
                if (Name == "ThunderApe" && Kernel.Rate(10))
                {

                    var infos = Database.ConquerItemInformation.BaseInformations[729088];
                    ushort X = Owner.X, Y = Owner.Y;
                    Game.Map Map = Kernel.Maps[Owner.MapID];
                    if (Map.SelectCoordonates(ref X, ref Y))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = 729088;
                        floorItem.Item.MobDropped = true;
                        floorItem.Item.MaximDurability = infos.Durability;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.Item.StackSize = 5;
                        floorItem.Item.MaxStackSize = infos.StackSize;
                        floorItem.ItemID = 729088;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = X;
                        floorItem.Y = Y;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (Map.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        Map.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                    }
                }
            }
            #endregion
            #region SnakeHeart
            {
                if (Name == "Snakeman" && Kernel.Rate(30))
                {

                    var infos = Database.ConquerItemInformation.BaseInformations[729089];
                    ushort X = Owner.X, Y = Owner.Y;
                    Game.Map Map = Kernel.Maps[Owner.MapID];
                    if (Map.SelectCoordonates(ref X, ref Y))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = 729089;
                        floorItem.Item.MobDropped = true;
                        floorItem.Item.MaximDurability = infos.Durability;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.Item.StackSize = 1;
                        floorItem.Item.MaxStackSize = infos.StackSize;
                        floorItem.ItemID = 729089;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = X;
                        floorItem.Y = Y;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (Map.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        Map.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                    }
                }
                if (Name == "Snakeman" && Kernel.Rate(10))
                {

                    var infos = Database.ConquerItemInformation.BaseInformations[729089];
                    ushort X = Owner.X, Y = Owner.Y;
                    Game.Map Map = Kernel.Maps[Owner.MapID];
                    if (Map.SelectCoordonates(ref X, ref Y))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = 729089;
                        floorItem.Item.MobDropped = true;
                        floorItem.Item.MaximDurability = infos.Durability;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.Item.StackSize = 5;
                        floorItem.Item.MaxStackSize = infos.StackSize;
                        floorItem.ItemID = 729089;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = X;
                        floorItem.Y = Y;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (Map.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        Map.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                    }
                }
            }
            #endregion
            #region BirdClaw
            {
                if (Name == "Birdman" && Kernel.Rate(30))
                {

                    var infos = Database.ConquerItemInformation.BaseInformations[729094];
                    ushort X = Owner.X, Y = Owner.Y;
                    Game.Map Map = Kernel.Maps[Owner.MapID];
                    if (Map.SelectCoordonates(ref X, ref Y))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = 729094;
                        floorItem.Item.MobDropped = true;
                        floorItem.Item.MaximDurability = infos.Durability;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.Item.StackSize = 1;
                        floorItem.Item.MaxStackSize = infos.StackSize;
                        floorItem.ItemID = 729094;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = X;
                        floorItem.Y = Y;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (Map.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        Map.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                    }
                }
                if (Name == "Birdman" && Kernel.Rate(10))
                {

                    var infos = Database.ConquerItemInformation.BaseInformations[729094];
                    ushort X = Owner.X, Y = Owner.Y;
                    Game.Map Map = Kernel.Maps[Owner.MapID];
                    if (Map.SelectCoordonates(ref X, ref Y))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = 729094;
                        floorItem.Item.MobDropped = true;
                        floorItem.Item.MaximDurability = infos.Durability;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.Item.StackSize = 5;
                        floorItem.Item.MaxStackSize = infos.StackSize;
                        floorItem.ItemID = 729094;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = X;
                        floorItem.Y = Y;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (Map.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        Map.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                    }
                }
            }
            #endregion
            #region BatWing
            {
                if (Name == "TombBat" && Kernel.Rate(30))
                {

                    var infos = Database.ConquerItemInformation.BaseInformations[729098];
                    ushort X = Owner.X, Y = Owner.Y;
                    Game.Map Map = Kernel.Maps[Owner.MapID];
                    if (Map.SelectCoordonates(ref X, ref Y))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = 729098;
                        floorItem.Item.MobDropped = true;
                        floorItem.Item.MaximDurability = infos.Durability;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.Item.StackSize = 1;
                        floorItem.Item.MaxStackSize = infos.StackSize;
                        floorItem.ItemID = 729098;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = X;
                        floorItem.Y = Y;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (Map.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        Map.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                    }
                }
                if (Name == "Tombat" && Kernel.Rate(10))
                {

                    var infos = Database.ConquerItemInformation.BaseInformations[729098];
                    ushort X = Owner.X, Y = Owner.Y;
                    Game.Map Map = Kernel.Maps[Owner.MapID];
                    if (Map.SelectCoordonates(ref X, ref Y))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = 729098;
                        floorItem.Item.MobDropped = true;
                        floorItem.Item.MaximDurability = infos.Durability;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.Item.StackSize = 5;
                        floorItem.Item.MaxStackSize = infos.StackSize;
                        floorItem.ItemID = 729098;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = X;
                        floorItem.Y = Y;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.Owner = killer.Owner;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (Map.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        Map.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                    }
                }
            }
            #endregion
            #endregion
            #region vip monster Quest Vip
            if (Name == "VIPZero")
            {

                killer.VipMonsterPoints += 1;
                killer.Owner.Send(new Message("killed  " + Name + " and get " + 1 + " VIP Monster Points #00", System.Drawing.Color.Azure, Message.TopLeft));

            }
            if (Name == "VIPOne")
            {

                killer.VipMonsterPoints += 1;
                killer.Owner.Send(new Message("killed  " + Name + " and get " + 1 + " VIP Monster Points #00", System.Drawing.Color.Azure, Message.TopLeft));

            }
            if (Name == "VIPTwo")
            {

                killer.VipMonsterPoints += 1;
                killer.Owner.Send(new Message("killed  " + Name + " and get " + 1 + " VIP Monster Points #00", System.Drawing.Color.Azure, Message.TopLeft));

            }
            if (Name == "VIPThree")
            {

                killer.VipMonsterPoints += 1;
                killer.Owner.Send(new Message("killed  " + Name + " and get " + 1 + " VIP Monster Points #00", System.Drawing.Color.Azure, Message.TopLeft));

            }
            if (Name == "VIPFour")
            {

                killer.VipMonsterPoints += 1;
                killer.Owner.Send(new Message("killed  " + Name + " and get " + 1 + " VIP Monster Points #00", System.Drawing.Color.Azure, Message.TopLeft));

            }
            if (Name == "VIPFive")
            {

                killer.VipMonsterPoints += 1;
                killer.Owner.Send(new Message("killed  " + Name + " and get " + 1 + " VIP Monster Points #00", System.Drawing.Color.Azure, Message.TopLeft));

            }
            #endregion  // quest vip 
            #region System Killed Massege KingDom
            if (Name == killer.QuestMob)
            {
                killer.QuestKO++;
                killer.Send(new Message(" " + killer.QuestMob + "s Killed: " + killer.QuestKO + ". Target: 600. From: " + killer.QuestFrom + "Realm.", 2005));
                if (killer.QuestKO >= 600)
                {
                    killer.Send(new Message("You have killed enough monsters for the KingDom quest. Go report to the " + killer.QuestFrom + " Realm.", 2005));
                }
            }
            #endregion
            #region Cloud Jar
            if (Name == killer.QuestMob)
            {
                killer.QuestKO++;
                killer.Send(new Message(" " + killer.QuestMob + "s Killed: " + killer.QuestKO + ". Target: 2000. From: " + killer.QuestFrom + "Captain.", 2005));
                if (killer.QuestKO >= 2000)
                {
                    killer.Send(new Message("You have killed enough monsters for the quest. Go report to the " + killer.QuestFrom + "Captain.", 2005));
                }
            }
            #endregion
            #region DisCity
            if (Name == "Naga")
            {
                {
                    killer.DisKO += 1;
                    killer.Owner.Send(new Message("Congratulations! You have got 1 Kill you have Now " + killer.DisKO + " DisKo Points", System.Drawing.Color.Azure, Message.TopLeft));
                    return;
                }
            }
            if (Name == "Temptress")
            {
                {
                    killer.DisKO += 1;
                    killer.Owner.Send(new Message("Congratulations! You have got 1 Kill you have Now " + killer.DisKO + " DisKo Points", System.Drawing.Color.Azure, Message.TopLeft));
                    return;
                }
            }
            if (Name == "Centicore")
            {
                {
                    killer.DisKO += 1;
                    killer.Owner.Send(new Message("Congratulations! You have got 1 Kill you have Now " + killer.DisKO + " DisKo Points", System.Drawing.Color.Azure, Message.TopLeft));
                    return;
                }
            }
            if (Name == "HellTroll")
            {
                {
                    killer.DisKO += 3;
                    killer.Owner.Send(new Message("Congratulations! You have got 3 Kill you have Now " + killer.DisKO + " DisKo Points", System.Drawing.Color.Azure, Message.TopLeft));
                    return;
                }
            }

            #endregion
            #region SpecialItemDrop
            foreach (SpecialItemDrop sitem in SpecialItemDropList)
            {
                if (sitem.Map != 0 && Owner.MapID != sitem.Map)
                    continue;
                if (Kernel.Rate(sitem.Rate, sitem.Discriminant))
                {
                    if (killer.VIPLevel < 0)
                    {
                        if (killer.Owner.Inventory.Count <= 39)
                        {
                            killer.Owner.Inventory.Add((uint)sitem.ItemID, 0, 1);
                            return;
                        }
                    }
                    if (sitem.ItemID == 0 || !Database.ConquerItemInformation.BaseInformations.ContainsKey((uint)sitem.ItemID))
                        return;
                    var infos = Database.ConquerItemInformation.BaseInformations[(uint)sitem.ItemID];
                    ushort X = Owner.X, Y = Owner.Y;
                    Game.Map Map = Kernel.Maps[Owner.MapID];
                    if (Map.SelectCoordonates(ref X, ref Y))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (KhaledMohamed.Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = (uint)sitem.ItemID;
                        floorItem.Item.MaximDurability = infos.Durability;
                        floorItem.Item.MobDropped = true;
                        if (!Network.PacketHandler.IsEquipment(sitem.ItemID) && infos.ConquerPointsWorth == 0)
                        {
                            floorItem.Item.StackSize = 1;
                            floorItem.Item.MaxStackSize = infos.StackSize;
                        }
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.ItemID = (uint)sitem.ItemID;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = X;
                        floorItem.Y = Y;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.Owner = killer.Owner;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (Map.Npcs.ContainsKey(floorItem.UID))
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        Map.AddFloorItem(floorItem);
                        SendScreenSpawn(floorItem);
                        break;
                    }
                }
            }
            #endregion
            #region ChestDemon - ahmed
            uint ran1 = (uint)KhaledMohamed.Kernel.Random.Next(1, 22);
            if (ran1 > 15)
            {
                if (this.Name == "ChestDemon")
                {
                    if (killer.Name.Contains("Guard"))
                        return;

                    uint Uid = 0;
                    Random R = new Random();
                    //int Nr = R.Next(1, 1);
                    switch (((byte)Kernel.Random.Next(1, 8)))
                    {
                        case 1:
                            Uid = 3000625;
                            break;


                        case 2:
                            Uid = 3000626;
                            break;


                        case 3:
                            Uid = 3000627;
                            break;
                    }

                    if (Uid != 0)
                    {
                        ushort X = Owner.X, Y = Owner.Y;
                        Game.Map Map = Kernel.Maps[Owner.MapID];
                        if (Map.SelectCoordonates(ref X, ref Y))
                        {
                            Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                            floorItem.Item = new Network.GamePackets.ConquerItem(true);
                            floorItem.Item.Color = (KhaledMohamed.Game.Enums.Color)Kernel.Random.Next(4, 8);
                            floorItem.Item.ID = Uid;
                            floorItem.Item.MaximDurability = floorItem.Item.Durability = 65535;
                            floorItem.Item.UID = ConquerItem.ItemUID.Next; ;
                            floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                            floorItem.ItemID = Uid;
                            floorItem.MapID = Owner.MapID;
                            floorItem.MapObjType = Game.MapObjectType.Item;
                            floorItem.X = X;
                            floorItem.Y = Y;
                            floorItem.Type = Network.GamePackets.FloorItem.Drop;
                            floorItem.OnFloor = Time32.Now;
                            floorItem.ItemColor = floorItem.Item.Color;
                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                            while (Map.Npcs.ContainsKey(floorItem.UID))
                                floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                            Map.AddFloorItem(floorItem);
                            SendScreenSpawn(floorItem);
                        }
                    }
                }
            }
            #endregion
            #region FuriousDevastato ( FirstStage Monster in TrojanEpicQuest ( Copra Edition ) )
            if (Name == "FuriousDevastato")
            {
                if (Kernel.Rate(80, 100))
                {
                    if (killer.Name.Contains("Guard"))
                    {
                        return;
                    }

                    uint ItemID = 3003336;
                    var infos = Database.ConquerItemInformation.BaseInformations[ItemID];
                    ushort X = Owner.X, Y = Owner.Y;
                    Game.Map Map = Kernel.Maps[Owner.MapID];
                    if (Map.SelectCoordonates(ref X, ref Y))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (KhaledMohamed.Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = ItemID;
                        floorItem.Item.Plus = floorItem.Item.Plus;
                        floorItem.Item.MaximDurability = infos.Durability;
                        floorItem.Item.Durability = infos.Durability;
                        floorItem.Item.MobDropped = true;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.ItemID = ItemID;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = X;
                        floorItem.Y = Y;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (Map.Npcs.ContainsKey(floorItem.UID))

                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;

                        Map.AddFloorItem(floorItem);

                        SendScreenSpawn(floorItem);
                    }
                    killer.Owner.Send(new Network.GamePackets.Message("Wow ! You Killed the " + Name + " and Got SolarScarp ! Keep Going !", System.Drawing.Color.Blue, 2005));
                    return;
                }
            }
            #endregion
            #region AwakeDevastator ( SecondStage Monster in TrojanEpicQuest ( Matrix Edition ) )
            if (Name == "AwakeDevastator")
            {
                if (Kernel.Rate(80, 100))
                {
                    if (killer.Name.Contains("Guard"))
                    {
                        return;
                    }

                    uint ItemID = 3003338;
                    var infos = Database.ConquerItemInformation.BaseInformations[ItemID];
                    ushort X = Owner.X, Y = Owner.Y;
                    Game.Map Map = Kernel.Maps[Owner.MapID];
                    if (Map.SelectCoordonates(ref X, ref Y))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (KhaledMohamed.Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = ItemID;
                        floorItem.Item.Plus = floorItem.Item.Plus;
                        floorItem.Item.MaximDurability = infos.Durability;
                        floorItem.Item.Durability = infos.Durability;
                        floorItem.Item.MobDropped = true;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.ItemID = ItemID;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = X;
                        floorItem.Y = Y;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (Map.Npcs.ContainsKey(floorItem.UID))

                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;

                        Map.AddFloorItem(floorItem);

                        SendScreenSpawn(floorItem);
                        killer.ConquerPoints += 100000;
                    }
                    killer.Owner.Send(new Message(" YOu killed  " + Name + " Got " + 20000 + " In MR-Naruto", System.Drawing.Color.Azure, 2005));
                    killer.Owner.Send(new Network.GamePackets.Message("Wow ! You Killed the " + Name + " and Got SolarEssence ! Keep Going !", System.Drawing.Color.Blue, 2005));
                    return;
                }
            }
            #endregion  
            #region EvilMonkMiseryA ( ThirdStage Monster in TrojanEpicQuest ( Copra Edition ) )
            if (Name == "EvilMonkMiseryA")
            {
                if (Kernel.Rate(80, 100))
                {
                    if (killer.Name.Contains("Guard"))
                    {
                        return;
                    }

                    uint ItemID = 3003335;
                    var infos = Database.ConquerItemInformation.BaseInformations[ItemID];
                    ushort X = Owner.X, Y = Owner.Y;
                    Game.Map Map = Kernel.Maps[Owner.MapID];
                    if (Map.SelectCoordonates(ref X, ref Y))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (KhaledMohamed.Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = ItemID;
                        floorItem.Item.Plus = floorItem.Item.Plus;
                        floorItem.Item.MaximDurability = infos.Durability;
                        floorItem.Item.Durability = infos.Durability;
                        floorItem.Item.MobDropped = true;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.ItemID = ItemID;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = X;
                        floorItem.Y = Y;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (Map.Npcs.ContainsKey(floorItem.UID))

                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;

                        Map.AddFloorItem(floorItem);

                        SendScreenSpawn(floorItem);
                    }
                    killer.Owner.Send(new Network.GamePackets.Message("Wow ! You Killed the " + Name + " and Got SolarBladeRemain ! Keep Going !", System.Drawing.Color.Blue, 2005));
                    return;
                }
            }
            #endregion
            #region GhostReaverAdv ( FourthStage Monster in TrojanEpicQuest ( Copra Edition ) )
            if (Name == "GhostReaverAdv")
            {
                if (Kernel.Rate(80, 100))
                {
                    if (killer.Name.Contains("Guard"))
                    {
                        return;
                    }

                    uint ItemID = 3003340;
                    var infos = Database.ConquerItemInformation.BaseInformations[ItemID];
                    ushort X = Owner.X, Y = Owner.Y;
                    Game.Map Map = Kernel.Maps[Owner.MapID];
                    if (Map.SelectCoordonates(ref X, ref Y))
                    {
                        Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                        floorItem.Item = new Network.GamePackets.ConquerItem(true);
                        floorItem.Item.Color = (KhaledMohamed.Game.Enums.Color)Kernel.Random.Next(4, 8);
                        floorItem.Item.ID = ItemID;
                        floorItem.Item.Plus = floorItem.Item.Plus;
                        floorItem.Item.MaximDurability = infos.Durability;
                        floorItem.Item.Durability = infos.Durability;
                        floorItem.Item.MobDropped = true;
                        floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Item;
                        floorItem.ItemID = ItemID;
                        floorItem.MapID = Owner.MapID;
                        floorItem.MapObjType = Game.MapObjectType.Item;
                        floorItem.X = X;
                        floorItem.Y = Y;
                        floorItem.Type = Network.GamePackets.FloorItem.Drop;
                        floorItem.OnFloor = Time32.Now;
                        floorItem.ItemColor = floorItem.Item.Color;
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                        while (Map.Npcs.ContainsKey(floorItem.UID))

                            floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;

                        Map.AddFloorItem(floorItem);

                        SendScreenSpawn(floorItem);
                    }
                    killer.Owner.Send(new Network.GamePackets.Message("Wow ! You Killed the " + Name + " and Got SolarBlade ! Keep Going !", System.Drawing.Color.Blue, 2005));
                    return;
                }
            }
            #endregion
            #region ThunderStrike
            if (killer.MapID == 3935)
            {
                if (killer.Owner.Quests.GetQuest(QuestID.ThunderStrike) == null || killer.Owner.Quests.CheckQuest(QuestID.ThunderStrike) == QuestPacket.QuestData.QuestStatus.Available)
                    killer.Owner.Quests.Accept(QuestID.ThunderStrike);
                if (killer.Owner.Quests.CheckQuest(QuestID.ThunderStrike) != QuestPacket.QuestData.QuestStatus.Finished)
                {
                    if (killer.Owner.Quests.GetQuest(QuestID.ThunderStrike).Kills < 300)
                    {
                        int R = 5;
                        if (Name == "RealmSolider")
                        {
                            R = Kernel.Random.Next(1, 5);
                        }
                        if (Name.Contains("MilitaryOfficer"))
                        {
                            killer.Owner.Send(new Message("A flood of enemy soldiers emerged from the haze when their leader was killed. Go and clear them!", System.Drawing.Color.Red, 2005));
                            R = 20;
                        }
                        if (Name == "KylinChariot")
                        {
                            R = 50;
                        }
                        killer.Owner.Quests.ThunderStrike(QuestID.ThunderStrike, (uint)R);
                        killer.Owner.Send(new Message("You've received " + killer.Owner.Quests.GetQuest(QuestID.ThunderStrike).Kills + " Strike Points by killing enemies firecrely. When you earn 300 Strike Points , you can claim a reward from the Kingdom Mission Envoy.", System.Drawing.Color.Red, Message.System));
                    }
                    else
                    {
                        if (!killer.RealmMessageBox)
                        {
                            killer.RealmMessageBox = true;
                            killer.Owner.MessageBox("You`ve completed the [Thunder Strike] mission in the realm. Report back to the Kingdom Mission Envoy to claim your reward.");
                        }
                        killer.Owner.Send(new Message("You've earend 300 Strike Points by killing enemies firercely. Go claim your reward from the Kingdom Mission Envoy.", System.Drawing.Color.Red, Message.System));
                    }
                }
            }

            #endregion ThunderStrike
            #region CrystalBounty

            if (killer.MapID == 3935)
            {
                if (killer.Owner.Quests.CheckQuest(QuestID.CrystalBounty) != QuestPacket.QuestData.QuestStatus.Finished)
                {
                    if (killer.Owner.Quests.GetQuest(QuestID.CrystalBounty) == null || killer.Owner.Quests.CheckQuest(QuestID.CrystalBounty) == QuestPacket.QuestData.QuestStatus.Available)
                        killer.Owner.Quests.Accept(QuestID.CrystalBounty);
                    if (killer.Owner.Quests.GetQuest(QuestID.CrystalBounty).Kills < 50)
                    {
                        int R = 5;
                        if (Name == "RealmSolider")
                        {
                            R = Kernel.Random.Next(1, 1);
                        }
                        if (Name.Contains("MilitaryOfficer"))
                        {
                            R = Kernel.Random.Next(1, 1);
                        }
                        if (Name == "KylinChariot")
                        {
                            R = Kernel.Random.Next(10, 10);
                        }
                        killer.Owner.Quests.CrystalBounty(QuestID.CrystalBounty, (uint)R);
                        if (killer.Owner.Quests.GetQuest(QuestID.CrystalBounty).Kills >= 50)
                        {
                            killer.Owner.Send(new Message("You've eliminated 50 enemies. Hurry and claim a bounty from the Realm Crystal.", System.Drawing.Color.Red, Message.System));
                        }
                    }
                    else
                    {
                        killer.Owner.Send(new Message("You've eliminated 50 enemies. Hurry and claim a bounty from the Realm Crystal.", System.Drawing.Color.Red, Message.System));
                    }
                }
            }

            #endregion CrystalBounty
            #region BeastsOfLegend
            if (killer.MapID == 3935)
            {
                if (killer.Owner.Quests.GetQuest(QuestID.BeastsOfLegend) == null || killer.Owner.Quests.CheckQuest(QuestID.BeastsOfLegend) == QuestPacket.QuestData.QuestStatus.Available)
                    killer.Owner.Quests.Accept(QuestID.BeastsOfLegend);
                if (killer.Owner.Quests.GetQuest(QuestID.BeastsOfLegend).QItem.Status != QuestPacket.QuestData.QuestStatus.Finished)
                {
                    bool spawn = false;
                    if (Name.Contains("VermilionBirdDefender") || Name.Contains("WhiteTigerDefender") || Name.Contains("AzureDragonDefender") || Name.Contains("BlackTurtleDefender"))
                    {
                        if (Kernel.Rate(30))
                        {
                            Database.MonsterInformation monster = new Database.MonsterInformation();
                            if (Name.Contains("AzureDragonDefender") && Kernel.Maps[3935].Entities.Where(i => i.Value.Name == "AzureDragon").Count() == 0)
                            {
                                monster.Mesh = 711;
                                monster.Name = "AzureDragon";
                                monster.ID = 7885;
                                spawn = true;
                            }
                            if (Name.Contains("BlackTurtleDefender") && Kernel.Maps[3935].Entities.Where(i => i.Value.Name == "BlackTurtle").Count() == 0)
                            {
                                monster.Mesh = 712;
                                monster.Name = "BlackTurtle";
                                monster.ID = 7888;
                                spawn = true;
                            }
                            if (Name.Contains("WhiteTigerDefender") && Kernel.Maps[3935].Entities.Where(i => i.Value.Name == "WhiteTiger").Count() == 0)
                            {
                                monster.Mesh = 709;
                                monster.Name = "WhiteTiger";
                                monster.ID = 7886;
                                spawn = true;
                            }
                            if (Name.Contains("VermilionBirdDefender") && Kernel.Maps[3935].Entities.Where(i => i.Value.Name == "VermilionBird").Count() == 0)
                            {
                                monster.Mesh = 710;
                                monster.Name = "VermilionBird";
                                monster.ID = 7887;
                                spawn = true;
                            }
                            if (spawn)
                            {
                                monster.Hitpoints = 500000;
                                monster.Level = 140;
                                monster.MaxAttack = 2100;
                                monster.AttackRange = 3;
                                monster.AttackType = 2;
                                monster.AttackSpeed = 1000;
                                monster.ViewRange = 7;
                                monster.MoveSpeed = 999999999;
                                monster.RunSpeed = 999999999;
                                monster.MinAttack = 1000;
                                Game.Entity entity = new Game.Entity(Game.EntityFlag.Monster, false);
                                entity.MapObjType = Game.MapObjectType.Monster;
                                entity.MonsterInfo = monster;
                                entity.MonsterInfo.Owner = entity;
                                entity.Name = monster.Name;
                                entity.MinAttack = monster.MinAttack;
                                entity.MaxAttack = entity.MagicAttack = monster.MaxAttack;
                                entity.Hitpoints = entity.MaxHitpoints = monster.Hitpoints;
                                entity.Body = monster.Mesh;
                                entity.Level = monster.Level;
                                entity.Defence = 90;
                                entity.X = killer.X;
                                entity.Y = killer.Y;
                                entity.UID = Kernel.Maps[3935].EntityUIDCounter.Next;
                                entity.MapID = 3935;
                                entity.SendUpdates = true;
                                killer.Owner.Map.RemoveEntity(entity);
                                killer.Owner.Map.AddEntity(entity);
                                killer.Owner.Screen.Reload(null);
                                spawn = false;
                            }
                        }
                    }
                    if (Name == "AzureDragon" || Name == "WhiteTiger" || Name == "BlackTurtle" || Name == "VermilionBird")
                    {
                        if (killer.Owner.Quests.GetQuest(QuestID.BeastsOfLegend).Kills == 0)
                        {
                            killer.Owner.Quests.IncreaseQuestKills(QuestID.BeastsOfLegend, 1);
                            killer.Owner.MessageBox("You`ve defeated the divine beast. Hurry and claim your reward from the Kingdom Mission Envoy!");
                        }
                    }
                }
            }
            #endregion
            #region Scramble

            if (killer.MapID == 3935)
            {
                if (killer.Owner.Quests.GetQuest(QuestID.ScrambleforJustice) == null || killer.Owner.Quests.CheckQuest(QuestID.ScrambleforJustice) == QuestPacket.QuestData.QuestStatus.Available)
                    killer.Owner.Quests.Accept(QuestID.ScrambleforJustice);
                if (killer.Owner.Quests.GetQuest(QuestID.ScrambleforJustice).QItem.Status != QuestPacket.QuestData.QuestStatus.Finished)
                {
                    if (Name == "AlluringWitch")
                    {
                        killer.Owner.MessageBox("You`ve defeated the AlluringWitch! Here's your reward!");
                        killer.Owner.Quests.FinishQuest(QuestID.ScrambleforJustice);
                    }
                }
            }
            #endregion Scramble
            #region DropMoney
            byte morepercent = 0;
            byte lessrate = 0;
            if (Kernel.Rate(Constants.MoneyDropRate - lessrate + morepercent))
            {
                if (killer.MapID == 2102) return;
                uint amount = (uint)Kernel.Random.Next((int)MinMoneyDropAmount, (int)MaxMoneyDropAmount);
                amount *= Constants.MoneyDropMultiple;
                if (amount > 1000000)
                    amount = 6000000;
                if (amount == 0) return;
                uint ItemID = KhaledMohamed.Network.PacketHandler.MoneyItemID(amount);
                ushort X = Owner.X, Y = Owner.Y;
                Game.Map Map = Kernel.Maps[Owner.MapID];
                if (Map.SelectCoordonates(ref X, ref Y))
                {
                    Network.GamePackets.FloorItem floorItem = new Network.GamePackets.FloorItem(true);
                    floorItem.ValueType = Network.GamePackets.FloorItem.FloorValueType.Money;
                    floorItem.Value = amount;
                    floorItem.ItemID = ItemID;
                    floorItem.MapID = Owner.MapID;
                    floorItem.MapObjType = Game.MapObjectType.Item;
                    floorItem.X = X;
                    floorItem.Y = Y;
                    floorItem.Type = Network.GamePackets.FloorItem.Drop;
                    floorItem.OnFloor = Time32.Now;
                    floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                    while (Map.Npcs.ContainsKey(floorItem.UID))
                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                    Map.AddFloorItem(floorItem);
                    SendScreenSpawn(floorItem);
                }
            }
            #endregion
            if (Name.Contains("ChestDemon"))
            {
                killer.ChestDemonkill += 50000;
                killer.Owner.Send(new Message("#00 You have killed " + Name + " Get 50000 Cps #00", System.Drawing.Color.Azure, Message.TopLeft));
            }

            else
            {
                if (killer.MapID != 3935)
                {
                    
                }

            }
        }
        public const int ReviverID = 9879;
        public static uint GetIDFromName(string Name)
        {
            foreach (var item in MonsterInformations.Values)
            {
                if (item.Name == Name)
                    return item.ID;
            }
            return 0;
        }
        public static SafeDictionary<uint, MonsterInformation> MonsterInformations = new SafeDictionary<uint, MonsterInformation>(8000);
        public void DropItem(Entity Owner, params uint[] param)
        {
            for (int x = 0; x < param.Length; x++)
            {
                var infos = ConquerItemInformation.BaseInformations[param[x]];
                ushort X = Owner.X, Y = Owner.Y;
                Game.Map Map = Kernel.Maps[Owner.MapID];
                if (Map.SelectCoordonates(ref X, ref Y))
                {

                    FloorItem floorItem = new FloorItem(true);
                    floorItem.Item = new ConquerItem(true);
                    floorItem.Item.Color = (Enums.Color)Kernel.Random.Next(4, 8);
                    floorItem.Item.ID = infos.ID;
                    floorItem.Item.Plus = 0;
                    floorItem.Item.StackSize = 1;
                    floorItem.Item.MaxStackSize = infos.StackSize;
                    floorItem.Item.MaximDurability = infos.Durability;
                    floorItem.Item.Durability = infos.Durability;
                    floorItem.Item.MobDropped = true;
                    floorItem.ValueType = FloorItem.FloorValueType.Item;
                    floorItem.ItemID = infos.ID;
                    floorItem.MapID = Owner.MapID;
                    floorItem.MapObjType = Game.MapObjectType.Item;
                    floorItem.X = X;
                    floorItem.Y = Y;
                    floorItem.Owner = Owner.Owner;
                    floorItem.Type = Network.GamePackets.FloorItem.Drop;
                    floorItem.OnFloor = Time32.Now;
                    floorItem.ItemColor = floorItem.Item.Color;
                    floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                    while (Map.Npcs.ContainsKey(floorItem.UID))

                        floorItem.UID = Network.GamePackets.FloorItem.FloorUID.Next;
                    Map.AddFloorItem(floorItem);

                    SendScreenSpawn(floorItem);
                }
            }
        }
        public static void Load()
        {
            using (var command = new MySqlCommand(MySqlCommandType.SELECT))
            {
                command.Select("monsterinfos");
                using (var reader = command.CreateReader())
                {

                    while (reader.Read())
                    {
                        MonsterInformation mf = new MonsterInformation();
                        mf.ID = reader.ReadUInt32("id");
                        mf.Name = reader.ReadString("name");
                        mf.Type = reader.ReadUInt32("type");
                        mf.Mesh = reader.ReadUInt16("lookface");
                        mf.Level = reader.ReadByte("level");
                        mf.Hitpoints = reader.ReadUInt32("life");
                        IniFile IniFile = new IniFile(Constants.MonstersPath);
                        if (IniFile.ReadString(mf.Name, "MaxLife") != "")
                        {
                            if (uint.Parse(IniFile.ReadString(mf.Name, "MaxLife")) != 0)
                            {
                                mf.Hitpoints = uint.Parse(IniFile.ReadString(mf.Name, "MaxLife"));
                              /*  byte boss = byte.Parse(IniFile.ReadString(mf.Name, "Boss"));
                                if (boss == 0)
                                    mf.Boss = false;
                                else mf.Boss = true;*/

                              
                            }
                        }
                        mf.Guard = mf.Name.Contains("Guard");
                        mf.Boss1 = reader.ReadUInt32("Boss1");
                        if (mf.Boss1 == 1 )
                        {
                            mf.Boss = true;
                        }
                        mf.ViewRange = reader.ReadUInt16("view_range");
                        mf.AttackRange = reader.ReadUInt16("attack_range");
                        mf.Defence = reader.ReadUInt16("defence");
                        mf.AttackType = reader.ReadByte("attack_user");
                        mf.MinAttack = reader.ReadUInt32("attack_min");
                        mf.MaxAttack = reader.ReadUInt32("attack_max");
                        mf.SpellID = reader.ReadUInt16("magic_type");
                        mf.MoveSpeed = reader.ReadInt32("move_speed");
                        mf.RunSpeed = reader.ReadInt32("run_speed");
                        mf.AttackSpeed = reader.ReadInt32("attack_speed");
                        mf.ExtraExperience = reader.ReadUInt32("extra_exp");
                        if (mf.MoveSpeed <= 500)
                            mf.MoveSpeed += 500;
                        if (mf.AttackSpeed <= 500)
                            mf.AttackSpeed += 500;
                       
                        MonsterInformations.Add(mf.ID, mf);
                    }
                }
            }

        }
        public MonsterInformation Copy()
        {
            MonsterInformation mf = new MonsterInformation();
            mf.ID = this.ID;
            mf.Name = this.Name;
            mf.Mesh = this.Mesh;
            mf.Level = this.Level;
            mf.Hitpoints = this.Hitpoints;
            mf.ViewRange = this.ViewRange;
            mf.AttackRange = this.AttackRange;
            mf.AttackType = this.AttackType;
            mf.MinAttack = this.MinAttack;
            mf.MaxAttack = this.MaxAttack;
            mf.SpellID = this.SpellID;
            mf.MoveSpeed = this.MoveSpeed;
            mf.RunSpeed = this.RunSpeed;
            mf.AttackSpeed = this.AttackSpeed;
            mf.BoundX = this.BoundX;
            mf.BoundY = this.BoundY;
            mf.BoundCX = this.BoundCX;
            mf.BoundCY = this.BoundCY;
            mf.RespawnTime = this.RespawnTime;
            mf.ExtraExperience = this.ExtraExperience;
            mf.OwnItemID = this.OwnItemID;
            mf.HPPotionID = this.HPPotionID;
            mf.MPPotionID = this.MPPotionID;
            mf.OwnItemRate = this.OwnItemRate;
            mf.Boss = this.Boss;
            mf.Guard = this.Guard;
            mf.Defence = this.Defence;
            return mf;
        }
    }
}