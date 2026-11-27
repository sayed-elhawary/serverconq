using System;
using System.Linq;
using KhaledMohamed.Network.GamePackets;

namespace KhaledMohamed.Game.Features.Tournaments
{
    public unsafe class HeroOfGame
    {
        public HeroOfGame()
        {
            open = false;
        }
        public void CheakUp()
        {
            if (DateTime.Now.Minute == 30 && !open)
            {
                Start();
            }
        }
        uint Secounds = 0;
        private IDisposable Subscribe;
        bool open = false;
        bool SendInvitation = false;
        public void Start()
        {
            if (!open)
            {
                Secounds = 0;
                SendInvitation = false;
                open = true;
                Subscribe = World.Subscribe(Work, 1000);
            }
        }
        public void SendMapMessage(string packet)
        {
            var data = new Network.GamePackets.Message(packet, System.Drawing.Color.Yellow, Network.GamePackets.Message.Center);
            var MapDictionary = Kernel.GamePool.Values.Where(p => p.Entity.MapID == 1507).ToArray();
            foreach (var client in MapDictionary)
            {
                client.Send(data);
            }
        }
        public int CkeckUPAlive()
        {
            int Count = 0;
            var MapDictionary = Kernel.GamePool.Values.Where(p => p.Entity.MapID == 1507).ToArray();
            foreach (var client in MapDictionary)
            {
                if (client.Entity.Hitpoints > 0)
                    Count++;
            }
            return Count;
        }
        public void Close()
        {
            open = false;
            Subscribe.Dispose();
        }
        public void Work(int time)
        {
            if (!SendInvitation)
            {
                Kernel.SendWorldMessage(new Message(" Hero OF Game has begun! Would you like to join?.", System.Drawing.Color.Black, Message.Talk), Program.Values);
                foreach (Client.GameState GameClient in Kernel.GamePool.Values)
                    GameClient.MessageBox("Hero OF Game has begun! Would you like to join [Prize: [50.000] ConquerPoints]?",
                          (p) => { p.Entity.Teleport(1507, 96, 113); }, null, 60);
                SendInvitation = true;
            }
            else
            {
                if (open)
                {
                    if (Secounds == 30)
                        SendMapMessage("Hero Of Game will start in 30 Secounds");
                    else if (Secounds == 40)
                        SendMapMessage("Hero Of Game will start in 20 Secounds");
                    else if (Secounds == 50)
                        SendMapMessage("Hero Of Game will start in 10 Secounds");
                    else if (Secounds == 55)
                        SendMapMessage("Hero Of Game will start in 5 Secounds");
                    else if (Secounds == 58)
                        SendMapMessage("Hero Of Game will start in 3 Secounds");
                    else if (Secounds == 60)
                    {
                        var MapDictionary = Kernel.GamePool.Values.Where(p => p.Entity.MapID == 1507).ToArray();
                        foreach (var client in MapDictionary)
                        {
                            client.Entity.AllowToAttack = true;
                        }
                        SendMapMessage("Fight !");
                    }
                    else if (Secounds > 60)
                    {
                        byte[] Messaje = new Network.GamePackets.Message("Alive Players : [ " + CkeckUPAlive() + " ]", System.Drawing.Color.Yellow, Network.GamePackets.Message.FirstRightCorner).ToArray();
                        var MapDictionar = Kernel.GamePool.Values.Where(p => p.Entity.MapID == 1507).ToArray();
                        foreach (var client in MapDictionar)
                            client.Send(Messaje);
                        if (CkeckUPAlive() == 1)
                        {
                            var client = Kernel.GamePool.Values.SingleOrDefault(p => p.Entity.MapID == 1507 && p.Entity.Hitpoints > 0);
                            if (client != null)
                            {
                                Game.Statue statue = new Statue(client.Entity.SpawnPacket);
                                #region Prize
                                client.Entity.ConquerPoints += 50000;
                                client.Entity.OnlinePoints += 100;
                                #endregion
                                #region Top
                                new Game.Statue(client.Entity.SpawnPacket);
                                client.Entity.AddTopStatus((ulong)Network.GamePackets.Update.Flags3.Champion_130, 3, DateTime.Now.AddMinutes(60).AddMinutes(-1));
                                #endregion
                                Game.Entity.SendWorldMessage("Congratulation ! " + client.Entity.Name + " win the Hero OF Game, he receice 50.000 Conquerpoint and 100 OnlinePoint");
                                Close();
                            }
                            foreach (var player in Kernel.GamePool.Values)
                            {
                                if (player.Entity.MapID == 1507)
                                    player.Entity.Teleport(1002, 289, 304);
                                player.Entity.AllowToAttack = false;
                            }
                        }
                        else if (CkeckUPAlive() == 0)
                        {
                            Close();
                        }
                    }
                    Secounds++;
                }
            }
        }
    }
}
