using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using KhaledMohamed.Game;

namespace KhaledMohamed
{
    public partial class NpcCreator : Form
    {
        public NpcCreator()
        {
            InitializeComponent();
        }



        public void WriteLine(string value)
        {
            richTextBox1.AppendText(value + "\n");
        }

        private void Control_Load(object sender, EventArgs e)
        {

        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
        }
        private void button3_Click_1(object sender, EventArgs e)
        {
            Interfaces.INpc npc = new Network.GamePackets.NpcSpawn();
            npc.UID = uint.Parse(textBox1.Text);
            if (!Kernel.Maps[ushort.Parse(textBox6.Text)].Npcs.ContainsKey(npc.UID))
            {
                npc.Type = (Enums.NpcType)byte.Parse(textBox2.Text);
                npc.X = ushort.Parse(textBox4.Text);
                npc.Y = ushort.Parse(textBox5.Text);
                npc.MapID = ushort.Parse(textBox6.Text);
                npc.Mesh = ushort.Parse(textBox7.Text);
                Database.MySqlCommand cmd = new Database.MySqlCommand(Database.MySqlCommandType.INSERT);
                cmd.Insert("npcs").Insert("id", npc.UID).Insert("name", textBox3.Text).Insert("type", (ushort)npc.Type).Insert("lookface", (int)npc.Mesh).Insert("cellx", npc.X).Insert("celly", npc.Y).Insert("mapid", npc.MapID);
                cmd.Execute();
                Kernel.Maps[ushort.Parse(textBox6.Text)].AddNpc(npc);
                WriteLine("Successfully added new NPC ID: " + npc.UID);
                Console.WriteLine("Successfully added new NPC ID :" + npc.UID);
            }
            else
            {
                WriteLine("The Map ID: " + textBox6.Text + " already Added NPC ID : " + npc.UID);
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
