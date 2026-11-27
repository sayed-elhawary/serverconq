using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KhaledMohamed
{
    public class ServerRates
    {
        public static uint
            ServerName = DarkOnline,
            //Control Cps Npcs////
            NpcDamge1 = 1000,
            ///////////////////
            BigMonster = 15000,          // الوحش الكبير = 15000
                                         //Pk-Tops
            Tops = 10000,                // التوب = 10000
            MoneyTops = 10000,           // توب الفلوس = 10000
            BTops = 10000,               // توب الـ B = 10000
                                         //Wars-Questes
            EliteGuildWar = 100000,     // الجيلد وار = 1 مليون  (⚠️ أكبر من 10000 - عدّله لو عايز)
            GuildWar = 1000000,          // الجيلد وار = 1 مليون  (⚠️ أكبر من 10000 - عدّله لو عايز)
                                         /////////////////////////
                                         //Other Npc
            JiangSeller = 500,
            ChiSeller = 500,
            InnerPower = 500,
            AreanaXp = 500,
            Lottry = 200,
            RemoveBound = 100000,
            CpsBoost = 1,
            Stone1 = 3009002,//x1
            Stone2 = 3009001, //x1
            Bless = 215,
            StudyPoints = 500,
            SatkeCps = 25,               // ⭐ تم التعديل من 25000 إلى 25
            OnlinePoints = 250000,
            Per_Exchange = 5000,
            Per_TransFer = 1000,
            Per_Signature = 1000,
            Stagejiang = 25,
            PKless = 10,
            OblivionDew = 200,
            LowerEquipment = 45,
            Sash = 3,
            ChiPoints4000 = 400,
            Reincarnation = 0,
            SkillSoul = 100,
            TeleportFee = 100,
            ChangeName = 850;

        /// ///////////////////////////
        public static uint DarkOnline { get; set; }

        public static double GetPrizeInMil(int prize)
        {
            return (prize / 1000000);
        }

        public static double GetPrizeInMil(uint prize)
        {
            return (prize / 1000000);
        }
    }
}