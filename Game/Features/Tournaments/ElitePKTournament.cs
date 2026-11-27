using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KhaledMohamed.Client;
using KhaledMohamed.Network.GamePackets;

namespace KhaledMohamed.Game
{
    public class ElitePKTournament
    {
        public const byte
            EPK_Lvl100Minus = 0,
            EPK_Lvl100To119 = 1,
            EPK_Lvl120To129 = 2,
            EPK_Lvl130Plus = 3;
        public class top_typ
        {
            public const byte Elite_PK_Champion__Low_ = 12,
            Elite_PK_2nd_Place_Low_ = 13,
            Elite_PK_3rd_Place_Low_ = 14,
            Elite_PK_Top_8__Low_ = 15,
            Elite_PK_Champion_High_ = 16,
            Elite_PK_2nd_Place_High_ = 17,
            Elite_PK_3rd_Place__High_ = 18,
            Elite_PK_Top_8_High_ = 19;
        }
        public enum GroupTyp : ushort
        {
            EPK_Lvl100Minus = 0,
            EPK_Lvl100To119 = 1,
            EPK_Lvl120To129 = 2,
            EPK_Lvl130Plus = 3,
            Count = 4
        }
        public static void ReceiceTitle(ElitePK tournament, byte Rank, Client.GameState client)
        {
            if (tournament.GroupID == (int)GroupTyp.EPK_Lvl130Plus)
            {
                if (Rank == 1) client.Entity.AddTopStatus((ulong)KhaledMohamed.Network.GamePackets.TitlePacket.Titles.ElitePKChamption_High, 0, DateTime.Now.AddDays(1), true);
                else if (Rank == 2) client.Entity.AddTopStatus((ulong)KhaledMohamed.Network.GamePackets.TitlePacket.Titles.ElitePK2ndPlace_High, 0, DateTime.Now.AddDays(1), true);
                else if (Rank == 3) client.Entity.AddTopStatus((ulong)KhaledMohamed.Network.GamePackets.TitlePacket.Titles.ElitePK3ndPlace_High, 0, DateTime.Now.AddDays(1), true);
                else client.Entity.AddTopStatus((ulong)KhaledMohamed.Network.GamePackets.TitlePacket.Titles.ElitePK3ndPlace_Low, 0, DateTime.Now.AddDays(1), true);
            }
            else
            {
                if (Rank == 1) client.Entity.AddTopStatus((ulong)KhaledMohamed.Network.GamePackets.TitlePacket.Titles.ElitePKChamption_Low, 0, DateTime.Now.AddDays(1), true);
                else if (Rank == 2) client.Entity.AddTopStatus((ulong)KhaledMohamed.Network.GamePackets.TitlePacket.Titles.ElitePK2ndPlace_Low, 0, DateTime.Now.AddDays(1), true);
                else if (Rank == 3) client.Entity.AddTopStatus((ulong)KhaledMohamed.Network.GamePackets.TitlePacket.Titles.ElitePK3ndPlace_Low, 0, DateTime.Now.AddDays(1), true);
                else client.Entity.AddTopStatus((ulong)KhaledMohamed.Network.GamePackets.TitlePacket.Titles.ElitePK3ndPlace_Low, 0, DateTime.Now.AddDays(1), true);
            }
        }
        public static bool GetReward(Client.GameState client)
        {
            foreach (var tournament in ElitePKTournament.Tournaments)
            {
                byte Rank = 0;
                if (!client.Inventory.HaveSpace(1))
                {
                    client.MessageBox("Please Empty Some Space", null, null);
                    return false;
                }
                if (tournament.GetReward(client, out Rank))
                {
                    if (tournament.GroupID == (int)GroupTyp.EPK_Lvl130Plus && Rank == 1)
                    {
                        new TitleStorage().AddTitle(client, 6001, 20, false);
                    }
                    tournament.SaveTop8();
                    ReceiceTitle(tournament, Rank, client);
                    uint ItemID = GetItemID(tournament, Rank);
                    Database.ConquerItemBaseInformation DBItem;
                    if (Database.ConquerItemInformation.BaseInformations.TryGetValue(ItemID, out DBItem))
                    {
                        if (client.Inventory.HaveSpace(1))
                            client.Inventory.Add(ItemID, 0, 1);
                    }
                    if (tournament.GroupID == (int)GroupTyp.EPK_Lvl130Plus)
                    {
                        if (Rank == 1)
                        {
                            client.Entity.ConquerPoints += 30000;
                            //client.Entity.BoundCps += ServerRates.BoundCpsElitePk1;
                            client.MessageBox("You've received a " + DBItem.Name + " , [" + 30000 + "] ConquerPoints wing (WingsofInfernal)");
                            string MSG = "Congratulation to " + client.Entity.Name + "  he/she get rank " + Rank + " on Elite PK Tournament and claimed [" + 30000 + "] ConquerPoints & wing (WingsofInfernal).";
                            Kernel.SendWorldMessage(new Message(MSG, System.Drawing.Color.Red, Message.System));
                            KhaledMohamed.Kernel.SendWorldMessage(new Message("Congratulation to " + client.Entity.Name + " ! he/she managed to get rank " + Rank + " on Elite PK Tournament and claimed [" + 30000 + "] ConquerPoints & wing (WingsofInfernal).", System.Drawing.Color.Black, Message.Center), Program.Values);
                        }
                        else if (Rank == 2)
                        {
                            client.Entity.ConquerPoints += 20000;
                            //client.Entity.BoundCps += ServerRates.BoundCpsElitePk2;
                            client.MessageBox("You've received a " + DBItem.Name + " , [" + 20000 + "] ConquerPoints ");
                            string MSG = "Congratulation to " + client.Entity.Name + " ! he/she managed to get rank " + Rank + " on Elite PK Tournament and claimed [" + 20000 + "] ConquerPoints";
                            Kernel.SendWorldMessage(new Message(MSG, System.Drawing.Color.Red, Message.System));
                            KhaledMohamed.Kernel.SendWorldMessage(new Message("Congratulation to " + client.Entity.Name + " ! he/she managed to get rank " + Rank + " on Elite PK Tournament and claimed [" + 20000 + "] ConquerPoints ", System.Drawing.Color.Black, Message.Center), Program.Values);
                        }
                        else if (Rank == 3)
                        {
                            client.Entity.ConquerPoints += 10000;
                            //client.Entity.BoundCps += ServerRates.BoundCpsElitePk3;
                            client.MessageBox("You've received a " + DBItem.Name + " , [" + 10000 + "] ConquerPoints");
                            string MSG = "Congratulation to " + client.Entity.Name + " ! he/she managed to get rank " + Rank + " on Elite PK Tournament and claimed [" + 10000 + "] ConquerPoints ";
                            Kernel.SendWorldMessage(new Message(MSG, System.Drawing.Color.Red, Message.System));
                            KhaledMohamed.Kernel.SendWorldMessage(new Message("Congratulation to " + client.Entity.Name + " ! he/she managed to get rank " + Rank + " on Elite PK Tournament and claimed [" + 10000 + "] ConquerPoints ", System.Drawing.Color.Black, Message.Center), Program.Values);

                        }
                        else
                        {
                            client.Entity.ConquerPoints += 10000;
                            //client.Entity.BoundCps += ServerRates.BoundCpsElitePkOthe;
                            client.MessageBox("You've received a " + DBItem.Name + " , [" + 10000 + "] ConquerPoints ");
                            string MSG = "Congratulation to " + client.Entity.Name + " ! he/she managed to get rank " + Rank + " on Elite PK Tournament and claimed [" + 10000 + "] ConquerPoints";
                            Kernel.SendWorldMessage(new Message(MSG, System.Drawing.Color.Red, Message.System));
                            KhaledMohamed.Kernel.SendWorldMessage(new Message("Congratulation to " + client.Entity.Name + " ! he/she managed to get rank " + Rank + " on Elite PK Tournament and claimed [" + 10000 + "] ConquerPoints ", System.Drawing.Color.Black, Message.Center), Program.Values);
                            Kernel.SendWorldMessage(new Message(MSG, System.Drawing.Color.Red, Message.System));
                        }
                    }
                    return true;
                }
            }
            return false;
        }
        public static uint GetItemID(ElitePK tournament, byte Rank)
        {
            return (uint)(720714 + 1 * (byte)tournament.GroupID + Math.Min(3, (Rank - 1)) * 4);
        }
        public static ElitePK[] Tournaments;
        public const ushort WaitingAreaID = 2068;
        public static bool TimersRegistered;

