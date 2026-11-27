namespace KhaledMohamed.Network.GamePackets
{
    using KhaledMohamed;
    using KhaledMohamed.Client;
    using KhaledMohamed.Interfaces;
    using KhaledMohamed.Network;
    using System;
    using System.Collections.Generic;
    using System.Runtime.InteropServices;
    using System.Text;

    public class JiangHu : Writer, IPacket
    {
        public enum AttackFlag
        {
            None = 0,
            NotHitFriends = 1,
            NotHitClanMembers = 2,
            NotHitGuildMembers = 4,
            NotHitAlliedGuild = 8,
            NoHitAlliesClan = 16

        }
        public const byte
        IconBar = 0,
        InfoStauts = 7,
        UpdateTalent = 5,
        UpdateStar = 11,
        OpenStage = 12,
        UpdateTime = 13,
        SetName = 14;
        private static byte[] Buffer;
        public byte StarsOpened;
        public JiangHu(bool Create)
        {
            if (Create)
            {
                Buffer = new byte[218];
                Writer.WriteUInt16(210, 0, Buffer);
                Writer.WriteUInt16(2701, 2, Buffer);

            }
        }

        public static byte[] ObservePackets(GameState client)
        {
            try
            {
                if (client.Entity.MyJiang != null)
                {
                    JiangHu hu = new JiangHu(true)
                    {
                        Name = client.Entity.MyJiang.JiangName,
                        Talent = client.Entity.MyJiang.Talent,
                        StageCount = client.Entity.MyJiang.StagesCount,
                        FreeTime = client.Entity.MyJiang.FreeTimeTodey,
                        CountDowan = client.Entity.MyJiang.FreeCours,
                        StudyPoint = client.Entity.SubClasses.StudyPoints
                    };
                    Buffer[22] = 1;
                    byte index = 48;
                    for (int i = 0; i < 9; i++)
                    {              //weba3den b2a         
                        if (client.Entity.MyJiang.Stages[i].Activate)
                        {
                            foreach (var stars in client.Entity.MyJiang.Stages[i].Stars)
                            {
                                Buffer[index] = (byte)stars.Type;
                                index++;
                                Buffer[index] = stars.Level;
                                index++;

                            }
                        }
                    }
                    return Buffer;
                }
            }
            catch (Exception e)
            {
                KhaledMohamed.Console.WriteLine(e);
            }
            return Buffer;
        }

        public void Deserialize(byte[] buffer)
        {
            Buffer = buffer;
        }

        public void Send(GameState client)
        {
            client.Send(Buffer);
        }

        public static void AttributesToArray(GameState client)
        {
            try
            {
                if (client.Entity.MyJiang != null)
                {
                    JiangHu hu = new JiangHu(true)
                    {
                        Name = client.Entity.MyJiang.JiangName,
                        Talent = client.Entity.MyJiang.Talent,
                        StageCount = client.Entity.MyJiang.StagesCount,
                        FreeTime = client.Entity.MyJiang.FreeTimeTodey,
                        CountDowan = client.Entity.MyJiang.FreeCours,
                        StudyPoint = client.Entity.SubClasses.StudyPoints
                    };
                    byte index = 48;
                    for (int i = 0; i < 9; i++)
                    {              //weba3den b2a         
                        if (client.Entity.MyJiang.Stages[i].Activate)
                        {
                            foreach (var stars in client.Entity.MyJiang.Stages[i].Stars)
                            {
                                Buffer[index] = (byte)stars.Type;
                                index++;
                                Buffer[index] = stars.Level;
                                index++;

                            }
                        }
                    }
                    client.Send(Buffer);
                }
            }
            catch (Exception e)
            {
                KhaledMohamed.Console.WriteLine(e);
            }
        }
        public byte[] ToArray()
        {
            return Buffer;
        }

        public uint CountDowan
        {
            get
            {
                return KhaledMohamed.BitConverter.ToUInt32(Buffer, 0x17);
            }
            set
            {
                Writer.WriteUInt32(value, 0x17, Buffer);
            }
        }
        public uint FreeTime
        {
            get
            {
                return KhaledMohamed.BitConverter.ToUInt32(Buffer, 0x23);
            }
            set
            {
                Writer.WriteUInt32(value, 0x23, Buffer);
            }
        }
        public uint Cous
        {
            get
            {
                return KhaledMohamed.BitConverter.ToUInt32(Buffer, 0x23);
            }
            set
            {
                Writer.WriteUInt32(value, 0x23, Buffer);
            }
        }
        public string Name
        {
            get
            {
                return Encoding.Default.GetString(Buffer, 0x10, Buffer[4]);
            }
            set
            {
                Writer.WriteString(value, 4, Buffer);
            }
        }

        public byte Talent
        {
            get
            {
                return Buffer[0x15];
            }
            set
            {
                Buffer[0x15] = value;
            }
        }

        public byte StageCount
        {
            get
            {
                return Buffer[20];
            }
            set
            {
                Buffer[20] = value;
            }
        }

        public byte Star1TypeStage1
        {
            get
            {
                return Buffer[0x30];
            }
            set
            {
                Buffer[0x30] = value;
            }
        }

        public byte Star1TypeStage2
        {
            get
            {
                return Buffer[0x42];
            }
            set
            {
                Buffer[0x42] = value;
            }
        }

        public byte Star1TypeStage3
        {
            get
            {
                return Buffer[0x54];
            }
            set
            {
                Buffer[0x54] = value;
            }
        }

        public byte Star1TypeStage4
        {
            get
            {
                return Buffer[0x66];
            }
            set
            {
                Buffer[0x66] = value;
            }
        }

        public byte Star1TypeStage5
        {
            get
            {
                return Buffer[120];
            }
            set
            {
                Buffer[120] = value;
            }
        }

        public byte Star1TypeStage6
        {
            get
            {
                return Buffer[0x8a];
            }
            set
            {
                Buffer[0x8a] = value;
            }
        }

        public byte Star1TypeStage7
        {
            get
            {
                return Buffer[0x9c];
            }
            set
            {
                Buffer[0x9c] = value;
            }
        }

        public byte Star1TypeStage8
        {
            get
            {
                return Buffer[0xae];
            }
            set
            {
                Buffer[0xae] = value;
            }
        }

        public byte Star1TypeStage9
        {
            get
            {
                return Buffer[0xc0];
            }
            set
            {
                Buffer[0xc0] = value;
            }
        }

        public byte Star1ValueStage1
        {
            get
            {
                return Buffer[0x31];
            }
            set
            {
                Buffer[0x31] = value;
            }
        }

        public byte Star1ValueStage2
        {
            get
            {
                return Buffer[0x43];
            }
            set
            {
                Buffer[0x43] = value;
            }
        }

        public byte Star1ValueStage3
        {
            get
            {
                return Buffer[0x55];
            }
            set
            {
                Buffer[0x55] = value;
            }
        }

        public byte Star1ValueStage4
        {
            get
            {
                return Buffer[0x67];
            }
            set
            {
                Buffer[0x67] = value;
            }
        }

        public byte Star1ValueStage5
        {
            get
            {
                return Buffer[0x79];
            }
            set
            {
                Buffer[0x79] = value;
            }
        }

        public byte Star1ValueStage6
        {
            get
            {
                return Buffer[0x8b];
            }
            set
            {
                Buffer[0x8b] = value;
            }
        }

        public byte Star1ValueStage7
        {
            get
            {
                return Buffer[0x9d];
            }
            set
            {
                Buffer[0x9d] = value;
            }
        }

        public byte Star1ValueStage8
        {
            get
            {
                return Buffer[0xaf];
            }
            set
            {
                Buffer[0xaf] = value;
            }
        }

        public byte Star1ValueStage9
        {
            get
            {
                return Buffer[0xc1];
            }
            set
            {
                Buffer[0xc1] = value;
            }
        }

        public byte Star2TypeStage1
        {
            get
            {
                return Buffer[50];
            }
            set
            {
                Buffer[50] = value;
            }
        }

        public byte Star2TypeStage2
        {
            get
            {
                return Buffer[0x44];
            }
            set
            {
                Buffer[0x44] = value;
            }
        }

        public byte Star2TypeStage3
        {
            get
            {
                return Buffer[0x56];
            }
            set
            {
                Buffer[0x56] = value;
            }
        }

        public byte Star2TypeStage4
        {
            get
            {
                return Buffer[0x68];
            }
            set
            {
                Buffer[0x68] = value;
            }
        }

        public byte Star2TypeStage5
        {
            get
            {
                return Buffer[0x7a];
            }
            set
            {
                Buffer[0x7a] = value;
            }
        }

        public byte Star2TypeStage6
        {
            get
            {
                return Buffer[140];
            }
            set
            {
                Buffer[140] = value;
            }
        }

        public byte Star2TypeStage7
        {
            get
            {
                return Buffer[0x9e];
            }
            set
            {
                Buffer[0x9e] = value;
            }
        }

        public byte Star2TypeStage8
        {
            get
            {
                return Buffer[0xb0];
            }
            set
            {
                Buffer[0xb0] = value;
            }
        }

        public byte Star2TypeStage9
        {
            get
            {
                return Buffer[0xc2];
            }
            set
            {
                Buffer[0xc2] = value;
            }
        }

        public byte Star2ValueStage1
        {
            get
            {
                return Buffer[0x33];
            }
            set
            {
                Buffer[0x33] = value;
            }
        }

        public byte Star2ValueStage2
        {
            get
            {
                return Buffer[0x45];
            }
            set
            {
                Buffer[0x45] = value;
            }
        }

        public byte Star2ValueStage3
        {
            get
            {
                return Buffer[0x57];
            }
            set
            {
                Buffer[0x57] = value;
            }
        }

        public byte Star2ValueStage4
        {
            get
            {
                return Buffer[0x69];
            }
            set
            {
                Buffer[0x69] = value;
            }
        }

        public byte Star2ValueStage5
        {
            get
            {
                return Buffer[0x7b];
            }
            set
            {
                Buffer[0x7b] = value;
            }
        }

        public byte Star2ValueStage6
        {
            get
            {
                return Buffer[0x8d];
            }
            set
            {
                Buffer[0x8d] = value;
            }
        }

        public byte Star2ValueStage7
        {
            get
            {
                return Buffer[0x9f];
            }
            set
            {
                Buffer[0x9f] = value;
            }
        }

        public byte Star2ValueStage8
        {
            get
            {
                return Buffer[0xb1];
            }
            set
            {
                Buffer[0xb1] = value;
            }
        }

        public byte Star2ValueStage9
        {
            get
            {
                return Buffer[0xc3];
            }
            set
            {
                Buffer[0xc3] = value;
            }
        }

        public byte Star3TypeStage1
        {
            get
            {
                return Buffer[0x34];
            }
            set
            {
                Buffer[0x34] = value;
            }
        }

        public byte Star3TypeStage2
        {
            get
            {
                return Buffer[70];
            }
            set
            {
                Buffer[70] = value;
            }
        }

        public byte Star3TypeStage3
        {
            get
            {
                return Buffer[0x58];
            }
            set
            {
                Buffer[0x58] = value;
            }
        }

        public byte Star3TypeStage4
        {
            get
            {
                return Buffer[0x6a];
            }
            set
            {
                Buffer[0x6a] = value;
            }
        }

        public byte Star3TypeStage5
        {
            get
            {
                return Buffer[0x7c];
            }
            set
            {
                Buffer[0x7c] = value;
            }
        }

        public byte Star3TypeStage6
        {
            get
            {
                return Buffer[0x8e];
            }
            set
            {
                Buffer[0x8e] = value;
            }
        }

        public byte Star3TypeStage7
        {
            get
            {
                return Buffer[160];
            }
            set
            {
                Buffer[160] = value;
            }
        }

        public byte Star3TypeStage8
        {
            get
            {
                return Buffer[0xb2];
            }
            set
            {
                Buffer[0xb2] = value;
            }
        }

        public byte Star3TypeStage9
        {
            get
            {
                return Buffer[0xc4];
            }
            set
            {
                Buffer[0xc4] = value;
            }
        }

        public byte Star3ValueStage1
        {
            get
            {
                return Buffer[0x35];
            }
            set
            {
                Buffer[0x35] = value;
            }
        }

        public byte Star3ValueStage2
        {
            get
            {
                return Buffer[0x47];
            }
            set
            {
                Buffer[0x47] = value;
            }
        }

        public byte Star3ValueStage3
        {
            get
            {
                return Buffer[0x59];
            }
            set
            {
                Buffer[0x59] = value;
            }
        }

        public byte Star3ValueStage4
        {
            get
            {
                return Buffer[0x6b];
            }
            set
            {
                Buffer[0x6b] = value;
            }
        }

        public byte Star3ValueStage5
        {
            get
            {
                return Buffer[0x7d];
            }
            set
            {
                Buffer[0x7d] = value;
            }
        }

        public byte Star3ValueStage6
        {
            get
            {
                return Buffer[0x8f];
            }
            set
            {
                Buffer[0x8f] = value;
            }
        }

        public byte Star3ValueStage7
        {
            get
            {
                return Buffer[0xa1];
            }
            set
            {
                Buffer[0xa1] = value;
            }
        }

        public byte Star3ValueStage8
        {
            get
            {
                return Buffer[0xb3];
            }
            set
            {
                Buffer[0xb3] = value;
            }
        }

        public byte Star3ValueStage9
        {
            get
            {
                return Buffer[0xc5];
            }
            set
            {
                Buffer[0xc5] = value;
            }
        }

        public byte Star4TypeStage1
        {
            get
            {
                return Buffer[0x36];
            }
            set
            {
                Buffer[0x36] = value;
            }
        }

        public byte Star4TypeStage2
        {
            get
            {
                return Buffer[0x48];
            }
            set
            {
                Buffer[0x48] = value;
            }
        }

        public byte Star4TypeStage3
        {
            get
            {
                return Buffer[90];
            }
            set
            {
                Buffer[90] = value;
            }
        }

        public byte Star4TypeStage4
        {
            get
            {
                return Buffer[0x6c];
            }
            set
            {
                Buffer[0x6c] = value;
            }
        }

        public byte Star4TypeStage5
        {
            get
            {
                return Buffer[0x7e];
            }
            set
            {
                Buffer[0x7e] = value;
            }
        }

        public byte Star4TypeStage6
        {
            get
            {
                return Buffer[0x90];
            }
            set
            {
                Buffer[0x90] = value;
            }
        }

        public byte Star4TypeStage7
        {
            get
            {
                return Buffer[0xa2];
            }
            set
            {
                Buffer[0xa2] = value;
            }
        }

        public byte Star4TypeStage8
        {
            get
            {
                return Buffer[180];
            }
            set
            {
                Buffer[180] = value;
            }
        }

        public byte Star4TypeStage9
        {
            get
            {
                return Buffer[0xc6];
            }
            set
            {
                Buffer[0xc6] = value;
            }
        }

        public byte Star4ValueStage1
        {
            get
            {
                return Buffer[0x37];
            }
            set
            {
                Buffer[0x37] = value;
            }
        }

        public byte Star4ValueStage2
        {
            get
            {
                return Buffer[0x49];
            }
            set
            {
                Buffer[0x49] = value;
            }
        }

        public byte Star4ValueStage3
        {
            get
            {
                return Buffer[0x5b];
            }
            set
            {
                Buffer[0x5b] = value;
            }
        }

        public byte Star4ValueStage4
        {
            get
            {
                return Buffer[0x6d];
            }
            set
            {
                Buffer[0x6d] = value;
            }
        }

        public byte Star4ValueStage5
        {
            get
            {
                return Buffer[0x7f];
            }
            set
            {
                Buffer[0x7f] = value;
            }
        }

        public byte Star4ValueStage6
        {
            get
            {
                return Buffer[0x91];
            }
            set
            {
                Buffer[0x91] = value;
            }
        }

        public byte Star4ValueStage7
        {
            get
            {
                return Buffer[0xa3];
            }
            set
            {
                Buffer[0xa3] = value;
            }
        }

        public byte Star4ValueStage8
        {
            get
            {
                return Buffer[0xb5];
            }
            set
            {
                Buffer[0xb5] = value;
            }
        }

        public byte Star4ValueStage9
        {
            get
            {
                return Buffer[0xc7];
            }
            set
            {
                Buffer[0xc7] = value;
            }
        }

        public byte Star5TypeStage1
        {
            get
            {
                return Buffer[0x38];
            }
            set
            {
                Buffer[0x38] = value;
            }
        }

        public byte Star5TypeStage2
        {
            get
            {
                return Buffer[0x4a];
            }
            set
            {
                Buffer[0x4a] = value;
            }
        }

        public byte Star5TypeStage3
        {
            get
            {
                return Buffer[0x5c];
            }
            set
            {
                Buffer[0x5c] = value;
            }
        }

        public byte Star5TypeStage4
        {
            get
            {
                return Buffer[110];
            }
            set
            {
                Buffer[110] = value;
            }
        }

        public byte Star5TypeStage5
        {
            get
            {
                return Buffer[0x80];
            }
            set
            {
                Buffer[0x80] = value;
            }
        }

        public byte Star5TypeStage6
        {
            get
            {
                return Buffer[0x92];
            }
            set
            {
                Buffer[0x92] = value;
            }
        }

        public byte Star5TypeStage7
        {
            get
            {
                return Buffer[0xa4];
            }
            set
            {
                Buffer[0xa4] = value;
            }
        }

        public byte Star5TypeStage8
        {
            get
            {
                return Buffer[0xb6];
            }
            set
            {
                Buffer[0xb6] = value;
            }
        }

        public byte Star5TypeStage9
        {
            get
            {
                return Buffer[200];
            }
            set
            {
                Buffer[200] = value;
            }
        }

        public byte Star5ValueStage1
        {
            get
            {
                return Buffer[0x39];
            }
            set
            {
                Buffer[0x39] = value;
            }
        }

        public byte Star5ValueStage2
        {
            get
            {
                return Buffer[0x4b];
            }
            set
            {
                Buffer[0x4b] = value;
            }
        }

        public byte Star5ValueStage3
        {
            get
            {
                return Buffer[0x5d];
            }
            set
            {
                Buffer[0x5d] = value;
            }
        }

        public byte Star5ValueStage4
        {
            get
            {
                return Buffer[0x6f];
            }
            set
            {
                Buffer[0x6f] = value;
            }
        }

        public byte Star5ValueStage5
        {
            get
            {
                return Buffer[0x81];
            }
            set
            {
                Buffer[0x81] = value;
            }
        }

        public byte Star5ValueStage6
        {
            get
            {
                return Buffer[0x93];
            }
            set
            {
                Buffer[0x93] = value;
            }
        }

        public byte Star5ValueStage7
        {
            get
            {
                return Buffer[0xa5];
            }
            set
            {
                Buffer[0xa5] = value;
            }
        }

        public byte Star5ValueStage8
        {
            get
            {
                return Buffer[0xb7];
            }
            set
            {
                Buffer[0xb7] = value;
            }
        }

        public byte Star5ValueStage9
        {
            get
            {
                return Buffer[0xc9];
            }
            set
            {
                Buffer[0xc9] = value;
            }
        }

        public byte Star6TypeStage1
        {
            get
            {
                return Buffer[0x3a];
            }
            set
            {
                Buffer[0x3a] = value;
            }
        }

        public byte Star6TypeStage2
        {
            get
            {
                return Buffer[0x4c];
            }
            set
            {
                Buffer[0x4c] = value;
            }
        }

        public byte Star6TypeStage3
        {
            get
            {
                return Buffer[0x5e];
            }
            set
            {
                Buffer[0x5e] = value;
            }
        }

        public byte Star6TypeStage4
        {
            get
            {
                return Buffer[0x70];
            }
            set
            {
                Buffer[0x70] = value;
            }
        }

        public byte Star6TypeStage5
        {
            get
            {
                return Buffer[130];
            }
            set
            {
                Buffer[130] = value;
            }
        }

        public byte Star6TypeStage6
        {
            get
            {
                return Buffer[0x94];
            }
            set
            {
                Buffer[0x94] = value;
            }
        }

        public byte Star6TypeStage7
        {
            get
            {
                return Buffer[0xa6];
            }
            set
            {
                Buffer[0xa6] = value;
            }
        }

        public byte Star6TypeStage8
        {
            get
            {
                return Buffer[0xb8];
            }
            set
            {
                Buffer[0xb8] = value;
            }
        }

        public byte Star6TypeStage9
        {
            get
            {
                return Buffer[0xca];
            }
            set
            {
                Buffer[0xca] = value;
            }
        }

        public byte Star6ValueStage1
        {
            get
            {
                return Buffer[0x3b];
            }
            set
            {
                Buffer[0x3b] = value;
            }
        }

        public byte Star6ValueStage2
        {
            get
            {
                return Buffer[0x4d];
            }
            set
            {
                Buffer[0x4d] = value;
            }
        }

        public byte Star6ValueStage3
        {
            get
            {
                return Buffer[0x5f];
            }
            set
            {
                Buffer[0x5f] = value;
            }
        }

        public byte Star6ValueStage4
        {
            get
            {
                return Buffer[0x71];
            }
            set
            {
                Buffer[0x71] = value;
            }
        }

        public byte Star6ValueStage5
        {
            get
            {
                return Buffer[0x83];
            }
            set
            {
                Buffer[0x83] = value;
            }
        }

        public byte Star6ValueStage6
        {
            get
            {
                return Buffer[0x95];
            }
            set
            {
                Buffer[0x95] = value;
            }
        }

        public byte Star6ValueStage7
        {
            get
            {
                return Buffer[0xa7];
            }
            set
            {
                Buffer[0xa7] = value;
            }
        }

        public byte Star6ValueStage8
        {
            get
            {
                return Buffer[0xb9];
            }
            set
            {
                Buffer[0xb9] = value;
            }
        }

        public byte Star6ValueStage9
        {
            get
            {
                return Buffer[0xcb];
            }
            set
            {
                Buffer[0xcb] = value;
            }
        }

        public byte Star7TypeStage1
        {
            get
            {
                return Buffer[60];
            }
            set
            {
                Buffer[60] = value;
            }
        }

        public byte Star7TypeStage2
        {
            get
            {
                return Buffer[0x4e];
            }
            set
            {
                Buffer[0x4e] = value;
            }
        }

        public byte Star7TypeStage3
        {
            get
            {
                return Buffer[0x60];
            }
            set
            {
                Buffer[0x60] = value;
            }
        }

        public byte Star7TypeStage4
        {
            get
            {
                return Buffer[0x72];
            }
            set
            {
                Buffer[0x72] = value;
            }
        }

        public byte Star7TypeStage5
        {
            get
            {
                return Buffer[0x84];
            }
            set
            {
                Buffer[0x84] = value;
            }
        }

        public byte Star7TypeStage6
        {
            get
            {
                return Buffer[150];
            }
            set
            {
                Buffer[150] = value;
            }
        }

        public byte Star7TypeStage7
        {
            get
            {
                return Buffer[0xa8];
            }
            set
            {
                Buffer[0xa8] = value;
            }
        }

        public byte Star7TypeStage8
        {
            get
            {
                return Buffer[0xba];
            }
            set
            {
                Buffer[0xba] = value;
            }
        }

        public byte Star7TypeStage9
        {
            get
            {
                return Buffer[0xcc];
            }
            set
            {
                Buffer[0xcc] = value;
            }
        }

        public byte Star7ValueStage1
        {
            get
            {
                return Buffer[0x3d];
            }
            set
            {
                Buffer[0x3d] = value;
            }
        }

        public byte Star7ValueStage2
        {
            get
            {
                return Buffer[0x4f];
            }
            set
            {
                Buffer[0x4f] = value;
            }
        }

        public byte Star7ValueStage3
        {
            get
            {
                return Buffer[0x61];
            }
            set
            {
                Buffer[0x61] = value;
            }
        }

        public byte Star7ValueStage4
        {
            get
            {
                return Buffer[0x73];
            }
            set
            {
                Buffer[0x73] = value;
            }
        }

        public byte Star7ValueStage5
        {
            get
            {
                return Buffer[0x85];
            }
            set
            {
                Buffer[0x85] = value;
            }
        }

        public byte Star7ValueStage6
        {
            get
            {
                return Buffer[0x97];
            }
            set
            {
                Buffer[0x97] = value;
            }
        }

        public byte Star7ValueStage7
        {
            get
            {
                return Buffer[0xa9];
            }
            set
            {
                Buffer[0xa9] = value;
            }
        }

        public byte Star7ValueStage8
        {
            get
            {
                return Buffer[0xbb];
            }
            set
            {
                Buffer[0xbb] = value;
            }
        }

        public byte Star7ValueStage9
        {
            get
            {
                return Buffer[0xcd];
            }
            set
            {
                Buffer[0xcd] = value;
            }
        }

        public byte Star8TypeStage1
        {
            get
            {
                return Buffer[0x3e];
            }
            set
            {
                Buffer[0x3e] = value;
            }
        }

        public byte Star8TypeStage2
        {
            get
            {
                return Buffer[80];
            }
            set
            {
                Buffer[80] = value;
            }
        }

        public byte Star8TypeStage3
        {
            get
            {
                return Buffer[0x62];
            }
            set
            {
                Buffer[0x62] = value;
            }
        }

        public byte Star8TypeStage4
        {
            get
            {
                return Buffer[0x74];
            }
            set
            {
                Buffer[0x74] = value;
            }
        }

        public byte Star8TypeStage5
        {
            get
            {
                return Buffer[0x86];
            }
            set
            {
                Buffer[0x86] = value;
            }
        }

        public byte Star8TypeStage6
        {
            get
            {
                return Buffer[0x98];
            }
            set
            {
                Buffer[0x98] = value;
            }
        }

        public byte Star8TypeStage7
        {
            get
            {
                return Buffer[170];
            }
            set
            {
                Buffer[170] = value;
            }
        }

        public byte Star8TypeStage8
        {
            get
            {
                return Buffer[0xbc];
            }
            set
            {
                Buffer[0xbc] = value;
            }
        }

        public byte Star8TypeStage9
        {
            get
            {
                return Buffer[0xce];
            }
            set
            {
                Buffer[0xce] = value;
            }
        }

        public byte Star8ValueStage1
        {
            get
            {
                return Buffer[0x3f];
            }
            set
            {
                Buffer[0x3f] = value;
            }
        }

        public byte Star8ValueStage2
        {
            get
            {
                return Buffer[0x51];
            }
            set
            {
                Buffer[0x51] = value;
            }
        }

        public byte Star8ValueStage3
        {
            get
            {
                return Buffer[0x63];
            }
            set
            {
                Buffer[0x63] = value;
            }
        }

        public byte Star8ValueStage4
        {
            get
            {
                return Buffer[0x75];
            }
            set
            {
                Buffer[0x75] = value;
            }
        }

        public byte Star8ValueStage5
        {
            get
            {
                return Buffer[0x87];
            }
            set
            {
                Buffer[0x87] = value;
            }
        }

        public byte Star8ValueStage6
        {
            get
            {
                return Buffer[0x99];
            }
            set
            {
                Buffer[0x99] = value;
            }
        }

        public byte Star8ValueStage7
        {
            get
            {
                return Buffer[0xab];
            }
            set
            {
                Buffer[0xab] = value;
            }
        }

        public byte Star8ValueStage8
        {
            get
            {
                return Buffer[0xbd];
            }
            set
            {
                Buffer[0xbd] = value;
            }
        }

        public byte Star8ValueStage9
        {
            get
            {
                return Buffer[0xcf];
            }
            set
            {
                Buffer[0xcf] = value;
            }
        }

        public byte Star9TypeStage1
        {
            get
            {
                return Buffer[0x40];
            }
            set
            {
                Buffer[0x40] = value;
            }
        }

        public byte Star9TypeStage2
        {
            get
            {
                return Buffer[0x52];
            }
            set
            {
                Buffer[0x52] = value;
            }
        }

        public byte Star9TypeStage3
        {
            get
            {
                return Buffer[100];
            }
            set
            {
                Buffer[100] = value;
            }
        }

        public byte Star9TypeStage4
        {
            get
            {
                return Buffer[0x76];
            }
            set
            {
                Buffer[0x76] = value;
            }
        }

        public byte Star9TypeStage5
        {
            get
            {
                return Buffer[0x88];
            }
            set
            {
                Buffer[0x88] = value;
            }
        }

        public byte Star9TypeStage6
        {
            get
            {
                return Buffer[0x9a];
            }
            set
            {
                Buffer[0x9a] = value;
            }
        }

        public byte Star9TypeStage7
        {
            get
            {
                return Buffer[0xac];
            }
            set
            {
                Buffer[0xac] = value;
            }
        }

        public byte Star9TypeStage8
        {
            get
            {
                return Buffer[190];
            }
            set
            {
                Buffer[190] = value;
            }
        }

        public byte Star9TypeStage9
        {
            get
            {
                return Buffer[0xd0];
            }
            set
            {
                Buffer[0xd0] = value;
            }
        }

        public byte Star9ValueStage1
        {
            get
            {
                return Buffer[0x41];
            }
            set
            {
                Buffer[0x41] = value;
            }
        }

        public byte Star9ValueStage2
        {
            get
            {
                return Buffer[0x53];
            }
            set
            {
                Buffer[0x53] = value;
            }
        }

        public byte Star9ValueStage3
        {
            get
            {
                return Buffer[0x65];
            }
            set
            {
                Buffer[0x65] = value;
            }
        }

        public byte Star9ValueStage4
        {
            get
            {
                return Buffer[0x77];
            }
            set
            {
                Buffer[0x77] = value;
            }
        }

        public byte Star9ValueStage5
        {
            get
            {
                return Buffer[0x89];
            }
            set
            {
                Buffer[0x89] = value;
            }
        }

        public byte Star9ValueStage6
        {
            get
            {
                return Buffer[0x9b];
            }
            set
            {
                Buffer[0x9b] = value;
            }
        }

        public byte Star9ValueStage7
        {
            get
            {
                return Buffer[0xad];
            }
            set
            {
                Buffer[0xae] = value;
            }
        }

        public byte Star9ValueStage8
        {
            get
            {
                return Buffer[0xbf];
            }
            set
            {
                Buffer[0xbf] = value;
            }
        }

        public byte Star9ValueStage9
        {
            get
            {
                return Buffer[0xd1];
            }
            set
            {
                Buffer[0xd1] = value;
            }
        }

        public uint StudyPoint
        {
            get
            {
                return KhaledMohamed.BitConverter.ToUInt32(Buffer, 0x1b);
            }
            set
            {
                Writer.WriteUInt32(value, 0x1b, Buffer);
            }
        }

        public uint StudyToday
        {
            get
            {
                return KhaledMohamed.BitConverter.ToUInt32(Buffer, 0x2b);
            }
            set
            {
                Writer.WriteUInt32(value, 0x2b, Buffer);
            }
        }
    }
}

