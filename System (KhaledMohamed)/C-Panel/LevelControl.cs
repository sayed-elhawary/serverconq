using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace KhaledMohamed
{
    public partial class LevelControl : Form
    {
        public LevelControl()
        {
            this.InitializeComponent();
            this.Levels();
        }

        private void LevelControl_Load(object sender, EventArgs e)
        {
        }
        private void button2_Click(object sender, EventArgs e)
        {
            string str = @"database\Level.txt";
            IniFile file = new IniFile(str);
            file.Write("LevelConfig", "High", Program.int_2);
            file.Write("LevelConfig", "Low", Program.int_3);
            file.Write("LevelConfig", "Level", Program.int_4);
            Program.int_4 = Convert.ToInt16(this.textBox1.Text);
            MessageBox.Show("Done Edite");
            this.Levels();
        }    
        public void Levels()
        {
            string str = @"database\Level.txt";
            IniFile file = new IniFile(str);
            Program.int_2 = file.ReadUInt16("LevelConfig", "High");
            this.trackBar5.Value = Program.int_2;
            Program.int_3 = file.ReadUInt16("LevelConfig", "Low");
            this.trackBar6.Value = Program.int_3;
            Program.int_4 = file.ReadUInt16("LevelConfig", "Level");
            this.textBox1.Text = Program.int_4.ToString();
            Program.int_4 = Convert.ToInt16(this.textBox1.Text);
            this.label1.Text = this.trackBar5.Value.ToString();
            this.label20.Text = this.trackBar6.Value.ToString();
        }

        private void mjpZrOdiMo(object sender, EventArgs e)
        {
            Program.int_2 = Convert.ToInt32(this.trackBar5.Value.ToString());
            this.label1.Text = this.trackBar5.Value.ToString();
        }

        private void trackBar6_Scroll(object sender, EventArgs e)
        {
            Program.int_3 = Convert.ToInt32(this.trackBar6.Value.ToString());
            this.label20.Text = this.trackBar6.Value.ToString();
        }

        private void label23_Click(object sender, EventArgs e)
        {

        }
    }
}