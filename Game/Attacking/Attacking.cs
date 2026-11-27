using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Text;
using KhaledMohamed.Network.GamePackets;
using KhaledMohamed.Game.ConquerStructures;
using KhaledMohamed.Network;
using KhaledMohamed.Interfaces;
using System.Drawing;
using KhaledMohamed.Database;
using KhaledMohamed.Copra;
using KhaledMohamed.Game.Features.Tournaments;
namespace KhaledMohamed.Game.Attacking
{
    public class LayTrapThree
    {
        public struct coords
        {
            public int X;
            public int Y;
            public coords(double x, double y)
            {
                this.X = (int)x;
                this.Y = (int)y;
            }
        }
        public ushort X1 { get; set; }
        public ushort Y1 { get; set; }
        public ushort X2 { get; set; }
        public ushort Y2 { get; set; }
        public byte Direction { get; set; }
        public List<coords> LCoords;
        public byte MaxDistance = 18;
        public LayTrapThree(ushort X1, ushort X2, ushort Y1, ushort Y2, byte MaxDistance)
        {
            this.X1 = X1;
            this.Y1 = Y1;
            this.X2 = X2;
            this.Y2 = Y2;
            this.MaxDistance = MaxDistance;
            LCoords = LineCoords(X1, Y1, X2, Y2);
        }
        List<coords> LineCoords(ushort userx, ushort usery, ushort shotx, ushort shoty)
        {
            return linedda(userx, usery, shotx, shoty);
        }
        List<coords> linedda(int xa, int ya, int xb, int yb)
        {
            int dx = xb - xa, dy = yb - ya, steps, k;
            float xincrement, yincrement, x = xa, y = ya;
            if (Math.Abs(dx) > Math.Abs(dy))
                steps = Math.Abs(dx);
            else
                steps = Math.Abs(dy);
            xincrement = dx / (float)steps;
            yincrement = dy / (float)steps;
            List<coords> ThisLine = new List<coords>();
            ThisLine.Add(new coords(Math.Round(x), Math.Round(y)));
            for (k = 0; k < MaxDistance; k++)
            {
                x += xincrement;
                y += yincrement;
                ThisLine.Add(new coords(Math.Round(x), Math.Round(y)));
            }
            return GenerateTrapCoord(ThisLine);
        }
        List<coords> GenerateTrapCoord(List<coords> LineCoord)
        {
            List<coords> ThreeCoords = new List<coords>();
            for (int x = 3; x < LineCoord.Count; x += 5)
            {
                if (ThreeCoords.Count == 3)
                    break;
                if (LineCoord.Count > x)
                {
                    ThreeCoords.Add(LineCoord[x]);
                }
            }
            return ThreeCoords;
        }
    }
    public class FloorSpell
    {
        public Time32 Stamp = new Time32();
        public Network.GamePackets.FloorItem FloorPacket;
        public Database.SpellInformation DBSkill;
        public FloorSpell(uint ID, ushort X, ushort Y, ushort color, Database.SpellInformation _DBSkill, int MillisecondsStamp)
        {
            FloorPacket = new Network.GamePackets.FloorItem(true);
            FloorPacket.UID = Network.GamePackets.FloorItem.FloorUID.Next;
            FloorPacket.ItemID = ID;
            FloorPacket.X = X;
            FloorPacket.Y = Y;
            FloorPacket.ItemColor = (Enums.Color)color;
            FloorPacket.Type = Network.GamePackets.FloorItem.Effect;
            Stamp = Time32.Now.AddMilliseconds(MillisecondsStamp);
            DBSkill = _DBSkill;
        }
        public class ClientFloorSpells
        {
            public List<FloorSpell> Spells = new List<FloorSpell>();
            public Network.GamePackets.SpellUse SpellPacket;
            public Database.SpellInformation DBSkill;
            public ushort X;
            public ushort Y;
            public uint UID;
            private object SyncRoot;
            public ClientFloorSpells(uint _UID, ushort _X, ushort _Y, byte _LevelHu, Database.SpellInformation _DBSkill)
            {
                DBSkill = _DBSkill;
                SyncRoot = new object();
                X = _X;
                Y = _Y;
                UID = _UID;
            }
            public void CreateMsgSpell(uint Target)
            {
                SpellPacket = new Network.GamePackets.SpellUse(true);
                SpellPacket.Attacker = UID;
                SpellPacket.Attacker1 = Target;
                SpellPacket.X = X;
                SpellPacket.Y = Y;
                SpellPacket.SpellID = DBSkill.ID;
                SpellPacket.SpellLevel = DBSkill.Level;
            }
            public bool CheckInvocke(Time32 Now, FloorSpell spell)
            {
                if (Now > spell.Stamp)
                {
                    return true;
                }
                return false;
            }
            public void RemoveItem(FloorSpell item)
            {
                lock (SyncRoot)
                    Spells.Remove(item);
            }
            public void SendView(Client.GameState client)
            {
                client.SendScreen(SpellPacket, true);
            }
            public void AddItem(FloorSpell item)
            {
                lock (SyncRoot)
                    Spells.Add(item);
            }
        }
    }
}