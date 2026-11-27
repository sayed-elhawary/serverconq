
using System;
using System.Linq;
using System.Text;
using KhaledMohamed.Client;
using System.Collections.Generic;

namespace KhaledMohamed.Network.GamePackets
{
    public unsafe class Chi : Writer, Interfaces.IPacket
    {
        public const byte
        Unlock = 0,
        QueryInfo = 1,
        Study = 2,
        BuyStrength = 3,
        BuyStrength2 = 6;

        byte[] Buffer;
        public Chi(bool Create)
        {
            if (Create)
            {
                Buffer = new byte[8 + 16];
                Writer.WriteUInt16(16, 0, Buffer);
                Writer.WriteUInt16(2533, 2, Buffer);
            }
        }
        public uint UID
        {
            get { return BitConverter.ToUInt32(Buffer, 4); }
            set { WriteUInt32(value, 4, Buffer); }
        }
        public ushort Type
        {
            get { return BitConverter.ToUInt16(Buffer, 8); }
            set { WriteUInt16(value, 8, Buffer); }
        }
        public Game.Enums.ChiPowerType Mode
        {
            get { return (Game.Enums.ChiPowerType)Buffer[10]; }
            set { Buffer[10] = (byte)value; }
        }
        public uint dwParam
        {
            get { return BitConverter.ToUInt32(Buffer, 11); }
            set { WriteUInt32(value, 11, Buffer); }
        }
        public byte[] ToArray()
        {
            return Buffer;
        }
        public void Deserialize(byte[] buffer)
        {
            Buffer = buffer;
        }
        public void Send(Client.GameState client)
        {
            client.Send(Buffer);
        }
        private static void QueryChi(Chi chi, GameState client)
        {
            Client.GameState pClient;
            if (Kernel.GamePool.TryGetValue(chi.UID, out pClient))
                client.Send(new ChiPowers(true).Query(pClient, false));
        }
        public static void Process(byte[] packet, GameState client)
        {
            Chi chi = new Chi(false);
            chi.Deserialize(packet);
            switch (chi.Type)
            {
                case Chi.Unlock:
                    {
                        UnlockChi(chi, client);
                        break;
                    }
                case Chi.QueryInfo:
                    {
                        QueryChi(chi, client);
                        break;
                    }
                case Chi.Study:
                    {
                        StudyChi(chi, client);
                        break;
                    }
                case Chi.BuyStrength:
                    {
                        BuyStrengthChi(chi, client);
                        break;
                    }
                case Chi.BuyStrength2:
                    {
                        BuyStrengthChi2(chi, client);
                        break;
                    }
                default: Console.WriteLine("[Chi] Unknown Type: " + chi.Type + ""); break;
            }
        }
   
