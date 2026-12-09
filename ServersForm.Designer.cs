namespace OneLife_Church_West_Runsheet_App
{
    partial class ServersForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ServersForm));
            Search_txb = new TextBox();
            Servers_dgv = new DataGridView();
            MC_chk = new CheckBox();
            Preacher_chk = new CheckBox();
            TeamTime_chk = new CheckBox();
            Welcoming_chk = new CheckBox();
            Band_chk = new CheckBox();
            Sound_chk = new CheckBox();
            Projection_chk = new CheckBox();
            Camera_chk = new CheckBox();
            SaveServer_btn = new Button();
            DeleteServer_btn = new Button();
            MediaDirector_chb = new CheckBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)Servers_dgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // Search_txb
            // 
            Search_txb.Location = new Point(324, 153);
            Search_txb.Name = "Search_txb";
            Search_txb.PlaceholderText = "Search For Server";
            Search_txb.Size = new Size(278, 23);
            Search_txb.TabIndex = 12;
            Search_txb.TextChanged += Search_txb_TextChanged;
            // 
            // Servers_dgv
            // 
            Servers_dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Servers_dgv.BackgroundColor = Color.White;
            Servers_dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Servers_dgv.Location = new Point(324, 202);
            Servers_dgv.MultiSelect = false;
            Servers_dgv.Name = "Servers_dgv";
            Servers_dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Servers_dgv.Size = new Size(521, 150);
            Servers_dgv.TabIndex = 1;
            // 
            // MC_chk
            // 
            MC_chk.AutoSize = true;
            MC_chk.BackColor = Color.Transparent;
            MC_chk.Location = new Point(324, 377);
            MC_chk.Name = "MC_chk";
            MC_chk.Size = new Size(45, 19);
            MC_chk.TabIndex = 2;
            MC_chk.Text = "MC";
            MC_chk.UseVisualStyleBackColor = false;
            // 
            // Preacher_chk
            // 
            Preacher_chk.AutoSize = true;
            Preacher_chk.BackColor = Color.Transparent;
            Preacher_chk.Location = new Point(324, 402);
            Preacher_chk.Name = "Preacher_chk";
            Preacher_chk.Size = new Size(72, 19);
            Preacher_chk.TabIndex = 3;
            Preacher_chk.Text = "Preacher";
            Preacher_chk.UseVisualStyleBackColor = false;
            // 
            // TeamTime_chk
            // 
            TeamTime_chk.AutoSize = true;
            TeamTime_chk.BackColor = Color.Transparent;
            TeamTime_chk.Location = new Point(428, 377);
            TeamTime_chk.Name = "TeamTime_chk";
            TeamTime_chk.Size = new Size(83, 19);
            TeamTime_chk.TabIndex = 4;
            TeamTime_chk.Text = "Team Time";
            TeamTime_chk.UseVisualStyleBackColor = false;
            // 
            // Welcoming_chk
            // 
            Welcoming_chk.AutoSize = true;
            Welcoming_chk.BackColor = Color.Transparent;
            Welcoming_chk.Location = new Point(428, 402);
            Welcoming_chk.Name = "Welcoming_chk";
            Welcoming_chk.Size = new Size(87, 19);
            Welcoming_chk.TabIndex = 5;
            Welcoming_chk.Text = "Welcoming";
            Welcoming_chk.UseVisualStyleBackColor = false;
            // 
            // Band_chk
            // 
            Band_chk.AutoSize = true;
            Band_chk.BackColor = Color.Transparent;
            Band_chk.Location = new Point(542, 377);
            Band_chk.Name = "Band_chk";
            Band_chk.Size = new Size(53, 19);
            Band_chk.TabIndex = 6;
            Band_chk.Text = "Band";
            Band_chk.UseVisualStyleBackColor = false;
            // 
            // Sound_chk
            // 
            Sound_chk.AutoSize = true;
            Sound_chk.BackColor = Color.Transparent;
            Sound_chk.Location = new Point(542, 402);
            Sound_chk.Name = "Sound_chk";
            Sound_chk.Size = new Size(60, 19);
            Sound_chk.TabIndex = 7;
            Sound_chk.Text = "Sound";
            Sound_chk.UseVisualStyleBackColor = false;
            // 
            // Projection_chk
            // 
            Projection_chk.AutoSize = true;
            Projection_chk.BackColor = Color.Transparent;
            Projection_chk.Location = new Point(645, 377);
            Projection_chk.Name = "Projection_chk";
            Projection_chk.Size = new Size(80, 19);
            Projection_chk.TabIndex = 8;
            Projection_chk.Text = "Projection";
            Projection_chk.UseVisualStyleBackColor = false;
            // 
            // Camera_chk
            // 
            Camera_chk.AutoSize = true;
            Camera_chk.BackColor = Color.Transparent;
            Camera_chk.Location = new Point(645, 402);
            Camera_chk.Name = "Camera_chk";
            Camera_chk.Size = new Size(67, 19);
            Camera_chk.TabIndex = 9;
            Camera_chk.Text = "Camera";
            Camera_chk.UseVisualStyleBackColor = false;
            // 
            // SaveServer_btn
            // 
            SaveServer_btn.BackColor = Color.White;
            SaveServer_btn.Cursor = Cursors.Hand;
            SaveServer_btn.ForeColor = Color.Black;
            SaveServer_btn.Location = new Point(324, 464);
            SaveServer_btn.Name = "SaveServer_btn";
            SaveServer_btn.Size = new Size(75, 23);
            SaveServer_btn.TabIndex = 11;
            SaveServer_btn.Text = "Save Server";
            SaveServer_btn.UseVisualStyleBackColor = false;
            SaveServer_btn.Click += SaveServer_btn_Click;
            // 
            // DeleteServer_btn
            // 
            DeleteServer_btn.BackColor = Color.White;
            DeleteServer_btn.Cursor = Cursors.Hand;
            DeleteServer_btn.ForeColor = Color.Black;
            DeleteServer_btn.Location = new Point(428, 464);
            DeleteServer_btn.Name = "DeleteServer_btn";
            DeleteServer_btn.Size = new Size(98, 23);
            DeleteServer_btn.TabIndex = 13;
            DeleteServer_btn.Text = "Delete Server";
            DeleteServer_btn.UseVisualStyleBackColor = false;
            DeleteServer_btn.Click += DeleteServer_btn_Click;
            // 
            // MediaDirector_chb
            // 
            MediaDirector_chb.AutoSize = true;
            MediaDirector_chb.BackColor = Color.Transparent;
            MediaDirector_chb.Location = new Point(741, 377);
            MediaDirector_chb.Name = "MediaDirector_chb";
            MediaDirector_chb.Size = new Size(104, 19);
            MediaDirector_chb.TabIndex = 14;
            MediaDirector_chb.Text = "Media Director";
            MediaDirector_chb.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(232, 125);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // ServersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1109, 639);
            Controls.Add(pictureBox1);
            Controls.Add(MediaDirector_chb);
            Controls.Add(DeleteServer_btn);
            Controls.Add(SaveServer_btn);
            Controls.Add(Camera_chk);
            Controls.Add(Projection_chk);
            Controls.Add(Sound_chk);
            Controls.Add(Band_chk);
            Controls.Add(Welcoming_chk);
            Controls.Add(TeamTime_chk);
            Controls.Add(Preacher_chk);
            Controls.Add(MC_chk);
            Controls.Add(Servers_dgv);
            Controls.Add(Search_txb);
            Name = "ServersForm";
            Text = "Servers Form";
            ((System.ComponentModel.ISupportInitialize)Servers_dgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Search_txb;
        private DataGridView Servers_dgv;
        private CheckBox MC_chk;
        private CheckBox Preacher_chk;
        private CheckBox TeamTime_chk;
        private CheckBox Welcoming_chk;
        private CheckBox Band_chk;
        private CheckBox Sound_chk;
        private CheckBox Projection_chk;
        private CheckBox Camera_chk;
        private Button SaveServer_btn;
        private Button DeleteServer_btn;
        private CheckBox MediaDirector_chb;
        private PictureBox pictureBox1;
    }
}