using System; //Coded By Mr.khled
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace KhaledMohamed.Database
{
    public class StaticShop
    {
        public static void LoadStatitcStalls()
        {
            foreach (string fname in System.IO.Directory.GetFiles(Environment.CurrentDirectory + "\\Database\\StaticShops\\"))
            {
                if (fname.Contains("Readme"))
                    continue;
                using (System.IO.StreamReader read = System.IO.File.OpenText(fname))
                {
                    Game.BotShop Shop = new Game.BotShop(read.ReadLine().Split('=')[1].ToString()
                        , ushort.Parse(read.ReadLine().Split('=')[1].ToString())
                        , ushort.Parse(read.ReadLine().Split('=')[1].ToString())
                        , ushort.Parse(read.ReadLine().Split('=')[1].ToString()));
                    Shop.Body = ushort.Parse(read.ReadLine().Split('=')[1].ToString());
                    Shop.Face = ushort.Parse(read.ReadLine().Split('=')[1].ToString());
                    Shop.HairStyle = ushort.Parse(read.ReadLine().Split('=')[1].ToString());
                    Shop.Action = ushort.Parse(read.ReadLine().Split('=')[1].ToString());
                    Shop.Facing = (Game.Enums.ConquerAngle)byte.Parse(read.ReadLine().Split('=')[1].ToString());
                    Shop.Hawk = read.ReadLine().Split('=')[1].ToString();

                    Shop.WriteItems(uint.Parse(read.ReadLine().Split('=')[1].ToString()), Game.BotShop.RightWeapon);
                    Shop.WriteItems(uint.Parse(read.ReadLine().Split('=')[1].ToString()), Game.BotShop.LeftWeapon);
                    Shop.WriteItems(uint.Parse(read.ReadLine().Split('=')[1].ToString()), Game.BotShop.Armor);

                    Shop.WriteItems(uint.Parse(read.ReadLine().Split('=')[1].ToString()), Game.BotShop.ArmorColor);

                    Shop.WriteItems(uint.Parse(read.ReadLine().Split('=')[1].ToString()), Game.BotShop.Head);
                    Shop.WriteItems(uint.Parse(read.ReadLine().Split('=')[1].ToString()), Game.BotShop.Garment);

                    Shop.WriteItems(uint.Parse(read.ReadLine().Split('=')[1].ToString()), Game.BotShop.RightWeaponSoul);
                    Shop.WriteItems(uint.Parse(read.ReadLine().Split('=')[1].ToString()), Game.BotShop.LeftWeaponSoul);
                    Shop.WriteItems(uint.Parse(read.ReadLine().Split('=')[1].ToString()), Game.BotShop.ArmorSoul);
                    Shop.WriteItems(uint.Parse(read.ReadLine().Split('=')[1].ToString()), Game.BotShop.HeadSoul);
                    Shop.WriteItems(uint.Parse(read.ReadLine().Split('=')[1].ToString()), Game.BotShop.MountArmor);


                    Shop.WriteItems(uint.Parse(read.ReadLine().Split('=')[1].ToString()), Game.BotShop._AssassinAsBattlePower);

                    string itemsss = read.ReadLine().Split('=')[1].ToString();
                    int itemsamount = int.Parse(itemsss);
                    for (int x = 0; x < itemsamount; x++)
                    {
                        string[] Line = read.ReadLine().Split(',');
                        uint CostType = byte.Parse(Line[0]);
                        uint Cost = uint.Parse(Line[1]);

                        var item = new Network.GamePackets.ConquerItem(true);
                        item.ID = uint.Parse(Line[2]);
                        item.Plus = byte.Parse(Line[3]);
                        item.Bless = byte.Parse(Line[4]);
                        item.Enchant = byte.Parse(Line[5]);
                        item.SocketOne = (Game.Enums.Gem)byte.Parse(Line[6]);
                        item.SocketTwo = (Game.Enums.Gem)byte.Parse(Line[7]);

                        item.Color = (Game.Enums.Color)(Game.Enums.Gem)byte.Parse(Line[8]);

                        var Purification = new Network.GamePackets.ItemAdding.Purification_();
                        Purification.Available = true;
                        Purification.PurificationDuration = 0;
                        Purification.PurificationItemID = uint.Parse(Line[9]);
                        Purification.PurificationLevel = uint.Parse(Line[10]);
                        item.Purification = Purification;

                        var ExtraEffect = new Network.GamePackets.ItemAdding.Refinery_();
                        ExtraEffect.Available = true;
                        ExtraEffect.EffectDuration = 0;
                        ExtraEffect.EffectID = uint.Parse(Line[11]);
                        ExtraEffect.EffectLevel = uint.Parse(Line[12]);
                        ExtraEffect.EffectPercent = uint.Parse(Line[13]);

                        Shop.AddItem((Game.ConquerStructures.BoothItem.CostType)CostType, Cost, item);
                    }

                }
            }
        }
    }
}
