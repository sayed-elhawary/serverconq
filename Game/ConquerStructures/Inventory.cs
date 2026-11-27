using System;
using System.Linq;
using System.Collections.Generic;
using KhaledMohamed.Network.GamePackets;
using KhaledMohamed.Client;

namespace KhaledMohamed.Game.ConquerStructures
{
    public class Inventory
    {
        Dictionary<uint, ConquerItem> inventory;
        ConquerItem[] objects;
        public bool Add98(uint id, uint seconds, byte plus, byte bless, byte enchant, byte onesoc, byte twosoc, byte times, bool bound = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                while (times > 0)
                {
                    ConquerItem _ExistingItem;
                    Database.ConquerItemInformation iteminfo = new Database.ConquerItemInformation(id, 0);
                    if (Owner.Inventory.Contains(iteminfo.BaseInformation.ID, bound, iteminfo.BaseInformation.StackSize, out _ExistingItem))
                    {
                        if (_ExistingItem.StackSize == 0)
                            _ExistingItem.StackSize = 1;
                        ushort _StackCount = iteminfo.BaseInformation.StackSize;
                        _StackCount -= (ushort)_ExistingItem.StackSize;
                        if (_StackCount >= 1)
                            _StackCount += 1;
                        _ExistingItem.StackSize += 1;
                        Database.ConquerItemTable.UpdateStack(_ExistingItem);
                        _ExistingItem.Mode = Game.Enums.ItemMode.Update;
                        _ExistingItem.Send(Owner);
                        _ExistingItem.Mode = Game.Enums.ItemMode.Default;
                    }
                    else
                    {
                        if (Count <= 39)
                        {
                            ConquerItem item = new Network.GamePackets.ConquerItem(true);
                            item.ID = id;
                            item.Plus = plus;
                            item.Bless = bless;
                            item.Bound = bound;
                            item.TimeStamp = DateTime.Now;
                            item.Minutes = (seconds / 60);
                            item.TimeLeftInMinutes = seconds;
                            item.Enchant = enchant;
                            if (onesoc == 1)
                            {
                                item.SocketOne = Game.Enums.Gem.EmptySocket;
                            }
                            if (twosoc == 1)
                            {
                                item.SocketTwo = Game.Enums.Gem.EmptySocket;
                            }
                            if (id == 201009 && onesoc == 103 && twosoc == 103)
                            {
                                item.SocketOne = Game.Enums.Gem.SuperThunderGem;
                                item.SocketTwo = Game.Enums.Gem.SuperThunderGem;
                            }
                            if (id == 202009 && onesoc == 123 && twosoc == 123)
                            {
                                item.SocketOne = Game.Enums.Gem.SuperGloryGem;
                                item.SocketTwo = Game.Enums.Gem.SuperGloryGem;
                            }
                            if (id == 204009 && onesoc == 103 && twosoc == 123)
                            {
                                item.SocketOne = Game.Enums.Gem.SuperThunderGem;
                                item.SocketTwo = Game.Enums.Gem.SuperGloryGem;
                            }
                            item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                            item.StackSize = 1;
                            item.MaxStackSize = infos.BaseInformation.StackSize;
                            Add(item, Enums.ItemUse.CreateAndAdd);
                        }
                    }
                    times--;
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool AddBound98(uint id, uint seconds, byte plus, byte bless, byte enchant, byte onesoc, byte twosoc, byte times)
        {
            return Add98(id, seconds, plus, bless, enchant, onesoc, twosoc, times, true);
        }
        public bool AddBound99(uint id, uint seconds, byte plus, byte bless, byte times, bool bound = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                while (times > 0)
                {

                    ConquerItem _ExistingItem;
                    Database.ConquerItemInformation iteminfo = new Database.ConquerItemInformation(id, 0);
                    //  if (Owner.Inventory.Contains(iteminfo.BaseInformation.ID, iteminfo.BaseInformation.StackSize, out _ExistingItem))
                    if (GetStackContainer(infos.BaseInformation.ID, infos.BaseInformation.StackSize, 1, out _ExistingItem))
                    {
                        if (_ExistingItem.StackSize == 0)
                            _ExistingItem.StackSize = 1;
                        ushort _StackCount = iteminfo.BaseInformation.StackSize;
                        _StackCount -= (ushort)_ExistingItem.StackSize;
                        if (_StackCount >= 1)
                            _StackCount += 1;
                        _ExistingItem.StackSize += 1;
                        Database.ConquerItemTable.UpdateStack(_ExistingItem);
                        _ExistingItem.Mode = Game.Enums.ItemMode.Update;
                        _ExistingItem.Send(Owner);
                        _ExistingItem.Mode = Game.Enums.ItemMode.Default;
                    }
                    else
                    {
                        if (Count <= 39)
                        {
                            ConquerItem item = new Network.GamePackets.ConquerItem(true);
                            item.ID = id;
                            item.Plus = plus;
                            item.Bless = bless;
                            item.Enchant = 0;
                            item.Bound = bound;
                            item.TimeStamp = DateTime.Now;
                            item.Minutes = (seconds / 60);
                            item.TimeLeftInMinutes = seconds;
                            /* if (onesoc == 1)
                             {
                                 item.SocketOne = Game.Enums.Gem.EmptySocket;
                             }
                             if (twosoc == 1)
                             {
                                 item.SocketTwo = Game.Enums.Gem.EmptySocket;
                             }
                             if (id == 201009 && onesoc == 103 && twosoc == 103)
                             {
                                 item.SocketOne = Game.Enums.Gem.SuperThunderGem;
                                 item.SocketTwo = Game.Enums.Gem.SuperThunderGem;
                             }
                             if (id == 202009 && onesoc == 123 && twosoc == 123)
                             {
                                 item.SocketOne = Game.Enums.Gem.SuperGloryGem;
                                 item.SocketTwo = Game.Enums.Gem.SuperGloryGem;
                             }
                             if (id == 204009 && onesoc == 103 && twosoc == 123)
                             {
                                 item.SocketOne = Game.Enums.Gem.SuperThunderGem;
                                 item.SocketTwo = Game.Enums.Gem.SuperGloryGem;
                             }*/
                            item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                            item.StackSize = 1;
                            item.MaxStackSize = infos.BaseInformation.StackSize;
                            item.Color = (Game.Enums.Color)Kernel.Random.Next(3, 9);
                            Add(item, Enums.ItemUse.CreateAndAdd);
                        }
                    }
                    times--;
                }
            }
            catch (Exception exception)
            {
                Program.SaveException(exception);
            }
            return true;
        }
        public bool AddTime(uint id, uint seconds, bool bound = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, 0);
                if (Count <= 39)
                {
                    ConquerItem item = new ConquerItem(true);
                    {
                        item.ID = id;
                        item.Bound = bound;
                        item.TimeStamp = DateTime.Now;
                        item.Minutes = (seconds / 60);
                        item.TimeLeftInMinutes = seconds;
                        item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                    };
                    Add(item, Enums.ItemUse.CreateAndAdd);
                }
                else
                {
                    return false;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return true;
        }
        Client.GameState Owner;
        public Inventory(Client.GameState client)
        {
            Owner = client;
            inventory = new Dictionary<uint, ConquerItem>(40);
            //if (client != null)
            //    inventory = new Dictionary<uint, ConquerItem>(40 + (int)client.SashSlots);
            objects = new ConquerItem[0];
        }
        //public bool PowerExpBall(byte times = 1, bool bound = true)
        //{
        //    try
        //    {
        //        Database.ConquerItemInformation infos = new Database.ConquerItemInformation(723744, 0);
        //        while (times > 0)
        //        {
        //            if (Count <= 39)
        //            {
        //                ConquerItem item = new Network.GamePackets.ConquerItem(true);
        //                item.ID = 723744;
        //                item.Plus = 0;
        //                item.Bless = 0;
        //                item.Enchant = 0;
        //                item.SocketOne = 0;
        //                item.SocketTwo = 0;
        //                item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
        //                Add(item, Enums.ItemUse.CreateAndAdd);
        //            }
        //            else
        //            {
        //                return false;
        //            }
        //            times--;
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        Program.SaveException(e);
        //    }
        //    return true;
        //}
        //public bool GoldCup(byte times = 1, bool bound = true)
        //{
        //    try
        //    {
        //        Database.ConquerItemInformation infos = new Database.ConquerItemInformation(2100095, 0);
        //        while (times > 0)
        //        {
        //            if (Count <= 39)
        //            {
        //                ConquerItem item = new Network.GamePackets.ConquerItem(true);
        //                item.ID = 2100095;
        //                item.Plus = 0;
        //                item.Bless = 0;
        //                item.Enchant = 0;
        //                item.SocketOne = 0;
        //                item.SocketTwo = 0;
        //                item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
        //                Add(item, Enums.ItemUse.CreateAndAdd);
        //            }
        //            else
        //            {
        //                return false;
        //            }
        //            times--;
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        Program.SaveException(e);
        //    }
        //    return true;
        //}
        //public bool MrMonkSoul7(uint id, uint soulitem, uint purfylevel, uint timeofpurfy, byte plus, byte times, bool purfystabliz = false, bool bound = false)
        //{
        //    try
        //    {
        //        Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
        //        while (times > 0)
        //        {
        //            if (Count <= 39)
        //            {
        //                ConquerItem item = new Network.GamePackets.ConquerItem(true);
        //                #region Stacksize
        //                if (infos.BaseInformation.StackSize > 1)
        //                {
        //                    //item.StackSize = (byte)times;                                
        //                    ushort _StackCount = infos.BaseInformation.StackSize;
        //                    if (times <= infos.BaseInformation.StackSize)
        //                        _StackCount = (ushort)times;
        //                    item.StackSize = (ushort)_StackCount;
        //                    Database.ConquerItemTable.UpdateStack(item);
        //                    times -= (byte)_StackCount;
        //                }
        //                else
        //                {
        //                    item = new ConquerItem(true);
        //                    item.StackSize = 1;
        //                    times--;
        //                }
        //                #endregion Stacksize
        //                item.ID = id;
        //                item.Plus = plus;
        //                item.Bound = true;
        //                item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
        //                item.StackSize = 1;
        //                item.MaxStackSize = infos.BaseInformation.StackSize;
        //                item.SocketOne = Game.Enums.Gem.SuperDragonGem;
        //                item.SocketTwo = Game.Enums.Gem.SuperDragonGem;
        //                item.Enchant = 255;
        //                item.Bless = 7;
        //                item.Days = 7;
        //                Add(item, Enums.ItemUse.CreateAndAdd);
        //                if (purfystabliz == false)
        //                {
        //                    #region purfy without stablize
        //                    ItemAdding.Purification_ purify = new ItemAdding.Purification_();
        //                    purify.AddedOn = DateTime.Now;
        //                    purify.Available = true;
        //                    purify.ItemUID = item.UID;
        //                    purify.PurificationLevel = purfylevel;
        //                    purify.PurificationDuration = timeofpurfy * 24 * 60 * 60;
        //                    purify.PurificationItemID = soulitem;
        //                    Database.ItemAddingTable.AddPurification(purify);
        //                    item.Purification = purify;
        //                    item.Mode = KhaledMohamed.Game.Enums.ItemMode.Update;
        //                    item.Send(Owner);
        //                    ItemAdding effect = new ItemAdding(true);
        //                    effect.Type = ItemAdding.PurificationEffect;
        //                    effect.Append2(purify);
        //                    Owner.Send(effect);
        //                    #endregion
        //                }
        //                else
        //                {
        //                    #region purfy with stabliz
        //                    ItemAdding.Purification_ purify = new ItemAdding.Purification_();
        //                    purify.AddedOn = DateTime.Now;
        //                    purify.Available = true;
        //                    purify.ItemUID = item.UID;
        //                    purify.PurificationLevel = purfylevel;
        //                    purify.PurificationDuration = timeofpurfy * 24 * 60 * 60;
        //                    purify.PurificationItemID = soulitem;
        //                    Database.ItemAddingTable.AddPurification(purify);
        //                    item.Purification = purify;
        //                    item.Mode = KhaledMohamed.Game.Enums.ItemMode.Update;
        //                    item.Send(Owner);
        //                    ItemAdding effect = new ItemAdding(true);
        //                    effect.Type = ItemAdding.PurificationEffect;
        //                    effect.Append2(purify);
        //                    Owner.Send(effect);
        //                    var Backup = item.Purification;
        //                    Backup.PurificationDuration = 0;
        //                    item.Purification = Backup;
        //                    item.Send(Owner);
        //                    effect.Type = ItemAdding.StabilizationEffect;
        //                    effect.Append2(Backup);
        //                    Owner.Send(effect);
        //                    Database.ItemAddingTable.Stabilize(item.UID, Backup.PurificationItemID);
        //                    #endregion
        //                }
        //            }
        //            else
        //            {
        //                return false;
        //            }

        //        }
        //        times--;
        //    }
        //    catch (Exception e)
        //    {
        //        Program.SaveException(e);
        //    }
        //    return true;
        //}
        public bool Add(uint id, byte plus, byte Bless, byte Hp, byte Soc1, byte Soc2, byte Days, byte times = 1, bool bound = true, uint PurificationItemID = 0, uint PurificationLevel = 0, uint PurificationDuration = 0, bool Permnant = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                while (times > 0)
                {
                    if (Count <= 39)
                    {
                        ConquerItem item;
                        item = new ConquerItem(true);
                        {
                            #region Stacksize
                            if (infos.BaseInformation.StackSize > 1)
                            {
                                //item.StackSize = (byte)times;                                
                                ushort _StackCount = infos.BaseInformation.StackSize;
                                if (times <= infos.BaseInformation.StackSize)
                                    _StackCount = (ushort)times;
                                item.StackSize = (ushort)_StackCount;
                                Database.ConquerItemTable.UpdateStack(item);
                                times -= (byte)_StackCount;
                            }
                            else
                            {
                                item = new ConquerItem(true);
                                item.StackSize = 1;
                                times--;
                            }
                            #endregion Stacksize
                            item.ID = id;
                            item.Plus = plus;
                            item.Bless = Bless;
                            item.Enchant = Hp;
                            item.SocketOne = (Enums.Gem)Soc1;
                            item.SocketTwo = (Enums.Gem)Soc2;
                            item.DayStamp = DateTime.Now;
                            item.Days = Days;
                            item.Bound = true;

                            TimeSpan Remain = item.DayStamp.AddDays(item.Days) - DateTime.Now;
                            item.TimeLeftInMinutes = (uint)Remain.TotalSeconds;
                            item.Durability = item.MaximDurability = infos.BaseInformation.Durability;

                        };
                        this.Add(item, Enums.ItemUse.CreateAndAdd);
                        Database.ConquerItemTable.Update_Free(item, Owner);
                        if (!Permnant)
                        {
                            #region purfy without stablize
                            ItemAdding.Purification_ purify = new ItemAdding.Purification_();
                            purify.AddedOn = DateTime.Now;
                            purify.Available = true;
                            purify.ItemUID = item.UID;
                            purify.PurificationLevel = PurificationLevel;
                            purify.PurificationDuration = PurificationDuration * 24 * 60 * 60;
                            purify.PurificationItemID = PurificationItemID;
                            Database.ItemAddingTable.AddPurification(purify);
                            item.Purification = purify;
                            item.Mode = KhaledMohamed.Game.Enums.ItemMode.Update;
                            item.Send(Owner);
                            ItemAdding effect = new ItemAdding(true);
                            effect.Type = ItemAdding.PurificationEffect;
                            effect.Append2(purify);
                            Owner.Send(effect);
                            #endregion
                        }
                        else
                        {
                            #region purfy with stabliz
                            ItemAdding.Purification_ purify = new ItemAdding.Purification_();
                            purify.AddedOn = DateTime.Now;
                            purify.Available = true;
                            purify.ItemUID = item.UID;
                            purify.PurificationLevel = PurificationLevel;
                            purify.PurificationDuration = PurificationDuration * 24 * 60 * 60;
                            purify.PurificationItemID = PurificationItemID;
                            Database.ItemAddingTable.AddPurification(purify);
                            item.Purification = purify;
                            item.Mode = KhaledMohamed.Game.Enums.ItemMode.Update;
                            item.Send(Owner);
                            ItemAdding effect = new ItemAdding(true);
                            effect.Type = ItemAdding.PurificationEffect;
                            effect.Append2(purify);
                            Owner.Send(effect);
                            var Backup = item.Purification;
                            Backup.PurificationDuration = 0;
                            item.Purification = Backup;
                            item.Send(Owner);
                            effect.Type = ItemAdding.StabilizationEffect;
                            effect.Append2(Backup);
                            Owner.Send(effect);
                            Database.ItemAddingTable.Stabilize(item.UID, Backup.PurificationItemID);
                            #endregion
                        }
                    }
                    else
                    {
                        return false;
                    }
                    // times--;
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool AddSoul(uint id, uint soulitem, uint purfylevel, uint timeofpurfy, byte plus, byte times, bool purfystabliz = false, bool bound = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                while (times > 0)
                {
                    if (Count <= 39)
                    {
                        ConquerItem item = new ConquerItem(true);

                        #region Stacksize
                        if (infos.BaseInformation.StackSize > 1)
                        {
                            ushort _StackCount = infos.BaseInformation.StackSize;
                            if (times <= infos.BaseInformation.StackSize)
                                _StackCount = (ushort)times;
                            item.StackSize = (ushort)_StackCount;
                            Database.ConquerItemTable.UpdateStack(item);
                            times -= (byte)_StackCount;
                        }
                        else
                        {
                            item = new ConquerItem(true);
                            item.StackSize = 1;
                            times--;
                        }
                        #endregion Stacksize
                        item.ID = id;
                        item.Plus = plus;
                        item.Bound = false;
                        item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                        item.StackSize = 1;
                        item.MaxStackSize = infos.BaseInformation.StackSize;
                        item.SocketOne = Game.Enums.Gem.SuperDragonGem;
                        item.SocketTwo = Game.Enums.Gem.SuperDragonGem;
                        item.Enchant = 255;
                        item.Bless = 7;
                        item.Color = (Game.Enums.Color)Kernel.Random.Next(4, 8);
                        Add(item, Enums.ItemUse.CreateAndAdd);
                       
                        }
                    }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool AddKhaled(uint id, uint soulitem, uint purfylevel, uint timeofpurfy, byte plus, byte times, bool purfystabliz = false, bool bound = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                while (times > 0)
                {
                    if (Count <= 39)
                    {
                        ConquerItem item = new ConquerItem(true);

                        #region Stacksize
                        if (infos.BaseInformation.StackSize > 1)
                        {
                            ushort _StackCount = infos.BaseInformation.StackSize;
                            if (times <= infos.BaseInformation.StackSize)
                                _StackCount = (ushort)times;
                            item.StackSize = (ushort)_StackCount;
                            Database.ConquerItemTable.UpdateStack(item);
                            times -= (byte)_StackCount;
                        }
                        else
                        {
                            item = new ConquerItem(true);
                            item.StackSize = 1;
                            times--;
                        }
                        #endregion Stacksize
                        item.ID = id;
                        item.Plus = plus;
                        item.Bound = false;
                        item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                        item.StackSize = 1;
                        item.MaxStackSize = infos.BaseInformation.StackSize;
                        item.SocketOne = Game.Enums.Gem.SuperDragonGem;
                        item.SocketTwo = Game.Enums.Gem.SuperDragonGem;
                        item.Enchant = 255;
                        item.Bless = 7;
                        Add(item, Enums.ItemUse.CreateAndAdd);
                        if (purfystabliz == false)
                        {
                            #region purfy with out stablize
                            ItemAdding.Purification_ purify = new ItemAdding.Purification_();
                            purify.AddedOn = DateTime.Now;
                            purify.Available = true;
                            purify.ItemUID = item.UID;
                            purify.PurificationLevel = purfylevel;
                            purify.PurificationDuration = timeofpurfy * 24 * 60 * 60;
                            purify.PurificationItemID = soulitem;
                            Database.ItemAddingTable.AddPurification(purify);
                            item.Purification = purify;
                            item.Mode = KhaledMohamed.Game.Enums.ItemMode.Update;
                            item.Send(Owner);
                            ItemAdding effect = new ItemAdding(true);
                            effect.Type = ItemAdding.PurificationEffect;
                            effect.Append2(purify);
                            Owner.Send(effect);
                            #endregion
                        }
                        else
                        {
                            #region purfy with stabliz
                            ItemAdding.Purification_ purify = new ItemAdding.Purification_();
                            purify.AddedOn = DateTime.Now;
                            purify.Available = true;
                            purify.ItemUID = item.UID;
                            purify.PurificationLevel = purfylevel;
                            purify.PurificationDuration = timeofpurfy * 24 * 60 * 60;
                            purify.PurificationItemID = soulitem;
                            Database.ItemAddingTable.AddPurification(purify);
                            item.Purification = purify;
                            item.Mode = KhaledMohamed.Game.Enums.ItemMode.Update;
                            item.Send(Owner);
                            ItemAdding effect = new ItemAdding(true);
                            effect.Type = ItemAdding.PurificationEffect;
                            effect.Append2(purify);
                            Owner.Send(effect);
                            var Backup = item.Purification;
                            Backup.PurificationDuration = 0;
                            item.Purification = Backup;
                            item.Send(Owner);
                            effect.Type = ItemAdding.StabilizationEffect;
                            effect.Append2(Backup);
                            Owner.Send(effect);
                            Database.ItemAddingTable.Stabilize(item.UID, Backup.PurificationItemID);
                            #endregion
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
                times--;
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool AddSoul9(uint id, uint soulitem, uint purfylevel, uint timeofpurfy, byte plus, byte times, bool purfystabliz = false, bool bound = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                while (times > 0)
                {
                    if (Count <= 39)
                    {
                        ConquerItem item = new ConquerItem(true);

                        #region Stacksize
                        if (infos.BaseInformation.StackSize > 1)
                        {
                            ushort _StackCount = infos.BaseInformation.StackSize;
                            if (times <= infos.BaseInformation.StackSize)
                                _StackCount = (ushort)times;
                            item.StackSize = (ushort)_StackCount;
                            Database.ConquerItemTable.UpdateStack(item);
                            times -= (byte)_StackCount;
                        }
                        else
                        {
                            item = new ConquerItem(true);
                            item.StackSize = 1;
                            times--;
                        }
                        #endregion Stacksize
                        item.ID = id;
                        item.Plus = plus;
                        item.Bound = false;
                        item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                        item.StackSize = 1;
                        item.MaxStackSize = infos.BaseInformation.StackSize;
                        item.SocketOne = Game.Enums.Gem.SuperTortoiseGem;
                        item.SocketTwo = Game.Enums.Gem.SuperTortoiseGem;
                        item.Enchant = 255;
                        item.Bless = 7;
                        Add(item, Enums.ItemUse.CreateAndAdd);
                    }
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool AddSoul11(uint id, uint soulitem, uint purfylevel, uint timeofpurfy, byte plus, byte times, bool purfystabliz = false, bool bound = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                while (times > 0)
                {
                    if (Count <= 39)
                    {
                        ConquerItem item = new ConquerItem(true);

                        #region Stacksize
                        if (infos.BaseInformation.StackSize > 1)
                        {
                            ushort _StackCount = infos.BaseInformation.StackSize;
                            if (times <= infos.BaseInformation.StackSize)
                                _StackCount = (ushort)times;
                            item.StackSize = (ushort)_StackCount;
                            Database.ConquerItemTable.UpdateStack(item);
                            times -= (byte)_StackCount;
                        }
                        else
                        {
                            item = new ConquerItem(true);
                            item.StackSize = 1;
                            times--;
                        }
                        #endregion Stacksize
                        item.ID = id;
                        item.Plus = plus;
                        item.Bound = false;
                        item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                        item.StackSize = 1;
                        item.MaxStackSize = infos.BaseInformation.StackSize;
                        item.SocketOne = Game.Enums.Gem.SuperTortoiseGem;
                        item.SocketTwo = Game.Enums.Gem.SuperTortoiseGem;
                        item.Enchant = 255;
                        item.Bless = 7;
                        Add(item, Enums.ItemUse.CreateAndAdd);
                        if (purfystabliz == false)
                        {
                            #region purfy with out stablize
                            ItemAdding.Purification_ purify = new ItemAdding.Purification_();
                            purify.AddedOn = DateTime.Now;
                            purify.Available = true;
                            purify.ItemUID = item.UID;
                            purify.PurificationLevel = purfylevel;
                            purify.PurificationDuration = timeofpurfy * 24 * 60 * 60;
                            purify.PurificationItemID = soulitem;
                            Database.ItemAddingTable.AddPurification(purify);
                            item.Purification = purify;
                            item.Mode = KhaledMohamed.Game.Enums.ItemMode.Update;
                            item.Send(Owner);
                            ItemAdding effect = new ItemAdding(true);
                            effect.Type = ItemAdding.PurificationEffect;
                            effect.Append2(purify);
                            Owner.Send(effect);
                            #endregion
                        }
                        else
                        {
                            #region purfy with stabliz
                            ItemAdding.Purification_ purify = new ItemAdding.Purification_();
                            purify.AddedOn = DateTime.Now;
                            purify.Available = true;
                            purify.ItemUID = item.UID;
                            purify.PurificationLevel = purfylevel;
                            purify.PurificationDuration = timeofpurfy * 24 * 60 * 60;
                            purify.PurificationItemID = soulitem;
                            Database.ItemAddingTable.AddPurification(purify);
                            item.Purification = purify;
                            item.Mode = KhaledMohamed.Game.Enums.ItemMode.Update;
                            item.Send(Owner);
                            ItemAdding effect = new ItemAdding(true);
                            effect.Type = ItemAdding.PurificationEffect;
                            effect.Append2(purify);
                            Owner.Send(effect);
                            var Backup = item.Purification;
                            Backup.PurificationDuration = 0;
                            item.Purification = Backup;
                            item.Send(Owner);
                            effect.Type = ItemAdding.StabilizationEffect;
                            effect.Append2(Backup);
                            Owner.Send(effect);
                            Database.ItemAddingTable.Stabilize(item.UID, Backup.PurificationItemID);
                            #endregion
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
                times--;
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool AddSoul10(uint id, uint soulitem, uint purfylevel, uint timeofpurfy, byte plus, byte times, bool purfystabliz = false, bool bound = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                while (times > 0)
                {
                    if (Count <= 39)
                    {
                        ConquerItem item = new ConquerItem(true);

                        #region Stacksize
                        if (infos.BaseInformation.StackSize > 1)
                        {
                            ushort _StackCount = infos.BaseInformation.StackSize;
                            if (times <= infos.BaseInformation.StackSize)
                                _StackCount = (ushort)times;
                            item.StackSize = (ushort)_StackCount;
                            Database.ConquerItemTable.UpdateStack(item);
                            times -= (byte)_StackCount;
                        }
                        else
                        {
                            item = new ConquerItem(true);
                            item.StackSize = 1;
                            times--;
                        }
                        #endregion Stacksize
                        item.ID = id;
                        item.Plus = plus;
                        item.Bound = false;
                        item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                        item.StackSize = 1;
                        item.MaxStackSize = infos.BaseInformation.StackSize;
                        item.SocketOne = Game.Enums.Gem.SuperPhoenixGem;
                        item.SocketTwo = Game.Enums.Gem.SuperPhoenixGem;
                        item.Enchant = 255;
                        item.Bless = 7;
                        Add(item, Enums.ItemUse.CreateAndAdd);
                        if (purfystabliz == false)
                        {
                            #region purfy with out stablize
                            ItemAdding.Purification_ purify = new ItemAdding.Purification_();
                            purify.AddedOn = DateTime.Now;
                            purify.Available = true;
                            purify.ItemUID = item.UID;
                            purify.PurificationLevel = purfylevel;
                            purify.PurificationDuration = timeofpurfy * 24 * 60 * 60;
                            purify.PurificationItemID = soulitem;
                            Database.ItemAddingTable.AddPurification(purify);
                            item.Purification = purify;
                            item.Mode = KhaledMohamed.Game.Enums.ItemMode.Update;
                            item.Send(Owner);
                            ItemAdding effect = new ItemAdding(true);
                            effect.Type = ItemAdding.PurificationEffect;
                            effect.Append2(purify);
                            Owner.Send(effect);
                            #endregion
                        }
                        else
                        {
                            #region purfy with stabliz
                            ItemAdding.Purification_ purify = new ItemAdding.Purification_();
                            purify.AddedOn = DateTime.Now;
                            purify.Available = true;
                            purify.ItemUID = item.UID;
                            purify.PurificationLevel = purfylevel;
                            purify.PurificationDuration = timeofpurfy * 24 * 60 * 60;
                            purify.PurificationItemID = soulitem;
                            Database.ItemAddingTable.AddPurification(purify);
                            item.Purification = purify;
                            item.Mode = KhaledMohamed.Game.Enums.ItemMode.Update;
                            item.Send(Owner);
                            ItemAdding effect = new ItemAdding(true);
                            effect.Type = ItemAdding.PurificationEffect;
                            effect.Append2(purify);
                            Owner.Send(effect);
                            var Backup = item.Purification;
                            Backup.PurificationDuration = 0;
                            item.Purification = Backup;
                            item.Send(Owner);
                            effect.Type = ItemAdding.StabilizationEffect;
                            effect.Append2(Backup);
                            Owner.Send(effect);
                            Database.ItemAddingTable.Stabilize(item.UID, Backup.PurificationItemID);
                            #endregion
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
                times--;
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool AddSoul8(uint id, uint soulitem, uint purfylevel, uint timeofpurfy, byte plus, byte times, bool purfystabliz = false, bool bound = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                while (times > 0)
                {
                    if (Count <= 39)
                    {
                        ConquerItem item = new ConquerItem(true);

                        #region Stacksize
                        if (infos.BaseInformation.StackSize > 1)
                        {
                            ushort _StackCount = infos.BaseInformation.StackSize;
                            if (times <= infos.BaseInformation.StackSize)
                                _StackCount = (ushort)times;
                            item.StackSize = (ushort)_StackCount;
                            Database.ConquerItemTable.UpdateStack(item);
                            times -= (byte)_StackCount;
                        }
                        else
                        {
                            item = new ConquerItem(true);
                            item.StackSize = 1;
                            times--;
                        }
                        #endregion Stacksize
                        item.ID = id;
                        item.Plus = plus;
                        item.Bound = false;
                        item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                        item.StackSize = 1;
                        item.MaxStackSize = infos.BaseInformation.StackSize;
                        item.SocketOne = Game.Enums.Gem.SuperPhoenixGem;
                        item.SocketTwo = Game.Enums.Gem.SuperPhoenixGem;
                        item.Enchant = 255;
                        item.Bless = 7;
                        Add(item, Enums.ItemUse.CreateAndAdd);
                    }
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool AddSoul28(uint id, uint soulitem, uint purfylevel, uint timeofpurfy, byte plus, byte times, bool purfystabliz = false, bool bound = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                while (times > 0)
                {
                    if (Count <= 39)
                    {
                        ConquerItem item = new Network.GamePackets.ConquerItem(true);
                        #region Stacksize
                        if (infos.BaseInformation.StackSize > 1)
                        {
                            //item.StackSize = (byte)times;                                 
                            ushort _StackCount = infos.BaseInformation.StackSize;
                            if (times <= infos.BaseInformation.StackSize)
                                _StackCount = (ushort)times;
                            item.StackSize = (ushort)_StackCount;
                            Database.ConquerItemTable.UpdateStack(item);
                            times -= (byte)_StackCount;
                        }
                        else
                        {
                            item = new ConquerItem(true);
                            item.StackSize = 1;
                            times--;
                        }
                        #endregion Stacksize
                        item.ID = id;
                        item.Plus = plus;
                        item.Bound = false;
                        item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                        item.StackSize = 1;
                        item.MaxStackSize = infos.BaseInformation.StackSize;
                        Add(item, Enums.ItemUse.CreateAndAdd);
                        if (purfystabliz == false)
                        {
                            #region purfy without stablize
                            ItemAdding.Purification_ purify = new ItemAdding.Purification_();
                            purify.AddedOn = DateTime.Now;
                            purify.Available = true;
                            purify.ItemUID = item.UID;
                            purify.PurificationLevel = purfylevel;
                            purify.PurificationDuration = timeofpurfy * 24 * 60 * 60;
                            purify.PurificationItemID = soulitem;
                            Database.ItemAddingTable.AddPurification(purify);
                            item.Purification = purify;
                            item.Mode = Game.Enums.ItemMode.Update;
                            item.Send(Owner);
                            ItemAdding effect = new ItemAdding(true);
                            effect.Type = ItemAdding.PurificationEffect;
                            effect.Append2(purify);
                            Owner.Send(effect);
                            #endregion
                        }
                        else
                        {
                            #region purfy with stabliz
                            ItemAdding.Purification_ purify = new ItemAdding.Purification_();
                            purify.AddedOn = DateTime.Now;
                            purify.Available = true;
                            purify.ItemUID = item.UID;
                            purify.PurificationLevel = purfylevel;
                            purify.PurificationDuration = timeofpurfy * 24 * 60 * 60;
                            purify.PurificationItemID = soulitem;
                            Database.ItemAddingTable.AddPurification(purify);
                            item.Purification = purify;
                            item.Mode = Game.Enums.ItemMode.Update;
                            item.Send(Owner);
                            ItemAdding effect = new ItemAdding(true);
                            effect.Type = ItemAdding.PurificationEffect;
                            effect.Append2(purify);
                            Owner.Send(effect);
                            var Backup = item.Purification;
                            Backup.PurificationDuration = 0;
                            item.Purification = Backup;
                            item.Send(Owner);
                            effect.Type = ItemAdding.StabilizationEffect;
                            effect.Append2(Backup);
                            Owner.Send(effect);
                            Database.ItemAddingTable.Stabilize(item.UID, Backup.PurificationItemID);
                            #endregion
                        }
                    }
                    else
                    {
                        return false;
                    }

                }
                times--;
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool AddSoul1(uint id, uint soulitem, uint purfylevel, uint timeofpurfy, byte plus, byte times, bool purfystabliz = false, bool bound = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                while (times > 0)
                {
                    if (Count <= 39)
                    {
                        ConquerItem item = new Network.GamePackets.ConquerItem(true);
                        #region Stacksize
                        if (infos.BaseInformation.StackSize > 1)
                        {
                            //item.StackSize = (byte)times;                                 
                            ushort _StackCount = infos.BaseInformation.StackSize;
                            if (times <= infos.BaseInformation.StackSize)
                                _StackCount = (ushort)times;
                            item.StackSize = (ushort)_StackCount;
                            Database.ConquerItemTable.UpdateStack(item);
                            times -= (byte)_StackCount;
                        }
                        else
                        {
                            item = new ConquerItem(true);
                            item.StackSize = 1;
                            times--;
                        }
                        #endregion Stacksize
                        item.ID = id;
                        item.Plus = plus;
                        item.Bound = false;
                        item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                        item.StackSize = 1;
                        item.MaxStackSize = infos.BaseInformation.StackSize;
                        Add(item, Enums.ItemUse.CreateAndAdd);
                    }
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool AddSoul2(uint id, uint soulitem, uint purfylevel, uint timeofpurfy, byte plus, byte times, bool purfystabliz = false, bool bound = false)
        {
            return Add(id, plus, 1, 255, 0, 0, 0, times, bound, soulitem, purfylevel, timeofpurfy, purfystabliz);
        }
        public bool Add(uint id, byte plus, byte times, bool bound = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                while (times > 0)
                {
                    if (Count <= 39)
                    {
                        ConquerItem item;
                        item = new ConquerItem(true);
                        {
                            #region Stacksize
                            if (infos.BaseInformation.StackSize > 1)
                            {
                                //item.StackSize = (byte)times;                                
                                ushort _StackCount = infos.BaseInformation.StackSize;
                                if (times <= infos.BaseInformation.StackSize)
                                    _StackCount = (ushort)times;
                                item.StackSize = (ushort)_StackCount;
                                Database.ConquerItemTable.UpdateStack(item);
                                times -= (byte)_StackCount;
                            }
                            else
                            {
                                item = new ConquerItem(true);
                                item.StackSize = 1;
                                times--;
                            }
                            #endregion Stacksize
                            item.ID = id;
                            item.Plus = plus;
                            item.Durability = item.MaximDurability = infos.BaseInformation.Durability;

                        };
                        this.Add(item, Enums.ItemUse.CreateAndAdd);
                    }
                    else
                    {
                        return false;
                    }
                    // times--;
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool Addpet(uint id, byte plus, byte damage, byte times, bool bound = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                while (times > 0)
                {
                    if (Count <= 39)
                    {
                        ConquerItem item;
                        item = new ConquerItem(true);
                        {
                            #region Stacksize
                            if (infos.BaseInformation.StackSize > 1)
                            {
                                //item.StackSize = (byte)times;                                
                                ushort _StackCount = infos.BaseInformation.StackSize;
                                if (times <= infos.BaseInformation.StackSize)
                                    _StackCount = (ushort)times;
                                item.StackSize = (ushort)_StackCount;
                                Database.ConquerItemTable.UpdateStack(item);
                                times -= (byte)_StackCount;
                            }
                            else
                            {
                                item = new ConquerItem(true);
                                item.StackSize = 1;
                                times--;
                            }
                            #endregion Stacksize
                            item.ID = id;
                            item.Bless = damage;
                            item.Plus = plus;
                            item.Durability = item.MaximDurability = infos.BaseInformation.Durability;

                        };
                        this.Add(item, Enums.ItemUse.CreateAndAdd);
                    }
                    else
                    {
                        return false;
                    }
                    // times--;
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool AddBoundItem(uint id, byte plus, byte times, bool bound = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                while (times > 0)
                {
                    if (Count <= 39)
                    {
                        ConquerItem item = new ConquerItem(true);
                        item.ID = id;
                        item.Plus = plus;
                        item.Bound = true;
                        item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                        Add(item, Enums.ItemUse.CreateAndAdd);
                    }
                    else
                    {
                        return false;
                    }
                    times--;
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool AddBound(uint id, byte plus, byte times)
        {
            return Add(id, plus, times, true);
        }
        uint[] IDs = new uint[4] { 204009, 203009, 201009, 202009};
        public bool AddFullTailsMan()
        {
            bool Done = false;
            for (int x = 0; x < IDs.Length; x++)
            {
                if (KhaledMohamed.Network.PacketHandler.IsFan(IDs[x]))
                {
                    Done &= Add(IDs[x], 12, 1, (byte)Game.Enums.Gem.SuperThunderGem, (byte)Game.Enums.Gem.SuperThunderGem, 1);
                }
                else if (KhaledMohamed.Network.PacketHandler.IsWing(IDs[x]))
                {
                    Done &= Add(IDs[x], 12, 1, (byte)Game.Enums.Gem.SuperThunderGem, (byte)Game.Enums.Gem.SuperGloryGem, 1);
                }
                else if (KhaledMohamed.Network.PacketHandler.IsTower(IDs[x]))
                {
                    Done &= Add(IDs[x], 12, 1, (byte)Game.Enums.Gem.SuperGloryGem, (byte)Game.Enums.Gem.SuperGloryGem, 1);
                }
                else if (KhaledMohamed.Network.PacketHandler.IsCrop(IDs[x]))
                {
                    Done &= Add(IDs[x], 12, 1, (byte)Game.Enums.Gem.NoSocket, (byte)Game.Enums.Gem.NoSocket, 1);
                }
                else
                    continue;
            }
            return Done;
        }
        public bool Add(uint id, byte plus, byte bless, byte Enchant, byte Soc1, byte Soc2, bool bound = false)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                if (Count <= 39)
                {
                    ConquerItem item;
                    item = new ConquerItem(true);
                    {
                        item.StackSize = 1;
                        item.ID = id;
                        item.Plus = plus;
                        item.Bless = bless;
                        item.Enchant = Enchant;
                        item.SocketOne = (Enums.Gem)Soc1;
                        item.SocketTwo = (Enums.Gem)Soc2;
                        item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                        item.Bound = bound;
                        item.Color = (Game.Enums.Color)Kernel.Random.Next(4, 8);
                    };
                    Add(item, Enums.ItemUse.CreateAndAdd);
                }
                else
                {
                    return false;
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool Add(uint id, Game.Enums.ItemEffect effect)
        {
            try
            {
                ConquerItem item = new Network.GamePackets.ConquerItem(true);
                item.ID = id;
                item.Effect = effect;
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, 0);
                item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                if (Count <= 39)
                {
                    Add(item, Enums.ItemUse.CreateAndAdd);
                }
                else
                {
                    return false;
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool Add(ConquerItem item, Enums.ItemUse use)
        {
            try
            {
                if (!Database.ConquerItemInformation.BaseInformations.ContainsKey(item.ID))
                    return true;
                if (Count == 40)
                {
                    Owner.Send(Constants.FullInventory);
                    return false;
                }
                if (!inventory.ContainsKey(item.UID))
                {
                    item.Position = 0;
                    switch (use)
                    {
                        case Enums.ItemUse.CreateAndAdd:
                            item.UID = KhaledMohamed.Network.GamePackets.ConquerItem.ItemUID.Next;
                            Database.ConquerItemTable.AddItem(ref item, Owner);
                            Database.ConquerItemTable.Update_Free(item, Owner);
                            item.MobDropped = false;
                            break;
                        case Enums.ItemUse.Add:
                            Database.ConquerItemTable.UpdateLocation(item, Owner);
                            break;
                        case Enums.ItemUse.Move:
                            item.Position = 0;
                            item.StatsLoaded = false;
                            Database.ConquerItemTable.UpdateLocation(item, Owner);
                            break;
                    }
                    if (use != Enums.ItemUse.None)
                        Database.ItemLog.LogItem(item.UID, Owner.Entity.UID, KhaledMohamed.Database.ItemLog.ItemLogAction.Add);
                    lock (inventory)
                    {
                        if (!inventory.ContainsKey(item.UID))
                        {
                            inventory.Add(item.UID, item);
                        }
                    }
                    objects = inventory.Values.ToArray();
                    item.Mode = Enums.ItemMode.Default;
                    if (use != Enums.ItemUse.None)
                        item.Send(Owner);

                    //Data data = new Data(true);
                    //data.ID = Data.OpenCustom;
                    //data.UID = Owner.Entity.UID;
                    //data.TimeStamp = Time32.Now;
                    //data.dwParam = 3382;
                    //data.wParam1 = Owner.Entity.X;
                    //data.wParam2 = Owner.Entity.Y;
                    //Owner.Send(data);
                    return true;
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return false;
        }
        public void Update()
        {
            objects = inventory.Values.ToArray();
        }
        public bool Remove(ConquerItem item, Enums.ItemUse use)
        {
            try
            {
                if (inventory.ContainsKey(item.UID))
                {
                    switch (use)
                    {
                        case Enums.ItemUse.RemoveFromStack:
                            {
                                if (item.StackSize > 1)
                                {
                                    item.StackSize -= 1;
                                    Database.ConquerItemTable.UpdateStack(item);
                                    item.Mode = Game.Enums.ItemMode.Update;
                                    item.Send(Owner);
                                    return true;
                                }
                                else
                                {
                                    Database.ConquerItemTable.RemoveItem(item.UID);
                                }
                                break;
                            }
                        case Enums.ItemUse.Remove:
                        case Enums.ItemUse.Delete:
                            Database.ConquerItemTable.RemoveItem(item.UID); break;
                        case Enums.ItemUse.Move: Database.ConquerItemTable.UpdateLocation(item, Owner); break;
                    }
                    Database.ItemLog.LogItem(item.UID, Owner.Entity.UID, KhaledMohamed.Database.ItemLog.ItemLogAction.Remove);

                    inventory.Remove(item.UID);
                    objects = inventory.Values.ToArray();
                    Network.GamePackets.ItemUsage iu = new Network.GamePackets.ItemUsage(true);
                    iu.UID = item.UID;
                    iu.ID = Network.GamePackets.ItemUsage.RemoveInventory;
                    Owner.Send(iu);
                    return true;
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return false;
        }
        public bool Remove(ConquerItem item, Enums.ItemUse use, bool equipment)
        {
            try
            {
                if (inventory.ContainsKey(item.UID))
                {
                    inventory.Remove(item.UID);
                    objects = inventory.Values.ToArray();
                    Network.GamePackets.ItemUsage iu = new Network.GamePackets.ItemUsage(true);
                    iu.UID = item.UID;
                    iu.ID = Network.GamePackets.ItemUsage.RemoveInventory;
                    Owner.Send(iu);
                    return true;
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return false;
        }
        public bool Remove(uint UID, Enums.ItemUse use, bool sendRemove)
        {
            try
            {
                if (inventory.ContainsKey(UID))
                {
                    switch (use)
                    {
                        case Enums.ItemUse.Remove: Database.ConquerItemTable.RemoveItem(UID); break;
                        case Enums.ItemUse.Move: Database.ConquerItemTable.UpdateLocation(inventory[UID], Owner); break;
                    }
                    Database.ItemLog.LogItem(UID, Owner.Entity.UID, KhaledMohamed.Database.ItemLog.ItemLogAction.Remove);
                    inventory.Remove(UID);
                    objects = inventory.Values.ToArray();
                    if (sendRemove)
                    {
                        Network.GamePackets.ItemUsage iu = new Network.GamePackets.ItemUsage(true);
                        iu.UID = UID;
                        iu.ID = Network.GamePackets.ItemUsage.RemoveInventory;
                        Owner.Send(iu);
                    }
                    return true;
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return false;
        }
        public bool Remove(string name)
        {
            try
            {
                string loweredName = name.ToLower();
                foreach (var item in inventory.Values)
                {
                    if (Database.ConquerItemInformation.BaseInformations[item.ID].LowerName == loweredName)
                    {
                        Database.ItemLog.LogItem(item.UID, Owner.Entity.UID, KhaledMohamed.Database.ItemLog.ItemLogAction.Remove);
                        Remove(item, Enums.ItemUse.Remove);
                        Network.GamePackets.ItemUsage iu = new Network.GamePackets.ItemUsage(true);
                        iu.UID = item.UID;
                        iu.ID = Network.GamePackets.ItemUsage.RemoveInventory;
                        Owner.Send(iu);
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return false;
        }
        public ConquerItem[] Objects
        {
            get
            {
                return objects;
            }
        }
        public byte Count { get { return (byte)Objects.Length; } }

        public bool TryGetItem(uint UID, out ConquerItem item)
        {
            return inventory.TryGetValue(UID, out item);
        }

        public bool ContainsUID(uint UID)
        {
            return inventory.ContainsKey(UID);
        }
        public bool Contains(uint ID, ushort maxstackamount, out ConquerItem Item, bool bound = false)
        {
            Item = null;
            if (ID == 0) return false;
            foreach (ConquerItem item in Objects)
            {
                if (item.ID == ID && item.Bound == bound && item.StackSize < maxstackamount)
                {
                    Item = item;
                    return true;
                }
            }
            return false;
        }
        public bool Contains(uint ID, bool bound, ushort maxstackamount, out ConquerItem Item)
        {
            Item = null;
            if (ID == 0) return false;
            foreach (ConquerItem item in Objects)
            {
                if (item.ID == ID && item.StackSize < maxstackamount)
                {
                    Item = item;
                    return true;
                }
            }
            return false;
        }
        public uint Contains(uint ID)
        {
            uint num = 0;
            if (ID != 0)
            {
                foreach (ConquerItem item in this.Objects)
                {
                    if (item.ID == ID)
                    {
                        if (item.StackSize == 0)
                        {
                            num = (ushort)(num + 1);
                        }
                        else
                        {
                            num = (ushort)(num + ((byte)item.StackSize));
                        }
                    }
                }
            }
            return (num);
        }
        public bool Contains(uint ID, ushort maxstackamount, out ConquerItem Item)
        {
            Item = null;
            if (ID == 0)
                return false;
            foreach (ConquerItem item in Objects)
            {
                if (item.ID == ID && item.StackSize < maxstackamount)
                {
                    Item = item;
                    return true;
                }
            }
            return false;
        }
        public bool Contains(uint ID, ushort times)
        {
            if (ID == 0)
                return true;
            ushort has = 0;
            foreach (ConquerItem item in Objects)
                if (item.ID == ID)
                {
                    if (item.StackSize == 0)
                        has++;
                    else
                        has += (byte)item.StackSize;
                }
            return has >= times;
        }
        public ConquerItem GetItemByID(uint ID)
        {
            foreach (ConquerItem item in Objects)
                if (item.ID == ID)
                    return item;
            return null;
        }
        public bool Remove(uint ID, ushort times)
        {
            if (ID == 0)
                return true;
            List<ConquerItem> items = new List<ConquerItem>();
            byte has = 0;
            foreach (ConquerItem item in Objects)
                if (item.ID == ID)
                {
                    if (item.StackSize > 1)
                    {
                        if (item.StackSize >= times)
                        {
                            item.StackSize -= times;
                            if (item.StackSize != 0)
                            {
                                Database.ConquerItemTable.UpdateStack(item);
                                item.Mode = Enums.ItemMode.Update;
                                item.Send(Owner);
                                item.Mode = Enums.ItemMode.Default;
                                return true;
                            }
                            else
                            {
                                Database.ConquerItemTable.DeleteItem(item.UID);
                                inventory.Remove(item.UID);
                                objects = inventory.Values.ToArray();
                                Network.GamePackets.ItemUsage iu = new Network.GamePackets.ItemUsage(true);
                                iu.UID = item.UID;
                                iu.ID = Network.GamePackets.ItemUsage.RemoveInventory;
                                Owner.Send(iu);
                                return true;
                            }
                        }
                        else
                        {
                            has += (byte)item.StackSize; items.Add(item); if (has >= times) break;
                        }
                    }
                    else
                    {
                        has++; items.Add(item); if (has >= times) break;
                    }
                }
            if (has >= times)
                foreach (ConquerItem item in items)
                    Remove(item, Enums.ItemUse.Remove);
            return has >= times;
        }
        public bool TryGetValue(uint UID, out ConquerItem Info)
        {
            Info = null;
            lock (inventory)
            {
                if (inventory.ContainsKey(UID))
                { return inventory.TryGetValue(UID, out Info); }
                else
                    return false;
            }
        }

        public bool GetStackContainer(uint ID, ushort maxStack, int amount, out ConquerItem Item)
        {
            Item = null;
            if (ID == 0) return false;
            foreach (ConquerItem item in Objects)
            {
                if (item.ID == ID)
                {
                    if (item.StackSize + amount <= maxStack)
                    {
                        Item = item;
                        return true;
                    }
                }
            }
            return false;
        }

        public bool AddandWear(uint id, byte plus, byte times, Client.GameState client)
        {
            try
            {
                Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
                while (times > 0)
                {
                    if (Count <= 39)
                    {
                        ConquerItem item = new Network.GamePackets.ConquerItem(true);
                        item.ID = id;
                        item.Plus = plus;
                        item.Color = Game.Enums.Color.Red;
                        item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                        Add(item, Enums.ItemUse.CreateAndAdd);
                        client.Inventory.Remove(item, Game.Enums.ItemUse.Move, true);
                        Network.PacketHandler.Positions pos = Network.PacketHandler.GetPositionFromID(item.ID);
                        item.Position = (byte)pos;
                        client.Equipment.Add(item);
                        item.Mode = Game.Enums.ItemMode.Update;
                        item.Send(client);
                        client.CalculateStatBonus();
                        client.CalculateHPBonus();
                        client.LoadItemStats();
                        Network.GamePackets.ClientEquip equips = new Network.GamePackets.ClientEquip();
                        equips.DoEquips(client);
                        client.Send(equips);
                        Database.ConquerItemTable.UpdateLocation(item, client);
                    }
                    else
                    {
                        return false;
                    }
                    times--;
                }
            }
            catch (Exception e)
            {
                Program.SaveException(e);
            }
            return true;
        }
        public bool AddLotto(uint id, byte plus, byte times, byte soc1, byte soc2)
        {
            Database.ConquerItemInformation infos = new Database.ConquerItemInformation(id, plus);
            while (times > 0)
            {
                if (Count <= 39)
                {
                    ConquerItem item = new Network.GamePackets.ConquerItem(true);
                    item.ID = id;
                    item.Plus = plus;
                    item.SocketOne = (Enums.Gem)soc1;
                    item.SocketTwo = (Enums.Gem)soc2;
                    item.Durability = item.MaximDurability = infos.BaseInformation.Durability;
                    Add(item, Enums.ItemUse.CreateAndAdd);
                }
                else
                {
                    return false;
                }
                times--;
            }
            return true;
        }


        internal void Remove(uint p)
        {
            Remove(p, 1);
        }
        private const byte File_Size = 40;
        public bool HaveSpace(byte count)
        {
            return (inventory.Count + count) <= File_Size;
        }
    }
}
