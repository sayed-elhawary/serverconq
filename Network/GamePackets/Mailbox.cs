using System;
using System.IO;
using System.Linq;
using System.Text;
using KhaledMohamed.Game;
using KhaledMohamed.Client;
using KhaledMohamed.Network;
using KhaledMohamed.Database;
using System.Collections.Generic;

namespace KhaledMohamed.Network.GamePackets
{
    public class Mailbox : Writer, Interfaces.IPacket
    {
        byte[] Packet;
        ushort Offset = 16;
        public Mailbox()
        {
            Packet = new byte[20];
            Ushort((ushort)(Packet.Length - 8), 0, Packet);
            Ushort(1046, 2, Packet);
        }
        public uint Count
        {
            get { return BitConverter.ReadUint(Packet, 4); }
            set { WriteUint(value, 4, Packet); }
        }
        public uint Page
        {
            get { return BitConverter.ReadUint(Packet, 8); }
            set { WriteUint(value, 8, Packet); }
        }
        public uint Unknown
        {
            get { return BitConverter.ReadUint(Packet, 12); }
            set { WriteUint(value, 12, Packet); }
        }
        public class PrizeInfo
        {
            public void WriteItem(BinaryWriter writer)
            {
                writer.Write(ID);
                writer.Write(Time);
                writer.Write(Sender);
                writer.Write(Subject);
                writer.Write(Message);
                writer.Write(goldprize);
                writer.Write(cpsprize);
                writer.Write(Attackment);
                if (ItemPrize != null)
                    writer.Write(ItemPrize.UID);
                else
                    writer.Write(0);
            }
            public PrizeInfo ReadItem(BinaryReader reader)
            {
                ID = reader.ReadUInt32();//4 
                Time = reader.ReadUInt32();//8 
                Sender = reader.ReadString();//10 
                Subject = reader.ReadString();//12 
                Message = reader.ReadString();//14 
                goldprize = reader.ReadUInt32();//18 
                cpsprize = reader.ReadUInt32();//22   
                Attackment = reader.ReadUInt32();//22 
                ItemPrize = Database.ConquerItemTable.LoadItem(reader.ReadUInt32());
                Database.ItemAddingTable.GetAddingsForItem(ItemPrize);
                return this;
            }
            public ConquerItem ItemPrize;
            public string Subject, Sender, Message;
            public uint ID, Time, cpsprize, Attackment, goldprize;
        }
        Random R = new Random();

