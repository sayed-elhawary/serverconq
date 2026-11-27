// * Created by Eslam Abdella
// * Copyright © 2010-2014
// * Emulator- Project

using System;
using System.Collections.Generic;

namespace KhaledMohamed.Network.GamePackets
{
    public unsafe class Trade : Writer, Interfaces.IPacket
    {
        public const byte
        Request = 1,
        Close = 2,
        ShowTable = 3,
        HideTable = 5,
        AddItem = 6,
        SetMoney = 7,
        ShowMoney = 8,
        Accept = 10,
        RemoveItem = 11,
        ShowConquerPoints = 12,
        SetConquerPoints = 13;

        byte[] Buffer;
        public Trade(bool Create)
        {
            if (Create)
            {
                Buffer = new byte[20];
                WriteUInt16(12, 0, Buffer);
                WriteUInt16(1056, 2, Buffer);
            }
        }
        public uint dwParam
        {
            get { return BitConverter.ToUInt32(Buffer, 4); }
            set { WriteUInt32(value, 4, Buffer); }
        }
        public byte Type
        {
            get { return Buffer[12]; }
            set { Buffer[12] = value; }
        }
        public void Deserialize(byte[] buffer)
        {
            Buffer = buffer;
        }
        public byte[] ToArray()
        {
            return Buffer;
        }
        public void Send(Client.GameState client)
        {
            client.Send(Buffer);
        }
        public static void Process(byte[] packet, Client.GameState client)
        {
            if (client.Action != 2) return;
            if (client.PokerPlayer != null) return;
            Trade trade = new Trade(false);
            if (!client.Entity.TradeOn) return;
            trade.Deserialize(packet);
            lock (client.ItemSyncRoot)
            {
                switch (trade.Type)
                {
                    case Trade.Request:
                        {
                            if (client.Entity.PokerHack == true)
                            {
                                client.Send(Constants.TradeError);
                                return;
                            }
                            if (client.PlayRouletteUID != 0)
                            { break; }
                            RequestTrade(trade, client);
                            break;
                        }
                    case Trade.Close:
                        {
                            CloseTrade(trade, client);
                            break;
                        }
                    case Trade.AddItem:
                        {
                            if (client.PlayRouletteUID != 0)
                            { break; }
                            AddTradeItem(trade, client);
                            break;
                        }
                    case Trade.SetMoney:
                        {
                            if (client.Entity.PokerHack == true)
                            {
                                client.Send(Constants.TradeError);
                                return;
                            }
                            if (client.PlayRouletteUID != 0)
                            { break; }
                            SetTradeMoney(trade, client);
                            break;
                        }
                    case Trade.SetConquerPoints:
                        {
                            if (client.Entity.PokerHack == true)
                            {
                                client.Send(Constants.TradeError);
                                return;
                            }
                            if (client.PlayRouletteUID != 0)
                            { break; }
                            SetTradeConquerPoints(trade, client);
                            break;
                        }
                    case Trade.Accept:
                        {
                            if (client.Entity.PokerHack == true)
                            {
                                client.Send(Constants.TradeError);
                                return;
                            }
                            if (client.PlayRouletteUID != 0)
                            { break; }
                            AcceptTrade(trade, client);
                            break;
                        }
                }
            }
        }
        static void RequestTrade(Trade trade, Client.GameState client)
        {
            Client.GameState _client = null;
            if (Kernel.GamePool.TryGetValue(trade.dwParam, out _client))
            {
                if (_client.Trade.InTrade || client.Trade.InTrade || client.Entity.UID == trade.dwParam || Kernel.GetDistance(client.Entity.X, client.Entity.Y, _client.Entity.X, _client.Entity.Y) > Constants.pScreenDistance)
                {
                    client.Send(Constants.TradeInProgress);
                    return;
                }
                client.Trade.TraderUID = _client.Entity.UID;
                if (_client.Trade.TraderUID == client.Entity.UID)
                {
                    _client.Trade.InTrade = client.Trade.InTrade = true;
                    trade.Type = Trade.ShowTable;
                    client.Send(trade);
                    trade.dwParam = client.Entity.UID;
                    _client.Send(trade);
                }
                else
                {
                    client.Send(Constants.TradeRequest);
                    trade.dwParam = client.Entity.UID;
                    RequestInformation request = new RequestInformation();
                    request.Requester = client.Entity.UID;
                    request.Receiver = _client.Entity.UID;
                    request.Level = client.Entity.Level;
                    request.BattlePower = (uint)client.Entity.BattlePower;
                    if (client.Entity.Spouse == _client.Entity.Name)//Spouse
                    {
                        request.Spouse = RequestInformation.Request;
                    }
                    if (client.Friends.ContainsKey(_client.Entity.UID))//Friends
                    {
                        request.Friends = RequestInformation.Request;
                    }
                    if (client.Partners.ContainsKey(_client.Entity.UID))//TradePartner
                    {
                        request.TradePartner = RequestInformation.Request;
                    }
                    if (client.Apprentices.ContainsKey(_client.Entity.UID))//Mentor
                    {
                        request.Mentor = RequestInformation.Request;
                    }
                    if (client.Mentor != null)//Apprentice
                    {
                        if (client.Mentor.ID == _client.Entity.UID)
                            request.Apprentice = RequestInformation.Request;
                    }
                    if (_client.Mentor != null)
                        if (_client.Mentor.ID == client.Entity.UID)
                            request.Apprentice = RequestInformation.Request;
                    if (client.Team != null && _client.Team != null)//Team
                    {
                        if (client.Team.Contain(_client.Entity.UID))
                            if (_client.Team.Contain(client.Entity.UID))
                                request.Team = RequestInformation.Request;
                    }
                    if (client.Entity.GuildID == _client.Entity.GuildID)//Guild
                    {
                        request.GuildRank = RequestInformation.Request;
                    }
                    if (_client.Enemy.ContainsKey(client.Entity.UID))//Enemy
                    {
                        request.Enemy = RequestInformation.Request;
                    }
                    _client.Send(request);
                    _client.Send(trade);
                    _client.Send(request);
                }
            }
        }
        static void CloseTrade(Trade trade, Client.GameState client)
        {
            Client.GameState _client = null;
            if (Kernel.GamePool.TryGetValue(client.Trade.TraderUID, out _client))
            {
                _client.Trade = new Game.ConquerStructures.Trade();
                client.Trade = new Game.ConquerStructures.Trade();
                trade.Type = Trade.HideTable;
                trade.dwParam = _client.Entity.UID;
                client.Send(trade);
                trade.dwParam = client.Entity.UID;
                _client.Send(trade);
            }
        }
        static void SetTradeMoney(Trade trade, Client.GameState client)
        {
            Client.GameState _client = null;
            if (Kernel.GamePool.TryGetValue(client.Trade.TraderUID, out _client))
            {
                if (client.Trade.Money == 0)
                {
                    if (client.Entity.Money >= trade.dwParam)
                    {
                        client.Trade.Money = trade.dwParam;
                        trade.Type = Trade.ShowMoney;
                        _client.Send(trade);
                    }
                    else
                        CloseTrade(trade, client);
                }
            }
        }
        static void SetTradeConquerPoints(Trade trade, Client.GameState client)
        {
            Client.GameState _client = null;
            if (Kernel.GamePool.TryGetValue(client.Trade.TraderUID, out _client))
            {
                if (client.Trade.ConquerPoints == 0)
                {
                    if (client.Entity.ConquerPoints >= trade.dwParam)
                    {
                        client.Trade.ConquerPoints = trade.dwParam;
                        trade.Type = Trade.ShowConquerPoints;
                        _client.Send(trade);
                    }
                    else
                        CloseTrade(trade, client);
                }
            }
        }
        static void AcceptTrade(Trade trade, Client.GameState client)
        {
            Client.GameState _client = null;
            if (Kernel.GamePool.TryGetValue(client.Trade.TraderUID, out _client))
            {
                client.Trade.Accepted = true;
                _client.Send(trade);
                if (_client.Trade.Accepted)
                {
                    lock (client.ItemSyncRoot)
                    {
                        lock (_client.ItemSyncRoot)
                        {
                            if (client.Inventory.Count + _client.Trade.Items.Count <= 40)
                            {
                                foreach (ConquerItem item in _client.Trade.Items)
                                {
                                    if (_client.Inventory.ContainsUID(item.UID))
                                    {
                                        client.Inventory.Add(item, Game.Enums.ItemUse.Move);
                                        _client.Inventory.Remove(item.UID, Game.Enums.ItemUse.None, true);
                                    }
                                }
                            }
                            if (_client.Inventory.Count + client.Trade.Items.Count <= 40)
                            {
                                foreach (ConquerItem item in client.Trade.Items)
                                {
                                    if (client.Inventory.ContainsUID(item.UID))
                                    {
                                        _client.Inventory.Add(item, Game.Enums.ItemUse.Move);
                                        client.Inventory.Remove(item.UID, Game.Enums.ItemUse.None, true);
                                    }
                                }
                            }

                            if (_client.Trade.Money <= _client.Entity.Money)
                            {
                                _client.Entity.Money -= _client.Trade.Money;
                                client.Entity.Money += _client.Trade.Money;
                            }
                            if (client.Trade.Money <= client.Entity.Money)
                            {
                                client.Entity.Money -= client.Trade.Money;
                                _client.Entity.Money += client.Trade.Money;
                            }
                            if (_client.Trade.ConquerPoints <= _client.Entity.ConquerPoints)
                            {
                                _client.Entity.ConquerPoints -= _client.Trade.ConquerPoints;
                                client.Entity.ConquerPoints += _client.Trade.ConquerPoints;
                            }
                            if (client.Trade.ConquerPoints <= client.Entity.ConquerPoints)
                            {
                                client.Entity.ConquerPoints -= client.Trade.ConquerPoints;
                                _client.Entity.ConquerPoints += client.Trade.ConquerPoints;
                            }

                            trade.Type = Trade.HideTable;
                            trade.dwParam = client.Entity.UID;
                            client.Send(trade);
                            trade.dwParam = _client.Entity.UID;
                            _client.Send(trade);

                            _client.Trade = new Game.ConquerStructures.Trade();
                            client.Trade = new Game.ConquerStructures.Trade();
                            client.Entity.Money = (uint)client.Entity.Money;
                            _client.Entity.Money = (uint)_client.Entity.Money;
                            client.Entity.ConquerPoints = (uint)client.Entity.ConquerPoints;
                            _client.Entity.ConquerPoints = (uint)_client.Entity.ConquerPoints;
                            Database.EntityTable.UpdateCps(client);
                            Database.EntityTable.UpdateCps(_client);
                        }
                    }
                }
            }
        }
        static void AddTradeItem(Trade trade, Client.GameState client)
        {
            ConquerItem item = null;
            if (client.Inventory.TryGetItem(trade.dwParam, out item))
            {
                Client.GameState _client = null;
                if (Kernel.GamePool.TryGetValue(client.Trade.TraderUID, out _client))
                {
                    Database.ConquerItemInformation infos = new Database.ConquerItemInformation(item.ID, 0);
                    try
                    {
                        if (infos.BaseInformation.Type != Database.ConquerItemBaseInformation.ItemType.Dropable || (item.Lock != 0 && !client.Partners.ContainsKey(_client.Entity.UID) && !client.Partners[_client.Entity.UID].StillOnProbation) || item.Bound || item.Suspicious)
                        {
                            trade.Type = Trade.RemoveItem;
                            client.Send(trade);
                            return;
                        }
                    }
                    catch
                    {
                        if (_client == null)
                            Console.WriteLine("null in _client");
                        if (client == null)
                            Console.WriteLine("null in client");
                        if (infos == null)
                            Console.WriteLine("null in infos");
                        if (infos.BaseInformation == null)
                            Console.WriteLine("null in infos.BaseInformation");
                        return;
                    }
                    if (_client.Inventory.Count + client.Trade.Items.Count >= 40 || client.Trade.Items.Count == 20)
                    {
                        trade.Type = Trade.RemoveItem;
                        client.Send(trade);
                        client.Send(Constants.TradeInventoryFull);
                        return;
                    }
                    client.Trade.Items.Add(item);
                    item.Mode = Game.Enums.ItemMode.Trade;
                    item.Send(_client);
                }
            }
        }
    }
}