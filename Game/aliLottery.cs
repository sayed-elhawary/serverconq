using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KhaledMohamed.Network.GamePackets;
using KhaledMohamed.Interfaces;

namespace KhaledMohamed.Game
{
    public class aliLottery
    {

        public static void LotteryRewardMessage(KhaledMohamed.Client.GameState Hero, ConquerItem i)
        {
            string str = "";
            string str2 = "";
            string str3 = "";
            if ((KhaledMohamed.Game.Enums.ItemQuality)(i.ID % 10) >= KhaledMohamed.Game.Enums.ItemQuality.Elite)
            {
                str = "Elite ";
                if ((KhaledMohamed.Game.Enums.ItemQuality)(i.ID % 10) >= KhaledMohamed.Game.Enums.ItemQuality.Super)
                {
                    str = "Super ";
                }
                if (KhaledMohamed.Database.ConquerItemInformation.BaseInformations[i.ID].Name.Contains("MoneyBag"))
                {
                    str = "";
                }
            }
            if (i.SocketOne > 0)
            {
                str2 = "1-Socket ";
                if (i.SocketTwo > 0)
                {
                    str2 = "2-Socket ";
                }
            }
            if (i.Plus > 0)
            {
                str3 = "(+" + i.Plus + ")";
            }
            string str4 = str + str2 + KhaledMohamed.Database.ConquerItemInformation.BaseInformations[i.ID].Name + str3;
            string msg = string.Format("{0} won a {1} from the Lottery!", Hero.Entity.Name, str4);

            if ((KhaledMohamed.Game.Enums.ItemQuality)(i.ID % 10) >= KhaledMohamed.Game.Enums.ItemQuality.Elite)
            {
                Kernel.SendWorldMessage(new Message(msg, System.Drawing.Color.Red, KhaledMohamed.Network.GamePackets.Message.Talk), Program.Values);



            }
            else
            {
                Hero.Send(new Message(msg, System.Drawing.Color.White, Message.Talk));

            }
        }
        public static void GiveLotteryPrize(KhaledMohamed.Client.GameState Hoda)
        {
            LotteryRewardMessage(Hoda, Hoda.Entity.LotteryPrize);
            KhaledMohamed.Database.ConquerItemInformation Itemd = new KhaledMohamed.Database.ConquerItemInformation(Hoda.Entity.LotteryItemID, 0);
            //var Itemd = XMeGoProject.Database.ConquerItemInformation.BaseInformations[Hoda.Entity.LotteryItemID];
            ConquerItem Item = new ConquerItem(true);
            Item.item_id = Hoda.Entity.LotteryItemID;

            Item.item_plus = (byte)Hoda.Entity.LotteryItemPlus;
            Item.item_quality = KhaledMohamed.Game.Enums.Color.Blue;
            if (Hoda.Entity.LotteryItemSoc1 > 0)
            {
                Item.SocketOne = KhaledMohamed.Game.Enums.Gem.EmptySocket;
                Hoda.Entity.LotteryItemSoc1 = 0;
            }
            if (Hoda.Entity.LotteryItemSoc2 > 0)
            {
                Item.SocketTwo = KhaledMohamed.Game.Enums.Gem.EmptySocket;
                Hoda.Entity.LotteryItemSoc2 = 0;
            }
            Item.Durability = Item.MaximDurability = Itemd.BaseInformation.Durability;

            Hoda.Inventory.Add(Item, KhaledMohamed.Game.Enums.ItemUse.CreateAndAdd);


            Hoda.Entity.LotteryItemID = 0;
            Hoda.Entity.LotteryJadeAdd = 0;
        }
        public static void Mahmoud_Vip_Luckybox(uint npcID, KhaledMohamed.Client.GameState h, bool jade = false)
        {
            if (h.LotteryEntries < 999999 || jade)
            {
                if (jade || h.Entity.lotterypoints >= 1)
                {
                    if (!jade)
                    {
                        h.LotteryEntries++;

                    }
                    else
                    {
                        h.Entity.LotteryJadeAdd++;
                    }
                    if ((npcID != 0) && !jade)
                    {
                        _String packet = new _String(true);
                        packet.UID = npcID;
                        packet.TextsCount = 1;
                        packet.Type = _String.Effect;
                        packet.Texts.Add("cool");
                        h.Send(packet);
                        if (h.Entity.LotteryItemID > 0)
                        {
                            //GiveLotteryPrize(h);
                        }
                    }
                tryagain:
                    int rand = Kernel.Random.Next(KhaledMohamed.Database.vipLottery.mahmouditems.Count);
                    var item = KhaledMohamed.Database.vipLottery.mahmouditems[rand];
                    var Itemd = KhaledMohamed.Database.ConquerItemInformation.BaseInformations[item.item_id];
                    if (Itemd == null)
                        goto tryagain;
                    if (Kernel.Rate(item.item_rank, item.item_chance) && Kernel.Rate(item.item_rank, 35 - item.item_rank))
                    {
                        ConquerItem Item = new ConquerItem(true);
                        Item.item_id = item.item_id;
                        h.Entity.LotteryItemID = item.item_id;
                        h.Entity.LotteryItemPlus = item.item_plus;
                        h.Entity.LotteryItemColor = (byte)KhaledMohamed.Game.Enums.Color.Blue;
                        Item.item_plus = item.item_plus;
                        Item.item_quality = KhaledMohamed.Game.Enums.Color.Blue;
                        if (item.item_socket > 0)
                        {
                            Item.SocketOne = KhaledMohamed.Game.Enums.Gem.EmptySocket;
                            h.Entity.LotteryItemSoc1 = 255;
                        }
                        if (item.item_socket > 1)
                        {
                            Item.SocketTwo = KhaledMohamed.Game.Enums.Gem.EmptySocket;
                            h.Entity.LotteryItemSoc2 = 255;

                        }
                        Item.Durability = Item.MaximDurability = Itemd.Durability;
                        // h.Inventory.Add(Item, Game.Enums.ItemUse.Add);
                        //h.Entity.LotteryPrize = Item;
                        if ((Item != null))
                        {
                            if (!jade)
                            {
                                if (h.Entity.lotterypoints >= 1)
                                {

                                    h.Entity.lotterypoints -= 1;
                                }
                                else
                                {
                                    return;
                                }
                            }
                            else
                            {
                                if (h.Entity.lotterypoints >= 1)
                                {

                                    h.Entity.lotterypoints -= 1;
                                }
                                else
                                {
                                    return;
                                }
                            }

                            h.Entity.LotteryPrize = Item;
                            KhaledMohamed.Network.GamePackets.LotteryPoints lottery_hoda = new KhaledMohamed.Network.GamePackets.LotteryPoints
                            {
                                //Chances = (byte)(10 - h.LotteryEntries),
                                Color = Item.item_quality,
                                Plus = Item.item_plus,
                                Prize = Item.item_id,
                                SocketOne = (byte)Item.SocketOne,
                                SocketTwo = (byte)Item.SocketTwo,
                                AddJadeChances = h.Entity.LotteryJadeAdd,
                                Type = KhaledMohamed.Network.GamePackets.LotteryPoints.LotteryTypes.ShowGUI
                            };
                            h.Send((byte[])lottery_hoda);

                        }
                        else
                        {
                            // string msg = string.Format("Error generating lottery prize.", h.Entity.Name, h.Entity.Name);
                            // h.Send(new Message(msg, System.Drawing.Color.White, Message.Talk));

                        }
                    }
                    else
                    {
                        goto tryagain;
                    }


                }
                else
                {
                    string msg = string.Format("You need 1 vip Lottery points to try at the Vip lottery!", h.Entity.Name, h.Entity.Name);
                    h.Send(new Message(msg, System.Drawing.Color.White, Message.Talk));

                }
            }
            else
            {
                string msg = string.Format("You have used up all your vip lottery attempts today! Come Back Tomorrow", h.Entity.Name, h.Entity.Name);
                h.Send(new Message(msg, System.Drawing.Color.White, Message.Talk));

            }
        }
        public static void Handle(byte[] Data, KhaledMohamed.Client.GameState Client)
        {

            KhaledMohamed.Network.GamePackets.LotteryPoints LotteryPoints = new KhaledMohamed.Network.GamePackets.LotteryPoints(Data);
            if (Client != null)
            {
                switch (LotteryPoints.Type)
                {
                    case KhaledMohamed.Network.GamePackets.LotteryPoints.LotteryTypes.Accept:
                        GiveLotteryPrize(Client);
                        break;
                }
            }
        }
    }
}