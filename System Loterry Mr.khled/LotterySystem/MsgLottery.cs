using KhaledMohamed.Game;
namespace KhaledMohamed.Network.GamePackets
{
    public unsafe class MsgLottery
    {
        public static void Handle(byte[] Data, Client.GameState Client)
        {

            KhaledMohamed.Network.GamePackets.MsgLottery lottery = new KhaledMohamed.Network.GamePackets.MsgLottery();
            lottery.Deserialize(Data);
            if (Client != null)
            {
                switch (lottery.Type)
                {
                    case KhaledMohamed.Network.GamePackets.MsgLottery.Mode.Accept:
                        GiveLotteryPrize(Client);
                        break;

                    case KhaledMohamed.Network.GamePackets.MsgLottery.Mode.AddJade:
                        if ((Client.Entity.LotteryJadeAdd < 2) && Client.Inventory.Contains(0xadb50, 1))
                        {
                            LuckyBox(0, Client, true);
                        }
                        break;

                    case KhaledMohamed.Network.GamePackets.MsgLottery.Mode.Continue:
                        LuckyBox(0, Client, false);
                        break;
                }
            }
        }
        private byte[] Buffer;
        public enum Mode
        {
            Accept = 0,
            AddJade = 1,
            Continue = 2,
            SocketOne = 7,
            SocketTwo = 8,
            ShowGUI = 259
        }
        public MsgLottery()
        {
            this.Buffer = new byte[34 - 6];
            Writer.WriteUshort((ushort)26 - 6, 0, this.Buffer);
            Writer.WriteUshort((ushort)1314, 2, this.Buffer);
            Writer.WriteUshort((ushort)1, 6, this.Buffer);
        }
        public Mode Type
        {
            get
            {
                return (MsgLottery.Mode)BitConverter.ToUInt16(this.Buffer, 4);
            }
            set
            {
                Writer.WriteUshort((ushort)value, 4, this.Buffer);
            }
        }
        public byte SocketOne
        {
            get
            {
                return this.Buffer[7];
            }
            set
            {
                Writer.WriteUshort((ushort)value, 7, this.Buffer);
            }
        }

        public byte SocketTwo
        {
            get
            {
                return this.Buffer[8];
            }
            set
            {
                Writer.WriteUshort((ushort)value, 8, this.Buffer);
            }
        }
        public byte Plus
        {
            get
            {
                return this.Buffer[9];
            }
            set
            {
                Writer.WriteUshort((ushort)value, 9, this.Buffer);
            }
        }

        public Enums.Color Color
        {
            get
            {
                return (Enums.Color)BitConverter.ToUInt16(this.Buffer, 10);
            }
            set
            {
                Writer.WriteUshort((ushort)value, 10, this.Buffer);
            }
        }
        public byte AddJadeChances
        {
            get
            {
                return this.Buffer[11];
            }
            set
            {
                this.Buffer[11] = value;
            }
        }

        public uint Prize
        {
            get
            {
                return BitConverter.ToUInt32(this.Buffer, 12);
            }
            set
            {
                Writer.WriteUInt32(value, 12, this.Buffer);
            }
        }

        public byte[] ToArray()
        {
            return this.Buffer;
        }