        public static void Create()
        {
            Tournaments = new ElitePK[4];
            for (int i = 0; i < 4; i++)
                Tournaments[i] = new ElitePK(i);
            // ElitePK.LoadTop(ElitePKTournament.Tournaments, "ElitePkTop8");
        }

        //public static void GiveClientReward(Client.GameState client)
        //{
        //    DateTime timer = new DateTime();
        //    timer = DateTime.Now.AddDays(1);
        //    bool ReceiveHightRward = false;
        //    //for (int i = 0; i < EPK_Lvl130Plus+1; i++)
        //    //{
        //    //    var Tops = Tournaments[i].Top8;  
        //    //     if (Tops != null)
        //    //     {
        //    //         for (ushort x = 0; x < Tops.Length; x++)
        //    //         {
        //    //             if (Tops[x] != null)
        //    //             {
        //    //                 var obj_client = Tops[x];
        //    //                 if (obj_client.UID == client.Entity.UID)
        //    //                 { 
        //    //                 //الاكونت في التوب

        //    //                 }
        //    //             }
        //    //         }
        //    //     }
        //    //}
        //    var BigRewaurdDictionary = Tournaments[EPK_Lvl130Plus].Top8;
        //    if (BigRewaurdDictionary != null)
        //    {
        //        sbyte client_rank = -1;
        //        for (ushort x = 0; x < BigRewaurdDictionary.Length; x++)
        //        {
        //            if (BigRewaurdDictionary[x] != null)
        //            {
        //                var obj_client = BigRewaurdDictionary[x];
        //                if (obj_client.UID == client.Entity.UID)
        //                    client_rank = (sbyte)x;
        //            }
        //        }
        //        if (client_rank != -1)
        //        {
        //            ReceiveHightRward = true;

