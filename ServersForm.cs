using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace OneLife_Church_West_Runsheet_App


{
    public partial class ServersForm : Form
    {
        public ServersForm()
        {
            InitializeComponent();

            SetupServersGrid();
            LoadServersGrid();

            Servers_dgv.SelectionChanged += Servers_dgv_SelectionChanged;
        }

        private DataTable serversTable;
        private void SaveServer_btn_Click(object sender, EventArgs e)
        {
            try
            {
                // Finish editing the current grid cell
                Servers_dgv.EndEdit();

                if (Servers_dgv.CurrentRow == null)
                {
                    MessageBox.Show("Please select a server.");
                    return;
                }

                // Get server details
                string firstName = Convert.ToString(
                    Servers_dgv.CurrentRow.Cells["FirstName_col"].Value)?.Trim() ?? "";

                string lastName = Convert.ToString(
                    Servers_dgv.CurrentRow.Cells["LastName_col"].Value)?.Trim() ?? "";

                string contactNumber = Convert.ToString(
                    Servers_dgv.CurrentRow.Cells["ContactNumber_col"].Value)?.Trim() ?? "";

                string email = Convert.ToString(
                    Servers_dgv.CurrentRow.Cells["Email_col"].Value)?.Trim() ?? "";

                // Commit any pending checkbox edit
                Servers_dgv.CommitEdit(DataGridViewDataErrorContexts.Commit);
                Servers_dgv.EndEdit();

                // Default new servers to active
                bool isActive = true;

                object activeValue =
                    Servers_dgv.CurrentRow.Cells["IsActive_col"].Value;

                if (activeValue != null && activeValue != DBNull.Value)
                {
                    isActive = Convert.ToBoolean(activeValue);
                }

                // Validate first name
                if (string.IsNullOrWhiteSpace(firstName))
                {
                    MessageBox.Show("First name cannot be empty.");
                    return;
                }

                // Check whether this is an existing server or a new one
                object idValue = Servers_dgv.CurrentRow.Cells["ServerID_col"].Value;



                int serverID;

                if (idValue == null || idValue == DBNull.Value)
                {
                    // INSERT a new server
                    serverID = DatabaseHelper.InsertServer(
                        firstName,
                        lastName,
                        contactNumber,
                        email,
                        isActive);
                }

                else
                {
                    // Try updating the existing server
                    serverID = Convert.ToInt32(idValue);

                    int rowsUpdated = DatabaseHelper.UpdateServer(
                        serverID,
                        firstName,
                        lastName,
                        contactNumber,
                        email,
                        isActive);

                    // If no matching server exists, insert a new one
                    if (rowsUpdated == 0)
                    {
                        serverID = DatabaseHelper.InsertServer(
                            firstName,
                            lastName,
                            contactNumber,
                            email,
                            isActive);
                    }
                }


                // Save role assignments
                List<string> selectedRoles = GetSelectedRoles();

                DatabaseHelper.SaveServerRoles(serverID, selectedRoles);

                // Reload the grid to show the saved server and its new ID
                LoadServersGrid();

                MessageBox.Show(
                    "Server saved successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while saving the server:\n" + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        

        private void SetupServersGrid()
        {
            Servers_dgv.Columns.Clear();

            Servers_dgv.AutoGenerateColumns = false;
            Servers_dgv.AllowUserToAddRows = true;
            Servers_dgv.AllowUserToDeleteRows = true;
            Servers_dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Servers_dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Servers_dgv.MultiSelect = false;
            Servers_dgv.ReadOnly = false;

            Servers_dgv.Columns.Add("ServerID_col", "ID");
            Servers_dgv.Columns.Add("FirstName_col", "First Name");
            Servers_dgv.Columns.Add("LastName_col", "Last Name");
            Servers_dgv.Columns.Add("ContactNumber_col", "Contact Number");
            Servers_dgv.Columns.Add("Email_col", "Email");

            // Create Active checkbox column FIRST
            DataGridViewCheckBoxColumn activeColumn = new DataGridViewCheckBoxColumn();

            activeColumn.Name = "IsActive_col";
            activeColumn.HeaderText = "Active";
            activeColumn.TrueValue = 1;
            activeColumn.FalseValue = 0;
            activeColumn.IndeterminateValue = 0;
            activeColumn.ThreeState = false;
            activeColumn.DefaultCellStyle.NullValue = false;


            Servers_dgv.Columns.Add(activeColumn);

            // Connect columns to database fields
            Servers_dgv.Columns["ServerID_col"].DataPropertyName = "ServerID";
            Servers_dgv.Columns["FirstName_col"].DataPropertyName = "FirstName";
            Servers_dgv.Columns["LastName_col"].DataPropertyName = "LastName";
            Servers_dgv.Columns["ContactNumber_col"].DataPropertyName = "ContactNumber";
            Servers_dgv.Columns["Email_col"].DataPropertyName = "Email";
            Servers_dgv.Columns["IsActive_col"].DataPropertyName = "IsActive";

            Servers_dgv.Columns["ServerID_col"].ReadOnly = true;

            Servers_dgv.DefaultValuesNeeded += Servers_dgv_DefaultValuesNeeded;
        }

        private void Servers_dgv_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            e.Row.Cells["IsActive_col"].Value = 1;
        }


        private void LoadServersGrid()
        {
            serversTable = DatabaseHelper.GetServersForManagement();

            Servers_dgv.DataSource = serversTable;
        }

        private void LoadServerRoles(int serverID)
        {
            List<string> roles = DatabaseHelper.GetServerRoles(serverID);

            MC_chk.Checked = roles.Contains("MC");
            Preacher_chk.Checked = roles.Contains("Preacher");
            TeamTime_chk.Checked = roles.Contains("Team Time");
            Welcoming_chk.Checked = roles.Contains("Welcoming");
            Band_chk.Checked = roles.Contains("Band");
            Projection_chk.Checked = roles.Contains("Projection");
            Sound_chk.Checked = roles.Contains("Sound");
            Camera_chk.Checked = roles.Contains("Camera");
            MediaDirector_chb.Checked = roles.Contains("Media Director");
        }

        private void Servers_dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (Servers_dgv.CurrentRow == null ||
                Servers_dgv.CurrentRow.IsNewRow)
            {
                return;
            }

            object idValue = Servers_dgv.CurrentRow.Cells["ServerID_col"].Value;

            if (idValue == null || idValue == DBNull.Value)
            {
                return;
            }

            int serverID = Convert.ToInt32(idValue);

            LoadServerRoles(serverID);
        }

        private List<string> GetSelectedRoles()
        {
            List<string> roles = new List<string>();

            if (MC_chk.Checked)
                roles.Add("MC");

            if (Preacher_chk.Checked)
                roles.Add("Preacher");

            if (TeamTime_chk.Checked)
                roles.Add("Team Time");

            if (Welcoming_chk.Checked)
                roles.Add("Welcoming");

            if (Band_chk.Checked)
                roles.Add("Band");

            if (Projection_chk.Checked)
                roles.Add("Projection");

            if (Sound_chk.Checked)
                roles.Add("Sound");

            if (Camera_chk.Checked)
                roles.Add("Camera");

            if (MediaDirector_chb.Checked)
                roles.Add("Media Director");

            return roles;
        }

        private void DeleteServer_btn_Click(object sender, EventArgs e)

        {
            // Check whether a server is selected
            if (Servers_dgv.CurrentRow == null ||
                Servers_dgv.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a server first.");
                return;
            }

            // Get the selected server ID
            object idValue = Servers_dgv.CurrentRow.Cells["ServerID_col"].Value;

            if (idValue == null || idValue == DBNull.Value)
            {
                MessageBox.Show("This server has not been saved yet.");
                return;
            }

            int serverID = Convert.ToInt32(idValue);

            // Get the server's name
            string firstName = Convert.ToString(
                Servers_dgv.CurrentRow.Cells["FirstName_col"].Value);

            string lastName = Convert.ToString(
                Servers_dgv.CurrentRow.Cells["LastName_col"].Value);

            string fullName = $"{firstName} {lastName}".Trim();

            // Ask for confirmation
            DialogResult result = MessageBox.Show(
                $"Are you sure you want to deactivate {fullName}?",
                "Confirm Deactivation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                // Deactivate the server
                DatabaseHelper.UpdateServer(
                    serverID,
                    firstName,
                    lastName,
                    Convert.ToString(Servers_dgv.CurrentRow.Cells["ContactNumber_col"].Value) ?? "",
                    Convert.ToString(Servers_dgv.CurrentRow.Cells["Email_col"].Value) ?? "",
                    false);

                // Reload the grid
                LoadServersGrid();

                // Clear role checkboxes
                foreach (Control control in this.Controls)
                {
                    if (control is CheckBox checkBox)
                        checkBox.Checked = false;
                }

                MessageBox.Show(
                    $"{fullName} has been deactivated successfully.",
                    "Server Deactivated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while deactivating the server:\n" + ex.Message,
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Search_txb_TextChanged(object sender, EventArgs e)
        {
       
            if (serversTable == null)
                return;

            DataView view = serversTable.DefaultView;

            string searchText = Search_txb.Text.Trim()
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");

            if (string.IsNullOrWhiteSpace(searchText))
            {
                view.RowFilter = "";
            }
            else
            {
                view.RowFilter =
                    $"Convert(ServerID, 'System.String') LIKE '%{searchText}%' " +
                    $"OR FirstName LIKE '%{searchText}%' " +
                    $"OR LastName LIKE '%{searchText}%' " +
                    $"OR ContactNumber LIKE '%{searchText}%' " +
                    $"OR Email LIKE '%{searchText}%'";
            }
        }
    }

    }

