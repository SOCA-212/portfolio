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
    public partial class EmploymentHistory : Form
    {
        public EmploymentHistory()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection(AMOEM.ConnectionString.connectionstring);
        BindingSource BindingSource1 = new BindingSource();
        private string GetEmploymentHistory_query = @"select * from [Employment History] order by [Staff ID] ASC";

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
        string CheckStaffID(string s)
        {
            string s0 = @"select [Staff ID] from [Employment History] where [Staff ID] = '" + s + "';";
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
            ADGVHistory.ClearFilter();
            BindingSource1.RemoveFilter();
            ADGVHistory.Columns.Clear();
            BindingSource1.DataSource = GetData(s).Tables[0];
            ADGVHistory.DataSource = BindingSource1;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }
        private void EmploymentHistory_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            // Gán sự kiện filter & sort
            ADGVHistory.FilterStringChanged += ADGVHistory_FilterStringChanged;
            ADGVHistory.SortStringChanged += ADGVHistory_SortStringChanged;
            ShowData(GetEmploymentHistory_query);
            this.ADGVHistory.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVHistory_CellContentClick);
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (StaffIDTextBox.Text != "")
            {
                string checkQuery = @"SELECT * FROM [Employment History]
                          WHERE [Staff ID] = @StaffID
                            AND [Company] = @Company
                            AND [Job position] = @JobPosition
                            AND ([From] = @FromDate OR @FromDate IS NULL)
                            AND ([To] = @ToDate OR @ToDate IS NULL)";

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Company", CompanytextBox.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@JobPosition", JobtextBox.Text.Trim());

                    checkCmd.Parameters.AddWithValue("@FromDate",
                        Fromdate.CustomFormat == " " ? (object)DBNull.Value : Fromdate.Value.Date);
                    checkCmd.Parameters.AddWithValue("@ToDate",
                        Todate.CustomFormat == " " ? (object)DBNull.Value : Todate.Value.Date);

                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(checkCmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    connection.Close();

                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show("This employment history record already exists!");
                    }
                    else
                    {
                        string insertQuery = @"INSERT INTO [Employment History]
                ([Staff ID], [Company], [Job position], [From], [To])
                VALUES
                (@StaffID, @Company, @JobPosition, @FromDate, @ToDate)";

                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, connection))
                        {
                            insertCmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text.Trim());
                            insertCmd.Parameters.AddWithValue("@Company", CompanytextBox.Text.Trim());
                            insertCmd.Parameters.AddWithValue("@JobPosition", JobtextBox.Text.Trim());
                            insertCmd.Parameters.AddWithValue("@FromDate",
                                Fromdate.CustomFormat == " " ? (object)DBNull.Value : Fromdate.Value.Date);
                            insertCmd.Parameters.AddWithValue("@ToDate",
                                Todate.CustomFormat == " " ? (object)DBNull.Value : Todate.Value.Date);

                            connection.Open();
                            insertCmd.ExecuteNonQuery();
                            connection.Close();

                            MessageBox.Show("Insert Successfully");

                            string s = @"SELECT * FROM [Employment History] WHERE [Staff ID] = '" + StaffIDTextBox.Text.Trim() + "'";
                            ShowData(s);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter 'Staff ID'!");
            }

            this.ActiveControl = null;

        }

        private void ADGVHistory_FilterStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Filter = this.ADGVHistory.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void ADGVHistory_SortStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Sort = this.ADGVHistory.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (StaffIDTextBox.Text != "")
            {
                string updateQuery = @"
        UPDATE [Employment History]
        SET 
            [From] = @FromDate,
            [To] = @ToDate
        WHERE 
            [Staff ID] = @StaffID 
            AND [Company] = @Company 
            AND [Job position] = @JobPosition";

                using (SqlCommand cmd = new SqlCommand(updateQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@Company", CompanytextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@JobPosition", JobtextBox.Text.Trim());

                    cmd.Parameters.AddWithValue("@FromDate",
                        Fromdate.CustomFormat == " " ? (object)DBNull.Value : Fromdate.Value.Date);
                    cmd.Parameters.AddWithValue("@ToDate",
                        Todate.CustomFormat == " " ? (object)DBNull.Value : Todate.Value.Date);

                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    connection.Close();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Update Successfully");
                        string s = @"SELECT * FROM [Employment History] 
                         WHERE [Staff ID] = '" + StaffIDTextBox.Text.Trim() + "'";
                        ShowData(s); // hiển thị lại dữ liệu vừa cập nhật
                    }
                    else
                    {
                        MessageBox.Show("No matching record found to update.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter 'Staff ID'!");
            }

            this.ActiveControl = null;
        }

        private void ShowAllDataButton_Click(object sender, EventArgs e)
        {
            ShowData(GetEmploymentHistory_query);
        }

        private void ADGVHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < ADGVHistory.Rows.Count)
            {
                DataGridViewRow row = ADGVHistory.Rows[e.RowIndex];

                // Staff ID
                StaffIDTextBox.Text = row.Cells["Staff ID"].Value?.ToString();

                // Company
                CompanytextBox.Text = row.Cells["Company"].Value?.ToString();

                // Job position
                JobtextBox.Text = row.Cells["Job position"].Value?.ToString();

                // From Date
                if (row.Cells["From"].Value != DBNull.Value && row.Cells["From"].Value != null)
                {
                    Fromdate.Value = Convert.ToDateTime(row.Cells["From"].Value);
                    Fromdate.CustomFormat = "yyyy-MM-dd";
                }
                else
                {
                    Fromdate.CustomFormat = " ";
                    Fromdate.Value = DateTime.Now;
                }

                // To Date
                if (row.Cells["To"].Value != DBNull.Value && row.Cells["To"].Value != null)
                {
                    Todate.Value = Convert.ToDateTime(row.Cells["To"].Value);
                    Todate.CustomFormat = "yyyy-MM-dd";
                }
                else
                {
                    Todate.CustomFormat = " ";
                    Todate.Value = DateTime.Now;
                }
            }

        }
    }
}