        public static void UnlockChi(Chi chi, GameState client)
        {
            if (chi.Mode == Game.Enums.ChiPowerType.Dragon)
                if (client.Entity.Level < 110)
                    return;
            if (chi.Mode == Game.Enums.ChiPowerType.Phoenix)
                if (client.Entity.Level < 110 || client.Entity.Reborn < 1 || client.ChiPowers.Count <= 0)
                    return;
                else if (client.ChiPowers[0].Points < 300)
                    return;
            if (chi.Mode == Game.Enums.ChiPowerType.Tiger)
                if (client.Entity.Level < 110 || client.Entity.Reborn < 2 || client.ChiPowers.Count <= 1)
                    return;
                else if (client.ChiPowers[1].Points < 300)
                    return;
            if (chi.Mode == Game.Enums.ChiPowerType.Turtle)
                if (client.Entity.Level < 110 || client.Entity.Reborn != 2 || client.ChiPowers.Count <= 2)
                    return;
                else if (client.ChiPowers[2].Points < 300)
                    return;

            if (client.ChiPoints >= 0)
            {
                foreach (var power in client.ChiPowers)
                    if (power.Power == chi.Mode)
                        return;
                StudyChi(chi, client);
                client.ChiPowers.Add(new Game.ConquerStructures.ChiPowerStructure(chi.Mode));
                client.Send(new ChiPowers(true).Query(client));
                Database.ChiTable.Save(client);
            }
        }
        public static Game.Enums.ChiAttribute test()
        {
            return (Game.Enums.ChiAttribute)Kernel.Random.Next(1, 14);
        }
        public static ushort ChiValue(Game.Enums.ChiAttribute attribute)
        {
            int max = Game.Enums.ChiMaxValues(attribute),
                min = Game.Enums.ChiMinValues(attribute);
            float baseDiff = max - min;
            baseDiff /= 10f;
            if (Kernel.Rate(4, 100)) return (ushort)Kernel.Random.Next((int)(max - baseDiff), max);
            else if (Kernel.Rate(10, 100)) return (ushort)Kernel.Random.Next((int)(max - 2 * baseDiff), (int)(max - baseDiff));
            else if (Kernel.Rate(1, 100)) return (ushort)Kernel.Random.Next((int)(max - 0 * baseDiff), (int)(max - baseDiff));
            else if (Kernel.Rate(40, 100)) return (ushort)Kernel.Random.Next((int)(max - 3 * baseDiff), (int)(max - 2 * baseDiff));
            else if (Kernel.Rate(3, 100)) return (ushort)Kernel.Random.Next((int)(max - 0 * baseDiff), (int)(max - 0 * baseDiff));
            else return (ushort)Kernel.Random.Next(min, max);
        }
        private static Game.Enums.ChiAttribute RandomChi()
        {
            return (Game.Enums.ChiAttribute)Kernel.Random.Next(1, 14);
        }
        private static bool CanKeepChiPower(Game.ConquerStructures.ChiPowerStructure strct, int attribute)
        {
            var attr = strct.Attributes;
            var att = attr[attribute];
            for (int i = 0; i < attr.Length; i++)
                if (i != attribute)
                    if (attr[i].Type == att.Type)
                        return false;
            return true;
        }
        private static void StudyChi(Chi chi, GameState client)
        {
            if (client.ChiPowers.Count >= (int)chi.Mode)
            {
                var powers = client.ChiPowers[(int)chi.Mode - 1];
                var attributes = powers.Attributes;
                uint cost = 50;
                if ((chi.dwParam & 0x1) == 0x1) cost += 50;
                if ((chi.dwParam & 0x2) == 0x2) cost += 50;
                if ((chi.dwParam & 0x4) == 0x4) cost += 50;
                if ((chi.dwParam & 0x8) == 0x8) cost += 50;
                if (client.ChiPoints >= cost)
                {
                    if ((chi.dwParam & 0x1) != 0x1)
                    {
                        do
                        {
                            attributes[0].Type = RandomChi();
                        } while (!CanKeepChiPower(powers, 0));
                        attributes[0].Value = ChiValue(attributes[0].Type);
                    }
                    if ((chi.dwParam & 0x2) != 0x2)
                    {
                        do
                        {
                            attributes[1].Type = RandomChi();
                        } while (!CanKeepChiPower(powers, 1));
                        attributes[1].Value = ChiValue(attributes[1].Type);
                    }
                    if ((chi.dwParam & 0x4) != 0x4)
                    {
                        do
                        {
                            attributes[2].Type = RandomChi();
                        } while (!CanKeepChiPower(powers, 2));
                        powers.Attributes[2].Value = ChiValue(attributes[2].Type);
                    }
                    if ((chi.dwParam & 0x8) != 0x8)
                    {
                        do
                        {
                            attributes[3].Type = RandomChi();
                        } while (!CanKeepChiPower(powers, 3));
                        powers.Attributes[3].Value = ChiValue(attributes[3].Type);
                    }
                    powers.CalculatePoints();
                    //  Database.ChiTable.Sort(chi.Mode);
                    powers.Power = chi.Mode;
                    client.Send(new ChiPowers(true).Query(client));
                    /*
                      #region update ranking
                      Database.ChiTable.ChiData[] array = null;
                      switch (chi.Mode)
                      {
                          case Game.Enums.ChiPowerType.Dragon:
                              array = Database.ChiTable.Dragon;
                              break;

                          case Game.Enums.ChiPowerType.Phoenix:
                              array = Database.ChiTable.Phoenix;
                              break;

                          case Game.Enums.ChiPowerType.Tiger:
                              array = Database.ChiTable.Tiger;
                              break;

                          case Game.Enums.ChiPowerType.Turtle:
                              array = Database.ChiTable.Turtle;
                              break;
                      }
                      foreach (var chiData in array)
                      {
                          if (Kernel.GamePool.ContainsKey(chiData.UID))
                          {
                              var pClient = Kernel.GamePool[chiData.UID];
                              if (pClient == null) continue;
                              if (pClient.ChiData == null) continue;
                              SendRankingQuery(new GenericRanking(true) { Mode = GenericRanking.QueryCount }, pClient, GenericRanking.Chi + (uint)chi.Mode, pClient.ChiData.SelectRank(chi.Mode), pClient.ChiData.SelectPoints(chi.Mode));
                              if (pClient.Entity.UID == client.Entity.UID || pClient.ChiData.SelectRank(chi.Mode) < 50)
                              {
                                  pClient.LoadItemStats();
                                  pClient.ReshareClan();
                                  if (pClient.Team != null)
                                      foreach (var teammate in pClient.Team.Teammates)
                                          teammate.ReshareClan();
                              }
                          }
                      }
                      #endregion
                      */
                    client.ChiPoints -= cost;
                    Database.ChiTable.Save(client);
                    client.LoadItemStats();
                }
            }
        }
        public static void BuyStrengthChi(Chi chi, GameState client)
        {
            uint cost = 4000 - client.ChiPoints;
            cost /= 4;
            cost *= 1;
            if (client.Entity.ConquerPoints >= cost)
            {
                client.Entity.ConquerPoints -= cost;
                client.ChiPoints = 4000;
                client.Send(new ChiPowers(true).Query(client));
                Database.ChiTable.Save(client);
            }
        }
        public static void BuyStrengthChi2(Chi chi, GameState client)
        {
            uint cost = 4000 - client.ChiPoints;
            cost /= 4;
            cost *= 1;
            if (client.Entity.ConquerPoints >= cost)
            {
                client.Entity.ConquerPoints -= cost;
                client.ChiPoints += 200;
                client.Send(new ChiPowers(true).Query(client));
                Database.ChiTable.Save(client);
            }
        }
    }
}