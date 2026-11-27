using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KhaledMohamed.Client;
using KhaledMohamed.Database;
using KhaledMohamed.Game.ConquerStructures.Society;

namespace KhaledMohamed.Game
{
    public class WarsPrizes
    {
        public static void AddPrize(WarType WType, Guild guild)
        {
            new MySqlCommand(MySqlCommandType.INSERT).Insert("WarPrizes")
                .Insert("WarType", GetWarName(WType))
                .Insert("PlayerName", guild.LeaderName)
                .Insert("UID", guild.ID)
                .Insert("Cliam", true)
                .Execute();
        }


        public static bool AvalableReward(WarType WT, Guild guild)
        {
            using (MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("WarPrizes").Where("WarType", GetWarName(WT)).And("UID", guild.ID).And("Cliam", true))
            using (MySqlReader Reader = new MySqlReader(cmd))
            {
                return Reader.Read();
            }
        }


        public static void Update_Reward(WarType WT, Guild guild)
        {
            using (var cmd = new MySqlCommand(MySqlCommandType.UPDATE))
                cmd.Update("WarPrizes")
                    .Set("Cliam", false)
                    .Where("WarType", GetWarName(WT))
                    .And("UID", guild.ID)
                    .And("Cliam", true)
                    .LIMIT(1)
                    .Execute();
        }

        public static bool TheresNoReward()
        {
            using (MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("WarPrizes").Where("Cliam", false))
            using (MySqlReader Reader = new MySqlReader(cmd))
            {
                return !Reader.ReadBoolean("Cliam");
            }
        }

        public static void Clear()
        {
            using (var cmd = new MySqlCommand(MySqlCommandType.CLEAR).Clear("WarPrizes"))
                cmd.Execute();
        }

        static string GetWarName(WarType WT)
        {
            string Warname = null;
            switch (WT)
            {
                case WarType.GuildWar:
                    {
                        Warname = "GuildWar";
                        break;
                    }
                case WarType.SuperGuildWar:
                    {
                        Warname = "SuperGuildWar";
                        break;
                    }
                case WarType.EliteGuildWar:
                    {
                        Warname = "EliteGuildWar";
                        break;
                    }
                case WarType.ClanWar:
                    {
                        Warname = "ClanWar";
                        break;
                    }
                case WarType.FightersWar:
                    {
                        Warname = "FightersWar";
                        break;
                    }
                case WarType.TeamPkTournment:
                    {
                        Warname = "TeamPkTournment";
                        break;
                    }
            }
            return Warname;
        }
    }



    public enum WarType
    {
        SuperGuildWar,
        GuildWar,
        EliteGuildWar,
        ClanWar,
        FightersWar,
        TeamPkTournment
    }
}
