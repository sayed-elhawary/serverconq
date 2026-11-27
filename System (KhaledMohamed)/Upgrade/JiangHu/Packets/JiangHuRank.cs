
using KhaledMohamed;
using KhaledMohamed.Client;
using KhaledMohamed.Database;
using KhaledMohamed.Network.GamePackets;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Net.Mail;
using System.Net;
namespace KhaledMohamed.Network
{
    public class JiangHuRank : KhaledMohamed.Network.Writer
    {
        private byte[] packet;
        private ushort Position = 8;

        public JiangHuRank(byte entry = 1)
        {
            this.packet = new byte[16 + (entry * 41)];
            KhaledMohamed.Network.Writer.WriteUInt16((ushort)(this.packet.Length - 8), 0, this.packet);
            KhaledMohamed.Network.Writer.WriteUInt16(2703, 2, this.packet);
            KhaledMohamed.Network.Writer.WriteByte(entry, 6, this.packet);
        }

        public void Appren(byte Rank, uint Inner_Strength, uint Level, string Name, string CustomizedName)
        {
            KhaledMohamed.Network.Writer.WriteByte(Rank, this.Position, this.packet);
            this.Position = (ushort)(this.Position + 1);
            KhaledMohamed.Network.Writer.WriteUInt32(Inner_Strength, this.Position, this.packet);
            this.Position = (ushort)(this.Position + 4);
            KhaledMohamed.Network.Writer.WriteUInt32(Level, this.Position, this.packet);
            this.Position = (ushort)(this.Position + 4);
            KhaledMohamed.Network.Writer.WriteString(Name, this.Position, this.packet);
            this.Position = (ushort)(this.Position + 16);
            KhaledMohamed.Network.Writer.WriteString(CustomizedName, this.Position, this.packet);
            this.Position = (ushort)(this.Position + 16);
        }

        public byte[] ToArray()
        {
            return this.packet;
        }

        public ushort Page
        {
            get
            {
                return KhaledMohamed.BitConverter.ToUInt16(this.packet, 4);
            }
            set
            {
                KhaledMohamed.Network.Writer.WriteUInt16(value, 4, this.packet);
            }
        }
        public byte Rank
        {
            get
            {
                return this.packet[5];
            }
            set
            {
                KhaledMohamed.Network.Writer.WriteByte(value, 5, this.packet);
            }
        }
        public byte RegisteredCount
        {
            get
            {
                return this.packet[7];
            }
            set
            {
                KhaledMohamed.Network.Writer.WriteByte(value, 7, this.packet);
            }
        }
    }
    public static class JiangHuRanking
    {
        private static object SyncRoot = new object();
        public static ConcurrentDictionary<uint, KhaledMohamed.Game.JiangClient> TopRank = new ConcurrentDictionary<uint, KhaledMohamed.Game.JiangClient>();
        public static KhaledMohamed.Game.JiangClient[] TopRank100 = null;

        public static void CalculateRanks()
        {
            foreach (KhaledMohamed.Game.JiangClient hu in TopRank.Values)
            {
                hu.Rank = 0;
            }
            IOrderedEnumerable<KhaledMohamed.Game.JiangClient> enumerable = from jiang in TopRank.Values.OrderByDescending(x => x.Inner_Strength).ToArray<KhaledMohamed.Game.JiangClient>()
                                                                        orderby jiang.Inner_Strength descending
                                                                        select jiang;
            List<KhaledMohamed.Game.JiangClient> list = new List<KhaledMohamed.Game.JiangClient>();
            byte num = 1;
            foreach (KhaledMohamed.Game.JiangClient hu in enumerable)
            {
                if (num == 200)
                {
                    break;
                }
                hu.Rank = num;
                list.Add(hu);
                num = (byte)(num + 1);
            }
            TopRank100 = list.ToArray();
            TopRank = new ConcurrentDictionary<uint, KhaledMohamed.Game.JiangClient>();
            foreach (KhaledMohamed.Game.JiangClient hu in list)
            {
                TopRank.TryAdd(hu.UID, hu);
            }
            list = null;
        }
        public static void UpdateRank(KhaledMohamed.Game.JiangClient jiang)
        {
            lock (SyncRoot)
            {
                if (!TopRank.ContainsKey(jiang.UID))
                {
                    TopRank.Add(jiang.UID, jiang);
                }
                else
                {
                    TopRank.Remove(jiang.UID);
                    TopRank.Add(jiang.UID, jiang);
                }
                CalculateRanks();
            }
        }
    }
}