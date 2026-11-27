using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KhaledMohamed.Network.GamePackets;
namespace KhaledMohamed.Game.ConquerStructures
{
    public class Daily
    {
        public static bool DailyPks = false;
        public static ushort Map = 8877;
        public static bool signup = false;
        public static int howmanyinmap = 0;
        public static int howmanyinmap22 = 0;
        public static int howmanyinmap23 = 0;
        public static int howmanyinmap24 = 0;
        public static int howmanyinmap29 = 0;
        public static int howmanyinmap53 = 0;
        public static int howmanyinmap25 = 0;
        public static int howmanyinmap2 = 0;
        public static int howmanyinmap12 = 0;
        public static int howmanyinmap3 = 0;
        public static int howmanyinmap11 = 0;
        public static int howmanyinmap10 = 0;
        public static int howmanyinmap52 = 0;
        public static int howmanyinmap16 = 0;
        public static int howmanyinmap17 = 0;
        public static int howmanyinmap19 = 0;
        public static int TopDlClaim = 0;
        public static int TopGlClaim = 0;
        public static void AddDl()
        {
            TopDlClaim++;
            //return;
        }
        public static void AddGl()
        {
            TopGlClaim++;
            //return;
        }
        public static void CheackAlive22()
        {
            howmanyinmap22 = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 3691 && client.Entity.Hitpoints >= 1)
                {
                    howmanyinmap22 += 1;
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Entitys Alive in Nobility King: " + howmanyinmap22 + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);
                }
            }
        }
        public static void CheackAlive16()
        {
            howmanyinmap16 = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 1365 && client.Entity.Hitpoints >= 1)
                {
                    howmanyinmap16 += 1;
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Entitys Alive in MSConquerHostess: " + howmanyinmap16 + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);
                }

            }
        }

        public static void CheackAlive17()
        {
            howmanyinmap17 = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 1366 && client.Entity.Hitpoints >= 1)
                {
                    howmanyinmap17 += 1;
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Entitys Alive in MRConquerHost: " + howmanyinmap17 + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);
                }

            }
        }
        public static void CheackAlive19()
        {
            howmanyinmap19 = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 2233 && client.Entity.Hitpoints >= 1)
                {
                    howmanyinmap19 += 1;
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Entitys Alive in TeamOfWar Now: " + howmanyinmap19 + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);
                }

            }
        }
        public static void CheackAlive25()
        {
            howmanyinmap25 = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 3073 && client.Entity.Hitpoints >= 1)
                {
                    howmanyinmap25 += 1;
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Entitys Alive in KillerWar: " + howmanyinmap25 + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);
                }
            }
        }
        public static void CheackAlive24()
        {
            howmanyinmap24 = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 3693 && client.Entity.Hitpoints >= 1)
                {
                    howmanyinmap24 += 1;
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Entitys Alive in Nobility Duke: " + howmanyinmap24 + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);
                }
            }
        }
        public static void CheackAlive23()
        {
            howmanyinmap23 = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 3692 && client.Entity.Hitpoints >= 1)
                {
                    howmanyinmap23 += 1;
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Entitys Alive in Nobility Prince: " + howmanyinmap23 + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);
                }
            }
        }
        public static void CheackAlive29()
        {
            howmanyinmap29 = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 3694 && client.Entity.Hitpoints >= 1)
                {
                    howmanyinmap29 += 1;
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Entitys Alive in Nobility Earl: " + howmanyinmap29 + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);
                }
            }
        }
        public static void CheackAlive53()
        {
            howmanyinmap53 = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 3071 && client.Entity.Hitpoints >= 1)
                {
                    howmanyinmap53 += 1;
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Entitys Alive in BlackName Now: " + howmanyinmap53 + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);
                }

            }
        }
        public static void CheackAlive10()
        {
            howmanyinmap10 = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 1701 && client.Entity.Hitpoints >= 1)
                {
                    howmanyinmap10 += 1;
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Entitys Alive in TopMaster Now: " + howmanyinmap10 + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);
                }

            }
        }
        public static void CheackAlive52()
        {
            howmanyinmap52 = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 3070 && client.Entity.Hitpoints >= 1)
                {
                    howmanyinmap52 += 1;
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Entitys Alive in HorsePk Now: " + howmanyinmap52 + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);
                }

            }
        }
        public static void CheackAlive11()
        {
            howmanyinmap11 = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 1702 && client.Entity.Hitpoints >= 1)
                {
                    howmanyinmap11 += 1;
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Entitys Alive in TopConquer Now: " + howmanyinmap11 + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);
                }

            }
        }
        public static void CheackAlive()
        {
            howmanyinmap = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 8877 && client.Entity.Hitpoints >= 1)
                {
                    howmanyinmap += 1;
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Entitys Alive in DailyPk Now: " + howmanyinmap + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);
                }

            }
        }
        public static void CheackAlive2()
        {
            howmanyinmap2 = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 3333 && client.Entity.Hitpoints >= 1)
                {
                    howmanyinmap2 += 1;
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Entitys Alive in LastManStanding: " + howmanyinmap2 + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);
                }

            }
        }
        public static void CheackAlive3()
        {
            howmanyinmap12 = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 3333 && client.Entity.Hitpoints >= 1)
                {
                    howmanyinmap12 += 1;
                    KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Entitys Alive in LastManStanding: " + howmanyinmap2 + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);
                }

            }
        }
        public static void CheackSpouse()
        {
            howmanyinmap3 = 0;
            foreach (Client.GameState client in Program.Values)
            {
                if (client.Entity.MapID == 1090 && client.Entity.Hitpoints >= 1)
                {
                    if (client.Entity.Body == 1003 || client.Entity.Body == 1004)
                    {
                        howmanyinmap3 += 1;
                        KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("Teams Alive in CouplesPk: " + howmanyinmap3 + " ", System.Drawing.Color.Black, KhaledMohamed.Network.GamePackets.Message.FirstRightCorner), Program.Values);

                    }
                }
            }
        }
        public static void SignUp()
        {
            foreach (Client.GameState client in Program.Values)
                if (DateTime.Now.Minute == 00 && signup == false && client.Entity.Class >= 10 && client.Entity.Class <= 15)
                {
                    signup = true;
                    DailyPks = true;
                    client.Entity.Status = 0;
                    client.Entity.RemoveFlag(KhaledMohamed.Network.GamePackets.Update.Flags.TopTrojan);
                }
        }


        public static void End()
        {
            if (DateTime.Now.Minute == 30)
            {
                //signup = false;
                //DailyPks = false;
                foreach (Client.GameState client in Program.Values)
                {
                    if (DateTime.Now.Minute == 30)
                    {
                        client.Entity.ConquerPoints += 150;
                        KhaledMohamed.Kernel.SendWorldMessage(new KhaledMohamed.Network.GamePackets.Message("[PhoenixCo]: Daily Has Ended Come Next Hour ", System.Drawing.Color.Red, KhaledMohamed.Network.GamePackets.Message.TopLeft), Program.Values);
                    }
                    if (client.Entity.MapID == 8877)
                    {
                        client.Entity.Teleport(1002, 400, 400);
                    }
                    client.Entity.RemoveFlag(Update.Flags.Flashy);
                }
            }
        }
    }
}
