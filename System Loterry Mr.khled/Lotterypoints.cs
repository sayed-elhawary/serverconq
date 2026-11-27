using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KhaledMohamed.Network.GamePackets
{
    internal class LotteryPoints
    {
        private byte[] mData;
        public enum LotteryTypes
        {
            Accept = 0,
            AddJade = 1,
            Continue = 2,
            SocketOne = 7,
            SocketTwo = 8,
            ShowGUI = 0x103
        }
        public LotteryPoints()
        {
            this.mData = new byte[34 - 6];
            Writer.WriteUshort((ushort)26 - 6, 0, this.mData);
            Writer.WriteUshort((ushort)1314, 2, this.mData);
            Writer.WriteUshort((ushort)1, 6, this.mData);
        }

        public LotteryPoints(byte[] d)
        {
            this.mData = new byte[d.Length];
            d.CopyTo(this.mData, 0);
        }

        public static implicit operator byte[](LotteryPoints d)
        {
            return d.mData;
        }

        public byte AddJadeChances
        {
            get
            {
                return this.mData[11];
            }
            set
            {
                this.mData[11] = value;
            }
        }

        public byte Chances
        {
            get
            {
                return this.mData[12];
            }
            set
            {
                this.mData[12] = value;
            }
        }

        public Game.Enums.Color Color
        {
            get
            {
                return (Game.Enums.Color)((byte)BitConverter.ToUInt16(this.mData, 10));
            }
            set
            {
                Writer.Write((ushort)value, 10, this.mData);
            }
        }

        public byte Plus
        {
            get
            {
                return this.mData[9];
            }
            set
            {
                Writer.Write(value, 9, this.mData);
            }
        }

        public uint Prize
        {
            get
            {
                return BitConverter.ToUInt32(this.mData, 12);
            }
            set
            {
                Writer.Write(value, 12, this.mData);
            }
        }

        public byte SocketOne
        {
            get
            {
                return this.mData[7];
            }
            set
            {
                Writer.Write(value, 7, this.mData);
            }
        }

        public byte SocketTwo
        {
            get
            {
                return this.mData[8];
            }
            set
            {
                Writer.Write(value, 8, this.mData);
            }
        }

        public LotteryTypes Type
        {
            get
            {
                return (LotteryTypes)BitConverter.ToUInt16(this.mData, 4);
            }
            set
            {
                Writer.Write((ushort)value, 4, this.mData);
            }
        }
    }
}