        //            if (client_rank == 0)
        //            {
        //                if (!client.Entity.Titles.ContainsKey(Network.GamePackets.TitlePacket.Titles.ElitePKChamption_High))
        //                    client.Entity.AddTopStatus((ulong)Network.GamePackets.TitlePacket.Titles.ElitePKChamption_High, timer, true);

        //                var EliteSecond = Network.GamePackets.TitlePacket.Titles.ElitePK2ndPlace_High;
        //                var EliteThird = Network.GamePackets.TitlePacket.Titles.ElitePK3ndPlace_High;
        //                var EliteEight = Network.GamePackets.TitlePacket.Titles.ElitePKChamption_Low;
        //                if (client.Entity.Titles.ContainsKey(EliteSecond))
        //                    client.Entity.RemoveTopStatus((ulong)EliteSecond);
        //                if (client.Entity.Titles.ContainsKey(EliteThird))
        //                    client.Entity.RemoveTopStatus((ulong)EliteThird);
        //                if (client.Entity.Titles.ContainsKey(EliteEight))
        //                    client.Entity.RemoveTopStatus((ulong)EliteEight);
        //            }
        //            else if (client_rank == 1)
        //            {
        //                if (!client.Entity.Titles.ContainsKey(Network.GamePackets.TitlePacket.Titles.ElitePK2ndPlace_High))
        //                    client.Entity.AddTopStatus((ulong)Network.GamePackets.TitlePacket.Titles.ElitePK2ndPlace_High, timer, true);

        //                var EliteChampion = Network.GamePackets.TitlePacket.Titles.ElitePKChamption_High;
        //                var EliteThird = Network.GamePackets.TitlePacket.Titles.ElitePK3ndPlace_High;
        //                var EliteEight = Network.GamePackets.TitlePacket.Titles.ElitePKChamption_Low;
        //                if (client.Entity.Titles.ContainsKey(EliteChampion))
        //                    client.Entity.RemoveTopStatus((ulong)EliteChampion);
        //                if (client.Entity.Titles.ContainsKey(EliteThird))
        //                    client.Entity.RemoveTopStatus((ulong)EliteThird);
        //                if (client.Entity.Titles.ContainsKey(EliteEight))
        //                    client.Entity.RemoveTopStatus((ulong)EliteEight);
        //            }
        //            else if (client_rank == 2)
        //            {
        //                if (!client.Entity.Titles.ContainsKey(Network.GamePackets.TitlePacket.Titles.ElitePK3ndPlace_High))
        //                    client.Entity.AddTopStatus((ulong)Network.GamePackets.TitlePacket.Titles.ElitePK3ndPlace_High, timer, true);

