using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AMOEMSUN
{
    public partial class HIRAform : Form
    {
        public HIRAform()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection(AMOEM.ConnectionString.connectionstring);
        BindingSource BindingSource1 = new BindingSource();
        private string GetHIRA_query = @"select * from [HIRA] order by [HIRA No] ASC";
        DataSet GetData(string s)
        {
            DataSet data = new DataSet();

            string query = s;
            using (SqlConnection connection = new SqlConnection(AMOEM.ConnectionString.connectionstring))
            {
                connection.Open();

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.Fill(data);
                connection.Close();
            }

            return data;
        }
        string CheckHIRAnumber(string s)
        {
            string s0 = @"select [HIRA No] from [HIRA] where [HIRA No] = '" + s + "';";
            if (GetData(s0).Tables[0].Rows.Count > 0)
            {
                return s;
            }
            else
            {
                return "";
            }
        }

        private void ShowData(string s)
        {
            ADGVHIRA.ClearFilter();
            BindingSource1.RemoveFilter();
            ADGVHIRA.Columns.Clear();
            BindingSource1.DataSource = GetData(s).Tables[0];
            ADGVHIRA.DataSource = BindingSource1;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (HIRAnumberTextBox.Text != "")
            {
                string s0 = @"select * from [HIRA] where [HIRA No] = '" + HIRAnumberTextBox.Text +
                    "' and [Department related] = '" + DepttextBox.Text + "' and [Safety event] = '" + SafetyeventtextBox.Text
                    + "' and [Identified hazard] = '" + HazardtextBox.Text + "' and [Risk index] = '" + RiskindexcomboBox.Text
                    + "' and [Risk tolerability] = '" + tolerabilitycomboBox.Text
                    + "' and [Action code] = '" + ActioncodetextBox.Text
                    + "' and [Mitigation] = '" + MitigationtextBox.Text
                    + "' and [Responsible] = '" + ResponsibletextBox.Text
                    + "' and [Due date] = '" + Duedate.Value.ToString("yyyy-MM-dd")
                    + "' and [Closed date] ='" + Closeddate.Value.ToString("yyyy-MM-dd")
                    + "' and [Status] = '" + StatusBox.Text + @"'";
                if (GetData(s0).Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("This record has already existed!");
                }
                else
                {
                    SqlCommand cmd = new SqlCommand(@"INSERT INTO [HIRA] 
            ([HIRA No], [Department related], [Safety event], [Identified hazard], 
             [Risk index], [Risk tolerability], [Action code], [Mitigation], 
             [Responsible], [Due date], [Closed date], [Status])
            VALUES 
            (@HIRANo, @Department, @SafetyEvent, @Hazard, 
             @RiskIndex, @Tolerability, @ActionCode, @Mitigation, 
             @Responsible, @DueDate, @ClosedDate, @Status)", connection);

                    connection.Open();

                    cmd.Parameters.AddWithValue("@HIRANo", HIRAnumberTextBox.Text);
                    cmd.Parameters.AddWithValue("@Department", DepttextBox.Text);
                    cmd.Parameters.AddWithValue("@SafetyEvent", SafetyeventtextBox.Text);
                    cmd.Parameters.AddWithValue("@Hazard", HazardtextBox.Text);
                    cmd.Parameters.AddWithValue("@RiskIndex", RiskindexcomboBox.Text);
                    cmd.Parameters.AddWithValue("@Tolerability", tolerabilitycomboBox.Text);
                    cmd.Parameters.AddWithValue("@ActionCode", ActioncodetextBox.Text);
                    cmd.Parameters.AddWithValue("@Mitigation", MitigationtextBox.Text);
                    cmd.Parameters.AddWithValue("@Responsible", ResponsibletextBox.Text);
                    cmd.Parameters.AddWithValue("@Status", StatusBox.Text);
                    cmd.Parameters.AddWithValue("@Duedate", Duedate.Value.ToString("yyyy-MM-dd"));

                    cmd.Parameters.AddWithValue("@Closeddate", System.Data.SqlTypes.SqlDateTime.Null); // Closed date luôn null khi insert mới


                    cmd.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Insert Successfully");
                    string s = @"select * from [HIRA] where [HIRA No] = '" + HIRAnumberTextBox.Text + "';";
                    ShowData(s);
                }
            }
            else
            {
                MessageBox.Show("Please detail 'HIRA Number'!");
            }

            this.ActiveControl = null;
        }

        private void ADGVHIRA_FilterStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Filter = this.ADGVHIRA.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void ADGVHIRA_SortStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Sort = this.ADGVHIRA.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            connection.Open();

            // 1. Lấy Due date gốc từ DB
            SqlCommand getOldDueDateCmd = new SqlCommand(
                @"SELECT [Due date] FROM [HIRA] 
          WHERE [HIRA No] = @HIRANo AND 
                [Department related] = @Department AND 
                [Safety event] = @SafetyEvent AND 
                [Identified hazard] = @Hazard AND 
                [Risk index] = @RiskIndex AND 
                [Risk tolerability] = @Tolerability AND 
                [Action code] = @ActionCode AND 
                [Mitigation] = @Mitigation AND 
                [Responsible] = @Responsible", connection);

            getOldDueDateCmd.Parameters.AddWithValue("@HIRANo", HIRAnumberTextBox.Text);
            getOldDueDateCmd.Parameters.AddWithValue("@Department", DepttextBox.Text);
            getOldDueDateCmd.Parameters.AddWithValue("@SafetyEvent", SafetyeventtextBox.Text);
            getOldDueDateCmd.Parameters.AddWithValue("@Hazard", HazardtextBox.Text);
            getOldDueDateCmd.Parameters.AddWithValue("@RiskIndex", RiskindexcomboBox.Text);
            getOldDueDateCmd.Parameters.AddWithValue("@Tolerability", tolerabilitycomboBox.Text);
            getOldDueDateCmd.Parameters.AddWithValue("@ActionCode", ActioncodetextBox.Text);
            getOldDueDateCmd.Parameters.AddWithValue("@Mitigation", MitigationtextBox.Text);
            getOldDueDateCmd.Parameters.AddWithValue("@Responsible", ResponsibletextBox.Text);

            object dbDueDateObj = getOldDueDateCmd.ExecuteScalar();

            DateTime? dbDueDate = null;
            if (dbDueDateObj != null && dbDueDateObj != DBNull.Value)
            {
                dbDueDate = Convert.ToDateTime(dbDueDateObj).Date;
            }

            // 2. Chuẩn bị câu lệnh UPDATE
            SqlCommand cmd = new SqlCommand(@"UPDATE [HIRA]
SET 
    [Status] = @Status,  
    [Closed date] = @Closeddate, 
    [Due date] = @Duedate
WHERE 
    [HIRA No] = @HIRANo AND 
    [Department related] = @Department AND 
    [Safety event] = @SafetyEvent AND 
    [Identified hazard] = @Hazard AND 
    [Risk index] = @RiskIndex AND 
    [Risk tolerability] = @Tolerability AND 
    [Action code] = @ActionCode AND 
    [Mitigation] = @Mitigation AND 
    [Responsible] = @Responsible", connection);

            // Gán các tham số WHERE
            cmd.Parameters.AddWithValue("@HIRANo", HIRAnumberTextBox.Text);
            cmd.Parameters.AddWithValue("@Department", DepttextBox.Text);
            cmd.Parameters.AddWithValue("@SafetyEvent", SafetyeventtextBox.Text);
            cmd.Parameters.AddWithValue("@Hazard", HazardtextBox.Text);
            cmd.Parameters.AddWithValue("@RiskIndex", RiskindexcomboBox.Text);
            cmd.Parameters.AddWithValue("@Tolerability", tolerabilitycomboBox.Text);
            cmd.Parameters.AddWithValue("@ActionCode", ActioncodetextBox.Text);
            cmd.Parameters.AddWithValue("@Mitigation", MitigationtextBox.Text);
            cmd.Parameters.AddWithValue("@Responsible", ResponsibletextBox.Text);

            // Giá trị cần update
            cmd.Parameters.AddWithValue("@Status", StatusBox.Text);
            cmd.Parameters.AddWithValue("@Duedate", Duedate.Value.Date);

            // 3. Xử lý Closed date tùy theo việc due date có bị thay đổi không
            if (dbDueDate == null || dbDueDate.Value != Duedate.Value.Date)
            {
                // Nếu Due Date thay đổi => Reset Closed date về null
                cmd.Parameters.AddWithValue("@Closeddate", DBNull.Value);
            }
            else
            {
                // Nếu Due Date không thay đổi => xử lý như bình thường theo checkbox
                if (Closeddate.Checked)
                    cmd.Parameters.AddWithValue("@Closeddate", Closeddate.Value.Date);
                else
                    cmd.Parameters.AddWithValue("@Closeddate", DBNull.Value);
            }

            cmd.ExecuteNonQuery();
            connection.Close();

            MessageBox.Show("Update Successfully");
            ShowData("SELECT * FROM [HIRA] WHERE [HIRA No] = '" + HIRAnumberTextBox.Text + "'");
            this.ActiveControl = null;
        }

        private void ShowAllDataButton_Click(object sender, EventArgs e)
        {
            ShowData(GetHIRA_query);
        }

        private void ADGVHIRA_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < ADGVHIRA.Rows.Count)
            {
                DataGridViewRow row = ADGVHIRA.Rows[e.RowIndex];

                HIRAnumberTextBox.Text = row.Cells["HIRA No"].Value?.ToString();
                DepttextBox.Text = row.Cells["Department related"].Value?.ToString();
                SafetyeventtextBox.Text = row.Cells["Safety event"].Value?.ToString();
                HazardtextBox.Text = row.Cells["Identified hazard"].Value?.ToString();
                RiskindexcomboBox.Text = row.Cells["Risk index"].Value?.ToString();
                tolerabilitycomboBox.Text = row.Cells["Risk tolerability"].Value?.ToString();
                ActioncodetextBox.Text = row.Cells["Action code"].Value?.ToString();
                MitigationtextBox.Text = row.Cells["Mitigation"].Value?.ToString();
                ResponsibletextBox.Text = row.Cells["Responsible"].Value?.ToString();
                StatusBox.Text = row.Cells["Status"].Value?.ToString();
                Duedate.Value = Convert.ToDateTime(row.Cells["Due date"].Value);

                // Xử lý Closed date có thể NULL
                if (row.Cells["Closed date"].Value != DBNull.Value && row.Cells["Closed date"].Value != null && !string.IsNullOrWhiteSpace(row.Cells["Closed date"].Value.ToString()))
                {
                    Closeddate.Value = Convert.ToDateTime(row.Cells["Closed date"].Value);
                    Closeddate.CustomFormat = "yyyy-MM-dd";
                }
                else
                {
                    Closeddate.Value = DateTime.Today;
                    Closeddate.CustomFormat = " "; // Làm trắng hiển thị
                }

                StatusBox.Text = row.Cells["Status"].Value?.ToString();
            }
        }

        private void HIRAform_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            // Gán sự kiện filter & sort
            ADGVHIRA.FilterStringChanged += ADGVHIRA_FilterStringChanged;
            ADGVHIRA.SortStringChanged += ADGVHIRA_SortStringChanged;
            ShowData(GetHIRA_query);
            this.ADGVHIRA.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVHIRA_CellContentClick);
        }
    }
}
