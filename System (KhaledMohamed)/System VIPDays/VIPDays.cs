using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using KhaledMohamed.Database;
namespace KhaledMohamed
{

    public class VIPDays
    {
        public DateTime StartOn, EndOn;
        public byte Level, OLDLevel;
        public Time32 CheckStamp = Time32.Now;
        public void Insert(DateTime _StartOn, DateTime _EndOn, byte _Level, byte _OLDLevel, Client.GameState client)
        {
            this.StartOn = _StartOn;
            this.EndOn = _EndOn;
            this.Level = _Level;
            this.OLDLevel = _OLDLevel;
            client.Entity.VIPLevel = this.Level;
            #region Insert
            using (var cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("vipdays").Where("UID", client.Entity.UID))
            using (var reader = new MySqlReader(cmd))
            {
                if (!reader.Read())
                    using (var cmds = new MySqlCommand(MySqlCommandType.INSERT))
                        cmds.Insert("vipdays").Insert("UID", client.Entity.UID).Execute();
            }
            #endregion
            this.Save(client);
            client.Send("Your VIP, Now level " + this.Level + " will end in " + this.EndOn + "");
            client.CalculateStatBonus();
            client.CalculateHPBonus();
            client.GemAlgorithm();
        }

        public void Check(Client.GameState client)
        {
            if (DateTime.Now >= this.EndOn)
            {
                client.Entity.VIPLevel = this.OLDLevel;
                this.Level = 0;
                this.OLDLevel = 0;
                this.Delete(client);
                client.CalculateStatBonus();
                client.CalculateHPBonus();
                client.GemAlgorithm();
                client.Send("Your VIP, is ended, Now your VIP level is " + client.Entity.VIPLevel + "");
            }
            this.CheckStamp = Time32.Now;
        }
        public void Load(Client.GameState c)
        {
            using (var cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("vipdays").Where("UID", c.Entity.UID))
            using (var reader = new MySqlReader(cmd))
            {
                if (reader.Read())
                {
                    this.Level = reader.ReadByte("Level");
                    this.OLDLevel = reader.ReadByte("OLDLevel");
                    this.StartOn = Kernel.FromDateTimeInt(reader.ReadUInt64("StartOn"));
                    this.EndOn = Kernel.FromDateTimeInt(reader.ReadUInt64("EndOn"));
                }
            }
        }
        public void Save(Client.GameState client)
        {
            Database.MySqlCommand cmd = new Database.MySqlCommand(Database.MySqlCommandType.UPDATE);
            cmd.Update("vipdays").Set("Level", this.Level).Set("OLDLevel", this.OLDLevel).Set("StartOn", Kernel.ToDateTimeInt(this.StartOn)).Set("EndOn", Kernel.ToDateTimeInt(this.EndOn))
            .Where("UID", client.Entity.UID).Execute();
        }
        public void Delete(Client.GameState client)
        {
            MySqlCommand cmd = new MySqlCommand(MySqlCommandType.DELETE);
            cmd.Delete("vipdays", "UID", client.Entity.UID).Execute();
        }

    }
}