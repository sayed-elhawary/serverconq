using KhaledMohamed;
using KhaledMohamed.Client;
using KhaledMohamed.Game;
using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KhaledMohamed.Network.GamePackets.Union
{
    public class Union
    {
        public unsafe class MsgLeagueOpt : KhaledMohamed.Network.Writer
        {
            private byte[] Packet;
            public MsgLeagueOpt(bool Create)
            {
                if (Create)
                {
                    Packet = new byte[23 + 8];
                    fixed (byte* ptr = Packet)
                    {
                        *(ushort*)(ptr + 0) = (ushort)(Packet.Length - 8);
                        *(ushort*)(ptr + 2) = (ushort)2622;
                    }
                }
            }

            public Union.Actions Action
            {
                get { return (Union.Actions)KhaledMohamed.BitConverter.ToUInt16(Packet, 4); }
                set { fixed (byte* Pack = Packet) *((ushort*)(Pack + 4)) = (ushort)value; }
            }
            public uint dwParam2
            {
                get { return KhaledMohamed.BitConverter.ToUInt32(Packet, 6); }
                set { fixed (byte* Pack = Packet) *((uint*)(Pack + 6)) = value; }
            }
            public uint UID
            {
                get { return KhaledMohamed.BitConverter.ToUInt32(Packet, 10); }
                set { fixed (byte* Pack = Packet) *((uint*)(Pack + 10)) = value; }
            }
            public uint dwParam3
            {
                get { return KhaledMohamed.BitConverter.ToUInt32(Packet, 14); }
                set { fixed (byte* Pack = Packet) *((uint*)(Pack + 14)) = value; }
            }
            public byte[] ToArray()
            {
                fixed (void* Pack = Packet)
                    return Packet;
            }
            public void Deserialize(byte[] buffer)
            {
                Packet = buffer;
            }
        }
        public static Counter UnionCounter = new Counter(0);
        public enum Actions : ushort
        {
            LeagueInfo = 0,
            LeagueSynList = 1,
            LeagueGuildMemList = 2,
            LeagueMemList = 3,
            LeagueAllegianceList = 4,
            KingdomIcon = 5,
            ChangeNameGui = 6,
            CreateLeague = 7,
            JoinLeagueOthers = 8,
            QuitLeague = 9,
            ExpelMember = 10,
            GuildJoinLeague = 11,
            GuildQuitLeague = 12,
            ExpelGuild = 13,
            TransferLeader = 14,
            SendLeagueRank = 15,
            SendAllLeagueRank = 16,
            KingdomTitleGui = 17,
            CreateKingdomTitle = 18,
            Declarationmsg = 20,
            LeaguePalaceGuardsList = 23,
            AppointPalaceGuard = 24,
            RemovePalaceGuard = 25,
            ReSignPalaceGuard = 26,
            Coreofficals = 27,
            AppointCoreOffical = 28,
            RemoveCoreOffical = 29,
            ReSignCoreOffical = 30,
            Officals = 34,
            SendLeagueOrderStatu = 37,
            SaveLeagueOrderStatu = 38,
            Stipend = 39,
            LeagueConcubinesList = 40,
            AppointLeagueConcubines = 41,
            RemoveHarem = 44,
            AppointCore = 47,
            AppointGuard = 48,
            AppointHarem = 49,
            Bulletionmsg = 66,
        }
        public static void Prosses(byte[] packet, GameState client)
        {
            Union.MsgLeagueOpt LeagueOpt = new Union.MsgLeagueOpt(false);
            LeagueOpt.Deserialize(packet);
            switch (LeagueOpt.Action)
            {
                case Union.Actions.ChangeNameGui:
                    {
                        if (client.Union != null)
                        {
                            if (client.Union.IsLeader(client.Entity.UID))
                            {
                                string NewName = Encoding.Default.GetString(packet, 20, packet[19]);
                                client.Union.Name = NewName;
                                client.Send(client.Union.SendOverheadLeagueInfo(client));
                                foreach (var Entity in Kernel.GamePool.Values)
                                {
                                    if (Entity.Union != null)
                                    {
                                        if (Entity.Union.ID == client.UnionID)
                                            client.Send(client.Union.SendOverheadLeagueInfo(Entity));
                                    }
                                }
                            }
                        }
                        break;
                    }
                case Actions.RemovePalaceGuard:
                    {
                        if (client.Union != null)
                        {
                            if (client.Union.IsLeader(client.Entity.UID))
                            {
                                var C = GameState.GetClientFromID(LeagueOpt.UID);
                                if (C != null)
                                {
                                    client.Union.RemoveGuards(C);
                                    client.Send(client.Union.ShowLeaguePalaceGuardsList(1));
                                }
                                else
                                {
                                    client.Union.RemoveOffGuards(LeagueOpt.UID);
                                    client.Send(client.Union.ShowLeaguePalaceGuardsList(1));
                                }
                            }
                        }
                        break;
                    }
                case Actions.ReSignPalaceGuard:
                    {
                        if (client.Union != null)
                        {
                            client.Union.RemoveGuards(client);
                            client.Send(client.Union.ShowLeaguePalaceGuardsList(1));
                        }
                        break;
                    }
                case Actions.AppointGuard:
                    {
                        if (client.Union != null)
                        {
                            if (client.Union.IsLeader(client.Entity.UID))
                            {
                                string name = Encoding.Default.GetString(packet, 20, packet[19]);
                                client.Union.AddGuards(client, name);
                            }
                        }
                        break;
                    }
                case Actions.AppointPalaceGuard:
                    {
                        if (client.Union != null)
                        {
                            if (client.Union.IsLeader(client.Entity.UID))
                            {
                                string name = Encoding.Default.GetString(packet, 20, packet[19]);
                                client.Union.AddGuards(client, name);
                            }
                        }
                        break;
                    }
                case Actions.LeaguePalaceGuardsList:
                    {
                        if (client.Union != null)
                        {
                            client.Send(client.Union.ShowLeaguePalaceGuardsList((byte)LeagueOpt.dwParam3));
                        }
                        break;
                    }
                case Actions.AppointHarem:
                    {
                        if (client.Union != null)
                        {
                            if (client.Union.IsLeader(client.Entity.UID))
                            {
                                string name = Encoding.Default.GetString(packet, 20, packet[19]);
                                client.Union.AddHarem(client, (ushort)LeagueOpt.dwParam3, name);
                            }
                        }
                        break;
                    }
                case Actions.RemoveHarem:
                    {
                        if (client.Union != null)
                        {
                            if (client.Union.IsLeader(client.Entity.UID))
                            {
                                var C = GameState.GetClientFromID(LeagueOpt.UID);
                                if (C != null)
                                {
                                    client.Union.RemoveHarem(C);
                                    client.Send(client.Union.ShowLeagueConcubinesList());
                                }
                                else
                                {
                                    client.Union.RemoveOffHarem(LeagueOpt.UID);
                                    client.Send(client.Union.ShowLeagueConcubinesList());
                                }
                            }
                        }
                        break;
                    }
                case Actions.AppointLeagueConcubines:
                    {
                        if (client.Union != null)
                        {
                            if (client.Union.IsLeader(client.Entity.UID))
                            {
                                string name = Encoding.Default.GetString(packet, 20, packet[19]);
                                client.Union.AddHarem(client, (ushort)LeagueOpt.dwParam3, name);
                            }
                        }
                        break;
                    }
                case Actions.Declarationmsg:
                    {
                        if (client.Union != null)
                        {
                            if (client.Union.IsLeader(client.Entity.UID))
                            {
                                string msg = Encoding.Default.GetString(packet, 20, packet[19]);
                                client.Union.Declaration = msg;
                            }
                        }
                        break;
                    }
                case Actions.Bulletionmsg:
                    {
                        if (client.Union != null)
                        {
                            if (client.Union.IsLeader(client.Entity.UID))
                            {
                                string msg = Encoding.Default.GetString(packet, 20, packet[19]);
                                client.Union.Bulletin = msg;
                            }
                        }
                        break;
                    }
                case Actions.CreateKingdomTitle:
                    {
                        if (client.Union != null && client.Union.IsLeader(client.Entity.UID))
                        {
                            string name = Encoding.Default.GetString(packet, 20, packet[19]);
                            if (name.Length <= 5)
                                client.Union.Title = name;
                        }
                        break;
                    }
                case Actions.CreateLeague:
                    {
                        if (client.Union == null && client.Guild != null && client.Entity.GuildRank == 1000)
                        {
                            string name = Encoding.Default.GetString(packet, 20, packet[19]);
                            var Cheak = Kernel.Unions.Values.Where(m => m.Name == name).FirstOrDefault();
                            if (Cheak == null)
                            {
                                client.Union = new UnionClass(client, name);
                            }
                            else client.Entity.SendSysMesage("There's a Union With Same Name Please Choose Another Name");
                        }
                        break;
                    }
                case Actions.Coreofficals:
                    {
                        if (client.Union != null)
                        {
                            client.Send(client.Union.ShowLeagueImperialCourtList());
                        }
                        break;
                    }
                case Actions.AppointCoreOffical:
                    {
                        if (client.Union != null)
                        {
                            if (client.Union.IsLeader(client.Entity.UID))
                            {
                                string name = Encoding.Default.GetString(packet, 20, packet[19]);
                                client.Union.AddCoreoffical(client, (ushort)LeagueOpt.dwParam3, name);
                            }
                        }
                        break;
                    }
                case Actions.RemoveCoreOffical:
                    {
                        if (client.Union != null)
                        {
                            if (client.Union.IsLeader(client.Entity.UID))
                            {
                                var C = GameState.GetClientFromID(LeagueOpt.UID);
                                if (C != null)
                                {
                                    client.Union.RemoveCoreoffical(C);
                                    client.Send(client.Union.ShowLeagueImperialCourtList());
                                }
                                else
                                {
                                    client.Union.RemoveOffCoreoffical(LeagueOpt.UID);
                                    client.Send(client.Union.ShowLeagueImperialCourtList());
                                }
                            }
                        }
                        break;
                    }
                case Actions.ReSignCoreOffical:
                    {
                        if (client.Union != null)
                        {
                            client.Union.RemoveCoreoffical(client);
                            client.Send(client.Union.ShowLeagueImperialCourtList());
                        }
                        break;
                    }
                case Actions.Officals:
                    {
                        if (client.Union != null)
                        {
                            client.Send(client.Union.ShowLeagueImperialCourt());
                        }
                        break;
                    }
                case Actions.AppointCore:
                    {
                        if (client.Union != null)
                        {
                            if (client.Union.IsLeader(client.Entity.UID))
                            {
                                string name = Encoding.Default.GetString(packet, 20, packet[19]);
                                client.Union.AddCoreoffical(client, (ushort)LeagueOpt.dwParam3, name);
                            }
                        }
                        break;
                    }
                case Actions.LeagueConcubinesList:
                    {
                        client.Send(client.Union.ShowLeagueConcubinesList());
                        break;
                    }
                case Actions.LeagueInfo:
                    {
                        if (client.Union != null)
                        {
                            client.Send(client.Union.SendLeagueInfo());
                        }
                        break;
                    }
                case Actions.LeagueSynList:
                    {
                        if (client.Union != null)
                        {
                            client.Send(client.Union.SendLeagueSynList((byte)LeagueOpt.dwParam3));
                        }
                        break;
                    }
                case Actions.LeagueGuildMemList:
                    {
                        if (client.Union != null)
                        {
                            client.Send(client.Union.ShowLeagueGuildMemList((ushort)LeagueOpt.dwParam2, (ushort)LeagueOpt.dwParam3));
                        }
                        break;
                    }
                case Actions.LeagueMemList:
                    {
                        if (client.Union != null)
                        {
                            client.Send(client.Union.ShowLeagueMemList((ushort)LeagueOpt.dwParam2, (ushort)LeagueOpt.dwParam3));
                        }
                        break;
                    }
                case Actions.LeagueAllegianceList:
                    {
                        if (client.Union == null)
                        {
                            client.Send(UnionClass.SendLeagueAllegianceList((byte)LeagueOpt.dwParam3));
                        }
                        break;
                    }
                case Actions.GuildJoinLeague:
                    {
                        if (client.Union == null && client.Guild != null && client.Entity.GuildRank == 1000)
                        {
                            var Union1 = Kernel.Unions[LeagueOpt.dwParam3];
                            Union1.AddGuild(client);
                        }
                        break;
                    }
                case Actions.GuildQuitLeague:
                    {
                        if (client.Union != null && client.Guild != null && client.Entity.GuildRank == 1000)
                        {
                            client.Union.RemoveGuild(client.Guild.ID);
                        }
                        break;
                    }
                case Actions.JoinLeagueOthers:
                    {
                        if (client.Union == null && client.Guild == null)
                        {
                            var Union2 = Kernel.Unions[LeagueOpt.dwParam3];
                            Union2.AddMember(client);
                        }
                        break;
                    }
                case Actions.QuitLeague:
                    {
                        if (client.Union != null)
                        {
                            var Union3 = client.Union;
                            Union3.RemoveMember(client);
                        }
                        break;
                    }
                case Actions.ExpelMember:
                    {
                        if (client.Union != null)
                        {
                            if (client.Union.IsLeader(client.Entity.UID))
                            {
                                var C = GameState.GetClientFromID(LeagueOpt.dwParam3);
                                if (C != null)
                                {
                                    client.Union.RemoveMember(C);
                                }
                                else
                                {
                                    client.Union.RemoveOffMember(LeagueOpt.dwParam3);
                                }
                            }
                        }
                        break;
                    }
                case Actions.ExpelGuild:
                    {
                        if (client.Union != null)
                        {
                            if (client.Union.IsLeader(client.Entity.UID))
                            {
                                client.Union.RemoveGuild(LeagueOpt.dwParam2);
                            }
                        }
                        break;
                    }
                case Actions.TransferLeader:
                    {
                        if (client.Union != null)
                        {
                            if (client.Union.IsLeader(client.Entity.UID))
                            {
                                var C = GameState.GetClientFromID(LeagueOpt.UID);
                                if (C != null)
                                {
                                    if (C.Union != null)
                                    {
                                        if (C.Union.ID == client.Union.ID)
                                        {
                                            client.Union.RemoveCoreoffical(C);
                                            client.Union.RemoveHarem(C);
                                            client.Union.RemoveGuards(C);
                                            client.Union.LeaderName = C.Entity.Name;
                                            client.Union.LeaderUID = C.Entity.UID;
                                            UnionTable.UpdateLeader(client.Union);
                                            C.Offical = 1;
                                            client.Offical = 0;
                                            C.Send(C.Union.SendOverheadLeagueInfo(C));
                                            client.Send(client.Union.SendOverheadLeagueInfo(client));
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    }
            }
        }
        [ProtoContract]
        public class OverheadLeagueInfo
        {
            [ProtoMember(1, IsRequired = true)]
            public uint Type;
            [ProtoMember(2, IsRequired = true)]
            public uint UID;
            [ProtoMember(3, IsRequired = true)]
            public uint UnionID;
            [ProtoMember(4, IsRequired = true)]
            public uint EntityRank;
            [ProtoMember(5, IsRequired = true)]
            public uint UnionRank;
            [ProtoMember(6, IsRequired = true)]
            public uint ServerID;
            [ProtoMember(7, IsRequired = true)]
            public string Name;
        }
        [ProtoContract]
        public class MsgImperialHaremStartPacket
        {
            [ProtoMember(1, IsRequired = true)]
            public uint count;
            [ProtoMember(2, IsRequired = true)]
            public List<MsgImperialHarem> Accounts { get; set; }
        }
        [ProtoContract]
        public class MsgImperialHarem
        {
            [ProtoMember(1, IsRequired = true)]
            public uint UID;
            [ProtoMember(2, IsRequired = true)]
            public uint PositionRank;
            [ProtoMember(3, IsRequired = true)]
            public string Name;
            [ProtoMember(4, IsRequired = true)]
            public uint Class;
            [ProtoMember(5, IsRequired = true)]
            public uint Level;
            [ProtoMember(6, IsRequired = true)]
            public uint BattlePower;
            [ProtoMember(7, IsRequired = true)]
            public uint Exploits;
            [ProtoMember(8, IsRequired = true)]
            public uint Nobility;
            [ProtoMember(9, IsRequired = true)]
            public uint Online_Offline;
            [ProtoMember(10, IsRequired = true)]
            public uint Mesh;
        }
    }
}
