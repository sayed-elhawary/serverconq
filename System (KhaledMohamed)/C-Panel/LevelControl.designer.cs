namespace KhaledMohamed
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;
    
    partial class LevelControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LevelControl));
            this.groupBox_1 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.trackBar5 = new System.Windows.Forms.TrackBar();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.trackBar6 = new System.Windows.Forms.TrackBar();
            this.label21 = new System.Windows.Forms.Label();
            this.groupBox_1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar6)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox_1
            // 
            this.groupBox_1.Controls.Add(this.button2);
            this.groupBox_1.Controls.Add(this.trackBar5);
            this.groupBox_1.Controls.Add(this.textBox1);
            this.groupBox_1.Controls.Add(this.label1);
            this.groupBox_1.Controls.Add(this.label20);
            this.groupBox_1.Controls.Add(this.label22);
            this.groupBox_1.Controls.Add(this.trackBar6);
            this.groupBox_1.Controls.Add(this.label21);
            this.groupBox_1.Location = new System.Drawing.Point(6, 12);
            this.groupBox_1.Name = "groupBox_1";
            this.groupBox_1.Size = new System.Drawing.Size(517, 204);
            this.groupBox_1.TabIndex = 53;
            this.groupBox_1.TabStop = false;
            this.groupBox_1.Text = "Level Settings";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(191, 157);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 49;
            this.button2.Text = "Save";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // trackBar5
            // 
            this.trackBar5.AutoSize = false;
            this.trackBar5.BackColor = System.Drawing.SystemColors.Control;
            this.trackBar5.LargeChange = 10;
            this.trackBar5.Location = new System.Drawing.Point(20, 37);
            this.trackBar5.Maximum = 1000;
            this.trackBar5.Name = "trackBar5";
            this.trackBar5.Size = new System.Drawing.Size(434, 38);
            this.trackBar5.SmallChange = 0;
            this.trackBar5.TabIndex = 41;
            this.trackBar5.TickStyle = System.Windows.Forms.TickStyle.Both;
            this.trackBar5.Scroll += new System.EventHandler(this.mjpZrOdiMo);
            // 
            // textBox1
            // 
            this.textBox1.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.textBox1.Location = new System.Drawing.Point(463, 113);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(31, 20);
            this.textBox1.TabIndex = 47;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(460, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(18, 16);
            this.label1.TabIndex = 42;
            this.label1.Text = "--";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(460, 135);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(18, 16);
            this.label20.TabIndex = 44;
            this.label20.Text = "--";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(59, 78);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(332, 32);
            this.label22.TabIndex = 46;
            this.label22.Text = "صعوبة اللفلفة للاكونتات من بعد الفلف اللي تحدده كل\r\n لمة تزود كل لمة كان اصعب وكل" +
                " لمة تقلل كل لمة كان اسهل\r\n";
            // 
            // trackBar6
            // 
            this.trackBar6.AutoSize = false;
            this.trackBar6.BackColor = System.Drawing.SystemColors.Control;
            this.trackBar6.LargeChange = 10;
            this.trackBar6.Location = new System.Drawing.Point(8, 113);
            this.trackBar6.Maximum = 200;
            this.trackBar6.Name = "trackBar6";
            this.trackBar6.Size = new System.Drawing.Size(431, 38);
            this.trackBar6.SmallChange = 0;
            this.trackBar6.TabIndex = 43;
            this.trackBar6.TickStyle = System.Windows.Forms.TickStyle.Both;
            this.trackBar6.Scroll += new System.EventHandler(this.trackBar6_Scroll);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(93, 18);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(261, 16);
            this.label21.TabIndex = 45;
            this.label21.Text = "سرعة اللفلفة كل لمة تزود كل لمة تكون سهلة ";
            // 
            // LevelControl
            // 
            this.ClientSize = new System.Drawing.Size(535, 227);
            this.Controls.Add(this.groupBox_1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "LevelControl";
            this.Text = "LevelControl";
            this.Load += new System.EventHandler(this.LevelControl_Load);
            this.groupBox_1.ResumeLayout(false);
            this.groupBox_1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar6)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.GroupBox groupBox_1;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TrackBar trackBar5;
        private System.Windows.Forms.TrackBar trackBar6;
        private TextBox textBox1;
        private Label label1;
    }
}