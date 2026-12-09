namespace OneLife_Church_West_Runsheet_App
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            OneLifeLogo = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            MC_cmb = new ComboBox();
            Preacher_cmb = new ComboBox();
            TeamTime_cmb = new ComboBox();
            Welcoming1_cmb = new ComboBox();
            Band_cmb = new ComboBox();
            Welcoming2_cmb = new ComboBox();
            Sound_cmb = new ComboBox();
            Projection_cmb = new ComboBox();
            MC_lbl = new Label();
            Preacher_lbl = new Label();
            TeamTime_lbl = new Label();
            Welcoming1_lbl = new Label();
            Welcoming2_lbl = new Label();
            Band_lbl = new Label();
            Sound_lbl = new Label();
            Projection_lbl = new Label();
            Roles_gb = new GroupBox();
            label4 = new Label();
            MediaDirector_cmb = new ComboBox();
            label3 = new Label();
            Camera_cmb = new ComboBox();
            ServiceProgram_dgv = new DataGridView();
            StartTime_col = new DataGridViewTextBoxColumn();
            Action_col = new DataGridViewTextBoxColumn();
            AssignedTo_col = new DataGridViewComboBoxColumn();
            Announcement_dgv = new DataGridView();
            AnnouncementText_col = new DataGridViewTextBoxColumn();
            SaveRunsheet_btn = new Button();
            ServiceDate_dgv = new DateTimePicker();
            LoadRunsheet_btn = new Button();
            Sidebar_panel = new Panel();
            pictureBox1 = new PictureBox();
            Runsheet_btn = new Button();
            Servers_btn = new Button();
            Print_btn = new Button();
            Runsheet_printDocument = new System.Drawing.Printing.PrintDocument();
            Runsheet_printPreviewDialog = new PrintPreviewDialog();
            ((System.ComponentModel.ISupportInitialize)OneLifeLogo).BeginInit();
            Roles_gb.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ServiceProgram_dgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Announcement_dgv).BeginInit();
            Sidebar_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // OneLifeLogo
            // 
            OneLifeLogo.Image = (Image)resources.GetObject("OneLifeLogo.Image");
            OneLifeLogo.Location = new Point(12, 12);
            OneLifeLogo.Name = "OneLifeLogo";
            OneLifeLogo.Size = new Size(238, 111);
            OneLifeLogo.SizeMode = PictureBoxSizeMode.Zoom;
            OneLifeLogo.TabIndex = 0;
            OneLifeLogo.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(581, 23);
            label1.Name = "label1";
            label1.Size = new Size(170, 28);
            label1.TabIndex = 3;
            label1.Text = "PMB West Site";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(628, 61);
            label2.Name = "label2";
            label2.Size = new Size(82, 19);
            label2.TabIndex = 4;
            label2.Text = "Runsheet";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.Click += label2_Click;
            // 
            // MC_cmb
            // 
            MC_cmb.FormattingEnabled = true;
            MC_cmb.Location = new Point(12, 38);
            MC_cmb.Name = "MC_cmb";
            MC_cmb.Size = new Size(121, 23);
            MC_cmb.TabIndex = 33;
            MC_cmb.SelectedIndexChanged += MC_cmb_SelectedIndexChanged;
            // 
            // Preacher_cmb
            // 
            Preacher_cmb.FormattingEnabled = true;
            Preacher_cmb.Location = new Point(12, 98);
            Preacher_cmb.Name = "Preacher_cmb";
            Preacher_cmb.Size = new Size(121, 23);
            Preacher_cmb.TabIndex = 34;
            // 
            // TeamTime_cmb
            // 
            TeamTime_cmb.FormattingEnabled = true;
            TeamTime_cmb.Location = new Point(182, 38);
            TeamTime_cmb.Name = "TeamTime_cmb";
            TeamTime_cmb.Size = new Size(121, 23);
            TeamTime_cmb.TabIndex = 35;
            // 
            // Welcoming1_cmb
            // 
            Welcoming1_cmb.FormattingEnabled = true;
            Welcoming1_cmb.Location = new Point(182, 98);
            Welcoming1_cmb.Name = "Welcoming1_cmb";
            Welcoming1_cmb.Size = new Size(121, 23);
            Welcoming1_cmb.TabIndex = 36;
            // 
            // Band_cmb
            // 
            Band_cmb.FormattingEnabled = true;
            Band_cmb.Location = new Point(363, 98);
            Band_cmb.Name = "Band_cmb";
            Band_cmb.Size = new Size(121, 23);
            Band_cmb.TabIndex = 37;
            // 
            // Welcoming2_cmb
            // 
            Welcoming2_cmb.FormattingEnabled = true;
            Welcoming2_cmb.Location = new Point(363, 35);
            Welcoming2_cmb.Name = "Welcoming2_cmb";
            Welcoming2_cmb.Size = new Size(121, 23);
            Welcoming2_cmb.TabIndex = 38;
            // 
            // Sound_cmb
            // 
            Sound_cmb.FormattingEnabled = true;
            Sound_cmb.Location = new Point(538, 35);
            Sound_cmb.Name = "Sound_cmb";
            Sound_cmb.Size = new Size(121, 23);
            Sound_cmb.TabIndex = 39;
            // 
            // Projection_cmb
            // 
            Projection_cmb.FormattingEnabled = true;
            Projection_cmb.Location = new Point(538, 98);
            Projection_cmb.Name = "Projection_cmb";
            Projection_cmb.Size = new Size(121, 23);
            Projection_cmb.TabIndex = 40;
            // 
            // MC_lbl
            // 
            MC_lbl.AutoSize = true;
            MC_lbl.Location = new Point(12, 20);
            MC_lbl.Name = "MC_lbl";
            MC_lbl.Size = new Size(26, 15);
            MC_lbl.TabIndex = 41;
            MC_lbl.Text = "MC";
            // 
            // Preacher_lbl
            // 
            Preacher_lbl.AutoSize = true;
            Preacher_lbl.Location = new Point(12, 80);
            Preacher_lbl.Name = "Preacher_lbl";
            Preacher_lbl.Size = new Size(53, 15);
            Preacher_lbl.TabIndex = 42;
            Preacher_lbl.Text = "Preacher";
            // 
            // TeamTime_lbl
            // 
            TeamTime_lbl.AutoSize = true;
            TeamTime_lbl.Location = new Point(182, 20);
            TeamTime_lbl.Name = "TeamTime_lbl";
            TeamTime_lbl.Size = new Size(64, 15);
            TeamTime_lbl.TabIndex = 43;
            TeamTime_lbl.Text = "Team Time";
            // 
            // Welcoming1_lbl
            // 
            Welcoming1_lbl.AutoSize = true;
            Welcoming1_lbl.Location = new Point(182, 80);
            Welcoming1_lbl.Name = "Welcoming1_lbl";
            Welcoming1_lbl.Size = new Size(68, 15);
            Welcoming1_lbl.TabIndex = 44;
            Welcoming1_lbl.Text = "Welcoming";
            // 
            // Welcoming2_lbl
            // 
            Welcoming2_lbl.AutoSize = true;
            Welcoming2_lbl.Location = new Point(363, 17);
            Welcoming2_lbl.Name = "Welcoming2_lbl";
            Welcoming2_lbl.Size = new Size(84, 15);
            Welcoming2_lbl.TabIndex = 45;
            Welcoming2_lbl.Text = "Welcoming #2";
            // 
            // Band_lbl
            // 
            Band_lbl.AutoSize = true;
            Band_lbl.Location = new Point(363, 80);
            Band_lbl.Name = "Band_lbl";
            Band_lbl.Size = new Size(34, 15);
            Band_lbl.TabIndex = 46;
            Band_lbl.Text = "Band";
            // 
            // Sound_lbl
            // 
            Sound_lbl.AutoSize = true;
            Sound_lbl.Location = new Point(538, 20);
            Sound_lbl.Name = "Sound_lbl";
            Sound_lbl.Size = new Size(41, 15);
            Sound_lbl.TabIndex = 47;
            Sound_lbl.Text = "Sound";
            // 
            // Projection_lbl
            // 
            Projection_lbl.AutoSize = true;
            Projection_lbl.Location = new Point(538, 80);
            Projection_lbl.Name = "Projection_lbl";
            Projection_lbl.Size = new Size(61, 15);
            Projection_lbl.TabIndex = 48;
            Projection_lbl.Text = "Projection";
            // 
            // Roles_gb
            // 
            Roles_gb.Anchor = AnchorStyles.Left;
            Roles_gb.Controls.Add(label4);
            Roles_gb.Controls.Add(MediaDirector_cmb);
            Roles_gb.Controls.Add(label3);
            Roles_gb.Controls.Add(Camera_cmb);
            Roles_gb.Controls.Add(MC_cmb);
            Roles_gb.Controls.Add(Projection_lbl);
            Roles_gb.Controls.Add(Preacher_cmb);
            Roles_gb.Controls.Add(Sound_lbl);
            Roles_gb.Controls.Add(TeamTime_cmb);
            Roles_gb.Controls.Add(Band_lbl);
            Roles_gb.Controls.Add(Welcoming1_cmb);
            Roles_gb.Controls.Add(Welcoming2_lbl);
            Roles_gb.Controls.Add(Band_cmb);
            Roles_gb.Controls.Add(Welcoming1_lbl);
            Roles_gb.Controls.Add(Welcoming2_cmb);
            Roles_gb.Controls.Add(TeamTime_lbl);
            Roles_gb.Controls.Add(Sound_cmb);
            Roles_gb.Controls.Add(Preacher_lbl);
            Roles_gb.Controls.Add(Projection_cmb);
            Roles_gb.Controls.Add(MC_lbl);
            Roles_gb.Location = new Point(43, 192);
            Roles_gb.Name = "Roles_gb";
            Roles_gb.Size = new Size(859, 146);
            Roles_gb.TabIndex = 49;
            Roles_gb.TabStop = false;
            Roles_gb.Text = "Roles";
            Roles_gb.Enter += groupBox1_Enter_1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(723, 80);
            label4.Name = "label4";
            label4.Size = new Size(85, 15);
            label4.TabIndex = 53;
            label4.Text = "Media Director";
            // 
            // MediaDirector_cmb
            // 
            MediaDirector_cmb.FormattingEnabled = true;
            MediaDirector_cmb.Location = new Point(723, 98);
            MediaDirector_cmb.Name = "MediaDirector_cmb";
            MediaDirector_cmb.Size = new Size(121, 23);
            MediaDirector_cmb.TabIndex = 52;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(723, 19);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 50;
            label3.Text = "Camera";
            // 
            // Camera_cmb
            // 
            Camera_cmb.FormattingEnabled = true;
            Camera_cmb.Location = new Point(723, 35);
            Camera_cmb.Name = "Camera_cmb";
            Camera_cmb.Size = new Size(121, 23);
            Camera_cmb.TabIndex = 49;
            // 
            // ServiceProgram_dgv
            // 
            ServiceProgram_dgv.Anchor = AnchorStyles.Left;
            ServiceProgram_dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ServiceProgram_dgv.BackgroundColor = Color.White;
            ServiceProgram_dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ServiceProgram_dgv.Columns.AddRange(new DataGridViewColumn[] { StartTime_col, Action_col, AssignedTo_col });
            ServiceProgram_dgv.Location = new Point(43, 368);
            ServiceProgram_dgv.MultiSelect = false;
            ServiceProgram_dgv.Name = "ServiceProgram_dgv";
            ServiceProgram_dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ServiceProgram_dgv.Size = new Size(692, 191);
            ServiceProgram_dgv.TabIndex = 50;
            ServiceProgram_dgv.CellContentClick += ServiceProgram_dgv_CellContentClick;
            // 
            // StartTime_col
            // 
            StartTime_col.HeaderText = "Time";
            StartTime_col.Name = "StartTime_col";
            StartTime_col.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // Action_col
            // 
            Action_col.HeaderText = "Action";
            Action_col.Name = "Action_col";
            // 
            // AssignedTo_col
            // 
            AssignedTo_col.HeaderText = "Assigned To";
            AssignedTo_col.Name = "AssignedTo_col";
            AssignedTo_col.Resizable = DataGridViewTriState.True;
            AssignedTo_col.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // Announcement_dgv
            // 
            Announcement_dgv.Anchor = AnchorStyles.Left;
            Announcement_dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Announcement_dgv.BackgroundColor = Color.White;
            Announcement_dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Announcement_dgv.Columns.AddRange(new DataGridViewColumn[] { AnnouncementText_col });
            Announcement_dgv.GridColor = Color.White;
            Announcement_dgv.Location = new Point(777, 368);
            Announcement_dgv.MultiSelect = false;
            Announcement_dgv.Name = "Announcement_dgv";
            Announcement_dgv.RowHeadersVisible = false;
            Announcement_dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Announcement_dgv.Size = new Size(334, 191);
            Announcement_dgv.TabIndex = 51;
            // 
            // AnnouncementText_col
            // 
            AnnouncementText_col.HeaderText = "Announcements:";
            AnnouncementText_col.Name = "AnnouncementText_col";
            // 
            // SaveRunsheet_btn
            // 
            SaveRunsheet_btn.Anchor = AnchorStyles.Top;
            SaveRunsheet_btn.Cursor = Cursors.Hand;
            SaveRunsheet_btn.Location = new Point(509, 138);
            SaveRunsheet_btn.Name = "SaveRunsheet_btn";
            SaveRunsheet_btn.Size = new Size(95, 23);
            SaveRunsheet_btn.TabIndex = 53;
            SaveRunsheet_btn.Text = "Save Runsheet";
            SaveRunsheet_btn.UseVisualStyleBackColor = true;
            SaveRunsheet_btn.Click += SaveRunsheet_btn_Click;
            // 
            // ServiceDate_dgv
            // 
            ServiceDate_dgv.Anchor = AnchorStyles.Top;
            ServiceDate_dgv.Location = new Point(556, 90);
            ServiceDate_dgv.Name = "ServiceDate_dgv";
            ServiceDate_dgv.Size = new Size(221, 23);
            ServiceDate_dgv.TabIndex = 54;
            // 
            // LoadRunsheet_btn
            // 
            LoadRunsheet_btn.Anchor = AnchorStyles.Top;
            LoadRunsheet_btn.Cursor = Cursors.Hand;
            LoadRunsheet_btn.Location = new Point(628, 138);
            LoadRunsheet_btn.Name = "LoadRunsheet_btn";
            LoadRunsheet_btn.Size = new Size(98, 23);
            LoadRunsheet_btn.TabIndex = 55;
            LoadRunsheet_btn.Text = "Load Runsheet";
            LoadRunsheet_btn.UseVisualStyleBackColor = true;
            LoadRunsheet_btn.Click += LoadRunsheet_btn_Click;
            // 
            // Sidebar_panel
            // 
            Sidebar_panel.BackColor = Color.FromArgb(46, 46, 46);
            Sidebar_panel.Controls.Add(pictureBox1);
            Sidebar_panel.Controls.Add(Runsheet_btn);
            Sidebar_panel.Controls.Add(Servers_btn);
            Sidebar_panel.Dock = DockStyle.Right;
            Sidebar_panel.Location = new Point(1148, 0);
            Sidebar_panel.Name = "Sidebar_panel";
            Sidebar_panel.Size = new Size(165, 694);
            Sidebar_panel.TabIndex = 56;
            Sidebar_panel.Paint += Sidebar_panel_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(13, 15);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(140, 65);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // Runsheet_btn
            // 
            Runsheet_btn.BackColor = Color.Transparent;
            Runsheet_btn.Cursor = Cursors.Hand;
            Runsheet_btn.FlatStyle = FlatStyle.Flat;
            Runsheet_btn.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Runsheet_btn.ForeColor = Color.Transparent;
            Runsheet_btn.Location = new Point(0, 138);
            Runsheet_btn.Margin = new Padding(0);
            Runsheet_btn.Name = "Runsheet_btn";
            Runsheet_btn.Size = new Size(172, 43);
            Runsheet_btn.TabIndex = 0;
            Runsheet_btn.Text = "Runsheet";
            Runsheet_btn.UseVisualStyleBackColor = false;
            Runsheet_btn.Click += Runsheet_btn_Click;
            // 
            // Servers_btn
            // 
            Servers_btn.BackColor = Color.Transparent;
            Servers_btn.Cursor = Cursors.Hand;
            Servers_btn.FlatStyle = FlatStyle.Flat;
            Servers_btn.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Servers_btn.ForeColor = Color.White;
            Servers_btn.Location = new Point(0, 95);
            Servers_btn.Margin = new Padding(0);
            Servers_btn.Name = "Servers_btn";
            Servers_btn.Size = new Size(172, 43);
            Servers_btn.TabIndex = 1;
            Servers_btn.Text = "Servers";
            Servers_btn.UseVisualStyleBackColor = false;
            Servers_btn.Click += button2_Click;
            // 
            // Print_btn
            // 
            Print_btn.Anchor = AnchorStyles.Top;
            Print_btn.Cursor = Cursors.Hand;
            Print_btn.Location = new Point(759, 138);
            Print_btn.Name = "Print_btn";
            Print_btn.Size = new Size(96, 23);
            Print_btn.TabIndex = 57;
            Print_btn.Text = "Print Runsheet";
            Print_btn.UseVisualStyleBackColor = true;
            Print_btn.Click += Print_btn_Click;
            // 
            // Runsheet_printDocument
            // 
            Runsheet_printDocument.PrintPage += Runsheet_printDocument_PrintPage;
            // 
            // Runsheet_printPreviewDialog
            // 
            Runsheet_printPreviewDialog.AutoScrollMargin = new Size(0, 0);
            Runsheet_printPreviewDialog.AutoScrollMinSize = new Size(0, 0);
            Runsheet_printPreviewDialog.ClientSize = new Size(400, 300);
            Runsheet_printPreviewDialog.Document = Runsheet_printDocument;
            Runsheet_printPreviewDialog.Enabled = true;
            Runsheet_printPreviewDialog.Icon = (Icon)resources.GetObject("Runsheet_printPreviewDialog.Icon");
            Runsheet_printPreviewDialog.Name = "Runsheet_printPreviewDialog";
            Runsheet_printPreviewDialog.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1313, 694);
            Controls.Add(Print_btn);
            Controls.Add(Sidebar_panel);
            Controls.Add(Announcement_dgv);
            Controls.Add(LoadRunsheet_btn);
            Controls.Add(ServiceDate_dgv);
            Controls.Add(SaveRunsheet_btn);
            Controls.Add(ServiceProgram_dgv);
            Controls.Add(Roles_gb);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(OneLifeLogo);
            Name = "Form1";
            Text = "Runsheet Mananger";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)OneLifeLogo).EndInit();
            Roles_gb.ResumeLayout(false);
            Roles_gb.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ServiceProgram_dgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)Announcement_dgv).EndInit();
            Sidebar_panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox OneLifeLogo;
        private Label label1;
        private Label label2;
        private ComboBox MC_cmb;
        private ComboBox Preacher_cmb;
        private ComboBox TeamTime_cmb;
        private ComboBox Welcoming1_cmb;
        private ComboBox Band_cmb;
        private ComboBox Welcoming2_cmb;
        private ComboBox Sound_cmb;
        private ComboBox Projection_cmb;
        private Label MC_lbl;
        private Label Preacher_lbl;
        private Label TeamTime_lbl;
        private Label Welcoming1_lbl;
        private Label Welcoming2_lbl;
        private Label Band_lbl;
        private Label Sound_lbl;
        private Label Projection_lbl;
        private GroupBox Roles_gb;
        private DataGridView ServiceProgram_dgv;
        private DataGridView Announcement_dgv;
        private DataGridViewTextBoxColumn StartTime_col;
        private DataGridViewTextBoxColumn Action_col;
        private DataGridViewComboBoxColumn AssignedTo_col;
        private Button SaveRunsheet_btn;
        private DateTimePicker ServiceDate_dgv;
        private Button LoadRunsheet_btn;
        private DataGridViewTextBoxColumn AnnouncementText_col;
        private Panel Sidebar_panel;
        private Button Servers_btn;
        private Button Runsheet_btn;
        private Button Print_btn;
        private Label label3;
        private ComboBox Camera_cmb;
        private Label label4;
        private ComboBox MediaDirector_cmb;
        private System.Drawing.Printing.PrintDocument Runsheet_printDocument;
        private PrintPreviewDialog Runsheet_printPreviewDialog;
        private PictureBox pictureBox1;
    }
}
