using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KhaledMohamed.Database;
using KhaledMohamed.Interfaces;
using KhaledMohamed.Network.GamePackets;


namespace KhaledMohamed.Game
{
    public class Calculations
    {
        public static double PointDirecton(double x1, double y1, double x2, double y2)
        {
            double direction = 0;

            double AddX = x2 - x1;
            double AddY = y2 - y1;
            double r = (double)Math.Atan2(AddY, AddX);

            if (r < 0) r += (double)Math.PI * 2;

            direction = 360 - (r * 180 / (double)Math.PI);
            return direction;
        }
        public static double PointDirectonRad(double x1, double y1, double x2, double y2)
        {
            double AddX = x2 - x1;
            double AddY = y2 - y1;
            double r = (double)Math.Atan2(AddY, AddX);

            return r;
        }
        public static double PointDirecton2(double x1, double y1, double x2, double y2)
        {
            double direction = 0;

            double AddX = x2 - x1;
            double AddY = y2 - y1;
            double r = (double)Math.Atan2(AddY, AddX);

            direction = (r * 180 / (double)Math.PI);
            return direction;
        }
        public static double RadianToDegree(double r)
        {
            if (r < 0) r += (double)Math.PI * 2;

            double direction = 360 - (r * 180 / (double)Math.PI);
            return direction;
        }
        public static double DegreeToRadian(double degr)
        {
            return degr * Math.PI / 180;
        }
        public static int PointDistance(double x1, double y1, double x2, double y2)
        {
            return (int)Math.Sqrt(((x1 - x2) * (x1 - x2)) + ((y1 - y2) * (y1 - y2)));
        }
        public static bool InBox(double x1, double y1, double x2, double y2, byte Range)
        {
            return (Math.Max(Math.Abs(x1 - x2), Math.Abs(y1 - y2)) <= Range);
        }
        public static uint Percent(Entity attacked, float percent)
        {
            return (uint)(attacked.Hitpoints * percent);
        }
        public static uint Percent(Entity attacked, double percent)
        {
            return (uint)(attacked.Hitpoints * percent);
        }
        public static uint Percent(int target, float percent)
        {
            return (uint)(target * percent);
        }
        public static void IsBreaking(Client.GameState client, ushort oldX, ushort oldY)
        {
            if (client.Entity.MapID == KhaledMohamed.Game.GuildWar.RightGate.MapID)
            {
                if (KhaledMohamed.Game.GuildWar.RightGate.Mesh == (270 + KhaledMohamed.Game.GuildWar.RightGate.Mesh % 10) && oldX >= KhaledMohamed.Game.GuildWar.RightGate.X && client.Entity.X <= KhaledMohamed.Game.GuildWar.RightGate.X && client.Entity.Y < KhaledMohamed.Game.GuildWar.LeftGate.Y)
                {
                    client.Entity.X = oldX;
                    client.Entity.Y = oldY;
                    client.Disconnect();
                    return;
                }

                if (KhaledMohamed.Game.GuildWar.LeftGate.Mesh == (240 + KhaledMohamed.Game.GuildWar.LeftGate.Mesh % 10) && oldY >= KhaledMohamed.Game.GuildWar.LeftGate.Y && client.Entity.Y <= KhaledMohamed.Game.GuildWar.LeftGate.Y && client.Entity.X < KhaledMohamed.Game.GuildWar.RightGate.X)
                {
                    client.Entity.X = oldX;
                    client.Entity.Y = oldY;
                    client.Disconnect();
                    return;
                }
            }
            if (client.Entity.MapID == KhaledMohamed.Game.SuperGuildWar.RightGate.MapID)
            {
                if (KhaledMohamed.Game.SuperGuildWar.RightGate.Mesh == (270 + KhaledMohamed.Game.SuperGuildWar.RightGate.Mesh % 10) && oldX >= KhaledMohamed.Game.SuperGuildWar.RightGate.X && client.Entity.X <= KhaledMohamed.Game.SuperGuildWar.RightGate.X && client.Entity.Y < KhaledMohamed.Game.SuperGuildWar.LeftGate.Y)
                {
                    client.Entity.X = oldX;
                    client.Entity.Y = oldY;
                    client.Disconnect();
                    return;
                }

                if (KhaledMohamed.Game.SuperGuildWar.LeftGate.Mesh == (240 + KhaledMohamed.Game.SuperGuildWar.LeftGate.Mesh % 10) && oldY >= KhaledMohamed.Game.SuperGuildWar.LeftGate.Y && client.Entity.Y <= KhaledMohamed.Game.SuperGuildWar.LeftGate.Y && client.Entity.X < KhaledMohamed.Game.SuperGuildWar.RightGate.X)
                {
                    client.Entity.X = oldX;
                    client.Entity.Y = oldY;
                    client.Disconnect();
                    return;
                }
            }
        }
    }
}
