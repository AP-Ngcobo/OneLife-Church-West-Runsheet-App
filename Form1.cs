using System.Data;
using System.Globalization;


namespace OneLife_Church_West_Runsheet_App
{
    public partial class Form1 : Form
    {
        private int printScheduleRowIndex = 0;
        private int printAnnouncementRowIndex = 0;
        private bool printFirstPage = true;


        private void ServiceProgram_dgv_CellValidating(
        object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (ServiceProgram_dgv.Columns[e.ColumnIndex].Name != "StartTime_col")
                return;

            string timeValue = e.FormattedValue?.ToString().Trim() ?? "";

           
            if (string.IsNullOrWhiteSpace(timeValue))
                return;

            bool validTime = DateTime.TryParseExact(
                timeValue,
                "HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _);

            if (!validTime)
            {
                MessageBox.Show(
                    "Please enter a valid time in 24-hour format (HH:mm).\nExample: 10:00 or 14:30.",
                    "Invalid Time",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                e.Cancel = true;
            }

        }
        public Form1()

        {
            InitializeComponent();
            Runsheet_printDocument.BeginPrint += Runsheet_printDocument_BeginPrint;
        }


        private void LoadServerComboBox(ComboBox comboBox, string roleName)
        {
            
            object selectedValue = comboBox.SelectedValue;

            
            DataTable servers = DatabaseHelper.GetServers(roleName);

            
            comboBox.DataSource = null;
            comboBox.DisplayMember = "FullName";
            comboBox.ValueMember = "ServerID";
            comboBox.DataSource = servers;

            
            comboBox.SelectedIndex = -1;

            
            if (selectedValue != null && selectedValue != DBNull.Value)
            {
                foreach (DataRow row in servers.Rows)
                {
                    if (row["ServerID"].ToString() == selectedValue.ToString())
                    {
                        comboBox.SelectedValue = selectedValue;
                        break;
                    }
                }
            }
        }

        private void RefreshServerComboBoxes()
        {
            LoadServerComboBox(MC_cmb, "MC");
            LoadServerComboBox(Preacher_cmb, "Preacher");
            LoadServerComboBox(TeamTime_cmb, "Team Time");
            LoadServerComboBox(Welcoming1_cmb, "Welcoming");
            LoadServerComboBox(Welcoming2_cmb, "Welcoming");
            LoadServerComboBox(Band_cmb, "Band");
            LoadServerComboBox(Sound_cmb, "Sound");
            LoadServerComboBox(Projection_cmb, "Projection");
            LoadServerComboBox(Camera_cmb, "Camera");
            LoadServerComboBox(MediaDirector_cmb, "Media Director");

            
            LoadAssignedToColumn();
        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (DatabaseHelper.TestConnection(out string message))
            {
                LoadServerComboBox(MC_cmb, "MC");
                LoadServerComboBox(Preacher_cmb, "Preacher");
                LoadServerComboBox(TeamTime_cmb, "Team Time");
                LoadServerComboBox(Welcoming1_cmb, "Welcoming");
                LoadServerComboBox(Welcoming2_cmb, "Welcoming");
                LoadServerComboBox(Band_cmb, "Band");
                LoadServerComboBox(Sound_cmb, "Sound");
                LoadServerComboBox(Projection_cmb, "Projection");
                LoadServerComboBox(Camera_cmb, "Camera");
                LoadServerComboBox(MediaDirector_cmb, "Media Director");

                LoadAssignedToColumn();
                ServiceProgram_dgv.CellValidating += ServiceProgram_dgv_CellValidating;

                MessageBox.Show("Role servers loaded successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(message, "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

            }

            this.Activated += Form1_Activated;
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            RefreshServerComboBoxes();
        }


        private void label3_Click_2(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void MC_cmb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void LoadAssignedToColumn()
        {
            DataTable servers = DatabaseHelper.GetAllServers();

            AssignedTo_col.DataSource = null;
            AssignedTo_col.DisplayMember = "FullName";
            AssignedTo_col.ValueMember = "ServerID";
            AssignedTo_col.DataSource = servers;

            ServiceProgram_dgv.Refresh();

        }




        private void SaveRunsheet_btn_Click(object sender, EventArgs e)
        {

            try
            {
                string serviceDate = ServiceDate_dgv.Value.ToString("yyyy-MM-dd");

                
                string site = "PMB West";
                string serviceTime = "10:00";

                int runsheetID = DatabaseHelper.GetOrCreateRunsheetID(
                    serviceDate,
                    site,
                    serviceTime
                );

                DatabaseHelper.SaveScheduleItems(
                    runsheetID,
                    ServiceProgram_dgv

                );

                DatabaseHelper.SaveAnnouncements(
                    runsheetID,
                    Announcement_dgv
                );
                DatabaseHelper.SaveRoleAssignments(
                    runsheetID,
                    GetRoleAssignments()
                );

                MessageBox.Show(
                    "Runsheet and service schedule saved successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not save the runsheet:\n" + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private Dictionary<string, int?> GetRoleAssignments()
        {
            return new Dictionary<string, int?>
    {
        { "MC", MC_cmb.SelectedValue == null ? null : Convert.ToInt32(MC_cmb.SelectedValue) },

        { "Preacher", Preacher_cmb.SelectedValue == null ? null : Convert.ToInt32(Preacher_cmb.SelectedValue) },

        { "Team Time", TeamTime_cmb.SelectedValue == null ? null : Convert.ToInt32(TeamTime_cmb.SelectedValue) },

        { "Welcoming", Welcoming1_cmb.SelectedValue == null ? null : Convert.ToInt32(Welcoming1_cmb.SelectedValue) },

        { "Welcoming #2", Welcoming2_cmb.SelectedValue == null ? null : Convert.ToInt32(Welcoming2_cmb.SelectedValue) },

        { "Band", Band_cmb.SelectedValue == null ? null : Convert.ToInt32(Band_cmb.SelectedValue) },

        { "Sound", Sound_cmb.SelectedValue == null ? null : Convert.ToInt32(Sound_cmb.SelectedValue) },

        { "Projection", Projection_cmb.SelectedValue == null ? null : Convert.ToInt32(Projection_cmb.SelectedValue) },

        { "Camera", Camera_cmb.SelectedValue == null ? null : Convert.ToInt32(Camera_cmb.SelectedValue) },

        { "Media Director", MediaDirector_cmb.SelectedValue == null ? null : Convert.ToInt32(MediaDirector_cmb.SelectedValue) }
    };
        }

        private void SetRoleAssignments(int runsheetID)
        {
            Dictionary<string, int?> assignments =
                DatabaseHelper.LoadRoleAssignments(runsheetID);

            SetComboBoxValue(MC_cmb, assignments, "MC");

            SetComboBoxValue(Preacher_cmb, assignments, "Preacher");

            SetComboBoxValue(TeamTime_cmb, assignments, "Team Time");

            SetComboBoxValue(Welcoming1_cmb, assignments, "Welcoming");

            SetComboBoxValue(Welcoming2_cmb, assignments, "Welcoming #2");

            SetComboBoxValue(Band_cmb, assignments, "Band");

            SetComboBoxValue(Sound_cmb, assignments, "Sound");

            SetComboBoxValue(Projection_cmb, assignments, "Projection");

            SetComboBoxValue(Camera_cmb, assignments, "Camera");

            SetComboBoxValue(MediaDirector_cmb, assignments, "Media Director");
        }



        private void SetComboBoxValue(
    ComboBox comboBox,
    Dictionary<string, int?> assignments,
    string roleName)
        {
            if (assignments.ContainsKey(roleName) &&
                assignments[roleName].HasValue)
            {
                comboBox.SelectedValue = assignments[roleName].Value;
            }
            else
            {
                comboBox.SelectedIndex = -1;
            }
        }

        private void LoadRunsheet_btn_Click(object sender, EventArgs e)

        {
            try
            {
                string serviceDate = ServiceDate_dgv.Value.ToString("yyyy-MM-dd");

                
                string site = "PMB West";

                int runsheetID = DatabaseHelper.GetRunsheetID(serviceDate, site);

                if (runsheetID == 0)
                {
                    MessageBox.Show(
                        "No runsheet was found for the selected date.",
                        "Runsheet Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }

                
                SetRoleAssignments(runsheetID);
                SetScheduleItems(runsheetID);
                SetAnnouncements(runsheetID);

                MessageBox.Show(
                    "Runsheet role assignments loaded successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Detailed Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void SetScheduleItems(int runsheetID)
        {
            DataTable schedule = DatabaseHelper.LoadScheduleItems(runsheetID);

            ServiceProgram_dgv.Rows.Clear();

            DataTable servers = DatabaseHelper.GetAllServers();

            foreach (DataRow item in schedule.Rows)
            {
                int rowIndex = ServiceProgram_dgv.Rows.Add();

                ServiceProgram_dgv.Rows[rowIndex].Cells["StartTime_col"].Value =
                    item["StartTime"];

                ServiceProgram_dgv.Rows[rowIndex].Cells["Action_col"].Value =
                    item["Action"];

                if (item["ServerID"] != DBNull.Value)
                {
                    long serverID = Convert.ToInt64(item["ServerID"]);

                    bool serverExists = servers.AsEnumerable()
     .Any(row => Convert.ToInt64(row["ServerID"]) == serverID);

                    if (serverExists)
                    {
                        ServiceProgram_dgv.Rows[rowIndex].Cells["AssignedTo_col"].Value =
                            serverID;
                    }
                    else
                    {
                        ServiceProgram_dgv.Rows[rowIndex].Cells["AssignedTo_col"].Value =
                            null;
                    }
                }
                else
                {
                    ServiceProgram_dgv.Rows[rowIndex].Cells["AssignedTo_col"].Value =
                        null;
                }
            }
        }
        private void SetAnnouncements(int runsheetID)
        {
            DataTable announcements = DatabaseHelper.LoadAnnouncements(runsheetID);

            Announcement_dgv.Rows.Clear();

            foreach (DataRow item in announcements.Rows)
            {
                int rowIndex = Announcement_dgv.Rows.Add();

                Announcement_dgv.Rows[rowIndex].Cells["AnnouncementText_col"].Value =
                    item["AnnouncementText"];
            }
        }

        private void ServiceProgram_dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                ServersForm serversForm = new ServersForm();

                serversForm.Show();
            }
        }

        private void Runsheet_btn_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Print_btn_Click(object sender, EventArgs e)
        {
            printScheduleRowIndex = 0;
            printAnnouncementRowIndex = 0;
            printFirstPage = true;

            Runsheet_printPreviewDialog.Document = Runsheet_printDocument;

            Runsheet_printPreviewDialog.ShowDialog();
        }

        private void Runsheet_printDocument_PrintPage(
    object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float pageWidth = e.MarginBounds.Width;
            float bottom = e.MarginBounds.Bottom;

            using (Font titleFont = new Font("Arial", 20, FontStyle.Bold))
            using (Font subtitleFont = new Font("Arial", 12, FontStyle.Bold))
            using (Font headingFont = new Font("Arial", 12, FontStyle.Bold))
            using (Font tableHeaderFont = new Font("Arial", 10, FontStyle.Bold))
            using (Font normalFont = new Font("Arial", 10, FontStyle.Regular))
            using (StringFormat centre = new StringFormat())
            {
                centre.Alignment = StringAlignment.Center;

                

                if (printFirstPage)
                {
                    g.DrawString(
                        "WEST SITE",
                        titleFont,
                        Brushes.Black,
                        new RectangleF(x, y, pageWidth, 35),
                        centre
                    );

                    y += 45;

                    string date = ServiceDate_dgv.Value.ToString("dd MMMM yyyy");

                    g.DrawString(
                        date.ToUpper() + " | RUNSHEET",
                        subtitleFont,
                        Brushes.Black,
                        new RectangleF(x, y, pageWidth, 30),
                        centre
                    );

                    y += 55;

                    
                    DrawTeamAssignments(g, x, y, pageWidth / 2, normalFont);

                    y += 155;

                    printFirstPage = false;
                }
                else
                {
                    g.DrawString(
                        "WEST SITE - RUNSHEET (CONTINUED)",
                        subtitleFont,
                        Brushes.Black,
                        x,
                        y
                    );

                    y += 40;
                }

                

                g.DrawString("SERVICE PROGRAMME", headingFont, Brushes.Black, x, y);

                y += 28;

                float timeWidth = 70;
                float personWidth = 130;
                float actionWidth = pageWidth - timeWidth - personWidth;

                float[] columnWidths = { timeWidth, actionWidth, personWidth };

                string[] headers = { "Time", "Action", "Person" };

                float headerHeight = 25;
                float currentX = x;

                for (int i = 0; i < headers.Length; i++)
                {
                    g.DrawRectangle(
                        Pens.Black,
                        currentX,
                        y,
                        columnWidths[i],
                        headerHeight
                    );

                    g.DrawString(
                        headers[i],
                        tableHeaderFont,
                        Brushes.Black,
                        new RectangleF(currentX + 4, y + 4, columnWidths[i] - 8, headerHeight - 8)
                    );

                    currentX += columnWidths[i];
                }

                y += headerHeight;

                // Print programme rows
                while (printScheduleRowIndex < ServiceProgram_dgv.Rows.Count)
                {
                    DataGridViewRow row =
                        ServiceProgram_dgv.Rows[printScheduleRowIndex];

                    if (row.IsNewRow)
                    {
                        printScheduleRowIndex++;
                        continue;
                    }

                    string time = Convert.ToString(
                        row.Cells["StartTime_col"].FormattedValue);

                    string action = Convert.ToString(
                        row.Cells["Action_col"].FormattedValue);

                    string person = Convert.ToString(
                        row.Cells["AssignedTo_col"].FormattedValue);

                    float actionHeight = g.MeasureString(
                        action ?? "",
                        normalFont,
                        (int)(actionWidth - 8)
                    ).Height;

                    float personHeight = g.MeasureString(
                        person ?? "",
                        normalFont,
                        (int)(personWidth - 8)
                    ).Height;

                    float rowHeight = Math.Max(
                        25,
                        Math.Max(actionHeight, personHeight) + 8
                    );

                    
                    if (y + rowHeight > bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    currentX = x;

                    string[] values = { time ?? "", action ?? "", person ?? "" };

                    for (int i = 0; i < values.Length; i++)
                    {
                        g.DrawRectangle(
                            Pens.Black,
                            currentX,
                            y,
                            columnWidths[i],
                            rowHeight
                        );

                        g.DrawString(
                            values[i],
                            normalFont,
                            Brushes.Black,
                            new RectangleF(
                                currentX + 4,
                                y + 4,
                                columnWidths[i] - 8,
                                rowHeight - 8
                            )
                        );

                        currentX += columnWidths[i];
                    }

                    y += rowHeight;

                    printScheduleRowIndex++;
                }

                

                y += 25;

                if (printAnnouncementRowIndex == 0)
                {
                    if (y + 35 > bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    g.DrawString(
                        "ANNOUNCEMENTS",
                        headingFont,
                        Brushes.Black,
                        x,
                        y
                    );

                    y += 30;
                }
                else
                {
                    g.DrawString(
                        "ANNOUNCEMENTS (CONTINUED)",
                        headingFont,
                        Brushes.Black,
                        x,
                        y
                    );

                    y += 30;
                }

                while (printAnnouncementRowIndex < Announcement_dgv.Rows.Count)
                {
                    DataGridViewRow row =
                        Announcement_dgv.Rows[printAnnouncementRowIndex];

                    if (row.IsNewRow)
                    {
                        printAnnouncementRowIndex++;
                        continue;
                    }

                    string announcement = Convert.ToString(
                        row.Cells["AnnouncementText_col"].FormattedValue);

                    if (string.IsNullOrWhiteSpace(announcement))
                    {
                        printAnnouncementRowIndex++;
                        continue;
                    }

                    string bulletText = "• " + announcement;

                    float textHeight = g.MeasureString(
                        bulletText,
                        normalFont,
                        (int)(pageWidth - 10)
                    ).Height;

                    float announcementHeight = textHeight + 10;

                    if (y + announcementHeight > bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    g.DrawString(
                        bulletText,
                        normalFont,
                        Brushes.Black,
                        new RectangleF(
                            x + 10,
                            y,
                            pageWidth - 10,
                            announcementHeight
                        )
                    );

                    y += announcementHeight;

                    printAnnouncementRowIndex++;
                }

                
                e.HasMorePages = false;
            }
        }


        private void DrawTeamAssignments(
        Graphics g, float x, float y, float columnWidth, Font font)
        {
            float lineHeight = 28;

            string[,] teams =
            {
                { "BAND", Band_cmb.Text },
                { "SOUND", Sound_cmb.Text },
                { "PROJECTION", Projection_cmb.Text },
                { "MEDIA DIRECTOR", MediaDirector_cmb.Text },
                { "MC", MC_cmb.Text },
                { "PREACHER", Preacher_cmb.Text },
                { "TEAM TIME", TeamTime_cmb.Text },
                { "CAMERA", Camera_cmb.Text },
                { "WELCOMING", GetWelcomingNames() }
            };

            for (int i = 0; i < teams.GetLength(0); i++)
            {
                int column = i % 2;
                int row = i / 2;

                float drawX = x + (column * columnWidth);
                float drawY = y + (row * lineHeight);

                string text = $"{teams[i, 0]}: {teams[i, 1]}";

                g.DrawString(text, font, Brushes.Black, drawX, drawY);
            }
        }
        private string GetWelcomingNames()
        {
            string first = Welcoming1_cmb.Text;
            string second = Welcoming2_cmb.Text;

            if (string.IsNullOrWhiteSpace(first))
                return second;

            if (string.IsNullOrWhiteSpace(second))
                return first;

            return first + " & " + second;
        }

        private void Sidebar_panel_Paint(object sender, PaintEventArgs e)
        {

        }
    
    private void Runsheet_printDocument_BeginPrint(
    object sender,
    System.Drawing.Printing.PrintEventArgs e)
        {
            printScheduleRowIndex = 0;
            printAnnouncementRowIndex = 0;
            printFirstPage = true;
        }
    }

}