using System;
using System.Collections.Generic;
using System.Text;
using KhaledMohamed.Client;
using KhaledMohamed.Database;
using KhaledMohamed.Network.GamePackets;
using KhaledMohamed.Interfaces;
using System.IO;

namespace KhaledMohamed.Game
{
    public class Challenge
    {
        public const int Rounds = 10;

        public GameState EntityOne, EntityTwo;
        public Map FightLocation;
        public uint Wager;
        public bool Inside;
        private bool done;

        public Challenge(GameState challenger, GameState challenged)
        {
            EntityOne = challenger;
            EntityTwo = challenged;
            if (EntityOne.Challenge == null && EntityTwo.Challenge == null)
            {
                /*if (EntityTwo.WarehousePW == 0)
                {
                    EntityTwo.MessageBox("You have been summoned to fight against someone, but for that you need to set a warehouse password first.", null, null);
                    EntityOne.Send(EntityTwo.Entity.Name + " doesn't have a warehouse password set. The fight cannot happen.");
                    return;
                }*/
                EntityOne.Challenge = EntityTwo.Challenge = this;
                EntityOne.ChallengeScore = EntityTwo.ChallengeScore = 0;

                FightLocation = Kernel.Maps[700].MakeDynamicMap();

                if (MonsterInformation.MonsterInformations.ContainsKey(MonsterInformation.ReviverID))
                {
                    MonsterInformation mi = MonsterInformation.MonsterInformations[MonsterInformation.ReviverID];
                    for (int i = -1; i < 1; i++)
                    {
                        for (int j = -1; j < 1; j++)
                        {
                            Entity reviver = new Entity(EntityFlag.Monster, false);
                            mi.RespawnTime = 0;
                            mi.BoundX = (ushort)(40 + i * -20);
                            mi.BoundY = (ushort)(40 + j * -20);

                            reviver.MapObjType = MapObjectType.Monster;
                            reviver.MonsterInfo = mi.Copy();
                            reviver.MonsterInfo.Owner = reviver;
                            reviver.Name = mi.Name;
                            reviver.MinAttack = mi.MinAttack;
                            reviver.MaxAttack = reviver.MagicAttack = mi.MaxAttack;
                            reviver.Hitpoints = reviver.MaxHitpoints = mi.Hitpoints;
                            reviver.Body = mi.Mesh;
                            reviver.Level = mi.Level;
                            reviver.UID = FightLocation.EntityUIDCounter.Next;
                            reviver.MapID = FightLocation.ID;
                            reviver.SendUpdates = true;
                            reviver.X = mi.BoundX;
                            reviver.Y = mi.BoundY;

                            FightLocation.AddEntity(reviver);
                        }
                    }
                }
            }
        }

        public static void Create(GameState challenger, GameState challenged)
        {
            Challenge challange = new Challenge(challenger, challenged);
        }

        private void VerifyPasswords()
        {
            if (EntityOne.Trade != null || EntityTwo.Trade != null)
                return;
            EntityOne.VerifiedChallenge = true;
            EntityOne.VerifyChallengeCount = 0;
            if (EntityOne.Challenge.EntityOne.VerifiedChallenge && EntityOne.Challenge.EntityTwo.VerifiedChallenge)
                EntityOne.Challenge.Import();

            EntityTwo.VerifiedChallenge = true;
            EntityTwo.VerifyChallengeCount = 0;
            if (EntityTwo.Challenge.EntityOne.VerifiedChallenge && EntityTwo.Challenge.EntityTwo.VerifiedChallenge)
                EntityTwo.Challenge.Import();

            if (EntityOne.VerifiedChallenge && EntityTwo.VerifiedChallenge)
                Import();
            /*if (EntityOne.WarehousePW != 0)
            {
                EntityOne.VerifiedChallenge = false;
                EntityOne.VerifyChallengeCount = 0;
                EntityOne.QCorrect = p =>
                {
                    p.VerifiedChallenge = true;
                    if (p.Challenge.EntityOne.VerifiedChallenge && p.Challenge.EntityTwo.VerifiedChallenge)
                        p.Challenge.Import();
                };
                EntityOne.QWrong = p =>
                {
                    p.VerifyChallengeCount++;
                    if (p.VerifyChallengeCount >= 3)
                    {
                        p.Send("Failed to authenticate! The challenge is destroyed.");
                        p.Challenge.Crash();
                        return;
                    }
                    p.Question("What's your warehouse password?", EntityOne.WarehousePW);

                };
                EntityOne.Question("What's your warehouse password?", EntityOne.WarehousePW);
            }
            else
                EntityOne.VerifiedChallenge = true;
            if (EntityTwo.WarehousePW != 0)
            {
                EntityTwo.VerifiedChallenge = false;
                EntityTwo.VerifyChallengeCount = 0;
                EntityTwo.QCorrect = p =>
                {
                    p.VerifiedChallenge = true;
                    if (p.Challenge.EntityOne.VerifiedChallenge && p.Challenge.EntityTwo.VerifiedChallenge)
                        p.Challenge.Import();
                };
                EntityTwo.QWrong = p =>
                {
                    p.VerifyChallengeCount++;
                    if (p.VerifyChallengeCount >= 3)
                    {
                        p.Send("Failed to authenticate! The challenge is destroyed.");
                        p.Challenge.Crash();
                        return;
                    }
                    p.Question("What's your warehouse password?", EntityTwo.WarehousePW);

                };
                EntityTwo.Question("What's your warehouse password?", EntityTwo.WarehousePW);
            }
            else
                EntityTwo.VerifiedChallenge = true;
            if (EntityOne.VerifiedChallenge && EntityTwo.VerifiedChallenge)
                Import();*/
        }

