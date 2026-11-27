using System;
using System.Linq;
using System.Collections.Generic;
using KhaledMohamed.Network.GamePackets;
using System.IO;


namespace KhaledMohamed.Game.ConquerStructures
{
    public class Nobility : KhaledMohamed.Network.Writer
    {


        public static ulong MaxDonation = 0;
        public static ulong MaxDonation1 = 0;
        public static ulong MaxDonation2 = 0;
        public static SafeDictionary<uint, NobilityInformation> Board = new SafeDictionary<uint, NobilityInformation>(10000);
        public static List<NobilityInformation> BoardList = new List<NobilityInformation>(10000);

        public static void Handle(NobilityInfo information, Client.GameState client)
        {
            // ✅ شيلنا الـ if اللي كان بيرجع دايماً قبل الـ switch

            switch (information.Type)
            {
                case NobilityInfo.Donate:
                    {
                        if (client.Trade.InTrade)
                            return;
                        if (client.Entity.DonateTime)
                            return;
                        ulong silvers = information.dwParam;
                        bool newDonator = false;
                        client.NobilityInformation.Gender = (byte)(client.Entity.Body % 10);
                        if (client.NobilityInformation.Donation == 0)
                            newDonator = true;
                        if (information.MoneyType == 1)
                        {
                            ulong cps = silvers / 50000;
                            if (client.Entity.ConquerPoints >= cps)
                            {
                                client.Entity.ConquerPoints -= cps;
                                client.NobilityInformation.Donation += silvers;
                            }
                        }
                        else
                        {
                            if (client.Entity.Money >= silvers)
                            {
                                client.Entity.Money -= (uint)silvers;
                                client.NobilityInformation.Donation += silvers;
                            }
                        }

                        if (!Board.ContainsKey(client.Entity.UID) && client.NobilityInformation.Donation == silvers && newDonator)
                        {
                            Board.Add(client.Entity.UID, client.NobilityInformation);
                            try
                            {
                                Database.NobilityTable.InsertNobilityInformation(client.NobilityInformation);
                            }
                            catch
                            {
                                Database.NobilityTable.UpdateNobilityInformation(client.NobilityInformation);
                            }
                        }
                        else
                        {
                            Database.NobilityTable.UpdateNobilityInformation(client.NobilityInformation);
                        }
                        Sort(client.Entity.UID);
                        break;
                    }
                case NobilityInfo.List:
                    {
                        byte[] packet = new byte[600 + 8];
                        Network.Writer.WriteUInt16(600, 0, packet);
                        Network.Writer.WriteUInt16(2064, 2, packet);
                        Network.Writer.WriteUInt16(2, 4, packet);
                        Network.Writer.WriteUInt16(5, 10, packet);
                        Network.Writer.WriteUInt16(20, 12, packet);
                        int offset = 120;
                        for (int i = (int)(information.wParam1 * 10); i < information.wParam1 * 10 + 10 && i < BoardList.Count; i++)
                        {
                            var nob = BoardList[i];
                            Network.Writer.WriteUInt32(nob.EntityUID, offset, packet);
                            offset += 4;
                            if (Kernel.GamePool.ContainsKey(nob.EntityUID))
                            {
                                Network.Writer.WriteUInt32(1, offset, packet);
                                offset += 4;
                                Network.Writer.WriteUInt32(nob.Mesh, offset, packet);
                                offset += 4;
                            }
                            else
                            {
                                offset += 8;
                            }
                            Network.Writer.WriteString(nob.Name, offset, packet);
                            offset += 20;
                            Network.Writer.WriteUInt64(nob.Donation, offset, packet);
                            offset += 8;
                            Network.Writer.WriteUInt32((uint)nob.Rank, offset, packet);
                            offset += 4;
                            Network.Writer.WriteUInt32((uint)i, offset, packet);
                            offset += 4;
                        }
                        client.Send(packet);
                        break;
                    }
            }
        }

        public static void Donate(ulong silvers, Client.GameState client, bool Npc = false)
        {
            if (Npc == false)
                return;
            bool newDonator = false;
            client.NobilityInformation.Gender = (byte)(client.Entity.Body % 10);
            if (client.NobilityInformation.Donation == 0)
                newDonator = true;

            client.NobilityInformation.Donation += silvers;

            if (!Board.ContainsKey(client.Entity.UID) && client.NobilityInformation.Donation == silvers && newDonator)
            {
                Board.Add(client.Entity.UID, client.NobilityInformation);
                try
                {
                    Database.NobilityTable.InsertNobilityInformation(client.NobilityInformation);
                }
                catch
                {
                    Database.NobilityTable.UpdateNobilityInformation(client.NobilityInformation);
                }
            }
            else
            {
                Database.NobilityTable.UpdateNobilityInformation(client.NobilityInformation);
            }
            Sort(client.Entity.UID);
        }

