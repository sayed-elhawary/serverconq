using KhaledMohamed.Network.GamePackets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KhaledMohamed.Game.Features;
using KhaledMohamed.Copra;

namespace KhaledMohamed.Game.Features
{
    public class PlanderWar
    {
        public PlanderWar()
        {
            open = false;
        }
        public void StartWar()
        {
            if (!open)
            {
                Start();
            }
        }
        public bool CheckClose()
        {
            if (DateTime.Now.Hour == 18 && DateTime.Now.Minute == 00 && open == true)
                return true;
            return false;
        }
        private IDisposable Subscribe;
        public static bool open = false;
        bool SendInvitation = false;
        public static void GetGold(Client.GameState client)
        {
            var Gold = Kernel.Random.Next(1, 10);
            client.ProgressBar = new ProgressBar(client, "Get " + Gold + " GoldBricks", p =>
            {
                p.Entity.PlanderP = (uint)Gold;
                _String str = new Network.GamePackets._String(true)
                {
                    Type = _String.Effect,
                    UID = p.Entity.UID
                };
                str.Texts.Add("accession3");
                str.Texts.Add("end_task");
                p.SendScreen(str.ToArray(), true);
            }, "Done", 5);
        }
        public void Start()
        {
            if (!open)
            {
                SendInvitation = false;
                open = true;
                Subscribe = World.Subscribe(Work, 1000);
            }
        }
        public void Close()
        {
            foreach (var client in Kernel.GamePool.Values.Where(U => U.Union != null && U.Entity.OnUnionWar == true))
            {
                client.Entity.PlanderP = 0;
                client.Entity.PKMode = Enums.PKMode.Capture;
                client.Send(new Data(true)
                {
                    UID = client.Entity.UID,
                    ID = Data.ChangePKMode,
                    dwParam = (uint)client.Entity.PKMode
                });
            }
            KhaledMohamed.Network.GamePackets.Union.UnionClass.UpGradeUnion();
            open = false;
            Subscribe.Dispose();
        }
        public void Work(int time)
        {
            if (!SendInvitation)
            {
                foreach (var client in Kernel.GamePool.Values.Where(U => U.Union != null))
                {
                    if (!client.InQualifier() && client.PokerPlayer != null && client.PlayRouletteUID == 0 && client.Map.BaseID != 6001 && client.Map.BaseID != 6000 && !client.Entity.Dead)
                    {
                        Network.GamePackets.AutoInvite alert = new Network.GamePackets.AutoInvite
                        {
                            InviteID = 10573,
                            Countdown = 60,
                            Action = 1
                        };
                        client.Entity.InviteID = 10573;
                        client.Send(alert.ToArray());
                    }
                }
                SendInvitation = true;
            }
            else
            {
                if (CheckClose() == true)
                {
                    Close();
                }
            }
        }
    }
}
