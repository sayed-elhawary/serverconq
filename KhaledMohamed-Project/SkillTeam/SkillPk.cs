using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.Concurrent;
using KhaledMohamed.Network.GamePackets;
using System.IO;
using KhaledMohamed.Database;
using KhaledMohamed.MaTrix;

namespace KhaledMohamed.Game.Features.Tournaments
{
    public class SkillPkStatus
    {
        public static int EventTime = 21;
        public void GetSkillPkReward(Client.GameState client, byte Rank)
        {
            uint ITEM_ID = 0;
            switch (Rank)
            {
                case 0:
                    ITEM_ID = (uint)(0 + GetTeamGroup(client.Entity.Level));
                    break;
                case 1:
                    ITEM_ID = (uint)(720798 + GetTeamGroup(client.Entity.Level));
                    break;
                case 2:
                    ITEM_ID = (uint)(720802 + GetTeamGroup(client.Entity.Level));
                    break;
                default:
                    ITEM_ID = (uint)(720806 + GetTeamGroup(client.Entity.Level));
                    break;

            }
            client.Inventory.Add(ITEM_ID, 0, 1);
        }

        public static byte[] BlockOpenArena = new byte[] { 20, 0, 86, 4, 255, 87, 14, 0, 160, 187, 13, 0, 103, 0, 21, 64, 204, 17, 0, 0, 84, 81, 83, 101, 114, 118, 101, 114 };

        public byte GetTeamGroup(byte level)
        {
            if (level >= 130)
                return 3;
            if (level >= 120)
                return 3;
            if (level >= 100)
                return 1;
            else
                return 0;
        }

        public enum top_typ
        {
            Elite_PK_Champion__Low_ = 12,
            Elite_PK_2nd_Place_Low_ = 13,
            Elite_PK_3rd_Place_Low_ = 14,
            Elite_PK_Top_8__Low_ = 15,

            Elite_PK_Champion_High_ = 16,
            Elite_PK_2nd_Place_High_ = 17,
            Elite_PK_3rd_Place__High_ = 18,
            Elite_PK_Top_8_High_ = 19
        }
        public class States
        {
            public const byte
                GUI_Top8Ranking = 0,
                GUI_Knockout = 3,
                GUI_Top8Qualifier = 4,
                GUI_Top4Qualifier = 5,
                GUI_Top2Qualifier = 6,
                GUI_Top3 = 7,
                GUI_Top1 = 8,
                GUI_ReconstructTop = 9;

            public const byte
                T_Organize = 0,
                T_CreateMatches = 1,
                T_Wait = 2,
                T_Fights = 3,
                T_Finished = 4,

