using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using System.Data;
using System.Collections.Generic;
using System.IO;

namespace OneLife_Church_West_Runsheet_App
{
    public static class DatabaseHelper
    {
        private static readonly string databasePath =
             Path.Combine(
             AppDomain.CurrentDomain.BaseDirectory,
             "Database",
             "OneLifeRunsheets.db"
         );

        private static readonly string connectionString =
            $"Data Source={databasePath};Foreign Keys=True;";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }

        public static bool TestConnection(out string message)
        {
            try
            {
                using (SqliteConnection connection = GetConnection())
                {
                    connection.Open();

                    message = "Successfully connected to the Runsheets database!";
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = "Database connection failed:\n" + ex.Message;
                return false;
            }
        }


        public static DataTable GetServers(string roleName)
        {
            DataTable servers = new DataTable();

            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT 
                Servers.ServerID,
                Servers.FirstName || ' ' || Servers.LastName AS FullName
            FROM Servers
            JOIN ServerRoles
                ON Servers.ServerID = ServerRoles.ServerID
            JOIN Roles
                ON ServerRoles.RoleID = Roles.RoleID
            WHERE Servers.IsActive = 1
              AND Roles.RoleName = @RoleName
            ORDER BY Servers.FirstName;";

                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RoleName", roleName);

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        servers.Load(reader);
                    }
                }
            }

            return servers;
        }

        public static DataTable GetAllServers()
        {
            DataTable servers = new DataTable();

            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                ServerID,
                TRIM(FirstName || ' ' || COALESCE(LastName, '')) AS FullName
            FROM Servers
            WHERE IsActive = 1
            ORDER BY FirstName;";

                using (SqliteCommand command = new SqliteCommand(query, connection))
                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    servers.Load(reader);
                }
            }

            return servers;
        }

        public static void SaveScheduleItems(
        int runsheetID,
        DataGridView scheduleGrid)
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    
                    string deleteQuery = @"
                DELETE FROM ScheduleItems
                WHERE RunsheetID = @RunsheetID;";

                    using (SqliteCommand deleteCommand =
                        new SqliteCommand(deleteQuery, connection, transaction))
                    {
                        deleteCommand.Parameters.AddWithValue("@RunsheetID", runsheetID);
                        deleteCommand.ExecuteNonQuery();
                    }

                    
                    string insertQuery = @"
                INSERT INTO ScheduleItems
                (RunsheetID, StartTime, Action, ServerID, AssignedLabel, SortOrder)
                VALUES
                (@RunsheetID, @StartTime, @Action, @ServerID, NULL, @SortOrder);";

                    using (SqliteCommand insertCommand =
                        new SqliteCommand(insertQuery, connection, transaction))
                    {
                        insertCommand.Parameters.Add("@RunsheetID", SqliteType.Integer);
                        insertCommand.Parameters.Add("@StartTime", SqliteType.Text);
                        insertCommand.Parameters.Add("@Action", SqliteType.Text);
                        insertCommand.Parameters.Add("@ServerID", SqliteType.Integer);
                        insertCommand.Parameters.Add("@SortOrder", SqliteType.Integer);

                        int sortOrder = 1;

                        foreach (DataGridViewRow row in scheduleGrid.Rows)
                        {
                            if (row.IsNewRow)
                                continue;

                            string startTime = Convert.ToString(
                                row.Cells["StartTime_col"].Value)?.Trim();

                            string action = Convert.ToString(
                                row.Cells["Action_col"].Value)?.Trim();

                            if (string.IsNullOrWhiteSpace(startTime) ||
                                string.IsNullOrWhiteSpace(action))
                                continue;

                            object assignedValue =
                                row.Cells["AssignedTo_col"].Value;

                            insertCommand.Parameters["@RunsheetID"].Value = runsheetID;
                            insertCommand.Parameters["@StartTime"].Value = startTime;
                            insertCommand.Parameters["@Action"].Value = action;

                            if (assignedValue == null ||
                                assignedValue == DBNull.Value ||
                                string.IsNullOrWhiteSpace(assignedValue.ToString()))
                            {
                                insertCommand.Parameters["@ServerID"].Value = DBNull.Value;
                            }
                            else
                            {
                                insertCommand.Parameters["@ServerID"].Value =
                                    Convert.ToInt32(assignedValue);
                            }

                            insertCommand.Parameters["@SortOrder"].Value = sortOrder++;

                            insertCommand.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }
        }

        public static int GetOrCreateRunsheetID(
        string serviceDate,
        string site,
        string serviceTime)
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    string insertQuery = @"
                INSERT INTO Runsheets (ServiceDate, Site, ServiceTime)
                VALUES (@ServiceDate, @Site, @ServiceTime)
                ON CONFLICT(ServiceDate, Site) DO NOTHING;";

                    using (SqliteCommand insertCommand =
                        new SqliteCommand(insertQuery, connection, transaction))
                    {
                        insertCommand.Parameters.AddWithValue("@ServiceDate", serviceDate);
                        insertCommand.Parameters.AddWithValue("@Site", site);
                        insertCommand.Parameters.AddWithValue("@ServiceTime", serviceTime);

                        insertCommand.ExecuteNonQuery();
                    }

                    string selectQuery = @"
                SELECT RunsheetID
                FROM Runsheets
                WHERE ServiceDate = @ServiceDate
                AND Site = @Site;";

                    int runsheetID;

                    using (SqliteCommand selectCommand =
                        new SqliteCommand(selectQuery, connection, transaction))
                    {
                        selectCommand.Parameters.AddWithValue("@ServiceDate", serviceDate);
                        selectCommand.Parameters.AddWithValue("@Site", site);

                        runsheetID = Convert.ToInt32(selectCommand.ExecuteScalar());
                    }

                    transaction.Commit();

                    return runsheetID;
                }
            }
        }


        public static void SaveAnnouncements(
        int runsheetID,
        DataGridView announcementGrid)
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    
                    string deleteQuery = @"
                DELETE FROM Announcements
                WHERE RunsheetID = @RunsheetID;";

                    using (SqliteCommand deleteCommand =
                        new SqliteCommand(deleteQuery, connection, transaction))
                    {
                        deleteCommand.Parameters.AddWithValue("@RunsheetID", runsheetID);
                        deleteCommand.ExecuteNonQuery();
                    }

                    
                    string insertQuery = @"
                INSERT INTO Announcements
                (RunsheetID, AnnouncementText, SortOrder)
                VALUES
                (@RunsheetID, @AnnouncementText, @SortOrder);";

                    using (SqliteCommand insertCommand =
                        new SqliteCommand(insertQuery, connection, transaction))
                    {
                        insertCommand.Parameters.Add("@RunsheetID", SqliteType.Integer);
                        insertCommand.Parameters.Add("@AnnouncementText", SqliteType.Text);
                        insertCommand.Parameters.Add("@SortOrder", SqliteType.Integer);

                        int sortOrder = 1;

                        foreach (DataGridViewRow row in announcementGrid.Rows)
                        {
                            if (row.IsNewRow)
                                continue;

                            string announcement = Convert.ToString(
                                row.Cells["AnnouncementText_col"].Value)?.Trim();

                            if (string.IsNullOrWhiteSpace(announcement))
                                continue;

                            insertCommand.Parameters["@RunsheetID"].Value = runsheetID;
                            insertCommand.Parameters["@AnnouncementText"].Value = announcement;
                            insertCommand.Parameters["@SortOrder"].Value = sortOrder++;

                            insertCommand.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }
        }


        public static void SaveRoleAssignments(
            int runsheetID,
            Dictionary<string, int?> roleAssignments)
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    string deleteQuery = @"
                        DELETE FROM RunsheetRoleAssignments
                        WHERE RunsheetID = @RunsheetID;";

                    using (SqliteCommand deleteCommand =
                        new SqliteCommand(deleteQuery, connection, transaction))
                    {
                        deleteCommand.Parameters.AddWithValue("@RunsheetID", runsheetID);
                        deleteCommand.ExecuteNonQuery();
                    }

                    string insertQuery = @"
                        INSERT INTO RunsheetRoleAssignments
                        (RunsheetID, RoleID, ServerID, SlotNumber)
                        VALUES
                        (@RunsheetID, @RoleID, @ServerID, 1);";

                    using (SqliteCommand insertCommand =
                        new SqliteCommand(insertQuery, connection, transaction))
                    {
                        insertCommand.Parameters.Add("@RunsheetID", SqliteType.Integer);
                        insertCommand.Parameters.Add("@RoleID", SqliteType.Integer);
                        insertCommand.Parameters.Add("@ServerID", SqliteType.Integer);

                        foreach (var assignment in roleAssignments)
                        {
                            
                            string roleQuery = @"
                                SELECT RoleID
                                FROM Roles
                                WHERE RoleName = @RoleName;";

                            int roleID;

                            using (SqliteCommand roleCommand =
                                new SqliteCommand(roleQuery, connection, transaction))
                            {
                                roleCommand.Parameters.AddWithValue(
                                    "@RoleName", assignment.Key);

                                object result = roleCommand.ExecuteScalar();

                                if (result == null)
                                    throw new Exception(
                                        $"Role '{assignment.Key}' was not found in the database.");

                                roleID = Convert.ToInt32(result);
                            }

                            insertCommand.Parameters["@RunsheetID"].Value = runsheetID;
                            insertCommand.Parameters["@RoleID"].Value = roleID;

                            insertCommand.Parameters["@ServerID"].Value =
                                assignment.Value.HasValue
                                    ? assignment.Value.Value
                                    : DBNull.Value;

                            insertCommand.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }
        }
        public static int GetRunsheetID(string serviceDate, string site)
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT RunsheetID
            FROM Runsheets
            WHERE ServiceDate = @ServiceDate
            AND Site = @Site;";

                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ServiceDate", serviceDate);
                    command.Parameters.AddWithValue("@Site", site);

                    object result = command.ExecuteScalar();

                    if (result == null)
                        return 0;

                    return Convert.ToInt32(result);
                }
            }
        }

        public static Dictionary<string, int?> LoadRoleAssignments(int runsheetID)
        {
            Dictionary<string, int?> assignments = new Dictionary<string, int?>();

            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT Roles.RoleName, RunsheetRoleAssignments.ServerID
            FROM RunsheetRoleAssignments
            INNER JOIN Roles
                ON RunsheetRoleAssignments.RoleID = Roles.RoleID
            WHERE RunsheetRoleAssignments.RunsheetID = @RunsheetID;";

                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RunsheetID", runsheetID);

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string roleName = reader["RoleName"].ToString();

                            int? serverID = reader["ServerID"] == DBNull.Value
                                ? null
                                : Convert.ToInt32(reader["ServerID"]);

                            assignments[roleName] = serverID;
                        }
                    }
                }
            }

            return assignments;
        }

        public static DataTable LoadScheduleItems(int runsheetID)
        {
            DataTable schedule = new DataTable();

            schedule.Columns.Add("StartTime", typeof(string));
            schedule.Columns.Add("Action", typeof(string));
            schedule.Columns.Add("ServerID", typeof(long));

            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT StartTime, Action, ServerID
            FROM ScheduleItems
            WHERE RunsheetID = @RunsheetID
            ORDER BY SortOrder;";

                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RunsheetID", runsheetID);

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DataRow row = schedule.NewRow();

                            row["StartTime"] = reader["StartTime"];
                            row["Action"] = reader["Action"];

                            row["ServerID"] = reader["ServerID"] == DBNull.Value
                                ? DBNull.Value
                                : Convert.ToInt32(reader["ServerID"]);

                            schedule.Rows.Add(row);
                        }
                    }
                }
            }

            return schedule;
        }

        public static DataTable LoadAnnouncements(int runsheetID)
        {
            DataTable announcements = new DataTable();

            announcements.Columns.Add("AnnouncementText", typeof(string));

            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT AnnouncementText
            FROM Announcements
            WHERE RunsheetID = @RunsheetID
            ORDER BY SortOrder;";

                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RunsheetID", runsheetID);

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DataRow row = announcements.NewRow();

                            row["AnnouncementText"] = reader["AnnouncementText"];

                            announcements.Rows.Add(row);
                        }
                    }
                }
            }

            return announcements;
        }

        public static DataTable GetServersForManagement()
        {
            DataTable servers = new DataTable();

            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
                SELECT
                    ServerID,
                    FirstName,
                    LastName,
                    ContactNumber,
                    Email,
                    IsActive
                FROM Servers
                ORDER BY ServerID ASC;";

                using (SqliteCommand command = new SqliteCommand(query, connection))
                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    servers.Load(reader);
                }

                
                servers.Columns["LastName"].AllowDBNull = true;
                servers.Columns["ContactNumber"].AllowDBNull = true;
                servers.Columns["Email"].AllowDBNull = true;
            }

            return servers;
        }

        public static List<string> GetServerRoles(int serverID)
        {
            List<string> roles = new List<string>();

            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT Roles.RoleName
            FROM ServerRoles
            INNER JOIN Roles ON ServerRoles.RoleID = Roles.RoleID
            WHERE ServerRoles.ServerID = @ServerID;";

                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ServerID", serverID);

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            roles.Add(reader["RoleName"].ToString());
                        }
                    }
                }
            }

            return roles;
        }

        public static void SaveServerRoles(int serverID, List<string> roles)
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    
                    string deleteQuery = @"
                DELETE FROM ServerRoles
                WHERE ServerID = @ServerID;";

                    using (SqliteCommand deleteCommand =
                        new SqliteCommand(deleteQuery, connection, transaction))
                    {
                        deleteCommand.Parameters.AddWithValue("@ServerID", serverID);
                        deleteCommand.ExecuteNonQuery();
                    }

                    
                    string insertQuery = @"
                INSERT INTO ServerRoles (ServerID, RoleID)
                SELECT @ServerID, RoleID
                FROM Roles
                WHERE RoleName = @RoleName;";

                    foreach (string role in roles)
                    {
                        using (SqliteCommand insertCommand =
                            new SqliteCommand(insertQuery, connection, transaction))
                        {
                            insertCommand.Parameters.AddWithValue("@ServerID", serverID);
                            insertCommand.Parameters.AddWithValue("@RoleName", role);

                            insertCommand.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }
        }

        public static int UpdateServer(
         int serverID,
         string firstName,
         string lastName,
         string contactNumber,
         string email,
         bool isActive)
            {
                using (SqliteConnection connection = GetConnection())
                {
                    connection.Open();

                    string query = @"
                UPDATE Servers
                SET
                    FirstName = @FirstName,
                    LastName = @LastName,
                    ContactNumber = @ContactNumber,
                    Email = @Email,
                    IsActive = @IsActive
                WHERE ServerID = @ServerID;";

                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ServerID", serverID);
                    command.Parameters.AddWithValue("@FirstName", firstName);
                    command.Parameters.AddWithValue("@LastName", lastName ?? "");
                    command.Parameters.AddWithValue("@ContactNumber", contactNumber ?? "");
                    command.Parameters.AddWithValue("@Email", email ?? "");
                    command.Parameters.AddWithValue("@IsActive", isActive ? 1 : 0);

                    return command.ExecuteNonQuery();
                }
            }
        }

        public static int InsertServer(
        string firstName,
        string lastName,
        string contactNumber,
        string email,
        bool isActive)
            {
                using (SqliteConnection connection = GetConnection())
                {
                    connection.Open();

                    string query = @"
                INSERT INTO Servers
                (FirstName, LastName, ContactNumber, Email, IsActive)
                VALUES
                (@FirstName, @LastName, @ContactNumber, @Email, @IsActive);

                SELECT last_insert_rowid();";

                    using (SqliteCommand command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FirstName", firstName);
                        command.Parameters.AddWithValue("@LastName", lastName ?? "");
                        command.Parameters.AddWithValue("@ContactNumber", contactNumber ?? "");
                        command.Parameters.AddWithValue("@Email", email ?? "");
                        command.Parameters.AddWithValue("@IsActive", isActive ? 1 : 0);

                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
        }
}