        //                var EliteChampion = Network.GamePackets.TitlePacket.Titles.ElitePKChamption_High;
        //                var EliteSecond = Network.GamePackets.TitlePacket.Titles.ElitePK2ndPlace_High;
        //                var EliteEight = Network.GamePackets.TitlePacket.Titles.ElitePKChamption_Low;
        //                if (client.Entity.Titles.ContainsKey(EliteChampion))
        //                    client.Entity.RemoveTopStatus((ulong)EliteChampion);
        //                if (client.Entity.Titles.ContainsKey(EliteSecond))
        //                    client.Entity.RemoveTopStatus((ulong)EliteSecond);
        //                if (client.Entity.Titles.ContainsKey(EliteEight))
        //                    client.Entity.RemoveTopStatus((ulong)EliteEight);
        //            }
        //            else
        //            {
        //                if (!client.Entity.Titles.ContainsKey(Network.GamePackets.TitlePacket.Titles.ElitePKTopEight_High))
        //                    client.Entity.AddTopStatus((ulong)Network.GamePackets.TitlePacket.Titles.ElitePKTopEight_High, timer, true);

        //                var EliteChampion = Network.GamePackets.TitlePacket.Titles.ElitePKChamption_High;
        //                var EliteSecond = Network.GamePackets.TitlePacket.Titles.ElitePK2ndPlace_High;
        //                var EliteThird = Network.GamePackets.TitlePacket.Titles.ElitePK3ndPlace_High;
        //                if (client.Entity.Titles.ContainsKey(EliteChampion))
        //                    client.Entity.RemoveTopStatus((ulong)EliteChampion);
        //                if (client.Entity.Titles.ContainsKey(EliteSecond))
        //                    client.Entity.RemoveTopStatus((ulong)EliteSecond);
        //                if (client.Entity.Titles.ContainsKey(EliteThird))
        //                    client.Entity.RemoveTopStatus((ulong)EliteThird);
        //            }
        //        }

        //    }
        //    if (!ReceiveHightRward)
        //    {
        //        sbyte client_rank = -1;
        //        for (byte i = 0; i < EPK_Lvl130Plus; i++)
        //        {
        //            var ditionaryLow = Tournaments[i].Top8;
        //            if (ditionaryLow != null)
        //            {
        //                for (byte x = 0; x < ditionaryLow.Length; x++)
        //                {
        //                    if (ditionaryLow[x] != null)
        //                    {
        //                        var obj = ditionaryLow[x];
        //                        if (obj.UID == client.Entity.UID)
        //                            client_rank = (sbyte)x;
        //                    }
        //                }
        //                if (client_rank != -1)
        //                {

        //                    if (client_rank == 0)
        //                    {
        //                        if (!client.Entity.Titles.ContainsKey(Network.GamePackets.TitlePacket.Titles.ElitePKChamption_Low))
        //                            client.Entity.AddTopStatus((ulong)Network.GamePackets.TitlePacket.Titles.ElitePKChamption_Low, timer, true);

        //                        var EliteEightSecond = Network.GamePackets.TitlePacket.Titles.ElitePK2ndPlace_Low;
        //                        var EliteEightThird = Network.GamePackets.TitlePacket.Titles.ElitePK3ndPlace_Low;
        //                        var EliteEight = Network.GamePackets.TitlePacket.Titles.ElitePKTopEight_Low;
        //                        if (client.Entity.Titles.ContainsKey(EliteEightSecond))
        //                            client.Entity.RemoveTopStatus((ulong)EliteEightSecond);
        //                        if (client.Entity.Titles.ContainsKey(EliteEightThird))
        //                            client.Entity.RemoveTopStatus((ulong)EliteEightThird);
        //                        if (client.Entity.Titles.ContainsKey(EliteEight))
        //                            client.Entity.RemoveTopStatus((ulong)EliteEight);
        //                    }
        //                    else if (client_rank == 1)
        //                    {
        //                        if (!client.Entity.Titles.ContainsKey(Network.GamePackets.TitlePacket.Titles.ElitePK2ndPlace_Low))
        //                            client.Entity.AddTopStatus((ulong)Network.GamePackets.TitlePacket.Titles.ElitePK2ndPlace_Low, timer, true);