        public void Deserialize(byte[] buffer)
        {
            this.Buffer = buffer;
        }
        public void Send(Client.GameState client)
        {
            client.Send(this.Buffer);
        }
        public static void LotteryRewardMessage(Client.GameState client, ConquerItem ItemInfo)
        {
            string str = "";
            string str2 = "";
            string str3 = "";
            if ((Game.Enums.ItemQuality)(ItemInfo.ID % 10) >= Game.Enums.ItemQuality.Elite)
            {
                str = "Elite ";
                if ((Game.Enums.ItemQuality)(ItemInfo.ID % 10) >= Game.Enums.ItemQuality.Super)
                {
                    str = "Super ";
                }
                if (Database.ConquerItemInformation.BaseInformations[ItemInfo.ID].Name.Contains("MoneyBag"))
                {
                    str = "";
                }
            }
            if (ItemInfo.SocketOne > 0)
            {
                str2 = "1-Socket ";
                if (ItemInfo.SocketTwo > 0)
                {
                    str2 = "2-Socket ";
                }
                return;
            }
            if (ItemInfo.Plus > 0)
            {
                str3 = "(+" + ItemInfo.Plus + ")";
            }
            string str4 = str + str2 + Database.ConquerItemInformation.BaseInformations[ItemInfo.ID].Name + str3;
            string msg = string.Format("{0} won a {1} from the Lottery!", client.Entity.Name, str4);
            if ((Game.Enums.ItemQuality)(ItemInfo.ID % 10) >= Game.Enums.ItemQuality.Elite)
            {
                Kernel.SendWorldMessage(new Message(msg, System.Drawing.Color.Red, Message.Talk), Program.GamePool);
            }
            else
            {
                client.Send(new Message(msg, System.Drawing.Color.White, Message.Talk));
            }
            if (client.Entity.LotteryTime <= 11)
            {
                client.Entity.LotteryTime += 1;
                //client.Entity.ActivenessPoint += 5;
            }
        }
        public static void GiveLotteryPrize(Client.GameState client)
        {
            LotteryRewardMessage(client, client.Entity.LotteryPrize);
            Database.ConquerItemInformation Itemd = new Database.ConquerItemInformation(client.Entity.LotteryItemID, 0);
            ConquerItem Item = new ConquerItem(true);
            Item.ID = client.Entity.LotteryItemID;
            Item.Plus = (byte)client.Entity.LotteryItemPlus;
            Item.Color = Game.Enums.Color.Blue;
            if (client.Entity.LotteryItemSoc1 > 0)
            {
                Item.SocketOne = Game.Enums.Gem.EmptySocket;
                client.Entity.LotteryItemSoc1 = 0;
            }
            if (client.Entity.LotteryItemSoc2 > 0)
            {
                Item.SocketTwo = Game.Enums.Gem.EmptySocket;
                client.Entity.LotteryItemSoc2 = 0;
            }
            Item.Durability = Item.MaximDurability = Itemd.BaseInformation.Durability;
            client.Inventory.Add(Item, Game.Enums.ItemUse.CreateAndAdd);
            client.Entity.LotteryItemID = 0;
            client.Entity.LotteryJadeAdd = 0;
        }
        public static void LuckyBox(uint npcID, Client.GameState client, bool Jade = false)
        {
            if (client.Trade.InTrade)
                return;
           
            if (client.Entity.ConquerPoints >= 0 || Jade)
            {
                if (Jade || client.Inventory.Contains(711504, 3))
                {
                    if (!Jade)
                    {
                        client.LotteryEntries++;
                    }
                    else
                    {
                        client.Entity.LotteryJadeAdd++;
                    }
                    if ((npcID != 0) && !Jade)
                    {
                        _String packet = new _String(true);
                        packet.UID = npcID;
                        packet.TextsCount = 1;
                        packet.Type = _String.Effect;
                        packet.Texts.Add("lottery");
                        client.Send(packet);
                        if (client.Entity.LotteryItemID > 0)
                        {

                        }
                    }
                tryagain:
                    int rand = Kernel.Random.Next(Database.LotteryTable.LotteryItems.Count);
                    var item = Database.LotteryTable.LotteryItems[rand];
                    var Itemd = Database.ConquerItemInformation.BaseInformations[item.ID];
                    if (Itemd == null)
                        goto tryagain;
                    if (Kernel.Rate(item.Rank, item.Chance) && Kernel.Rate(item.Rank, 35 - item.Rank))
                    {
                        ConquerItem Item = new ConquerItem(true);
                        Item.ID = item.ID;
                        client.Entity.LotteryItemID = item.ID;
                        client.Entity.LotteryItemPlus = item.Plus;
                        client.Entity.LotteryItemColor = (byte)Game.Enums.Color.Blue;
                        Item.Plus = item.Plus;
                        Item.Color = Game.Enums.Color.Blue;
                        if (item.Sockets > 0)
                        {
                            Item.SocketOne = Game.Enums.Gem.EmptySocket;
                            client.Entity.LotteryItemSoc1 = 255;
                        }
                        if (item.Sockets > 1)
                        {
                            Item.SocketTwo = Game.Enums.Gem.EmptySocket;
                            client.Entity.LotteryItemSoc2 = 255;
                        }
                        Item.Durability = Item.MaximDurability = Itemd.Durability;
                        if ((Item != null))
                        {
                            if (!Jade)
                            {
                                if (client.Inventory.Contains(711504, 3))
                                {
                                    client.Inventory.Remove(711504, 3);
                                }
                                else
                                {
                                    return;
                                }
                            }
                            else if (client.Inventory.Contains(711504, 1))
                            {
                                client.Inventory.Remove(711504, 1);
                            }
                            else
                            {
                                return;
                            }
                            client.Entity.LotteryPrize = Item;
                            MsgLottery lottery = new MsgLottery
                            {
                                Color = Item.Color,
                                Plus = Item.Plus,
                                Prize = Item.ID,
                                SocketOne = (byte)Item.SocketOne,
                                SocketTwo = (byte)Item.SocketTwo,
                                AddJadeChances = client.Entity.LotteryJadeAdd,
                                Type = Mode.ShowGUI
                            };
                            lottery.Send(client);
                        }
                        else
                        {
                        }
                    }
                    else
                    {
                        goto tryagain;
                    }
                }
                else
                {
                    string msg = string.Format("You need 3 Small Lottery Tickets to try at the lottery!", client.Entity.Name, client.Entity.Name);
                    client.Send(new Message(msg, System.Drawing.Color.White, Message.Talk));
                }
            }
            else
            {
                string msg = string.Format("You have used up all your lottery attempts today! But if you have a LotteryTicket you can exchange it for another try from Lady Luck!", client.Entity.Name, client.Entity.Name);
                client.Send(new Message(msg, System.Drawing.Color.White, Message.Talk));
            }
        }
        public static void Process(byte[] Packet, Client.GameState Client)
        {
            MsgLottery lottery = new MsgLottery();
            lottery.Deserialize(Packet);
            if (Client != null)
            {
                switch (lottery.Type)
                {
                    case Mode.Accept:
                        {
                            GiveLotteryPrize(Client);
                            break;
                        }
                    case Mode.AddJade:
                        {
                            if ((Client.Entity.LotteryJadeAdd < 2) && Client.Inventory.Contains(711504, 1))
                            {
                                LuckyBox(0, Client, true);
                            }
                            break;
                        }
                    case Mode.Continue:
                        {
                            LuckyBox(0, Client, false);
                            break;
                        }
                }
            }
        }
    }
}