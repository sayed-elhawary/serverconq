using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KhaledMohamed.Client;

namespace KhaledMohamed.Database
{
    public class VipVariables
    {
        public string EntityName;
        public DateTime SuscribtionDate;
        public uint EntityID;
        public byte Days = 0, VIPLevel = 0;
    }
    
    public class VipTable
    {
        public static Dictionary<uint, VipVariables> VipList = new Dictionary<uint, VipVariables>();
        
        public static void LoadAllVips()
        {
            VipList.Clear();
            MySqlCommand Cmd = new MySqlCommand(MySqlCommandType.SELECT);
            Cmd.Select("VIP");
            MySqlReader Reader = new MySqlReader(Cmd);
            while (Reader.Read())
            {
                VipVariables vip = new VipVariables();
                vip.EntityID = Reader.ReadUInt32("EntityID");
                vip.EntityName = Reader.ReadString("EntityName");
                
                // تم التعديل هنا: قراءة التاريخ كنص ثم تحويله بأمان لتجنب تعارض الـ Ticks أو Binary
                string dateStr = Reader.ReadString("SuscribtionDate");
                if (!DateTime.TryParse(dateStr, out vip.SuscribtionDate))
                {
                    // قيمة احتياطية في حال كان الحقل يحتوي على رقم قديم أو صيغة خاطئة
                    vip.SuscribtionDate = DateTime.Now; 
                }
                
                vip.Days = Reader.ReadByte("Days");
                vip.VIPLevel = Reader.ReadByte("VIPLevel");
                
                if (DateTime.Now < vip.SuscribtionDate.AddDays(vip.Days))
                    VipList.Add(vip.EntityID, vip);
            }
            //Console.WriteLine("All Vip Entitys Are Loaded.");
        }

        public static void SaveEntity(Client.GameState client, byte VIPLevel, byte Days)
        {
            // تم التعديل هنا: حفظ التاريخ بصيغة نصية قياسية ومفهومة (سنة-شهر-يوم)
            new MySqlCommand(MySqlCommandType.INSERT)
                .Insert("VIP")
                .Insert("EntityID", client.Entity.UID)
                .Insert("EntityName", client.Entity.Name)
                .Insert("SuscribtionDate", DateTime.Now.ToString("yyyy-MM-dd"))
                .Insert("VIPLevel", VIPLevel)
                .Insert("Days", Days)
                .Execute();
                
            LoadAllVips();
        }

        public static void Delete(string EntityName)
        {
            new MySqlCommand(MySqlCommandType.DELETE).Delete("VIP", "EntityName", EntityName).Execute();
            Console.WriteLine(EntityName + "'s Vip Suscribtion is Expired");
        }
    }   
}
