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
    public partial class TrainingRequest : Form
    {
        public TrainingRequest()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection(AMOEM.ConnectionString.connectionstring);
        BindingSource BindingSource1 = new BindingSource();
        private string GetTrainingRequest_query = @"select * from [Training Request] order by [Request No] ASC";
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
        string CheckRequestNumber(string s)
        {
            string s0 = @"select [Request No] from [Training Request] where [Request No] = '" + s + "';";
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
            ADGVTrainingRequest.ClearFilter();
            BindingSource1.RemoveFilter();
            ADGVTrainingRequest.Columns.Clear();
            BindingSource1.DataSource = GetData(s).Tables[0];
            ADGVTrainingRequest.DataSource = BindingSource1;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void MORnumber_Click(object sender, EventArgs e)
        {

        }

        private void TrainingRequest_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            // Gán sự kiện filter & sort
            ADGVTrainingRequest.FilterStringChanged += ADGVTrainingRequest_FilterStringChanged;
            ADGVTrainingRequest.SortStringChanged += ADGVTrainingRequest_SortStringChanged;
            ShowData(GetTrainingRequest_query);
            this.ADGVTrainingRequest.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVTrainingRequest_CellContentClick);
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (RQnumberTextBox.Text != "")
            {
                string checkQuery = @"SELECT * FROM [Training Request]
        WHERE [Request No] = @RequestNo
        AND [Course Description] = @CourseDescription
        AND [Date of request] = @DateOfRequest
        AND [Date of implementation] = @DateOfImplementation
        AND [Annual Plan] = @AnnualPlan
        AND [Training location] = @TrainingLocation
        AND [Status] = @Status
        AND [Remarks] = @Remarks";

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@RequestNo", RQnumberTextBox.Text);
                    checkCmd.Parameters.AddWithValue("@CourseDescription", courseDcrstextBox.Text);
                    checkCmd.Parameters.AddWithValue("@DateOfRequest", Reportdate.Value.ToString("yyyy-MM-dd"));
                    checkCmd.Parameters.AddWithValue("@DateOfImplementation", impldate.Value.ToString("yyyy-MM-dd"));
                    checkCmd.Parameters.AddWithValue("@AnnualPlan", ANplan.Text);
                    checkCmd.Parameters.AddWithValue("@TrainingLocation", locationtextBox.Text);
                    checkCmd.Parameters.AddWithValue("@Status", statustextBox.Text);
                    checkCmd.Parameters.AddWithValue("@Remarks", RemarktextBox.Text);

                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(checkCmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    connection.Close();

                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show("This record has already existed!");
                    }
                    else
                    {
                        string insertQuery = @"INSERT INTO [Training Request]
                ([Request No], [Course Description], [Date of request],
                 [Date of implementation], [Annual Plan], [Training location],
                 [Status], [Remarks])
                 VALUES
                (@RequestNo, @CourseDescription, @DateOfRequest,
                 @DateOfImplementation, @AnnualPlan, @TrainingLocation,
                 @Status, @Remarks)";

                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, connection))
                        {
                            insertCmd.Parameters.AddWithValue("@RequestNo", RQnumberTextBox.Text);
                            insertCmd.Parameters.AddWithValue("@CourseDescription", courseDcrstextBox.Text);
                            insertCmd.Parameters.AddWithValue("@DateOfRequest", Reportdate.Value.ToString("yyyy-MM-dd"));
                            insertCmd.Parameters.AddWithValue("@DateOfImplementation", impldate.Value.ToString("yyyy-MM-dd"));
                            insertCmd.Parameters.AddWithValue("@AnnualPlan", ANplan.Text);
                            insertCmd.Parameters.AddWithValue("@TrainingLocation", locationtextBox.Text);
                            insertCmd.Parameters.AddWithValue("@Status", statustextBox.Text);
                            insertCmd.Parameters.AddWithValue("@Remarks", RemarktextBox.Text);

                            connection.Open();
                            insertCmd.ExecuteNonQuery();
                            connection.Close();

                            MessageBox.Show("Insert Successfully");

                            string s = @"SELECT * FROM [Training Request] WHERE [Request No] = @RequestNo";
                            ShowData(s.Replace("@RequestNo", "'" + RQnumberTextBox.Text + "'")); // hoặc chuyển sang command-based cho an toàn hơn
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please detail 'Request No'!");
            }

            this.ActiveControl = null;
        }

        private void ADGVTrainingRequest_FilterStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Filter = this.ADGVTrainingRequest.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void ADGVTrainingRequest_SortStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Sort = this.ADGVTrainingRequest.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            string updateQuery = @"
    UPDATE [Training Request]
    SET 
        [Course Description] = @CourseDescription,
        [Date of request] = @DateOfRequest,
        [Date of implementation] = @DateOfImplementation,
        [Annual Plan] = @AnnualPlan,
        [Training location] = @TrainingLocation,
        [Status] = @Status,
        [Remarks] = @Remarks
    WHERE 
        [Request No] = @RequestNo";

            using (SqlCommand cmd = new SqlCommand(updateQuery, connection))
            {
                cmd.Parameters.AddWithValue("@RequestNo", RQnumberTextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@CourseDescription", courseDcrstextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@DateOfRequest", Reportdate.Value.Date);
                cmd.Parameters.AddWithValue("@DateOfImplementation", impldate.Value.Date);
                cmd.Parameters.AddWithValue("@AnnualPlan", ANplan.Text.Trim());
                cmd.Parameters.AddWithValue("@TrainingLocation", locationtextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@Status", statustextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@Remarks", RemarktextBox.Text.Trim());

                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                connection.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Update Successfully");
                    string s = @"SELECT * FROM [Training Request] WHERE [Request No] = '" + RQnumberTextBox.Text + "'";
                    ShowData(s);  // Hiển thị lại dữ liệu vừa cập nhật
                }
                else
                {
                    MessageBox.Show("No matching record found to update.");
                }
            }

            this.ActiveControl = null;
        }

        private void ShowAllDataButton_Click(object sender, EventArgs e)
        {
            ShowData(GetTrainingRequest_query);
        }

        private void ADGVTrainingRequest_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < ADGVTrainingRequest.Rows.Count)
            {
                DataGridViewRow row = ADGVTrainingRequest.Rows[e.RowIndex];

                RQnumberTextBox.Text = row.Cells["Request No"].Value?.ToString();
                courseDcrstextBox.Text = row.Cells["Course Description"].Value?.ToString();

                // Date of request
                if (row.Cells["Date of request"].Value != DBNull.Value)
                {
                    Reportdate.Value = Convert.ToDateTime(row.Cells["Date of request"].Value);
                    Reportdate.CustomFormat = "yyyy-MM-dd";
                }
                else
                {
                    Reportdate.CustomFormat = " ";  // Hiển thị rỗng
                    Reportdate.Value = DateTime.Now;  // Tránh lỗi null (nếu cần)
                }

                // Date of implementation
                if (row.Cells["Date of implementation"].Value != DBNull.Value)
                {
                    impldate.Value = Convert.ToDateTime(row.Cells["Date of implementation"].Value);
                    impldate.CustomFormat = "yyyy-MM-dd";
                }
                else
                {
                    impldate.CustomFormat = " ";
                    impldate.Value = DateTime.Now;
                }

                ANplan.Text = row.Cells["Annual Plan"].Value?.ToString();
                locationtextBox.Text = row.Cells["Training location"].Value?.ToString();
                statustextBox.Text = row.Cells["Status"].Value?.ToString();
                RemarktextBox.Text = row.Cells["Remarks"].Value?.ToString();
            }
        }


    }
    }