                T_ReOrganize = 5;
        }

    }
    public class SkillPk : SkillPkStatus
    {
        public enum GamePackets : ushort
        {
            SkillEliteSetTeamName = 2260,
            SkillElitePkTop = 2253,
            SkillElitePkBrackets = 2252,
            SkillElitePKMatchStats = 2251,
            SkillElitePKMatchUI = 2250,
            TeamEliteSetTeamName = 2240,
            SkillPkTop = 2233,
            SkillPkBrackets = 2232,
            SkillPkMatchStats = 2231,
            SkillPkMatchUI = 2230,
        }
        public class SkillTournament
        {
            public static uint WaitingAreaID = 2068;
            public static SkillPk[] Tournaments;
            public static bool Opened = false;
            public static void Create()
            {
                try
                {
                    Tournaments = new SkillPk[4];
                    for (byte x = 0; x < Tournaments.Length; x++)
                        Tournaments[x] = new SkillPk(x);

                    //   LoadTop(Tournaments, "SkillPkTop8");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                }

            }
            public static void Save()
            {
                // SaveTop(Tournaments, "SkillPkTop8");
            }
            public static bool GetReward(Client.GameState client, out byte rank, out byte elitestage)
            {
                if (Tournaments != null)

                    for (byte x = 0; x < Tournaments.Length; x++)
                    {
                        if (Tournaments[x] != null)
                        {
                            if (Tournaments[x].Top8 != null)
                            {
                                for (byte i = 0; i < Tournaments[x].Top8.Length; i++)
                                {
                                    if (Tournaments[x].Top8[i] != null)
                                    {
                                        if (Tournaments[x].Top8[i].LeaderUID == client.Entity.UID)
                                        {

                                            if (Tournaments[x].Top8[i].RceiveReward == 0)
                                            {
                                                rank = (byte)(i + 1);
                                                elitestage = x;
                                                Tournaments[x].Top8[i].RceiveReward = 1;
                                                return true;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                rank = 0;
                elitestage = 0;
                return false;
            }
            public static void Open()
            {
                if (!Opened)
                {
                    Opened = true;
                    for (byte x = 0; x < Tournaments.Length; x++)
                    {
                        Tournaments[x].SubscribeTimer(1);
                        Tournaments[x].AllowJoin = true;
                    }
                    Kernel.SendWorldMessage(new Message("The Skill Team PK Tournament will start at 22:00. Prepare Yourself And Sign Up For It As a Team.", System.Drawing.Color.White, Message.BroadcastMessage), Program.Values);
                    foreach (var client in Program.Values)
                    {
                        client.ClaimedSkillTeam = 0;
                        client.MessageBox("The Skill Team PK Tournament began Would you like to join?",
                        p => { p.Entity.Teleport(1002, 308, 148); }, null, 60);
                    }

                }
            }
            public static bool Join(Client.GameState client, byte Grope)
            {
                if (client.Team == null)
                    return false;

                if (Grope <= 3)
                {
                    client.Team.SetSkillFighterStats(true);
                    return Tournaments[Grope].SignUp(client);
                }
                return false;
            }
        }
        private void SaveTop8(string epk)
        {
            try
            {
                int len = Top8.Count(p => p.LeaderUID != 0);
                var stream = new MemoryStream();
                var writer = new BinaryWriter(stream);
                writer.Write(len);
                for (int i = 0; i < len; i++)
                {
                    writer.Write(Top8[i].LeaderUID);
                    writer.Write(Top8[i].Name);
                    writer.Write(Top8[i].LeaderMesh);
                    writer.Write(Top8[i].Rank);
                    writer.Write(Top8[i].Title);
                    writer.Write(Top8[i].RceiveReward);
                }

                string SQL = "UPDATE `matrixvariable` SET data=@data where ID = '" + epk + "' ;";
                byte[] rawData = stream.ToArray();
                using (var conn = DataHolder.MySqlConnection)
                {
                    conn.Open();
                    using (var cmd = new MySql.Data.MySqlClient.MySqlCommand())
                    {
                        cmd.Connection = conn;
                        cmd.CommandText = SQL;
                        cmd.Parameters.AddWithValue("@data", rawData);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
        private void LoadTop8(string epk)
        {
            try
            {
                Top8 = new FighterStats[8];
                using (var cmd = new MySqlCommand(MySqlCommandType.SELECT))
                {
                    cmd.Select("matrixvariable").Where("ID", epk);
                    using (MySqlReader rdr = new MySqlReader(cmd))
                    {
                        if (rdr.Read())
                        {
                            byte[] data = rdr.ReadBlob("data");
                            if (data.Length > 0)
                            {
                                using (var stream = new MemoryStream(data))
                                using (var reader = new BinaryReader(stream))
                                {
                                    int len = reader.ReadInt32();
                                    for (int i = 0; i < len; i++)
                                    {
                                        Top8[i] = new FighterStats(reader.ReadUInt32(), reader.ReadString(), reader.ReadUInt32(), null);
                                        Top8[i].Rank = reader.ReadByte();
                                        Top8[i].Title = reader.ReadByte();
                                        Top8[i].RceiveReward = reader.ReadByte();
                                    }
                                }
                            }
                        }
                        else
                        {
                            using (var command = new MySqlCommand(MySqlCommandType.INSERT))
                            {
                                command.Insert("matrixvariable").Insert("ID", epk);
                                command.Execute();
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {

                Console.WriteLine(e);
            }
        }
        public class FighterStats
        {
            public enum StatusFlag : int
            {
                None = 0,
                Fighting = 2,
                Lost = 4,
                Qualified = 3,
                Waiting = 1,
            }

            public Game.ConquerStructures.Team Team;

            public string Name;
            public uint LeaderUID;
            public uint LeaderMesh;

            public bool OnNextMatch = false;
            public uint Cheers;
            public uint Points;
            public StatusFlag Flag;
            public bool Teleported;

            public byte RceiveReward;
            public byte Title;
            public byte Rank;

            public bool Waiting { get { return Flag == StatusFlag.Waiting; } }
            public bool NoFlag { get { return Flag == StatusFlag.None; } }
            public bool Fighting { get { return Flag == StatusFlag.Fighting; } }
            public bool Winner { get { return Flag == StatusFlag.Qualified; } }
            public bool Lost { get { return Flag == StatusFlag.Lost; } }


            public FighterStats(uint id, string name, uint mesh, Game.ConquerStructures.Team temate)
            {
                LeaderUID = id;
                Name = name;
                LeaderMesh = mesh;
                Team = temate;
            }
            public void Reset(bool noflag = false)
            {
                Points = 0;
                Cheers = 0;
                if (!noflag)
                {
                    if (!Lost)
                        Flag = StatusFlag.Waiting;
                }
            }
            public FighterStats Clone()
            {
                FighterStats stats = new FighterStats(LeaderUID, Name, LeaderMesh, Team);
                stats.Points = this.Points;
                stats.Flag = this.Flag;

                return stats;
            }
            public override string ToString()
            {
                if (Name.Contains('^'))
                    Name.Replace("^", "");
                if (Name.Contains('#'))
                    Name.Replace('#', ' ');
                StringBuilder build = new StringBuilder();
                build.Append(LeaderUID + "#" + Name + "#" + LeaderMesh + "#" + Rank + "#" + Title + "#" + RceiveReward + "");
                return build.ToString();
            }
            public void Load(string Line)
            {
                string[] data = Line.Split('#');
                LeaderUID = uint.Parse(data[0]);
                Name = data[1];
                LeaderMesh = uint.Parse(data[2]);
                Rank = byte.Parse(data[3]);
                Title = byte.Parse(data[4]);
                RceiveReward = byte.Parse(data[5]);
            }
        }

        public class Match
        {
            public enum StatusFlag : int
            {
                SwitchOut = 0,
                Watchable = 1,
                Waiting = 3,
                OK = 2,
            }
            public IEnumerable<Client.GameState> Players
            {
                get
                {

                    foreach (var team in MatchStats)
                        foreach (var player in team.Team.Players)
                            yield return player;
                }
            }
            public List<uint> Cheerers = new List<uint>();
            public FighterStats[] MatchStats;
            public bool OnGoing { get { return Flag == StatusFlag.Watchable; } }
            public int GroupID { get { return (int)ID / 100000 - 1; } }

            public uint TimeLeft
            {
                get
                {
                    int val = 0;
                    if (MatchStats.Length == 1)
                        val = 0;
                    else
                        val = (int)((ImportTime.AddMinutes(10).TotalMilliseconds - Time32.Now.TotalMilliseconds) / 1000);
                    if (val < 0)
                        val = 0;
                    return (uint)val;
                }
            }
            public void Send(Client.GameState client, int gui_state)
            {
                SkillPkBrackets brackets = new SkillPkBrackets(1);
                brackets.Group = (ushort)GroupID;
                brackets.GUIType = (ushort)gui_state;
                brackets.TotalMatchesOnRoom = brackets.MatchCount = 1;
                brackets.Type = ElitePKBrackets.StaticUpdate;
                brackets.Append(this);
                client.Send(brackets);
            }
            public void Commit()
            {
                var matchStats = new FighterStats[MatchStats.Length];
                for (int i = 0; i < matchStats.Length; i++)
                {
                    matchStats[i] = MatchStats[i].Clone();
                }
                MatchStats = matchStats;
            }
            public ConcurrentDictionary<uint, Client.GameState> Watchers;
            public FighterStats Return(Func<FighterStats, bool> fn)
            {
                try
                {
                    foreach (var stat in MatchStats)
                    {
                        if (stat != null)
                        {
                            if (fn(stat))
                            {
                                return SkillTournament.Tournaments[GroupID].Teams[stat.Team.UID].SkillFighterStats;
                            }
                        }
                    }
                    MatchStats[0].Flag = FighterStats.StatusFlag.Qualified;
                    return MatchStats[0];
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
                return null;
            }
            public uint ID;
            public StatusFlag Flag;
            public bool Inside;
            public bool Done;
            public bool Exported;

            public bool Completed;
            public ushort Index;

            public Time32 ImportTime;
            public Map Map;
            private Time32 DoneStamp;

            private int Imports;

            public void CheckAlive(Game.ConquerStructures.Team team)
            {
                if (!Inside)
                    return;
                bool dead = true;
                foreach (var players in team.Teammates)
                {
                    if (players.Entity.MapID == Map.ID)
                    {
                        if (players.Entity.Hitpoints > 0)
                            dead = false;
                    }
                }
                if (dead)
                    End(team);
            }
            public void CheckForEnd()
            {
                if (Done) return;
                foreach (var team in MatchStats)
                {
                    if (Inside)
                    {
                        CheckAlive(team.Team);
                    }
                }
            }
            public void AliveMatch()
            {

                if (Flag != StatusFlag.OK)
                {
                    if (Inside && !Done)
                    {
                        foreach (var dismised in MatchStats)
                        {
                            if (Flag != StatusFlag.OK)
                            {
                                if (MatchStats.Length == 2)
                                {
                                    if (MatchStats[0].Winner)
                                        return;
                                    if (MatchStats[1].Winner)
                                        return;
                                }
                                if (!dismised.Team.OnPopulates)
                                {
                                    if (dismised.Waiting)
                                    {
                                        dismised.Flag = FighterStats.StatusFlag.Lost;
                                        dismised.Team.SkillFighterStats.Flag = FighterStats.StatusFlag.Lost;
                                    }
                                    if (!dismised.Lost)
                                    {
                                        Console.WriteLine("team " + dismised.Team.SkillFighterStats.Name + " has lost");
                                        this.End(dismised.Team);
                                    }
                                }
                                else
                                {
                                    CheckAlive(dismised.Team);
                                }
                            }
                        }
                    }
                }
            }
            public static SafeConcurrentDictionary<uint, Match> ThreadMatch = new SafeConcurrentDictionary<uint, Match>();
            public static void AddMatch(Game.ConquerStructures.Team team)
            {
                if (ThreadMatch.ContainsKey(team.UID))
                    ThreadMatch.Remove(team.UID);
                ThreadMatch.Add(team.UID, team.SkillMatch);
            }
            public Match(params FighterStats[] teamates)
            {
                try
                {
                    Map = Kernel.Maps[700].MakeDynamicMap();
                    if (teamates.Length == 1)
                    {
                        Flag = StatusFlag.OK;
                        MatchStats = new FighterStats[1];
                        MatchStats[0] = teamates[0].Team.SkillFighterStats;
                        MatchStats[0].Team.SkillMatch = this;
                        Match.AddMatch(MatchStats[0].Team);
                        MatchStats[0].Points = 0;
                        MatchStats[0].Cheers = 0;
                        MatchStats[0].Flag = FighterStats.StatusFlag.Qualified;
                        Flag = StatusFlag.OK;
                        Exported = true;
                    }
                    else
                    {
                        Watchers = new ConcurrentDictionary<uint, Client.GameState>();
                        MatchStats = new FighterStats[teamates.Length];
                        for (int i = 0; i < teamates.Length; i++)
                        {
                            MatchStats[i] = teamates[i].Team.SkillFighterStats;
                            MatchStats[i].Team.SkillMatch = this;
                            Match.AddMatch(MatchStats[i].Team);
                            MatchStats[i].Flag = FighterStats.StatusFlag.Waiting;
                            MatchStats[i].Points = 0;
                            MatchStats[i].Cheers = 0;
                            MatchStats[i].Teleported = false;
                        }
                        if (MatchStats.Length == 3)
                            MatchStats[0].Flag = FighterStats.StatusFlag.None;

                        Imports = 0;
                        Flag = StatusFlag.Waiting;
                    }
                }
                catch (Exception e) { Console.WriteLine(e.ToString()); }
            }

            public void Import(StatusFlag flag = StatusFlag.Watchable)
            {
                try
                {

                    Imports++;
                    Exported = Done = false;
                    Inside = true;
                    Flag = StatusFlag.Watchable;
                    ImportTime = Time32.Now;
                    if (MatchStats.Length > 1)
                    {
                        Game.ConquerStructures.Team team1 = null, team2 = null;
                        for (int i = 0; i < MatchStats.Length; i++)
                            if (!MatchStats[i].NoFlag && !MatchStats[i].Lost)
                                if (team1 == null)
                                    team1 = MatchStats[i].Team;
                                else
                                    team2 = MatchStats[i].Team;
                        if (!team1.CanFightSkillPK)
                        {
                            Exported = Done = true;
                            Flag = StatusFlag.OK;
                            if (MatchStats.Length == 3)
                                Flag = StatusFlag.SwitchOut;
                            Completed = true;
                            var statsArray = team2.Teammates;
                            team1.SkillFighterStats.Flag = FighterStats.StatusFlag.Lost;
                            team2.SkillFighterStats.Flag = FighterStats.StatusFlag.Qualified;
                            return;
                        }
                        if (!team2.CanFightSkillPK)
                        {
                            Exported = Done = true;
                            Flag = StatusFlag.OK;
                            if (MatchStats.Length == 3)
                                Flag = StatusFlag.SwitchOut;
                            Completed = true;
                            var statsArray = team2.Teammates;
                            team2.SkillFighterStats.Flag = FighterStats.StatusFlag.Lost;
                            team1.SkillFighterStats.Flag = FighterStats.StatusFlag.Qualified;
                            return;
                        }
                        team1.SkillFighterStats.Flag = FighterStats.StatusFlag.Fighting;
                        team2.SkillFighterStats.Flag = FighterStats.StatusFlag.Fighting;
                        importPlayer(team1, team2);
                        importPlayer(team2, team1);
                        team1.SkillMatch = this;
                        team2.SkillMatch = this;
                        Match.AddMatch(team1);
                        Match.AddMatch(team2);
                        team1.Lider.Match = this;
                        team2.Lider.Match = this;
                        Network.GamePackets.SkillPkBrackets brackets = new Network.GamePackets.SkillPkBrackets(1);
                        {
                            brackets.Group = (ushort)GroupID;
                            brackets.GUIType = (ushort)SkillTournament.Tournaments[GroupID].State;
                            brackets.TotalMatchesOnRoom = brackets.MatchCount = 1;
                            brackets.Type = Network.GamePackets.SkillPkBrackets.StaticUpdate;
                            brackets.Append(this);
                            Kernel.SendWorldMessage(brackets.ToArray());
                        }
                        MapStatus status = new MapStatus();
                        status.BaseID = 700;
                        status.ID = Map.ID;
                        status.Statu = 19568946643047;
                        SendMapPacket(status.ToArray());
                    }
                    else
                    {
                        Done = true;
                        Flag = StatusFlag.OK;
                        Exported = true;
                        Completed = true;
                        MatchStats[0].Flag = FighterStats.StatusFlag.Qualified;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
            public void SendMapPacket(byte[] buffer)
            {
                foreach (var player in Players)
                    if (player.Entity.MapID == Map.ID)
                        player.Send(buffer);
            }
            private void importPlayer(Game.ConquerStructures.Team teamone, Game.ConquerStructures.Team opponent)
            {
                if (MatchStats.Length > 1)
                {
                    teamone.SkillFighterStats.Teleported = true;
                    opponent.SkillFighterStats.Teleported = true;
                    //   ushort x = 0; ushort y = 0;
                    foreach (var player in teamone.Players)
                    {
                        if (player.Entity.MapID != SkillPk.SkillTournament.Tournaments[GroupID].WaitingArea.ID)
                            continue;
                        if (player.Entity.ContainsFlag(Network.GamePackets.Update.Flags.Ride))
                        {
                            player.Entity.RemoveFlag(Network.GamePackets.Update.Flags.Ride);
                        }
                        player.LoadItemStats();
                        var coords = Map.RandomCoordinates();
                        player.Entity.Teleport(Map.BaseID, Map.ID, coords.Item1, coords.Item2);
                        player.Entity.BringToLife();
                        player.Entity.SkillWatchingMatch = null;
                        if (player.Guild != null)
                            player.Entity.GuildBattlePower = player.Guild.GetSharedBattlepower(player.AsMember.Rank);
                        Network.GamePackets.SkillPkMatchUI ui = new Network.GamePackets.SkillPkMatchUI();
                        {
                            ui.Append(opponent);
                            ui.TimeLeft = TimeLeft;
                            ui.Type = Network.GamePackets.SkillPkMatchUI.BeginMatch;
                            player.Send(ui.ToArray());
                        }
                        player.Send(BlockOpenArena);
                        player.Send(CreateUpdate().ToArray());
                        player.CantAttack = Time32.Now.AddSeconds(11);
                        player.Entity.PrevPKMode = player.Entity.PKMode;
                        player.Entity.PKMode = Enums.PKMode.Team;
                        Network.GamePackets.Data dat = new Network.GamePackets.Data(true);
                        {
                            dat.UID = player.Entity.UID;
                            dat.ID = Network.GamePackets.Data.ChangePKMode;
                            dat.dwParam = (uint)player.Entity.PKMode;
                            player.Send(dat.ToArray());
                        }
                    }
                }
                else
                {
                    MatchStats[0].Flag = FighterStats.StatusFlag.Qualified;
                    Done = true;
                    Flag = StatusFlag.OK;
                    Exported = true;
                    Completed = true;
                }
            }
            public void End(Game.ConquerStructures.Team team)
            {
                try
                {

                    if (MatchStats.Length == 1)
                    {
                        MatchStats[0].Flag = FighterStats.StatusFlag.Qualified;
                        Flag = StatusFlag.OK;
                        return;
                    }
                    if (Done) return;
                    Done = true;
                    DoneStamp = Time32.Now;
                    Flag = StatusFlag.OK;
                    team.SkillFighterStats.Flag = FighterStats.StatusFlag.Lost;
                    Network.GamePackets.SkillPkMatchUI ui = new Network.GamePackets.SkillPkMatchUI();
                    {
                        ui.Type = Network.GamePackets.SkillPkMatchUI.Effect;
                        ui.dwParam = Network.GamePackets.SkillPkMatchUI.Effect_Lose;
                        team.SendMesageTeam(ui.ToArray(), 0);
                        var team_win = targetOfWin(team);
                        if (team_win != null)
                        {
                            ui.Append(team_win.Team);
                            ui.dwParam = Network.GamePackets.SkillPkMatchUI.Effect_Win;

                            foreach (var target in team_win.Team.Players)
                            {
                                target.Send(ui.ToArray());
                                ui.Type = Network.GamePackets.SkillPkMatchUI.EndMatch;
                                team.SendMesageTeam(ui.ToArray(), 0);
                                target.Send(ui.ToArray());

                                target.Inventory.Add(720981, 0, 1);

                                ui.Type = Network.GamePackets.SkillPkMatchUI.Reward;
                                target.Send(ui.ToArray());

                                if (Imports == 2 || MatchStats.Length != 3 || MatchStats[0] == null)
                                {
                                    team_win.Flag = FighterStats.StatusFlag.Qualified;
                                }
                                else
                                {
                                    var dictionar = MatchStats.Where(p => !p.Lost).ToArray();
                                    if (dictionar.Length == 2)
                                    {
                                        Flag = StatusFlag.SwitchOut;
                                        team_win.Flag = FighterStats.StatusFlag.Waiting;
                                        team_win.OnNextMatch = true;
                                    }
                                    else
                                        team_win.Flag = FighterStats.StatusFlag.Qualified;
                                }
                            }

                        }
                    }
                    Network.GamePackets.SkillPkBrackets brackets = new Network.GamePackets.SkillPkBrackets(1);
                    {
                        brackets.Group = (ushort)GroupID;
                        brackets.GUIType = (ushort)SkillTournament.Tournaments[GroupID].State;
                        brackets.TotalMatchesOnRoom = brackets.MatchCount = 1;
                        brackets.Type = Network.GamePackets.SkillPkBrackets.StaticUpdate;
                        brackets.Append(this);
                        Kernel.SendWorldMessage(brackets.ToArray());
                    }
                    foreach (var clien in Watchers.Values)
                        if (clien.Entity.MapID == Map.ID)
                            LeaveWatch(clien);
                }
                catch (Exception e) { Console.WriteLine(e.ToString()); }
            }
            public void Export()
            {
                try
                {
                    if (Time32.Now > DoneStamp.AddSeconds(3) || TimeLeft == 0)
                    {
                        #region !Done
                        if (!Done)
                        {
                            if (MatchStats.Length == 1)
                            {
                                MatchStats[0].Flag = FighterStats.StatusFlag.Qualified;
                                Flag = StatusFlag.OK;
                                Exported = true;
                                Exported = true;
                                Completed = true;
                                return;
                            }
                            else
                            {
                                var fighters = MatchStats.Where(p => p.Fighting).OrderBy(p => p.Points).ToArray();
                                for (int i = 0; i < fighters.Length; i++)
                                {
                                    var team = fighters[i];
                                    End(team.Team);

                                }
                                //var fighters = MatchStats.Where(p => p.Fighting).ToArray();
                                //if (fighters.Length > 1)
                                //{
                                //    if (fighters[0].Fighting && fighters[1].Fighting)
                                //    {
                                //        if (fighters[0].Points == fighters[1].Points)
                                //            End(fighters.Last(p => p.Team.UID == fighters[0].Team.UID).Team);
                                //        else
                                //        {
                                //            if (fighters[0].Points > fighters[1].Points)
                                //                End(fighters.Last(p => p.Team.UID == fighters[0].Team.UID).Team);
                                //            else
                                //                End(fighters.Last(p => p.Team.UID == fighters[1].Team.UID).Team);
                                //        }
                                //    }
                                //}
                                //else if (fighters.Length == 1)
                                //    End(fighters.First(p => p.Team.UID == fighters[0].Team.UID).Team);
                            }
                        }
                        #endregion
                        foreach (var teams in MatchStats)
                        {
                            if (teams != null)
                            {
                                if (!teams.Waiting && teams.Teleported || teams.OnNextMatch)
                                {
                                    foreach (var player in teams.Team.Players)
                                    {

                                        if (player.Entity.MapID == Map.ID)
                                        {
                                            player.Entity.InSkillPk = false;

                                            var map = SkillTournament.Tournaments[GroupID].WaitingArea;
                                            var coords = map.RandomCoordinates();
                                            Data dat = new Data(true);
                                            dat.UID = player.Entity.UID;
                                            dat.ID = Data.ChangePKMode;
                                            dat.dwParam = (uint)player.Entity.PrevPKMode;
                                            player.Send(dat);
                                            player.Entity.Teleport(map.ID, coords.Item1, coords.Item2);
                                            if (player.Entity.Hitpoints == 0)
                                                player.Entity.BringToLife();
                                            MapStatus status = new MapStatus();
                                            status.BaseID = map.BaseID;
                                            status.ID = map.ID;
                                            status.Statu = 2568946643047;
                                            player.Send(status);
                                        }
                                    }
                                    teams.Teleported = true;
                                }
                            }
                        }

                        Exported = true;
                        Completed = true;
                    }
                }
                catch (Exception e) { Console.WriteLine(e.ToString()); }
            }

            public void SwitchBetween()
            {
                if (Imports == 1 && MatchStats.Length == 3 && MatchStats[0] != null && !MatchStats[0].Lost)
                {
                    MatchStats[0].Flag = FighterStats.StatusFlag.Waiting;
                    if (MatchStats[1].Winner)
                    {
                        MatchStats[1].Teleported = false;
                        MatchStats[1].Flag = FighterStats.StatusFlag.Waiting;

                    }
                    if (MatchStats[2].Winner)
                    {
                        MatchStats[2].Teleported = false;
                        MatchStats[2].Flag = FighterStats.StatusFlag.Waiting;
                    }
                    Completed = false;
                }
            }
            public SkillPk.FighterStats targetOfWin(Game.ConquerStructures.Team team)
            {
                var dictionar = MatchStats.Where(p => p.Fighting).ToArray();
                for (int i = 0; i < dictionar.Length; i++)
                    if (dictionar[i] != null)
                        if (dictionar[i].Team.UID != team.UID)
                            return dictionar[i];
                return null;
            }
            public SkillPkMatchStats CreateUpdate()
            {
                Network.GamePackets.SkillPkMatchStats stats = new Network.GamePackets.SkillPkMatchStats();
                stats.Append(this);
                return stats;
            }
            public void BeginWatch(Client.GameState client)
            {
                if (client.Entity.SkillWatchingMatch != null) return;
                if (Watchers.ContainsKey(client.Entity.UID)) return;
                Watchers.TryAdd(client.Entity.UID, client);
                client.Entity.SkillWatchingMatch = this;
                client.Entity.WatchingArena = 1;
                var coords = Map.RandomCoordinates();
                client.Entity.Teleport(Map.BaseID, Map.ID, coords.Item1, coords.Item2);
                Network.GamePackets.ElitePKWatch watch = new Network.GamePackets.ElitePKWatch(true, MatchStats.Length);
                watch.dwParam = MatchStats.First().Team.UID;
                watch.Type = Network.GamePackets.ElitePKWatch.RequestView;
                watch.dwCheers1 = MatchStats[0].Cheers;
                watch.dwCheers2 = MatchStats[1].Cheers;
                client.Send(watch.ToArray());
                client.Send(CreateUpdate().ToArray());
                UpdateWatchers();
                MapStatus status = new MapStatus();
                status.BaseID = Map.BaseID;
                status.ID = Map.ID;
                status.Statu = 2568946643047;
                client.Send(status);

                client.Entity.PKMode = Enums.PKMode.Capture;
                client.Entity.Send(new Data(true) { UID = client.Entity.UID, ID = Data.ChangePKMode, dwParam = (uint)client.Entity.PKMode });
            }

            public void Update()
            {
                var update = CreateUpdate();
                foreach (var player in Players)
                    if (player != null)
                        if (player.Team.SkillFighterStats.Fighting)
                            player.Send(update.ToArray());
                foreach (var watch in Watchers.Values)
                    if (watch != null)
                        watch.Send(update.ToArray());
            }
            public void UpdateWatchers()
            {
                Network.GamePackets.ElitePKWatch watch = new Network.GamePackets.ElitePKWatch(true, Watchers.Count);
                {
                    watch.ID = ID;
                    watch.Type = Network.GamePackets.ElitePKWatch.Watchers;
                    watch.WatcherCount = (uint)Watchers.Count;
                    watch.dwCheers1 = MatchStats[0].Cheers;
                    watch.dwCheers2 = MatchStats[1].Cheers;
                    foreach (var pClient in Watchers.Values)
                        watch.Append(pClient.Entity.Mesh, pClient.Entity.Name);
                    foreach (var pClient in Watchers.Values)
                        pClient.Send(watch.ToArray());
                    foreach (var pClient in Players)
                        if (pClient != null)
                            pClient.Send(watch.ToArray());
                }
            }
            public void LeaveWatch(Client.GameState client)
            {
                if (Watchers.TryRemove(client.Entity.UID, out client))
                {
                    if (!Done)
                        UpdateWatchers();
                    client.Entity.SkillWatchingMatch = null;
                    Network.GamePackets.ElitePKWatch watch = new Network.GamePackets.ElitePKWatch(true);
                    {
                        watch.ID = ID;
                        watch.Type = Network.GamePackets.ElitePKWatch.Leave;
                        client.Send(watch.ToArray());
                    }
                    if (Program.EventsMap.Contains(client.Entity.PreviousMapID))
                        client.Entity.Teleport(1002, 300, 278);
                    else
                        client.Entity.PreviousTeleport();
                }
            }

            public void Cheer(Client.GameState client, uint fighter)
            {
                if (!this.Cheerers.Contains(client.Entity.UID))
                {
                    Cheerers.Add(client.Entity.UID);
                    ElitePKWatch watch = new ElitePKWatch(true, MatchStats.Length);
                    watch.ID = ID;
                    watch.Type = ElitePKWatch.Fighters;
                    watch.dwCheers1 = MatchStats[0].Cheers;
                    watch.dwCheers2 = MatchStats[1].Cheers;
                    if (MatchStats[0].LeaderUID == fighter)
                    {
                        watch.Append(0, MatchStats[0].Name);
                        MatchStats[0].Cheers += 1;
                    }
                    else if (MatchStats[1].LeaderUID == fighter)
                    {
                        watch.Append(0, MatchStats[1].Name);
                        MatchStats[1].Cheers += 1;
                    }
                    watch.Append(client.Entity.Name);
                    foreach (var watchers in Watchers.Values)
                        watchers.Send(watch);
                    foreach (var fighters in Players)
                        fighters.Send(watch);
                    UpdateWatchers();
                    SendGlobal(CreateUpdate().ToArray());
                }
            }
            public void SendGlobal(byte[] buffer)
            {
                foreach (var pClient in Watchers.Values)
                    if (pClient != null)
                        pClient.Send(buffer);
                foreach (var pClient in Players)
                    if (pClient != null)
                        pClient.Send(buffer);
            }
        }
        public FighterStats[] Top8 = new FighterStats[0];

        public ConcurrentDictionary<uint, Game.ConquerStructures.Team> Teams;
        public ConcurrentDictionary<uint, Match> Matches;
        public Match[] MatchArray;
        private Match[] Top4MatchArray;
        public Match[] ExtendedMatchArray;
        public Match FinalMatch;
        private Counter MatchCounter;
        private ushort MatchIndex;

        public bool Alive = false;
        public DateTime ConstructTop8 = new DateTime();
        public Map WaitingArea;
        public int State;
        private int pState = States.T_Organize;
        public int GroupID;
        private bool willAdvance;

        private Time32 pStamp;
        public GamePackets ID;
        public ushort TimeLeft
        {
            get
            {
                int value = (int)((pStamp.TotalMilliseconds - Time32.Now.TotalMilliseconds) / 1000);
                if (value < 0) return 0;
                return (ushort)value;
            }
        }



        public SkillPk(int group)
        {
            if (!Alive)
            {

                Alive = true;
                Teams = new ConcurrentDictionary<uint, ConquerStructures.Team>();
                Matches = new ConcurrentDictionary<uint, Match>();

                GroupID = group;

                var name = "SkillPk";
                LoadTop8(string.Format("{0}{1}", name, GroupID));

                MatchCounter = new Counter((uint)(GroupID * 100000 + 100000));

                WaitingArea = Kernel.Maps[(ushort)ElitePKTournament.WaitingAreaID].MakeDynamicMap();
                Constants.PKForbiddenMaps.Add(WaitingArea.ID);
                Interfaces.INpc npc = new Network.GamePackets.NpcSpawn();
                npc.UID = 7911;
                npc.Name = "SkillPKClerk";
                npc.Mesh = 1340;
                npc.Type = (Enums.NpcType)2;
                npc.X = 49;
                npc.Y = 47;
                npc.MapID = WaitingArea.ID;
                WaitingArea.AddNpc(npc);
                State = States.GUI_Top8Ranking;
                pState = States.T_Organize;
            }
        }

        public bool SignUp(Client.GameState client)
        {
            if (AllowJoin || client.Fake)
            {
                var coords = WaitingArea.RandomCoordinates();
                client.Entity.Teleport(WaitingArea.ID, coords.Item1, coords.Item2);


                if (!Teams.ContainsKey(client.Team.UID))
                    Teams.Add(client.Team.UID, client.Team);
                client.Entity.InSkillPk = true;
                client.LoadItemStats();
                Network.GamePackets.SkillPkMatchUI ui = new Network.GamePackets.SkillPkMatchUI();
                {
                    ui.Type = 1;
                    ui.dwParam = Network.GamePackets.SkillPkMatchUI.Effect_Win;
                    ui.Append(client.Team);
                    client.Send(ui.ToArray());
                    ui.Type = 5;
                    client.Send(ui.ToArray());
                }
                if (client.Team.TeamLider(client))
                {
                    Network.GamePackets.TeamSetName teamname = new Network.GamePackets.TeamSetName();
                    {
                        teamname.TeamID = client.Team.UID;
                        teamname.TeamName = client.Team.SkillFighterStats.Name;
                        client.Send(teamname.ToArray());
                    }
                }
                MapStatus status = new MapStatus();
                status.BaseID = WaitingArea.BaseID;
                status.ID = WaitingArea.ID;
                status.Statu = 2568946643047;
                client.Send(status);
                return true;
            }
            return false;
        }
        DateTime StarTimer = new DateTime();
        private bool AllowJoin = false;
        private IDisposable Subscriber;
        public bool Organization = false;
        public void SubscribeTimer(int minutes)
        {
            StarTimer = DateTime.Now;
            StarTimer = StarTimer.AddSeconds(10);
            AllowJoin = true;
            Organization = true;
            if (Subscriber == null)
                Subscriber = World.Subscribe(timerCallback, 1000);
        }
        public void Purge()
        {
            foreach (var team in Teams.Values)
            {
                if (State == States.GUI_Top8Qualifier)
                {
                    if (Teams.Count > 8)
                    {
                        if (team.SkillFighterStats.Lost || !team.OnPopulates)// && player.Entity.MyLocation.DinamicID != WaitingArea)
                        {
                            Remove(team.UID);
                        }
                    }
                }
                else if (team.SkillFighterStats.Lost)
                {
                    if (Teams.Count > 8)
                    {
                        Remove(team.UID);
                    }
                }
            }
        }
        public static Time32 Test;
        public static List<AI> Ais = new List<AI>();
        public void Remove(uint uid)
        {
            if (!Teams.ContainsKey(uid))
                return;
            foreach (var teamtes in Teams[uid].Teammates)
            {
                if (teamtes.Entity.Dead)
                    teamtes.Entity.BringToLife();
                if (teamtes.Guild != null)
                    teamtes.Entity.GuildBattlePower = teamtes.Guild.GetSharedBattlepower(teamtes.AsMember.Rank);
                teamtes.LoadItemStats();
                teamtes.Entity.Teleport();
                teamtes.Team.SkillMatch = null;
                teamtes.Entity.InSkillPk = false;

            }
            if (State >= States.GUI_Top4Qualifier)
            {
                for (int x = 0; x < 8; x++)
                {
                    if (Top8[x] != null && Top8[x].LeaderUID == Teams[uid].Lider.Entity.UID)
                    {
                        var Lider = Teams[uid].Lider;
                        if (Lider != null && Kernel.GamePool.ContainsKey(Lider.Entity.UID))
                        {
                            uint UID = (uint)(721300 + 1 * (byte)GroupID + Math.Min(3, (x)) * 4);
                            if (Lider.Inventory.Count <= 39)
                                Lider.Inventory.Add(UID, 0, 1);
                        }
                    }
                }
            }
            Teams.Remove(uid);
        }
        public bool Started = false;
        public bool SendMatches = false;
        private void timerCallback(int tim)
        {
            try
            {

                if (!Alive)
                {
                    SkillTournament.Opened = false;
                    Subscriber.Dispose();
                    return;
                }
                #region ReconstructTop
                if (State == States.GUI_ReconstructTop)
                {
                    if (DateTime.Now > ConstructTop8.AddMinutes(2))
                    {
                        State = States.GUI_Top8Ranking;
                        Kernel.SendWorldMessage(new Network.GamePackets.SkillPkBrackets() { Type = 6, OnGoing = false }.ToArray());
                        Alive = false;
                    }
                    return;
                }
                #endregion
                DateTime Now64 = DateTime.Now;
                if (Now64.Hour == (EventTime + 1) && Now64.Minute >= (3 - GroupID) * 2)
                {
                    SkillTournament.Opened = false;
                    Started = true;
                    if (Organization)
                    {
                        Organization = false;
                        this.Top8 = new SkillPk.FighterStats[8];
                        for (int i = 0; i < this.Top8.Length; i++)
                        {
                            this.Top8[i] = new SkillPk.FighterStats(0u, "", 0u, null);
                        }
                        foreach (var team in Teams.Values)
                        {
                            foreach (var player in team.Players)
                            {
                                if (player != null)
                                {
                                    if (player.Team != null)
                                    {
                                        Network.GamePackets.TeamSetName teamname = new Network.GamePackets.TeamSetName();
                                        {
                                            teamname.Type = Network.GamePackets.TeamSetName.SuccessfulName;
                                            teamname.TeamID = player.Team.UID;
                                            teamname.TeamName = player.Team.SkillFighterStats.Name;
                                            player.Send(teamname.ToArray());

                                            if (player.Team.TeamLider(player))
                                            {
                                                teamname.Type = Network.GamePackets.TeamSetName.Remove;
                                                player.Send(teamname.ToArray());
                                            }
                                        }
                                        //SkillPk A~prize~for~every~participant~in~the~Team~PK~Tournament.~Right~click~it~to~get~1~hour`s~double~EXP.                                            
                                        player.Inventory.Add(720793, 0, 1);
                                    }
                                }
                            }
                        }
                        if (Teams.Count < 1)
                        {
                            // Remove(Teams.First().Value.UID);
                            Teams.Clear();
                            Alive = false;
                            Kernel.SendWorldMessage(new Network.GamePackets.SkillPkBrackets() { Type = 6, OnGoing = false }.ToArray());
                            return;
                        }
                    }
                    #region GetState
                    if (State == States.GUI_Top8Ranking)
                    {
                        willAdvance = Teams.Count > 8;
                        Kernel.SendWorldMessage(new Network.GamePackets.SkillPkBrackets() { Type = 6, OnGoing = true }.ToArray());
                        if (Teams.Count == 1)
                        {
                            Top8[0] = Teams.FirstOrDefault().Value.SkillFighterStats;
                            ConstructTop8 = DateTime.Now;
                            var name = "SkillPk";
                            SaveTop8(string.Format("{0}{1}", name, GroupID));
                            foreach (var team in Teams.Values)
                                foreach (var player in team.Players)
                                    Remove(player.Team.UID);
                            State = States.GUI_ReconstructTop;
                            foreach (var client in Kernel.GamePool.Values)
                                Rankings(client);
                            var brackets = CreateBrackets(ExtendedMatchArray, 0, Network.GamePackets.SkillPkBrackets.UpdateList);
                            foreach (var packet in brackets)
                                Kernel.SendWorldMessage(packet.ToArray());
                            Kernel.SendWorldMessage(new Network.GamePackets.SkillPkBrackets() { Type = 6, OnGoing = false }.ToArray());
                        }
                        else if (Teams.Count == 2)
                        {
                            State = States.GUI_Top1;
                            pState = States.T_Organize;
                        }
                        else if (Teams.Count > 2 && Teams.Count <= 4)
                        {
                            State = States.GUI_Top2Qualifier;
                            pState = States.T_Organize;
                        }
                        else if (Teams.Count > 4 && Teams.Count <= 8)
                        {
                            State = States.GUI_Top4Qualifier;
                            pState = States.T_Organize;
                        }
                        else if (willAdvance && Teams.Count <= 24)
                            State = States.GUI_Top8Qualifier;
                        else
                            State = States.GUI_Knockout;
                    }
                    #endregion
                    #region Knockout
                    if (State == States.GUI_Knockout)
                    {
                        AllowJoin = false;
                        if (pState == States.T_Organize)
                        {
                            if (willAdvance && Teams.Count <= 24)
                            {
                                State = States.GUI_Top8Qualifier;
                            }
                            else
                            {
                                MatchIndex = 0;
                                var array = Teams.Values.ToArray();
                                ushort counter = 0;
                                bool NoPar = array.Length % 2 == 0;
                                if (NoPar)
                                {
                                    for (ushort x = 0; x < array.Length; x++)
                                    {
                                        int r = counter;
                                        counter++;
                                        int t = counter;
                                        counter++;
                                        if (counter <= array.Length)
                                        {
                                            Match match = new Match(array[r].SkillFighterStats, array[t].SkillFighterStats);
                                            match.Index = MatchIndex++;
                                            match.ID = MatchCounter.Next;
                                            Matches.TryAdd(match.ID, match);
                                        }
                                    }
                                }
                                else
                                {
                                    for (ushort x = 0; x < array.Length - 1; x++)
                                    {
                                        int r = counter;
                                        counter++;
                                        int t = counter;
                                        counter++;
                                        if (counter <= array.Length)
                                        {
                                            Match match = new Match(array[r].SkillFighterStats, array[t].SkillFighterStats);
                                            match.Index = MatchIndex++;
                                            match.ID = MatchCounter.Next;
                                            Matches.TryAdd(match.ID, match);
                                        }
                                    }
                                    Match math_bye = new Match(array[array.Length - 1].SkillFighterStats);
                                    math_bye.Index = MatchIndex++;
                                    math_bye.ID = MatchCounter.Next;
                                    Matches.TryAdd(math_bye.ID, math_bye);
                                }
                                pStamp = Time32.Now.AddSeconds(60);
                                pState = States.T_Wait;
                                MatchArray = (from match in Matches.Values orderby match.MatchStats.Length descending select match).ToArray();
                                var brackets = CreateBrackets(MatchArray, 0);
                                foreach (var packet in brackets)
                                {
                                    Kernel.SendWorldMessage(packet.ToArray());
                                }
                            }
                        }
                        else if (pState == States.T_Wait)
                        {
                            if (TimeLeft == 0)
                            {
                                int doneMatches = 0;

                                foreach (var match in MatchArray)
                                {
                                    match.AliveMatch();
                                    if (!match.Inside)
                                    {
                                        match.Import(Match.StatusFlag.Watchable);
                                    }
                                    else
                                    {
                                        if (!match.Exported && (match.Done || match.TimeLeft == 0))
                                        {
                                            match.Export();
                                        }
                                        if (match.Exported || match.MatchStats.Length == 1)
                                            doneMatches++;
                                    }
                                }
                                if (doneMatches == Matches.Count)
                                {
                                    Matches.Clear();
                                    Purge();
                                    pState = States.T_Organize;
                                }
                            }
                        }
                    }
                    #endregion
                    #region Top8Qualifier
                    if (State == States.GUI_Top8Qualifier)
                    {

                        if (pState == States.T_Organize)
                        {
                            if (Teams.Count == 8)
                            {
                                State = States.GUI_Top4Qualifier;
                            }
                            else
                            {
                                MatchIndex = 0;
                                var array = Teams.Values.ToArray();
                                int[] taken = new int[array.Length];
                                if (array.Length <= 16)
                                {
                                    ushort counter = 0;
                                    int t1Group = array.Length - 8;
                                    int lim = taken.Length / 2;
                                    for (int i = 0; i < t1Group; i++)
                                    {
                                        int r = counter;
                                        counter++;
                                        int t = counter;
                                        counter++;
                                        Match match = new Match(array[r].SkillFighterStats, array[t].SkillFighterStats);
                                        match.Index = MatchIndex++;
                                        match.ID = MatchCounter.Next;
                                        Matches.TryAdd(match.ID, match);
                                    }
                                    for (int i = 0; i < 8 - t1Group; i++)
                                    {
                                        ushort r = counter;
                                        counter++;
                                        Match match = new Match(array[r].SkillFighterStats);
                                        match.Index = MatchIndex++;
                                        match.ID = MatchCounter.Next;
                                        Matches.TryAdd(match.ID, match);
                                    }
                                }
                                else
                                {
                                    ushort counter = 0;
                                    int t3GroupCount = array.Length - 16;
                                    for (int i = 0; i < t3GroupCount; i++)
                                    {
                                        int r = counter;
                                        counter++;
                                        int t = counter;
                                        counter++;
                                        int y = counter;
                                        counter++;
                                        Match match = new Match(array[r].SkillFighterStats, array[t].SkillFighterStats, array[y].SkillFighterStats);
                                        match.Index = MatchIndex++;
                                        match.ID = MatchCounter.Next;
                                        Matches.TryAdd(match.ID, match);
                                    }
                                    int t2GroupCount = array.Length - counter;
                                    for (int i = 0; i < t2GroupCount / 2; i++)
                                    {
                                        int r = counter;
                                        counter++;
                                        int t = counter;
                                        counter++;
                                        Match match = new Match(array[r].SkillFighterStats, array[t].SkillFighterStats);
                                        match.Index = MatchIndex++;
                                        match.ID = MatchCounter.Next;
                                        Matches.TryAdd(match.ID, match);
                                    }
                                }
                                pStamp = Time32.Now.AddSeconds(60);
                                pState = States.T_Wait;
                                MatchArray = (from match in Matches.Values orderby match.MatchStats.Length descending select match).ToArray();

                                var brackets = CreateBrackets(MatchArray, 0, Network.GamePackets.SkillPkBrackets.UpdateList);
                                foreach (var packet in brackets)
                                {
                                    Kernel.SendWorldMessage(packet.ToArray());
                                }
                                Network.GamePackets.SkillPkBrackets brea = new Network.GamePackets.SkillPkBrackets(0);
                                brea.Type = Network.GamePackets.SkillPkBrackets.EPK_State;
                                brea.OnGoing = true;
                                Kernel.SendWorldMessage(brea.ToArray());
                                SendMatches = true;
                            }
                        }
                        else if (pState == States.T_Wait)
                        {
                            if (TimeLeft == 0)
                            {
                                int doneMatches = 0;
                                foreach (var match in MatchArray)
                                {
                                    match.AliveMatch();
                                    if (!match.Inside)
                                    {
                                        if (match.MatchStats.Length > 1)
                                        {
                                            match.Import(Match.StatusFlag.Watchable);
                                        }
                                        else
                                        {
                                            match.Inside = true;
                                            match.Completed = true;
                                            match.Done = true;
                                            match.MatchStats
                                                .First(p => p != null).Team
                                                .SkillFighterStats.Flag = FighterStats.StatusFlag.Qualified;
                                        }
                                    }
                                    else
                                    {
                                        if (!match.Exported && (match.Done || match.TimeLeft == 0))
                                        {
                                            match.Export();
                                            if (match.MatchStats.Length == 3)
                                                match.SwitchBetween();
                                            else
                                                match.Flag = Match.StatusFlag.OK;
                                        }

                                        if (match.Exported || match.MatchStats.Length == 1)
                                            doneMatches++;
                                    }
                                }
                                if (SendMatches)
                                {
                                    SendMatches = false;
                                    var brackets = CreateBrackets(MatchArray, 0, 0);
                                    foreach (var packet in brackets)
                                    {
                                        Kernel.SendWorldMessage(packet.ToArray());
                                    }
                                }
                                if (doneMatches == Matches.Count)
                                {
                                    bool finishedRound = true;
                                    foreach (var match in MatchArray)
                                    {
                                        if (!match.Completed)
                                        {
                                            finishedRound = false;
                                            break;
                                        }
                                    }
                                    if (!finishedRound)
                                    {
                                        foreach (var match in MatchArray)
                                        {
                                            if (!match.Completed)
                                            {
                                                foreach (var stats in match.MatchStats)
                                                    stats.Reset(true);
                                                match.Inside = false;
                                                match.Done = false;
                                                match.Exported = false;
                                                if (match.MatchStats.Length != 1)
                                                    match.Flag = Match.StatusFlag.Waiting;
                                            }
                                        }
                                        pStamp = Time32.Now.AddSeconds(60);
                                        pState = States.T_Wait;
                                        var brakets = CreateBrackets(MatchArray, 0, Network.GamePackets.SkillPkBrackets.UpdateList);
                                        foreach (var packet in brakets)
                                        {
                                            Kernel.SendWorldMessage(packet.ToArray());
                                        }

                                    }
                                    else
                                    {
                                        Matches.Clear();
                                        Purge();
                                        pState = States.T_Organize;
                                    }
                                }
                            }
                        }
                    }
                    #endregion
                    #region Top4Qualifier
                    if (State == States.GUI_Top4Qualifier)
                    {
                        if (pState == States.T_Organize)
                        {
                            try
                            {
                                MatchIndex = 0;
                                var array = Teams.Values.ToArray();
                                int[] taken = new int[array.Length];
                                int lim = taken.Length / 2;
                                for (int i = 0; i < taken.Length; i += 2)
                                {
                                    if (array.Length > i + 1)
                                    {
                                        Match match = new Match(array[i].SkillFighterStats, array[i + 1].SkillFighterStats);
                                        match.Index = MatchIndex++;
                                        match.ID = MatchCounter.Next;
                                        Matches.TryAdd(match.ID, match);

                                    }
                                    else
                                    {
                                        Match match = new Match(array[i].SkillFighterStats);
                                        match.Index = MatchIndex++;
                                        match.ID = MatchCounter.Next;
                                        Matches.TryAdd(match.ID, match);
                                    }
                                }
                                pStamp = Time32.Now.AddSeconds(60);
                                pState = States.T_Wait;
                                MatchArray = Matches.Values.ToArray();
                                var brackets = CreateBrackets(MatchArray, 0, Network.GamePackets.SkillPkBrackets.UpdateList);
                                foreach (var packet in brackets)
                                    Kernel.SendWorldMessage(packet.ToArray());
                                brackets = CreateBrackets(MatchArray, 0, Network.GamePackets.SkillPkBrackets.InitialList);
                                foreach (var packet in brackets)
                                    Kernel.SendWorldMessage(packet.ToArray());
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.ToString());
                            }

                        }
                        else if (pState == States.T_Wait)
                        {
                            if (TimeLeft == 0)
                            {
                                try
                                {
                                    int doneMatches = 0;
                                    foreach (var match in MatchArray)
                                    {
                                        match.AliveMatch();
                                        if (!match.Inside && !match.Completed)
                                        {
                                            match.Import(Match.StatusFlag.Watchable);
                                        }
                                        else
                                        {
                                            if (!match.Exported && (match.Done || match.TimeLeft == 0))
                                                match.Export();
                                            if (match.Exported)
                                                doneMatches++;
                                        }
                                    }
                                    if (doneMatches == MatchArray.Length)
                                    {
                                        int i = 4;
                                        foreach (var match in MatchArray)
                                        {
                                            foreach (var stats in match.MatchStats)
                                                if (stats.Flag == FighterStats.StatusFlag.Lost)
                                                {
                                                    Top8[Math.Min(7, i++)] = stats.Clone();
                                                    //Remove(stats.Team.UID);
                                                }
                                            match.Commit();
                                        }
                                        foreach (var list in Teams.Values)
                                            if (list.SkillFighterStats.Lost)
                                            {
                                                foreach (var teama in list.Teammates)
                                                    Remove(list.UID);
                                            }
                                        State = States.GUI_Top8Ranking;
                                        pState = States.T_Organize;
                                    }
                                }
                                catch (Exception e)
                                {
                                    Console.WriteLine(e.ToString());
                                }
                            }
                        }
                    }
                    #endregion
                    #region Top2Qualifier
                    if (State == States.GUI_Top2Qualifier)
                    {
                        if (pState == States.T_Organize)
                        {
                            try
                            {
                                MatchIndex = 0;
                                Top4MatchArray = new Match[2];
                                if (MatchArray == null || MatchArray.Length == 0)
                                {
                                    var array = Teams.Values.ToArray();
                                    int[] taken = new int[array.Length];
                                    int lim = taken.Length / 2;
                                    int mat = 0;
                                    for (int i = 0; i < taken.Length; i += 2)
                                    {
                                        if (array.Length > i + 1)
                                        {
                                            Match match = new Match(array[i].SkillFighterStats, array[i + 1].SkillFighterStats);
                                            match.Index = MatchIndex++;
                                            match.ID = MatchCounter.Next;
                                            Top4MatchArray[mat] = match;
                                            mat++;
                                            Matches.TryAdd(match.ID, match);

                                        }
                                        else
                                        {
                                            Match match = new Match(array[i].SkillFighterStats);
                                            match.Index = MatchIndex++;
                                            match.ID = MatchCounter.Next;
                                            Top4MatchArray[mat] = match;
                                            mat++;
                                            Matches.TryAdd(match.ID, match);
                                        }
                                    }
                                }
                                else
                                {
                                    for (int i = 0; i < Top4MatchArray.Length; i++)
                                    {
                                        if (MatchArray.Length > i + 2)
                                        {
                                            Match match = new Match(//p.winer este
                                                MatchArray[i].Return(p => p.Team.SkillFighterStats.Winner),//.MatchStats.First(p => p.Team.SkillFighterStats.Winner),
                                                MatchArray[i + 2].Return(p => p.Team.SkillFighterStats.Winner));//.MatchStats.First(p => p.Team.SkillFighterStats.Winner));
                                            match.Index = MatchIndex++;
                                            match.ID = MatchCounter.Next;
                                            Top4MatchArray[i] = match;
                                            Matches.TryAdd(match.ID, match);
                                        }
                                        else
                                        {
                                            Match match = new Match(//p.winer este
                                                MatchArray[i].Return(p => p.Team.SkillFighterStats.Winner));//.MatchStats.First(p => p.Team.SkillFighterStats.Winner));
                                            match.Index = MatchIndex++;
                                            match.ID = MatchCounter.Next;
                                            Top4MatchArray[i] = match;
                                            Matches.TryAdd(match.ID, match);
                                        }
                                    }
                                }
                                pStamp = Time32.Now.AddSeconds(60);
                                pState = States.T_Wait;
                                if (MatchArray == null)
                                    MatchArray = Matches.Values.ToArray();
                                var brackets = CreateBrackets(Top4MatchArray, 0, Network.GamePackets.SkillPkBrackets.UpdateList);
                                foreach (var packet in brackets)
                                    Kernel.SendWorldMessage(packet.ToArray());
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.ToString());
                            }

                        }
                        else if (pState == States.T_Wait)
                        {
                            if (TimeLeft == 0)
                            {
                                try
                                {
                                    int doneMatches = 0;
                                    foreach (var match in Top4MatchArray)
                                    {
                                        match.AliveMatch();
                                        if (!match.Inside && !match.Completed)
                                        {
                                            match.Import(Match.StatusFlag.Watchable);
                                        }
                                        else
                                        {
                                            if (!match.Exported && (match.Done || match.TimeLeft == 0))
                                                match.Export();
                                            if (match.Exported)
                                                doneMatches++;
                                        }
                                    }
                                    if (doneMatches == Top4MatchArray.Length)
                                    {
                                        List<Game.ConquerStructures.Team> list = new List<Game.ConquerStructures.Team>();
                                        foreach (var player in Teams.Values)
                                            if (player.SkillFighterStats.Lost)
                                                list.Add(player);
                                        foreach (var match in Top4MatchArray)
                                            match.Commit();
                                        if (list.Count == 1)
                                        {
                                            foreach (Game.ConquerStructures.Team current in list)
                                            {
                                                Remove(current.UID);
                                                this.Top8[2] = current.SkillFighterStats;
                                            }
                                            this.State = States.GUI_Top8Ranking;
                                            this.pState = States.T_Organize;
                                        }
                                        else
                                        {
                                            pState = States.T_Organize;
                                            State = States.GUI_Top3;
                                        }
                                    }
                                }
                                catch (Exception e)
                                {
                                    Console.WriteLine(e.ToString());
                                }
                            }
                        }
                    }
                    #endregion
                    #region Top3
                    if (State == States.GUI_Top3)
                    {
                        if (pState == States.T_Organize)
                        {
                            try
                            {
                                MatchIndex = 0;

                                ExtendedMatchArray = new Match[2];
                                Match match = new Match(
                                    Top4MatchArray[0].Return(p => !p.Team.SkillFighterStats.Winner),//.MatchStats.First(p => !p.Team.SkillFighterStats.Winner),
                                    Top4MatchArray[1].Return(p => !p.Team.SkillFighterStats.Winner));//.MatchStats.First(p => !p.Team.SkillFighterStats.Winner));
                                match.Index = MatchIndex++;
                                match.ID = MatchCounter.Next;
                                ExtendedMatchArray[0] = match;
                                Matches.TryAdd(match.ID, match);
                                pStamp = Time32.Now.AddSeconds(60);
                                pState = States.T_Wait;
                                var brackets = CreateBrackets(ExtendedMatchArray, 0, Network.GamePackets.TeamPkBrackets.UpdateList);
                                foreach (var packet in brackets)
                                    Kernel.SendWorldMessage(packet.ToArray());

                                Kernel.SendWorldMessage(new Network.GamePackets.TeamPkBrackets() { Type = 6, OnGoing = true }.ToArray());
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.ToString());
                            }
                        }
                        else if (pState == States.T_Wait)
                        {
                            if (TimeLeft == 0)
                            {
                                try
                                {
                                    var match = ExtendedMatchArray[0];
                                    match.AliveMatch();
                                    if (!match.Inside)
                                    {
                                        match.Import(Match.StatusFlag.Watchable);
                                    }
                                    else
                                    {
                                        if (!match.Exported && (match.Done || match.TimeLeft == 0))
                                            match.Export();
                                        if (match.Exported)
                                        {

                                            //var a_math =ExtendedMatchArray[0].MatchStats;
                                            var top3 = ExtendedMatchArray[0].Return(p => p.Team.SkillFighterStats.Winner);
                                            //.First(p => p.Team.SkillFighterStats.Winner).Team.SkillFighterStats;
                                            var top4 = ExtendedMatchArray[0].Return(p => !p.Team.SkillFighterStats.Winner);
                                            //ExtendedMatchArray[0].MatchStats
                                            //.First(p => !p.Team.SkillFighterStats.Winner).Team.SkillFighterStats;

                                            Top8[2] = top3.Clone();
                                            Top8[3] = top4.Clone();
                                            Remove(top3.Team.UID);
                                            Remove(top4.Team.UID);
                                            pState = States.T_Organize;
                                            State = States.GUI_Top8Ranking;

                                        }
                                    }
                                }
                                catch (Exception e)
                                {
                                    Console.WriteLine(e.ToString());
                                }

                            }
                        }
                    }
                    #endregion
                    #region Top1
                    if (State == States.GUI_Top1)
                    {
                        if (pState == States.T_Organize)
                        {
                            try
                            {
                                MatchIndex = 0;
                                //  var brackets = CreateBrackets(MatchArray, 0, Client.GamePackets.SkillElitePkBrackets.GUIEdit);
                                //  foreach (var packet in brackets)
                                //       CMD.MapPackets.Enqueue(new CMD.MapPackets.Models() { data = packet.ToArray() });
                                Match match = new Match(Teams.Values.First().SkillFighterStats, Teams.Values.Last().SkillFighterStats);
                                ExtendedMatchArray = new Match[1];
                                match.Index = MatchIndex++;
                                match.ID = MatchCounter.Next;
                                ExtendedMatchArray[0] = match;
                                Matches.TryAdd(match.ID, match);
                                pStamp = Time32.Now.AddSeconds(60);
                                pState = States.T_Wait;
                                if (MatchArray == null)
                                    MatchArray = Matches.Values.ToArray();
                                var brackets = CreateBrackets(MatchArray, 0, Network.GamePackets.SkillPkBrackets.GUIEdit);
                                foreach (var packet in brackets)
                                    Kernel.SendWorldMessage(packet.ToArray());
                                brackets = CreateBrackets(ExtendedMatchArray, 0, Network.GamePackets.SkillPkBrackets.UpdateList);
                                foreach (var packet in brackets)
                                    Kernel.SendWorldMessage(packet.ToArray());

                                Kernel.SendWorldMessage(new Network.GamePackets.SkillPkBrackets() { Type = 6, OnGoing = true }.ToArray());
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.ToString());
                            }
                        }
                        else if (pState == States.T_Wait)
                        {
                            if (TimeLeft == 0)
                            {
                                try
                                {
                                    int doneMatches = 0;
                                    foreach (var match in ExtendedMatchArray)
                                    {
                                        match.AliveMatch();
                                        if (!match.Inside && !match.Completed)
                                        {
                                            match.Import(Match.StatusFlag.Watchable);
                                        }
                                        else
                                        {
                                            if (!match.Exported && (match.Done || match.TimeLeft == 0))
                                                match.Export();
                                            if (match.Exported)
                                                doneMatches++;
                                        }
                                    }
                                    if (doneMatches == ExtendedMatchArray.Length)
                                    {
                                        try
                                        {
                                            var top1 = ExtendedMatchArray[0].MatchStats
                                                .First(p => p.Team.SkillFighterStats.Winner).Team.SkillFighterStats;
                                            var top2 = ExtendedMatchArray[0].MatchStats
                                                .First(p => !p.Team.SkillFighterStats.Winner).Team.SkillFighterStats;
                                            Top8[0] = top1;
                                            Top8[1] = top2;
                                            ConstructTop8 = DateTime.Now;
                                            var name = "SkillPk";
                                            SaveTop8(string.Format("{0}{1}", name, GroupID));
                                            foreach (var team in Teams.Values)
                                                Remove(team.UID);
                                            State = States.GUI_ReconstructTop;
                                            foreach (var client in Kernel.GamePool.Values)
                                                Rankings(client);
                                            var brackets = CreateBrackets(ExtendedMatchArray, 0, Network.GamePackets.SkillPkBrackets.UpdateList);
                                            foreach (var packet in brackets)
                                                Kernel.SendWorldMessage(packet.ToArray());
                                            Kernel.SendWorldMessage(new Network.GamePackets.SkillPkBrackets() { Type = 6, OnGoing = false }.ToArray());
                                        }
                                        catch (Exception e)
                                        {
                                            Console.WriteLine(e.ToString());
                                        }
                                    }
                                }
                                catch (Exception e)
                                {
                                    Console.WriteLine(e.ToString());
                                }
                            }
                        }
                    }
                    #endregion

                }
            }
            catch (Exception e)
            { Console.WriteLine(e.ToString()); }
        }
        public SkillPk.Match[] ArrayMatchesTop3()
        {
            SkillPk.Match[] array = new SkillPk.Match[((this.Top4MatchArray != null) ? this.Top4MatchArray.Length : 0) + ((this.ExtendedMatchArray != null) ? this.ExtendedMatchArray.Length : 0)];
            int num = -1;
            for (int i = 0; i < ((this.Top4MatchArray != null) ? this.Top4MatchArray.Length : 0); i++)
            {
                array[++num] = this.Top4MatchArray[i];
            }
            for (int i = 0; i < ((this.ExtendedMatchArray != null) ? this.ExtendedMatchArray.Length : 0); i++)
            {
                array[++num] = this.ExtendedMatchArray[i];
            }
            return array;
        }
        public bool GetReward(Client.GameState client, out byte Rank)
        {
            if (Top8.Length == 8)
            {
                for (int x = 0; x < Top8.Length; x++)
                {
                    if (Top8[x] != null)
                    {
                        if (Top8[x].LeaderUID == client.Entity.UID || Top8[x].Name == client.Entity.Name)
                        {
                            if (Top8[x].RceiveReward == 0)
                            {
                                Top8[x].RceiveReward = 1;
                                Rank = (byte)(x + 1);
                                return true;
                            }
                            else
                            {
                                Rank = (byte)(x + 1);
                                return false;
                            }
                        }
                    }
                }
            }
            Rank = 0;
            return false;
        }
        public static bool GetReward(Client.GameState client)
        {
            if (!client.Inventory.HaveSpace(1))
            {
                client.MessageBox("Please Empty Some Space First");
                return false;
            }
            foreach (var tournament in SkillPk.SkillTournament.Tournaments)
            {
                byte Rank = 0;
                if (tournament.GetReward(client, out Rank))
                {
                    var name = "SkillPk";
                    tournament.SaveTop8(string.Format("{0}{1}", name, tournament.GroupID));
                    uint ItemID = GetItemID(tournament, Rank);
                    if (client.Entity.Level >= 100 || client.Entity.Level >= 120 || client.Entity.Level >= 130)
                    {
                        if (Rank == 1)
                        {
                            client.Entity.ConquerPoints += 80000000;
                            client.Entity.AddTopStatus((ulong)KhaledMohamed.Network.GamePackets.TitlePacket.Titles.ElitePKChamption_Low, 0, DateTime.Now.AddDays(1), true);
                            client.MessageBox("You've received [80.000.000] ConquerPoints ");
                            string MSG = "Congratulation to " + client.Entity.Name + " ! he/she managed to get rank " + Rank + " on SkillPK Tournament and claimed [80.000.000] ConquerPoints ";
                            Kernel.SendWorldMessage(new Message(MSG, System.Drawing.Color.Red, Message.System));
                            KhaledMohamed.Kernel.SendWorldMessage(new Message("Congratulation to " + client.Entity.Name + " ! he/she managed to get rank " + Rank + " on SkillPK Tournament and claimed [80.000.000] ConquerPoints ", System.Drawing.Color.Black, Message.Center), Program.Values);

                        }
                        else if (Rank == 2)
                        {
                            client.Entity.ConquerPoints += 70000000;
                            client.Entity.AddTopStatus((ulong)KhaledMohamed.Network.GamePackets.TitlePacket.Titles.ElitePK2ndPlace_Low, 0, DateTime.Now.AddDays(1), true);
                            client.MessageBox("You've received [70.000.000] ConquerPoints ");
                            string MSG = "Congratulation to " + client.Entity.Name + " ! he/she managed to get rank " + Rank + " on SkillPK Tournament and claimed [70.000.000] ConquerPoints ";
                            Kernel.SendWorldMessage(new Message(MSG, System.Drawing.Color.Red, Message.System));
                            KhaledMohamed.Kernel.SendWorldMessage(new Message("Congratulation to " + client.Entity.Name + " ! he/she managed to get rank " + Rank + " on SkillPK Tournament and claimed [70.000.000] ConquerPoints ", System.Drawing.Color.Black, Message.Center), Program.Values);

                        }
                        else if (Rank == 3)
                        {
                            client.Entity.ConquerPoints += 60000000;
                            client.Entity.AddTopStatus((ulong)KhaledMohamed.Network.GamePackets.TitlePacket.Titles.ElitePK3ndPlace_Low, 0, DateTime.Now.AddDays(1), true);
                            client.MessageBox("You've received [60.000.000] ConquerPoints ");
                            string MSG = "Congratulation to " + client.Entity.Name + " ! he/she managed to get rank " + Rank + " on SkillPK Tournament and claimed [60.000.000] ConquerPoints ";
                            Kernel.SendWorldMessage(new Message(MSG, System.Drawing.Color.Red, Message.System));
                            KhaledMohamed.Kernel.SendWorldMessage(new Message("Congratulation to " + client.Entity.Name + " ! he/she managed to get rank " + Rank + " on SkillPK Tournament and claimed [60.000.000] ConquerPoints ", System.Drawing.Color.Black, Message.Center), Program.Values);

                        }
                        else
                        {
                            client.Entity.ConquerPoints += 50000000;
                            client.Entity.AddTopStatus((ulong)KhaledMohamed.Network.GamePackets.TitlePacket.Titles.ElitePKTopEight_Low, 0, DateTime.Now.AddDays(1), true);
                            client.MessageBox("You've received [50.000.000] ConquerPoints ");
                            string MSG = "Congratulation to " + client.Entity.Name + " ! he/she managed to get rank " + Rank + " on SkillPK Tournament and claimed [50.000.000] ConquerPoints ";
                            Kernel.SendWorldMessage(new Message(MSG, System.Drawing.Color.Red, Message.System));
                            KhaledMohamed.Kernel.SendWorldMessage(new Message("Congratulation to " + client.Entity.Name + " ! he/she managed to get rank " + Rank + " on SkillPK Tournament and claimed [50.000.000] ConquerPoints ", System.Drawing.Color.Black, Message.Center), Program.Values);
                        }
                    }
                    return true;
                }
            }
            return false;
        }
        public static uint GetItemID(SkillPk tournament, byte Rank)
        {
            return (uint)(721300 + 1 * (byte)tournament.GroupID + Math.Min(3, (Rank - 1)) * 4);
        }
        public void Update(Client.GameState client, int page = 0)
        {
            try
            {
                if (State == States.GUI_Top8Ranking)
                {
                    Rankings(client);
                }
                else
                {
                    if (State >= States.GUI_Top4Qualifier)
                    {
                        var brackets = CreateBrackets(MatchArray, 0, Network.GamePackets.SkillPkBrackets.GUIEdit);
                        foreach (var packet in brackets)
                            client.Send(packet.ToArray());
                    }
                    else
                    {
                        var brackets = CreateBrackets(MatchArray, page);
                        foreach (var packet in brackets)
                            client.Send(packet.ToArray());
                    }
                    if (State >= States.GUI_Top1)
                        Rankings(client);
                }
            }
            catch (Exception e) { Console.WriteLine(e.ToString()); }
        }
        public void Rankings(Client.GameState client)
        {
            Network.GamePackets.SkillPkTop ranks = new Network.GamePackets.SkillPkTop();
            {
                ranks.Type = Network.GamePackets.SkillPkTop.Top8;
                ranks.Group = (uint)GroupID;
                ranks.GroupStatus = (uint)State;
                //ranks.UID = client.Entity.UID;
                if (State >= States.GUI_Top1)
                {
                    ranks.Type = Network.GamePackets.SkillPkTop.Top3;
                    if (State == States.GUI_Top1)
                    {
                        ranks.Count = 1;
                        ranks.Append(Top8[2], 3);
                    }
                    else
                    {
                        ranks.Count = 3;
                        for (int i = 0; i < 3; i++)
                        {
                            ranks.Append(Top8[i], i + 1);
                        }
                    }
                    client.Send(ranks.ToArray());
                }
                else
                {
                    ranks.Count = (uint)Top8.Length;
                    for (int i = 0; i < ranks.Count; i++)
                        if (Top8[i] != null)
                        {
                            ranks.Append(Top8[i], i + 1);
                        }
                    client.Send(ranks.ToArray());
                }
            }
        }
        public Network.GamePackets.SkillPkBrackets[] CreateBrackets(Match[] matches, int page = 0, byte type = 0)
        {
            try
            {
                int lim = 0, count = 0;
                if (matches == null) return new Network.GamePackets.SkillPkBrackets[0];
                if (State == States.GUI_Knockout)
                {
                    const int max = 5;
                    int offset = page * max;

                    int Do_count = matches.Length - page * max;

                    if (page * max > matches.Length)
                        Do_count = 0;
                    uint ccount = (uint)Math.Min(max, Do_count);

                    Network.GamePackets.SkillPkBrackets brackets = new Network.GamePackets.SkillPkBrackets((int)ccount);
                    brackets.Group = (ushort)GroupID;
                    brackets.GUIType = (ushort)State;
                    brackets.TotalMatchesOnRoom = (ushort)ccount;
                    brackets.Page = (byte)page;
                    brackets.TimeLeft = TimeLeft;
                    brackets.MatchCount = (ushort)matches.Length;
                    brackets.Type = type;
                    for (int i = 0; i < ccount; i++)
                    {
                        var element = matches[i + offset];
                        brackets.Append(element);
                    }
                    Network.GamePackets.SkillPkBrackets[] buffer = new Network.GamePackets.SkillPkBrackets[1];
                    buffer[0] = brackets;
                    return buffer;
                }
                else if (State == States.GUI_Top8Qualifier)
                {
                    const int max = 5;
                    int offset = page * max;

                    int Do_count = matches.Length - page * max;

                    if (page * max > matches.Length)
                        Do_count = 0;
                    uint ccount = (uint)Math.Min(max, Do_count);

                    Network.GamePackets.SkillPkBrackets[] buffer;
                    if (matches.Length > ccount)
                        buffer = new Network.GamePackets.SkillPkBrackets[2];
                    else
                        buffer = new Network.GamePackets.SkillPkBrackets[1];

                    Network.GamePackets.SkillPkBrackets brackets = new Network.GamePackets.SkillPkBrackets((int)ccount);
                    brackets.Group = (ushort)GroupID;
                    brackets.GUIType = (ushort)State;
                    brackets.TotalMatchesOnRoom = (ushort)ccount;
                    brackets.Page = (byte)page;
                    brackets.TimeLeft = TimeLeft;
                    brackets.MatchCount = (ushort)matches.Length;
                    brackets.Type = type;
                    for (int i = 0; i < ccount; i++)
                    {
                        var element = matches[i + offset];
                        brackets.Append(element);
                    }
                    buffer[0] = brackets;
                    if (matches.Length > ccount)
                    {
                        ushort towcount = (ushort)(matches.Length - ccount);
                        Network.GamePackets.SkillPkBrackets twobrackets = new Network.GamePackets.SkillPkBrackets((int)towcount);
                        twobrackets.Group = (ushort)GroupID;
                        twobrackets.GUIType = (ushort)State;
                        twobrackets.TotalMatchesOnRoom = (ushort)towcount;
                        twobrackets.Page = (byte)page;
                        twobrackets.TimeLeft = TimeLeft;
                        twobrackets.ListCount = 1;
                        twobrackets.MatchCount = (ushort)matches.Length;
                        twobrackets.Type = type;
                        for (int i = 0; i < towcount; i++)
                        {
                            var element = matches[i + ccount];
                            twobrackets.Append(element);
                        }
                        buffer[1] = twobrackets;
                        return buffer;
                    }
                    return buffer;
                }
                lim = matches.Length;
                count = Math.Min(lim, matches.Length - page * lim);
                if (State >= States.GUI_Top2Qualifier)
                {
                    lim = MatchArray.Length;
                    count = Math.Min(lim, MatchArray.Length - page * lim);
                    Network.GamePackets.SkillPkBrackets[] buffer = new Network.GamePackets.SkillPkBrackets[2];
                    Network.GamePackets.SkillPkBrackets qbrackets = new Network.GamePackets.SkillPkBrackets(count);
                    {
                        qbrackets.Group = (ushort)GroupID;
                        qbrackets.GUIType = (ushort)State;
                        qbrackets.TotalMatchesOnRoom = (ushort)(count);
                        qbrackets.Page = (byte)page;
                        qbrackets.TimeLeft = TimeLeft;
                        qbrackets.MatchCount = (byte)(MatchArray.Length * 2);
                        qbrackets.Type = type;
                        for (int i = page * lim; i < page * lim + count; i++)
                            qbrackets.Append(MatchArray[i]);
                        buffer[0] = qbrackets;
                    }
                    if (State >= States.GUI_Top3)
                    {
                        lim = 4;
                        Network.GamePackets.SkillPkBrackets Twoqbrackets = new Network.GamePackets.SkillPkBrackets(count);
                        if (Top4MatchArray != null)
                        {
                            count = (byte)(Top4MatchArray.Length + ExtendedMatchArray.Length);
                            {
                                Twoqbrackets.Group = (ushort)GroupID;
                                Twoqbrackets.GUIType = (ushort)State;
                                Twoqbrackets.TotalMatchesOnRoom = (ushort)count;
                                Twoqbrackets.Page = (byte)1;
                                Twoqbrackets.TimeLeft = TimeLeft;
                                Twoqbrackets.MatchCount = (byte)((Top4MatchArray.Length + ExtendedMatchArray.Length) * 2);
                                Twoqbrackets.Type = type;
                                for (int i = 0; i < 2; i++)
                                    Twoqbrackets.Append(Top4MatchArray[i]);
                                for (int x = 0; x < ExtendedMatchArray.Length; x++)
                                    Twoqbrackets.Append(ExtendedMatchArray[x]);
                                buffer[1] = Twoqbrackets;
                            }
                            buffer[1] = Twoqbrackets;
                        }
                        else
                        {
                            lim = 4;
                            count = (byte)(ExtendedMatchArray.Length);
                            {
                                Twoqbrackets.Group = (ushort)GroupID;
                                Twoqbrackets.GUIType = (ushort)State;
                                Twoqbrackets.TotalMatchesOnRoom = (ushort)count;
                                Twoqbrackets.Page = (byte)1;
                                Twoqbrackets.TimeLeft = TimeLeft;
                                Twoqbrackets.MatchCount = (byte)((ExtendedMatchArray.Length) * 2);
                                Twoqbrackets.Type = type;
                                for (int x = 0; x < ExtendedMatchArray.Length; x++)
                                    Twoqbrackets.Append(ExtendedMatchArray[x]);
                                buffer[1] = Twoqbrackets;
                            }
                            buffer[1] = Twoqbrackets;
                        }
                    }
                    else
                    {
                        lim = 2;
                        count = Top4MatchArray.Length;
                        Network.GamePackets.SkillPkBrackets Twoqbrackets = new Network.GamePackets.SkillPkBrackets(count);
                        {
                            Twoqbrackets.Group = (ushort)GroupID;
                            Twoqbrackets.GUIType = (ushort)State;
                            // Twoqbrackets.ListCount = 1;
                            Twoqbrackets.TotalMatchesOnRoom = (ushort)count;
                            Twoqbrackets.Page = (byte)1;
                            Twoqbrackets.TimeLeft = TimeLeft;
                            Twoqbrackets.MatchCount = (byte)MatchArray.Length;
                            Twoqbrackets.Type = type;
                            for (int i = page * lim; i < page * lim + count; i++)
                                Twoqbrackets.Append(Top4MatchArray[i]);
                            buffer[1] = Twoqbrackets;
                        }
                    }
                    return buffer;
                }

                Network.GamePackets.SkillPkBrackets aqbrackets = new Network.GamePackets.SkillPkBrackets(count);
                {
                    aqbrackets.Group = (ushort)GroupID;
                    aqbrackets.GUIType = (ushort)State;
                    aqbrackets.TotalMatchesOnRoom = (ushort)count;
                    aqbrackets.Page = (byte)page;
                    aqbrackets.TimeLeft = TimeLeft;
                    aqbrackets.MatchCount = (ushort)matches.Length;
                    aqbrackets.Type = type;
                    for (int i = page * lim; i < page * lim + count; i++)
                        aqbrackets.Append(matches[i]);
                    Network.GamePackets.SkillPkBrackets[] buffer = new Network.GamePackets.SkillPkBrackets[1];
                    buffer[0] = aqbrackets;
                    return buffer;
                }
            }
            catch (Exception e) { Console.WriteLine(e.ToString()); return new Network.GamePackets.SkillPkBrackets[0]; }
        }
    }
}
