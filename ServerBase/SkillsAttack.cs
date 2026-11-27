using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KhaledMohamed.Database;

namespace KhaledMohamed.AttackSpell
{
    class SkillsAttack
    {
        #region Ninja
        #region TwilightDance
        public static string TwilightDanceSkillName = "";
        public static double TwilightDancePlayers;
        public static double TwilightDanceMonsters;
        public static double TwilightDancePoles;
        public static void TwilightDanceTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "TwilightDance");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                TwilightDanceSkillName = r.ReadString("SkillName");
                TwilightDancePlayers = r.ReadDouble("Players");
                TwilightDanceMonsters = r.ReadDouble("Monsters");
                TwilightDancePoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region SuperTwofoldBlade
        public static string SuperTwofoldBladeSkillName = "";
        public static double SuperTwofoldBladePlayers;
        public static double SuperTwofoldBladeMonsters;
        public static double SuperTwofoldBladePoles;
        public static void SuperTwofoldBladeTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "SuperTwofoldBlade");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                SuperTwofoldBladeSkillName = r.ReadString("SkillName");
                SuperTwofoldBladePlayers = r.ReadDouble("Players");
                SuperTwofoldBladeMonsters = r.ReadDouble("Monsters");
                SuperTwofoldBladePoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
       
        #region MortalDrag
        public static string MortalDragSkillName = "";
        public static double MortalDragPlayers;
        public static double MortalDragMonsters;
        public static double MortalDragPoles;
        public static void MortalDragTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "MortalDrag");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                MortalDragSkillName = r.ReadString("SkillName");
                MortalDragPlayers = r.ReadDouble("Players");
                MortalDragMonsters = r.ReadDouble("Monsters");
                MortalDragPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #endregion
        #region WindWalker
        #region Omnipotence
        public static string OmnipotenceSkillName = "";
        public static double OmnipotencePlayers;
        public static double OmnipotenceMonsters;
        public static double OmnipotencePoles;
        public static void OmnipotenceTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "Omnipotence");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                OmnipotenceSkillName = r.ReadString("SkillName");
                OmnipotencePlayers = r.ReadDouble("Players");
                OmnipotenceMonsters = r.ReadDouble("Monsters");
                OmnipotencePoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region RageofWar
        public static string RageofWarSkillName = "";
        public static double RageofWarPlayers;
        public static double RageofWarMonsters;
        public static double RageofWarPoles;
        public static void RageofWarTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "RageofWar");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                RageofWarSkillName = r.ReadString("SkillName");
                RageofWarPlayers = r.ReadDouble("Players");
                RageofWarMonsters = r.ReadDouble("Monsters");
                RageofWarPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region BurntFrost
        public static string BurntFrostSkillName = "";
        public static double BurntFrostPlayers;
        public static double BurntFrostMonsters;
        public static double BurntFrostPoles;
        public static void BurntFrostTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "BurntFrost");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                BurntFrostSkillName = r.ReadString("SkillName");
                BurntFrostPlayers = r.ReadDouble("Players");
                BurntFrostMonsters = r.ReadDouble("Monsters");
                BurntFrostPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region SwirlingStorm
        public static string SwirlingStormSkillName = "";
        public static double SwirlingStormPlayers;
        public static double SwirlingStormMonsters;
        public static double SwirlingStormPoles;
        public static void SwirlingStormTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "SwirlingStorm");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                SwirlingStormSkillName = r.ReadString("SkillName");
                SwirlingStormPlayers = r.ReadDouble("Players");
                SwirlingStormMonsters = r.ReadDouble("Monsters");
                SwirlingStormPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region Thundercloud
        public static string ThundercloudSkillName = "";
        public static double ThundercloudPlayers;
        public static double ThundercloudMonsters;
        public static double ThundercloudPoles;
        public static void ThundercloudTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "Thundercloud");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                ThundercloudSkillName = r.ReadString("SkillName");
                ThundercloudPlayers = r.ReadDouble("Players");
                ThundercloudMonsters = r.ReadDouble("Monsters");
                ThundercloudPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region Thunderbolt
        public static string ThunderboltSkillName = "";
        public static double ThunderboltPlayers;
        public static double ThunderboltMonsters;
        public static double ThunderboltPoles;
        public static void ThunderboltTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "Thunderbolt");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                ThunderboltSkillName = r.ReadString("SkillName");
                ThunderboltPlayers = r.ReadDouble("Players");
                ThunderboltMonsters = r.ReadDouble("Monsters");
                ThunderboltPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region TripleBlasts
        public static string TripleBlastsSkillName = "";
        public static double TripleBlastsPlayers;
        public static double TripleBlastsMonsters;
        public static double TripleBlastsPoles;
        public static void TripleBlastsTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "TripleBlasts");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                TripleBlastsSkillName = r.ReadString("SkillName");
                TripleBlastsPlayers = r.ReadDouble("Players");
                TripleBlastsMonsters = r.ReadDouble("Monsters");
                TripleBlastsPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region AngerofStomper
        public static string AngerofStomperSkillName = "";
        public static double AngerofStomperPlayers;
        public static double AngerofStomperMonsters;
        public static double AngerofStomperPoles;
        public static void AngerofStomperTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "AngerofStomper");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                AngerofStomperSkillName = r.ReadString("SkillName");
                AngerofStomperPlayers = r.ReadDouble("Players");
                AngerofStomperMonsters = r.ReadDouble("Monsters");
                AngerofStomperPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region HorrorofStomper
        public static string HorrorofStomperSkillName = "";
        public static double HorrorofStomperPlayers;
        public static double HorrorofStomperMonsters;
        public static double HorrorofStomperPoles;
        public static void HorrorofStomperTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "HorrorofStomper");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                HorrorofStomperSkillName = r.ReadString("SkillName");
                HorrorofStomperPlayers = r.ReadDouble("Players");
                HorrorofStomperMonsters = r.ReadDouble("Monsters");
                HorrorofStomperPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region PeaceofStomper
        public static string PeaceofStomperSkillName = "";
        public static double PeaceofStomperPlayers;
        public static double PeaceofStomperMonsters;
        public static double PeaceofStomperPoles;
        public static void PeaceofStomperTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "PeaceofStomper");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                PeaceofStomperSkillName = r.ReadString("SkillName");
                PeaceofStomperPlayers = r.ReadDouble("Players");
                PeaceofStomperMonsters = r.ReadDouble("Monsters");
                PeaceofStomperPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region Sector
        public static string SectorSkillName = "";
        public static double SectorPlayers;
        public static double SectorMonsters;
        public static double SectorPoles;
        public static void SectorTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "Sector");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                SectorSkillName = r.ReadString("SkillName");
                SectorPlayers = r.ReadDouble("Players");
                SectorMonsters = r.ReadDouble("Monsters");
                SectorPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region Circle
        public static string CircleSkillName = "";
        public static double CirclePlayers;
        public static double CircleMonsters;
        public static double CirclePoles;
        public static void CircleTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "Circle");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                CircleSkillName = r.ReadString("SkillName");
                CirclePlayers = r.ReadDouble("Players");
                CircleMonsters = r.ReadDouble("Monsters");
                CirclePoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region Rectangle
        public static string RectangleSkillName = "";
        public static double RectanglePlayers;
        public static double RectangleMonsters;
        public static double RectanglePoles;
        public static void RectangleTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "Rectangle");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                RectangleSkillName = r.ReadString("SkillName");
                RectanglePlayers = r.ReadDouble("Players");
                RectangleMonsters = r.ReadDouble("Monsters");
                RectanglePoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #endregion
        #region DragonWarrior
        #region DragonCyclone
        public static string DragonCycloneSkillName = "";
        public static double DragonCyclonePlayers;
        public static double DragonCycloneMonsters;
        public static double DragonCyclonePoles;
        public static void DragonCycloneTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "DragonCyclone");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                DragonCycloneSkillName = r.ReadString("SkillName");
                DragonCyclonePlayers = r.ReadDouble("Players");
                DragonCycloneMonsters = r.ReadDouble("Monsters");
                DragonCyclonePoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region DragonSlash
        public static string DragonSlashSkillName = "";
        public static double DragonSlashPlayers;
        public static double DragonSlashMonsters;
        public static double DragonSlashPoles;
        public static void DragonSlashTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "DragonSlash");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                DragonSlashSkillName = r.ReadString("SkillName");
                DragonSlashPlayers = r.ReadDouble("Players");
                DragonSlashMonsters = r.ReadDouble("Monsters");
                DragonSlashPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region DragonPunch
        public static string DragonPunchSkillName = "";
        public static double DragonPunchPlayers;
        public static double DragonPunchMonsters;
        public static double DragonPunchPoles;
        public static void DragonPunchTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "DragonPunch");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                DragonPunchSkillName = r.ReadString("SkillName");
                DragonPunchPlayers = r.ReadDouble("Players");
                DragonPunchMonsters = r.ReadDouble("Monsters");
                DragonPunchPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region CrackingSwipe
        public static string CrackingSwipeSkillName = "";
        public static double CrackingSwipePlayers;
        public static double CrackingSwipeMonsters;
        public static double CrackingSwipePoles;
        public static void CrackingSwipeTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "CrackingSwipe");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                CrackingSwipeSkillName = r.ReadString("SkillName");
                CrackingSwipePlayers = r.ReadDouble("Players");
                CrackingSwipeMonsters = r.ReadDouble("Monsters");
                CrackingSwipePoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region SplittingSwipe
        public static string SplittingSwipeSkillName = "";
        public static double SplittingSwipePlayers;
        public static double SplittingSwipeMonsters;
        public static double SplittingSwipePoles;
        public static void SplittingSwipeTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "SplittingSwipe");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                SplittingSwipeSkillName = r.ReadString("SkillName");
                SplittingSwipePlayers = r.ReadDouble("Players");
                SplittingSwipeMonsters = r.ReadDouble("Monsters");
                SplittingSwipePoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region SpeedKick
        public static string SpeedKickSkillName = "";
        public static double SpeedKickPlayers;
        public static double SpeedKickMonsters;
        public static double SpeedKickPoles;
        public static void SpeedKickTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "SpeedKick");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                SpeedKickSkillName = r.ReadString("SkillName");
                SpeedKickPlayers = r.ReadDouble("Players");
                SpeedKickMonsters = r.ReadDouble("Monsters");
                SpeedKickPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region ViolentKick
        public static string ViolentKickSkillName = "";
        public static double ViolentKickPlayers;
        public static double ViolentKickMonsters;
        public static double ViolentKickPoles;
        public static void ViolentKickTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "ViolentKick");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                ViolentKickSkillName = r.ReadString("SkillName");
                ViolentKickPlayers = r.ReadDouble("Players");
                ViolentKickMonsters = r.ReadDouble("Monsters");
                ViolentKickPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region StormKick
        public static string StormKickSkillName = "";
        public static double StormKickPlayers;
        public static double StormKickMonsters;
        public static double StormKickPoles;
        public static void StormKickTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "StormKick");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                StormKickSkillName = r.ReadString("SkillName");
                StormKickPlayers = r.ReadDouble("Players");
                StormKickMonsters = r.ReadDouble("Monsters");
                StormKickPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region AirKick
        public static string AirKickSkillName = "";
        public static double AirKickPlayers;
        public static double AirKickMonsters;
        public static double AirKickPoles;
        public static void AirKickTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "AirKick");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                AirKickSkillName = r.ReadString("SkillName");
                AirKickPlayers = r.ReadDouble("Players");
                AirKickMonsters = r.ReadDouble("Monsters");
                AirKickPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #endregion
        #region Monk
        #region RadiantPalm
        public static string RadiantPalmSkillName = "";
        public static double RadiantPalmPlayers;
        public static double RadiantPalmMonsters;
        public static double RadiantPalmPoles;
        public static void RadiantPalmTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "RadiantPalm");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                RadiantPalmSkillName = r.ReadString("SkillName");
                RadiantPalmPlayers = r.ReadDouble("Players");
                RadiantPalmMonsters = r.ReadDouble("Monsters");
                RadiantPalmPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region WhirlwindKick
        public static string WhirlwindKickSkillName = "";
        public static double WhirlwindKickPlayers;
        public static double WhirlwindKickMonsters;
        public static double WhirlwindKickPoles;
        public static void WhirlwindKickTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "WhirlwindKick");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                WhirlwindKickSkillName = r.ReadString("SkillName");
                WhirlwindKickPlayers = r.ReadDouble("Players");
                WhirlwindKickMonsters = r.ReadDouble("Monsters");
                WhirlwindKickPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region InfernalEcho
        public static string InfernalEchoSkillName = "";
        public static double InfernalEchoPlayers;
        public static double InfernalEchoMonsters;
        public static double InfernalEchoPoles;
        public static void InfernalEchoTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "InfernalEcho");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                InfernalEchoSkillName = r.ReadString("SkillName");
                InfernalEchoPlayers = r.ReadDouble("Players");
                InfernalEchoMonsters = r.ReadDouble("Monsters");
                InfernalEchoPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region WrathoftheEmperor
        public static string WrathoftheEmperorSkillName = "";
        public static double WrathoftheEmperorPlayers;
        public static double WrathoftheEmperorMonsters;
        public static double WrathoftheEmperorPoles;
        public static void WrathoftheEmperorTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "WrathoftheEmperor");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                WrathoftheEmperorSkillName = r.ReadString("SkillName");
                WrathoftheEmperorPlayers = r.ReadDouble("Players");
                WrathoftheEmperorMonsters = r.ReadDouble("Monsters");
                WrathoftheEmperorPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #endregion
        #region Warrior
        #region WaveofBlood
        public static string WaveofBloodSkillName = "";
        public static double WaveofBloodPlayers;
        public static double WaveofBloodMonsters;
        public static double WaveofBloodPoles;
        public static void WaveofBloodTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "WaveofBlood");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                WaveofBloodSkillName = r.ReadString("SkillName");
                WaveofBloodPlayers = r.ReadDouble("Players");
                WaveofBloodMonsters = r.ReadDouble("Monsters");
                WaveofBloodPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #endregion
        #region Pirate
        #region BladeTempest
        public static string BladeTempestSkillName = "";
        public static double BladeTempestPlayers;
        public static double BladeTempestMonsters;
        public static double BladeTempestPoles;
        public static void BladeTempestTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "BladeTempest");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                BladeTempestSkillName = r.ReadString("SkillName");
                BladeTempestPlayers = r.ReadDouble("Players");
                BladeTempestMonsters = r.ReadDouble("Monsters");
                BladeTempestPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region GaleBomb
        public static string GaleBombSkillName = "";
        public static double GaleBombPlayers;
        public static double GaleBombMonsters;
        public static double GaleBombPoles;
        public static void GaleBombTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "GaleBomb");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                GaleBombSkillName = r.ReadString("SkillName");
                GaleBombPlayers = r.ReadDouble("Players");
                GaleBombMonsters = r.ReadDouble("Monsters");
                GaleBombPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region EagleEye
        public static string EagleEyeSkillName = "";
        public static double EagleEyePlayers;
        public static double EagleEyeMonsters;
        public static double EagleEyePoles;
        public static void EagleEyeTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "EagleEye");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                EagleEyeSkillName = r.ReadString("SkillName");
                EagleEyePlayers = r.ReadDouble("Players");
                EagleEyeMonsters = r.ReadDouble("Monsters");
                EagleEyePoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #endregion
        #region Trojan
        #region FastBlade
        public static string FastBladeSkillName = "";
        public static double FastBladePlayers;
        public static double FastBladeMonsters;
        public static double FastBladePoles;
        public static void FastBladeTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "FastBlade");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                FastBladeSkillName = r.ReadString("SkillName");
                FastBladePlayers = r.ReadDouble("Players");
                FastBladeMonsters = r.ReadDouble("Monsters");
                FastBladePoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region ScentSword
        public static string ScentSwordSkillName = "";
        public static double ScentSwordPlayers;
        public static double ScentSwordMonsters;
        public static double ScentSwordPoles;
        public static void ScentSwordTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "ScentSword");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                ScentSwordSkillName = r.ReadString("SkillName");
                ScentSwordPlayers = r.ReadDouble("Players");
                ScentSwordMonsters = r.ReadDouble("Monsters");
                ScentSwordPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region Rage
        public static string RageSkillName = "";
        public static double RagePlayers;
        public static double RageMonsters;
        public static double RagePoles;
        public static void RageTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "Rage");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                RageSkillName = r.ReadString("SkillName");
                RagePlayers = r.ReadDouble("Players");
                RageMonsters = r.ReadDouble("Monsters");
                RagePoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region Hercules
        public static string HerculesSkillName = "";
        public static double HerculesPlayers;
        public static double HerculesMonsters;
        public static double HerculesPoles;
        public static void HerculesTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "Hercules");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                HerculesSkillName = r.ReadString("SkillName");
                HerculesPlayers = r.ReadDouble("Players");
                HerculesMonsters = r.ReadDouble("Monsters");
                HerculesPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region FatalCross
        public static string FatalCrossSkillName = "";
        public static double FatalCrossPlayers;
        public static double FatalCrossMonsters;
        public static double FatalCrossPoles;
        public static void FatalCrossTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "FatalCross");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                FatalCrossSkillName = r.ReadString("SkillName");
                FatalCrossPlayers = r.ReadDouble("Players");
                FatalCrossMonsters = r.ReadDouble("Monsters");
                FatalCrossPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #endregion
        #region Taoist
        #region Thunder
        public static string ThunderSkillName = "";
        public static double ThunderPlayers;
        public static double ThunderMonsters;
        public static double ThunderPoles;
        public static void ThunderTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "Thunder");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                ThunderSkillName = r.ReadString("SkillName");
                ThunderPlayers = r.ReadDouble("Players");
                ThunderMonsters = r.ReadDouble("Monsters");
                ThunderPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region Fire
        public static string FireSkillName = "";
        public static double FirePlayers;
        public static double FireMonsters;
        public static double FirePoles;
        public static void FireTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "Fire");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                FireSkillName = r.ReadString("SkillName");
                FirePlayers = r.ReadDouble("Players");
                FireMonsters = r.ReadDouble("Monsters");
                FirePoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region Tornado
        public static string TornadoSkillName = "";
        public static double TornadoPlayers;
        public static double TornadoMonsters;
        public static double TornadoPoles;
        public static void TornadoTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "Tornado");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                TornadoSkillName = r.ReadString("SkillName");
                TornadoPlayers = r.ReadDouble("Players");
                TornadoMonsters = r.ReadDouble("Monsters");
                TornadoPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #endregion
        #region Archer
        #region DaggerStorm
        public static string DaggerStormSkillName = "";
        public static double DaggerStormPlayers;
        public static double DaggerStormMonsters;
        public static double DaggerStormPoles;
        public static void DaggerStormTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "DaggerStorm");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                DaggerStormSkillName = r.ReadString("SkillName");
                DaggerStormPlayers = r.ReadDouble("Players");
                DaggerStormMonsters = r.ReadDouble("Monsters");
                DaggerStormPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #endregion
        #region Weapons
        #region Phoenix
        public static string PhoenixSkillName = "";
        public static double PhoenixPlayers;
        public static double PhoenixMonsters;
        public static double PhoenixPoles;
        public static void PhoenixTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "Phoenix");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                PhoenixSkillName = r.ReadString("SkillName");
                PhoenixPlayers = r.ReadDouble("Players");
                PhoenixMonsters = r.ReadDouble("Monsters");
                PhoenixPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region BlisteringWave
        public static string MortalWoundSkillName = "";
        public static double MortalWoundPlayers;
        public static double MortalWoundMonsters;
        public static double MortalWoundPoles;
        public static void MortalWoundTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "MortalWound");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                MortalWoundSkillName = r.ReadString("SkillName");
                MortalWoundPlayers = r.ReadDouble("Players");
                MortalWoundMonsters = r.ReadDouble("Monsters");
                MortalWoundPoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #region BlisteringWave
        public static string BlisteringWaveSkillName = "";
        public static double BlisteringWavePlayers;
        public static double BlisteringWaveMonsters;
        public static double BlisteringWavePoles;
        public static void BlisteringWaveTime()
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack").Where("SkillName", "BlisteringWave");
            Database.MySqlReader r = new Database.MySqlReader(cmd);
            if (r.Read())
            {
                BlisteringWaveSkillName = r.ReadString("SkillName");
                BlisteringWavePlayers = r.ReadDouble("Players");
                BlisteringWaveMonsters = r.ReadDouble("Monsters");
                BlisteringWavePoles = r.ReadDouble("Poles");
            }
            r.Close();
            r.Dispose();
        }
        #endregion
        #endregion
        public static void Load()
        {
            using (var cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("skillsattack"))
            using (var reader = new MySqlReader(cmd))
            {
                while (reader.Read())
                {
                    Console.WriteLine("------------------------------------------", ConsoleColor.Green);
                    Console.WriteLine("SkillsAttack Loading");
                    #region Ninja
                    TwilightDanceTime();
                    SuperTwofoldBladeTime();
               
                    MortalDragTime();
                    #endregion
                    #region WindWalker
                    OmnipotenceTime();
                    RageofWarTime();
                    BurntFrostTime();
                    SwirlingStormTime();
                    ThundercloudTime();
                    ThunderboltTime();
                    TripleBlastsTime();
                    AngerofStomperTime();
                    HorrorofStomperTime();
                    PeaceofStomperTime();
                    SectorTime();
                    CircleTime();
                    RectangleTime();
                    #endregion
                    #region DragonWarrior
                    DragonCycloneTime();
                    DragonSlashTime();
                    CrackingSwipeTime();
                    SplittingSwipeTime();
                    SpeedKickTime();
                    ViolentKickTime();
                    StormKickTime();
                    AirKickTime();
                    #endregion
                    #region Monk
                    RadiantPalmTime();
                    WhirlwindKickTime();
                    InfernalEchoTime();
                    WrathoftheEmperorTime();
                    #endregion
                    #region Warrior
                    WaveofBloodTime();
                    #endregion
                    #region Pirate
                    BladeTempestTime();
                    GaleBombTime();
                    EagleEyeTime();
                    #endregion
                    #region Trojan
                    FastBladeTime();
                    ScentSwordTime();
                    RageTime();
                    HerculesTime();
                    FatalCrossTime();
                    #endregion
                    #region Taoist
                    ThunderTime();
                    FireTime();
                    TornadoTime();
                    #endregion
                    #region Archer
                    DaggerStormTime();
                    #endregion
                    #region Weapons
                    PhoenixTime();
                    BlisteringWaveTime();
                    #endregion
                    return;
                }
            }
        }
    }
}