        private void Crash()
        {
            EntityOne = EntityTwo = null;
            FightLocation.Dispose();
        }

        public void Import()
        {
            if (EntityOne.Entity.ConquerPoints >= Wager && EntityTwo.Entity.ConquerPoints >= Wager)
            {
                if ((EntityOne.Online && EntityTwo.Online) && (EntityOne.Challenge.Inside == false && EntityTwo.Challenge.Inside == false))
                {
                    injectEntity(EntityOne);
                    injectEntity(EntityTwo);

                    Inside = true;

                    sendScores();
                }
            }
            else
            {
                if (EntityOne.Entity.ConquerPoints < Wager)
                {
                    EntityOne.Send("You don't have enough money to fight this fight!");
                    EntityTwo.Send("he don't have enough money to fight this fight!");
                }
                else
                {
                    EntityTwo.Send("You don't have enough money to fight this fight!");
                    EntityOne.Send("he don't have enough money to fight this fight!");
                }
            }
        }
        private void injectEntity(GameState Entity)
        {
            Time32 now = Time32.Now;
            var coordinates = FightLocation.RandomCoordinates();
            Entity.Entity.Teleport(FightLocation.BaseID, FightLocation.ID, coordinates.Item1, coordinates.Item2);
            Entity.Challenge.Inside = true;
            Entity.Time(10);
            Entity.CantAttack = now.AddSeconds(10);
            Entity.Entity.BringToLife();
            Entity.Entity.ConquerPoints -= Wager / 2;
            Entity.Entity.PrevPKMode = Entity.Entity.PKMode;
            Entity.Entity.PKMode = Game.Enums.PKMode.PK;
            Entity.Send(new Data(true) { UID = Entity.Entity.UID, ID = Data.ChangePKMode, dwParam = (uint)Entity.Entity.PKMode });
            Entity.Entity.OnDeath = p =>
            {
                if (p != null && p.Owner != null && p.Owner.Challenge != null)
                {
                    p.Owner.ChallengeScore++;
                    p.Owner.Challenge.sendScores();
                    p.Owner.Challenge.processScores();
                }
            };
        }

        public void End(GameState loser)
        {
            ChanllengeEnd(Opponent(loser), loser);
        }
        public GameState Opponent(GameState Entity)
        {
            if (EntityOne.Entity.UID == Entity.Entity.UID)
                return EntityTwo;
            return EntityOne;
        }
        private void processScores()
        {
            float scoreOne = EntityTwo.ChallengeScore,
                scoreTwo = EntityOne.ChallengeScore;
            if (scoreOne + scoreTwo != Rounds)
            {
                if (scoreOne - scoreTwo >= Rounds / 2 + 1)
                {
                    end(EntityOne, EntityTwo);
                }
                else if (scoreTwo - scoreOne >= Rounds / 2 + 1)
                {
                    end(EntityTwo, EntityOne);
                }
            }
            else
            {
                if (scoreOne > scoreTwo)
                {
                    end(EntityOne, EntityTwo);
                }
                else
                {
                    end(EntityTwo, EntityOne);
                }
            }
        }
        private void sendScores()
        {
            sendInside(new Message("----- 1 vs 1 -----", Message.FirstRightCorner));
            sendInside(new Message("-*_*- Scores -*_*-", Message.ContinueRightCorner));
            sendInside(new Message(EntityOne.Entity.Name + ": " + EntityTwo.ChallengeScore, Message.ContinueRightCorner));
            sendInside(new Message(EntityTwo.Entity.Name + ": " + EntityOne.ChallengeScore, Message.ContinueRightCorner));
        }
        private void sendInside(IPacket packet)
        {
            EntityOne.Send(packet);
            EntityTwo.Send(packet);
        }
        private void end(GameState winner, GameState loser)
        {
            if (!done)
            {
                done = true;
                File.AppendAllText("challenge.txt", winner.Entity.Name + " vs " + loser.Entity.Name + " for " + Wager + ". Winner: " + winner.Entity.Name + "\r\n");
                File.AppendAllText("challenge.txt", winner.Entity.Name + " Cps : " + winner.Entity.ConquerPoints + " && " + loser.Entity.Name + ". Cps: " + loser.Entity.ConquerPoints + "\r\n" + "\r\n");

                winner.ChallengeScore = loser.ChallengeScore = 0;

                if (winner.Challenge.Inside && loser.Challenge.Inside)
                    winner.Entity.ConquerPoints += Wager;
                else
                    winner.MessageBox("The challanged has Crashed.", null, null, 5);
                File.AppendAllText("challenge.txt", winner.Entity.Name + " Cps : " + winner.Entity.ConquerPoints + " && " + loser.Entity.Name + ". Cps: " + loser.Entity.ConquerPoints + "\r\n");
                File.AppendAllText("challenge.txt", "-----------------------------------" + "\r\n");

                winner.Entity.Teleport(1002, 300, 278);
                loser.Entity.Teleport(1002, 300, 278);
                winner.Challenge = loser.Challenge = null;

                //winner.Challenge.Inside = false;
                //loser.Challenge.Inside = false;

                winner.Entity.PKMode = winner.Entity.PrevPKMode;
                winner.Send(new Data(true) { UID = winner.Entity.UID, ID = Data.ChangePKMode, dwParam = (uint)winner.Entity.PKMode });
                loser.Entity.PKMode = loser.Entity.PrevPKMode;
                loser.Send(new Data(true) { UID = loser.Entity.UID, ID = Data.ChangePKMode, dwParam = (uint)loser.Entity.PKMode });

                var sign = new Game.Arena.ArenaSignup();
                sign.Stats = loser.ArenaStatistic;
                sign.DialogID = Game.Arena.ArenaSignup.MainIDs.Dialog;
                sign.OptionID = Game.Arena.ArenaSignup.DialogButton.Win;
                sign.Stats = winner.ArenaStatistic;
                winner.Send(sign.BuildPacket());
                sign.OptionID = Game.Arena.ArenaSignup.DialogButton.Lose;
                loser.Send(sign.BuildPacket());

                FightLocation.Dispose();

                winner.Entity.BringToLife();
                loser.Entity.BringToLife();
            }
        }