        //                        var EliteEightChampion = Network.GamePackets.TitlePacket.Titles.ElitePKChamption_Low;
        //                        var EliteEightThird = Network.GamePackets.TitlePacket.Titles.ElitePK3ndPlace_Low;
        //                        var EliteEight = Network.GamePackets.TitlePacket.Titles.ElitePKTopEight_Low;
        //                        if (client.Entity.Titles.ContainsKey(EliteEightChampion))
        //                            client.Entity.RemoveTopStatus((ulong)EliteEightChampion);
        //                        if (client.Entity.Titles.ContainsKey(EliteEightThird))
        //                            client.Entity.RemoveTopStatus((ulong)EliteEightThird);
        //                        if (client.Entity.Titles.ContainsKey(EliteEight))
        //                            client.Entity.RemoveTopStatus((ulong)EliteEight);
        //                    }
        //                    else if (client_rank == 2)
        //                    {
        //                        if (!client.Entity.Titles.ContainsKey(Network.GamePackets.TitlePacket.Titles.ElitePK3ndPlace_Low))
        //                            client.Entity.AddTopStatus((ulong)Network.GamePackets.TitlePacket.Titles.ElitePK3ndPlace_Low, timer, true);

        //                        var EliteEightChampion = Network.GamePackets.TitlePacket.Titles.ElitePKChamption_Low;
        //                        var EliteEightSecond = Network.GamePackets.TitlePacket.Titles.ElitePK2ndPlace_Low;
        //                        var EliteEight = Network.GamePackets.TitlePacket.Titles.ElitePKTopEight_Low;
        //                        if (client.Entity.Titles.ContainsKey(EliteEightChampion))
        //                            client.Entity.RemoveTopStatus((ulong)EliteEightChampion);
        //                        if (client.Entity.Titles.ContainsKey(EliteEightSecond))
        //                            client.Entity.RemoveTopStatus((ulong)EliteEightSecond);
        //                        if (client.Entity.Titles.ContainsKey(EliteEight))
        //                            client.Entity.RemoveTopStatus((ulong)EliteEight);
        //                    }
        //                    else
        //                    {
        //                        if (!client.Entity.Titles.ContainsKey(Network.GamePackets.TitlePacket.Titles.ElitePKTopEight_Low))
        //                            client.Entity.AddTopStatus((ulong)Network.GamePackets.TitlePacket.Titles.ElitePKTopEight_Low, timer, true);

        //                        var EliteEightChampion = Network.GamePackets.TitlePacket.Titles.ElitePKChamption_Low;
        //                        var EliteEightSecond = Network.GamePackets.TitlePacket.Titles.ElitePK2ndPlace_Low;
        //                        var EliteEightThird = Network.GamePackets.TitlePacket.Titles.ElitePK3ndPlace_Low;
        //                        if (client.Entity.Titles.ContainsKey(EliteEightChampion))
        //                            client.Entity.RemoveTopStatus((ulong)EliteEightChampion);
        //                        if (client.Entity.Titles.ContainsKey(EliteEightSecond))
        //                            client.Entity.RemoveTopStatus((ulong)EliteEightSecond);
        //                        if (client.Entity.Titles.ContainsKey(EliteEightThird))
        //                            client.Entity.RemoveTopStatus((ulong)EliteEightThird);
        //                    } break;
        //                }
        //            }
        //        }
        //    }
        //}
        public static byte GetEliteGroup(byte p)
        {
            if (p <= 99)
                return 0;
            if (p >= 100 && p <= 119)
                return 1;
            if (p >= 120 && p <= 130)
                return 2;
            return 3;
        }
        public static bool SignUp(GameState client)
        {
            DateTime Now = DateTime.Now;
            //if (Now.DayOfWeek != DayOfWeek.Friday) return false;

            byte tournament = 0;
            if (client.Entity.Level >= 130)
                tournament = EPK_Lvl130Plus;
            else if (client.Entity.Level >= 120)
                tournament = EPK_Lvl120To129;
            else if (client.Entity.Level >= 100)
                tournament = EPK_Lvl100To119;
            else
                tournament = EPK_Lvl100Minus;
            //  tournament = EPK_Lvl130Plus;
            int extraTime = 3 - tournament;
            extraTime *= 2;
            //if((Now.Hour == 19 && Now.Minute >= 55) || (Now.Hour == 20 && Now.Minute < extraTime))
            if (((Now.Hour == ElitePK.EventTime) && Now.Minute >= 1) || ((Now.Hour == ElitePK.EventTime + 1) && Now.Minute < extraTime))
            {
                Tournaments[tournament].SignUp(client);
                return true;
            }
            return false;
        }

        public static void RegisterTimers()
        {
            if (Tournaments == null) return;
            TimersRegistered = true;
            foreach (var epk in Tournaments)
                if (epk != null)
                    epk.SubscribeTimer();
        }
    }
}