        // ريست كامل للوحة النبلاء: كل الدونيشن يتصفّر وكل الرتب ترجع Serf
        // (بتتنادى من أمر GM — مثلاً @resetnobility)
        public static void Reset()
        {
            foreach (NobilityInformation entry in Board.Values.ToList())
            {
                try
                {
                    entry.Donation = 0;
                    entry.Rank = NobilityRank.Serf;
                    entry.Position = 0;
                    Database.NobilityTable.UpdateNobilityInformation(entry);

                    Client.GameState client;
                    if (Kernel.GamePool.TryGetValue(entry.EntityUID, out client))
                    {
                        client.Entity.NobilityRank = NobilityRank.Serf;
                        NobilityInfo update = new NobilityInfo(true);
                        update.Type = NobilityInfo.Icon;
                        update.dwParam = entry.EntityUID;
                        update.UpdateString(entry);
                        client.SendScreen(update, true);
                    }
                }
                catch (Exception e) { Program.SaveException(e); }
            }
            Board = new SafeDictionary<uint, NobilityInformation>(10000);
            lock (BoardList)
                BoardList = new List<NobilityInformation>(10000);
            MaxDonation = MaxDonation1 = MaxDonation2 = 0;
        }

        public static void Sort(uint UpdateUID)
        {
            SafeDictionary<uint, NobilityInformation> sortedBoard = new SafeDictionary<uint, NobilityInformation>();

            int Place = 0;
            foreach (NobilityInformation entry in Board.Values.OrderByDescending((p) => p.Donation))
            {
                Client.GameState client = null;
                try
                {
                    int previousPlace = entry.Position;
                    entry.Position = Place;
                    NobilityRank Rank = NobilityRank.Serf;

                    // ===== التوزيع الجديد =====
                    // المركز 0          = King   (ملك واحد فقط)
                    // المراكز 1 -> 5    = Prince (5 أمراء)
                    // الباقي            = Duke   (كل الباقي دوقات)
                    if (Place == 0)
                    {
                        Rank = NobilityRank.King;
                        MaxDonation = entry.Donation; // أعلى ملك
                    }
                    else if (Place >= 1 && Place <= 5)
                    {
                        Rank = NobilityRank.Prince;
                        if (Place == 1)
                            MaxDonation1 = entry.Donation; // أعلى أمير
                    }
                    else
                    {
                        Rank = NobilityRank.Duke;
                        if (Place == 6)
                            MaxDonation2 = entry.Donation; // أعلى دوق
                    }

                    var oldRank = entry.Rank;
                    entry.Rank = Rank;
                    if (Kernel.GamePool.TryGetValue(entry.EntityUID, out client))
                    {
                        bool UpdateTheClient = false;
                        if (oldRank != Rank)
                        {
                            UpdateTheClient = true;
                            if (Rank == NobilityRank.Duke)
                            {
                                Kernel.SendWorldMessage(new Message(" Congratulation " + client.Entity.Name + " has the Duke By Khaled~Rayzo~Rider ", System.Drawing.Color.White, Message.Center), Program.Values);
                            }
                            if (Rank == NobilityRank.Prince)
                            {
                                Kernel.SendWorldMessage(new Message(" Congratulation " + client.Entity.Name + " has the Prince By Khaled~Rayzo~Rider ", System.Drawing.Color.White, Message.Center), Program.Values);
                            }
                            if (Rank == NobilityRank.King)
                            {
                                Kernel.SendWorldMessage(new Message(" Congratulation " + client.Entity.Name + " has become the new King/Queen By Khaled~Rayzo~Rider ", System.Drawing.Color.White, Message.Center), Program.Values);
                            }
                        }
                        else
                        {
                            if (previousPlace != Place)
                            {
                                UpdateTheClient = true;
                            }
                        }
                        if (UpdateTheClient || client.Entity.UID == UpdateUID)
                        {
                            NobilityInfo Update = new NobilityInfo(true);
                            Update.Type = NobilityInfo.Icon;
                            Update.dwParam = entry.EntityUID;
                            Update.UpdateString(entry);
                            client.SendScreen(Update, true);
                            client.Entity.NobilityRank = entry.Rank;
                        }
                    }
                    sortedBoard.Add(entry.EntityUID, entry);
                    Place++;
                }
                catch { }
            }
            Board = sortedBoard;
            lock (BoardList)
                BoardList = Board.Values.ToList();
        }
    }

    public class NobilityInformation
    {
        public string Name;
        public uint EntityUID;
        public uint Mesh;
        public ulong Donation;
        public byte Gender;
        public int Position;
        public NobilityRank Rank;
        public bool king;
        public DateTime KingDays;
    }

    public enum NobilityRank : byte
    {
        Serf = 0,
        Knight = 1,
        Baron = 3,
        Earl = 5,
        Duke = 7,
        Prince = 9,
        King = 12
    }
}