        private void ChanllengeEnd(GameState winner, GameState loser)
        {
            if (!done)
            {
                done = true;
                File.AppendAllText("challenge.txt", winner.Entity.Name + " vs " + loser.Entity.Name + " for " + Wager + ". Winner: " + winner.Entity.Name + "\r\n");
                File.AppendAllText("challenge.txt", winner.Entity.Name + " Cps : " + winner.Entity.ConquerPoints + " && " + loser.Entity.Name + ". Cps: " + loser.Entity.ConquerPoints + "\r\n" + "\r\n");

                winner.ChallengeScore = loser.ChallengeScore = 0;

                if (winner.Challenge.Inside && loser.Challenge.Inside)
                    winner.Entity.ConquerPoints += Wager;
                else
                    winner.MessageBox("The challanged has Crashed.", null, null, 5);
                File.AppendAllText("challenge.txt", winner.Entity.Name + " Cps : " + winner.Entity.ConquerPoints + " && " + loser.Entity.Name + ". Cps: " + loser.Entity.ConquerPoints + "\r\n");
                File.AppendAllText("challenge.txt", "-----------------------------------" + "\r\n");

                winner.Entity.Teleport(1002, 300, 278);
                loser.Entity.Teleport(1002, 300, 278);
                winner.Challenge = loser.Challenge = null;

                //winner.Challenge.Inside = false;
                //loser.Challenge.Inside = false;

                winner.Entity.PKMode = winner.Entity.PrevPKMode;
                winner.Send(new Data(true) { UID = winner.Entity.UID, ID = Data.ChangePKMode, dwParam = (uint)winner.Entity.PKMode });
                loser.Entity.PKMode = loser.Entity.PrevPKMode;
                loser.Send(new Data(true) { UID = loser.Entity.UID, ID = Data.ChangePKMode, dwParam = (uint)loser.Entity.PKMode });

                var sign = new Game.Arena.ArenaSignup();
                sign.Stats = loser.ArenaStatistic;
                sign.DialogID = Game.Arena.ArenaSignup.MainIDs.Dialog;
                sign.OptionID = Game.Arena.ArenaSignup.DialogButton.Win;
                sign.Stats = winner.ArenaStatistic;
                winner.Send(sign.BuildPacket());
                sign.OptionID = Game.Arena.ArenaSignup.DialogButton.Lose;
                loser.Send(sign.BuildPacket());

                FightLocation.Dispose();

                winner.Entity.BringToLife();
                loser.Entity.BringToLife();
            }
        }

        public void Send()
        {
            if (EntityTwo.Trade != null)
                return;
            EntityTwo.MessageBox(EntityOne.Entity.Name + " has challenged you to a 1vs1 fight! The wager is: " + Wager + " ConquerPoints! Winner gets it all. Do you accept!",
                p => { p.Challenge.VerifyPasswords(); },
                p => { p.Challenge.EntityOne.Send("The challanged has refused.", Message.Talk); }, 60);
        }
    }
}