        List<PrizeInfo> List = new List<PrizeInfo>();
        public void Check(GameState client, uint page)
        {
            List<Mailbox.PrizeInfo> prizes = client.Prizes.Values.ToList();
            List.Clear();
            for (int i = (int)page; i < page + 7; i++)
            {
                if (i < prizes.Count)
                {
                    List.Add(prizes[i]);
                }
            }
            if (List.Count > 0)
            {
                Packet = new byte[20 + 92 * List.Count];
                Ushort((ushort)(Packet.Length - 8), 0, Packet);
                Ushort(1046, 2, Packet);
                Count = (uint)List.Count;
                Page = page;
                Unknown = (uint)prizes.Count;
                for (int i = 0; i < List.Count; i++)
                    Append(List[i], client);
            }
        }
        public void Append(PrizeInfo prize, GameState C)
        {
            Uint(prize.ID, Offset, Packet);//uid  
            Offset += 4;
            WriteString(prize.Sender, Offset, Packet);//sender 
            Offset += 32;
            WriteString(prize.Subject, Offset, Packet);//Subject 
            Offset += 32;
            Uint(prize.goldprize, Offset, Packet);//attachment 
            Offset += 4;
            Uint(prize.cpsprize, Offset, Packet);//attachment 
            Offset += 4;
            Uint(prize.Time, Offset, Packet);//Time 
            Offset += 4;
            if (prize.ItemPrize != null)
            {
                Uint(prize.ItemPrize.UID, Offset, Packet);//image   
                prize.ItemPrize.Mode = Enums.ItemMode.ItemInbox;//Enums.ItemMode.Inbox; 
                prize.ItemPrize.Send(C);
            }
            Offset += 4;
            Uint(prize.Attackment, Offset, Packet);//Attackment 
            Offset += 4;
        }
        public static void SendMailbox(GameState client, bool On)
        {
            byte[] test = new byte[12 + 8];
            WriteUshort((ushort)(test.Length - 8), 0, test);
            WriteUshort(1047, 2, test);
            if (On)
                Byte(3, 4, test);
            else
                Byte(2, 4, test);
            client.Send(test);
        }
        public static void AddPrize(GameState client, string Sender = "Copra", string Subject = "Inbox Test", string Message = "Message...", uint money = 500000, uint cps = 500000, uint Time = 600, uint attachment = 0, ConquerItem item = null)
        {
            int id = 0;
            do
            {
                id = Kernel.Random.Next();
            }
            while (client.Prizes.ContainsKey((uint)id));
            PrizeInfo prize = new PrizeInfo();
            prize.ID = (uint)id;
            prize.Sender = Sender;
            prize.Subject = Subject;
            prize.Message = Message;
            prize.goldprize = money;
            prize.cpsprize = cps;
            prize.Time = Time;
            prize.ItemPrize = item;
            prize.Attackment = attachment;
            //client.Prizes.Add(prize.ID, prize);
            if (client.Prizes.Count > 0)
                SendMailbox(client, true);
        }
        public byte[] ToArray()
        {
            return Packet;
        }
        public void Send(GameState client)
        {
            client.Send(ToArray());
        }
        public void Deserialize(byte[] Data)
        {
            Packet = Data;
        }
        public static void Process(byte[] Packet, GameState client)
        {
            uint Action = BitConverter.ReadUint(Packet, 4);
            uint ID = BitConverter.ReadUint(Packet, 8);
            switch (Action)
            {
                case 1://show 
                    {
                        byte[] inbox = new byte[272];
                        Ushort((ushort)(inbox.Length - 8), 0, inbox);
                        Ushort(1048, 2, inbox);
                        Uint(ID, 4, inbox);//ID     
                        WriteString(client.Prizes[ID].Message, 8, inbox);//String 
                        client.Send(inbox);
                        break;
                    }
                case 2://delete 
                    {
                        if (client.Prizes.ContainsKey(ID))
                            client.Prizes.Remove(ID);
                        if (client.Prizes.Count == 0)
                            Mailbox.SendMailbox(client, false);
                        break;
                    }
                case 3://Money 
                    {
                        client.Entity.Money += client.Prizes[ID].goldprize;
                        client.Prizes[ID].goldprize = 0;
                        break;
                    }
                case 4://ConquerPoints 
                    {
                        client.Entity.ConquerPoints += client.Prizes[ID].cpsprize;
                        client.Prizes[ID].cpsprize = 0;
                        break;
                    }
                case 5://ItemPrize 
                    {
                       client.Prizes[ID].ItemPrize.UID = ConquerItem.ItemUID.Next;
                       client.Prizes[ID].ItemPrize.Mode = Enums.ItemMode.Default;
                        client.Inventory.Add(client.Prizes[ID].ItemPrize, Enums.ItemUse.CreateAndAdd);
                        if (client.Prizes[ID].ItemPrize.Purification.PurificationItemID > 0)
                        {
                            //client.Prizes[ID].ItemPrize.Purification.ItemUID = client.Prizes[ID].ItemPrize.UID;
                            Database.ItemAddingTable.AddPurification(client.Prizes[ID].ItemPrize.Purification);
                        }
                        if (client.Prizes[ID].ItemPrize.ExtraEffect.EffectID > 0)
                        {
                            //client.Prizes[ID].ItemPrize.ExtraEffect.ItemUID = client.Prizes[ID].ItemPrize.UID;
                            Database.ItemAddingTable.AddExtraEffect(client.Prizes[ID].ItemPrize.ExtraEffect);
                        }
                        client.Prizes[ID].ItemPrize.SendExtras(client);
                        client.Prizes[ID].ItemPrize = null;
                        break;
                    }
                case 6://Attackment 
                    {
                        client.Inventory.Add(client.Prizes[ID].Attackment, 0, 1);
                        client.Prizes[ID].Attackment = 0;
                        break;
                    }
                default: Console.WriteLine("[Mailbox] Unknown Type:" + Action); break;
            }
            client.Send(Packet);
        }
    }
}