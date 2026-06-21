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
    public partial class ChangeManagementform : Form
    {
        public ChangeManagementform()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection(AMOEM.ConnectionString.connectionstring);
        BindingSource BindingSource1 = new BindingSource();
        private string GetChangeManagement_query = @"select * from [Change Management] order by [Change Assessment Report No] ASC";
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
        string CheckChangenumber(string s)
        {
            string s0 = @"select [Change Assessment Report No] from [Change Management] where [Change Assessment Report No] = '" + s + "';";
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
            ADGVChange.ClearFilter();
            BindingSource1.RemoveFilter();
            ADGVChange.Columns.Clear();
            BindingSource1.DataSource = GetData(s).Tables[0];
            ADGVChange.DataSource = BindingSource1;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (ChangenumberTextBox.Text != "")
            {
                string s0 = @"select * from [Change Management] where [Change Assessment Report No] = '" + ChangenumberTextBox.Text +
                    "' and [Report by] = '" + ReportbytextBox.Text + "' and [Change Description] = '" + DesctextBox.Text
                    + "' and [Assessment] = '" + AssessmenttextBox.Text + "' and [HIRA Related] = '" + HIRARelatedtextBox.Text
                    + "' and [Action taken] = '" + ActiontakentextBox.Text
                    + "' and [Due date] = '" + Duedate.Value.ToString("yyyy-MM-dd")
                    + "' and [Closed date] ='" + Closeddate.Value.ToString("yyyy-MM-dd")
                    + "' and [Status] = '" + StatusBox.Text + @"'";
                if (GetData(s0).Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("This record has already existed!");
                }
                else
                {
                    SqlCommand cmd = new SqlCommand(@"insert into [Change Management] 
                ([Change Assessment Report No], [Report by], [Change Description], [Assessment], [HIRA Related], 
                 [Action taken], [Due date], [Closed date], [Status]) 
                values (@ChangeAssessmentReportNo, @Reportby, @ChangeDescription, @Assessment, @HIRARelated, 
                        @Actiontaken, @Duedate, @Closeddate, @Status)", connection);

                    connection.Open();

                    cmd.Parameters.AddWithValue("@ChangeAssessmentReportNo", ChangenumberTextBox.Text);
                    cmd.Parameters.AddWithValue("@Reportby", ReportbytextBox.Text);
                    cmd.Parameters.AddWithValue("@ChangeDescription", DesctextBox.Text);
                    cmd.Parameters.AddWithValue("@Assessment", AssessmenttextBox.Text);
                    cmd.Parameters.AddWithValue("@HIRARelated", HIRARelatedtextBox.Text);
                    cmd.Parameters.AddWithValue("@Actiontaken", ActiontakentextBox.Text);

                    // Kiểm tra Action taken
                    if (string.IsNullOrWhiteSpace(ActiontakentextBox.Text) || ActiontakentextBox.Text.Trim().ToUpper() == "N/A")
                    {
                        cmd.Parameters.AddWithValue("@Duedate", DBNull.Value);  // Đặt null cho due date
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Duedate", Duedate.Value.ToString("yyyy-MM-dd"));
                    }

                    cmd.Parameters.AddWithValue("@Closeddate", System.Data.SqlTypes.SqlDateTime.Null); // Closed date luôn null khi insert mới
                    cmd.Parameters.AddWithValue("@Status", StatusBox.Text);

                    cmd.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Insert Successfully");
                    string s = @"select * from [Change Management] where [Change Assessment Report No] = '" + ChangenumberTextBox.Text + "';";
                    ShowData(s);
                }
            }
            else
            {
                MessageBox.Show("Please detail 'Change Assessment Report Number'!");
            }

            this.ActiveControl = null;
        }

        private void ADGVChange_FilterStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Filter = this.ADGVChange.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void ADGVChange_SortStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Sort = this.ADGVChange.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            connection.Open();

            // 1. Lấy Due date gốc từ database
            SqlCommand getOldDueDateCmd = new SqlCommand(
                @"SELECT [Due date] FROM [Change Management]
      WHERE 
        [Change Assessment Report No] = @ChangeAssessmentReportNo AND 
        [Report by] = @Reportby AND 
        [Change Description] = @ChangeDescription AND 
        [Assessment] = @Assessment AND 
        [HIRA Related] = @HIRARelated AND
        [Action taken] = @Actiontaken", connection);

            getOldDueDateCmd.Parameters.AddWithValue("@ChangeAssessmentReportNo", ChangenumberTextBox.Text);
            getOldDueDateCmd.Parameters.AddWithValue("@Reportby", ReportbytextBox.Text);
            getOldDueDateCmd.Parameters.AddWithValue("@ChangeDescription", DesctextBox.Text);
            getOldDueDateCmd.Parameters.AddWithValue("@Assessment", AssessmenttextBox.Text);
            getOldDueDateCmd.Parameters.AddWithValue("@HIRARelated", HIRARelatedtextBox.Text);
            getOldDueDateCmd.Parameters.AddWithValue("@Actiontaken", ActiontakentextBox.Text);

            object dbDueDateObj = getOldDueDateCmd.ExecuteScalar();
            DateTime? dbDueDate = null;

            if (dbDueDateObj != null && dbDueDateObj != DBNull.Value)
            {
                dbDueDate = Convert.ToDateTime(dbDueDateObj).Date;
            }

            // 2. Câu lệnh UPDATE
            SqlCommand cmd = new SqlCommand(@"UPDATE [Change Management]
    SET [Status] = @Status,  
        [Closed date] = @Closeddate, 
        [Due date] = @Duedate
    WHERE 
        [Change Assessment Report No] = @ChangeAssessmentReportNo AND 
        [Report by] = @Reportby AND 
        [Change Description] = @ChangeDescription AND 
        [Assessment] = @Assessment AND 
        [HIRA Related] = @HIRARelated AND
        [Action taken] = @Actiontaken", connection);

            cmd.Parameters.AddWithValue("@ChangeAssessmentReportNo", ChangenumberTextBox.Text);
            cmd.Parameters.AddWithValue("@Reportby", ReportbytextBox.Text);
            cmd.Parameters.AddWithValue("@ChangeDescription", DesctextBox.Text);
            cmd.Parameters.AddWithValue("@Assessment", AssessmenttextBox.Text);
            cmd.Parameters.AddWithValue("@HIRARelated", HIRARelatedtextBox.Text);
            cmd.Parameters.AddWithValue("@Actiontaken", ActiontakentextBox.Text);
            cmd.Parameters.AddWithValue("@Status", StatusBox.Text);

            // 3. Xử lý Due date theo Action Taken
            string actionTaken = ActiontakentextBox.Text?.Trim().ToUpper();
            bool isDueDateNull = string.IsNullOrEmpty(actionTaken) || actionTaken == "N/A";

            if (isDueDateNull)
            {
                cmd.Parameters.AddWithValue("@Duedate", DBNull.Value);
                // Nếu không có due date => closed date giữ nguyên theo checkbox
                if (Closeddate.Checked)
                    cmd.Parameters.AddWithValue("@Closeddate", Closeddate.Value.Date);
                else
                    cmd.Parameters.AddWithValue("@Closeddate", DBNull.Value);
            }
            else
            {
                // Nếu có due date thì so sánh với database
                DateTime currentDueDate = Duedate.Value.Date;
                cmd.Parameters.AddWithValue("@Duedate", currentDueDate);

                if (dbDueDate == null || dbDueDate.Value != currentDueDate)
                {
                    // Due date thay đổi => reset Closed date
                    cmd.Parameters.AddWithValue("@Closeddate", DBNull.Value);
                }
                else
                {
                    // Due date không thay đổi => xử lý Closed date theo người dùng
                    if (Closeddate.Checked)
                        cmd.Parameters.AddWithValue("@Closeddate", Closeddate.Value.Date);
                    else
                        cmd.Parameters.AddWithValue("@Closeddate", DBNull.Value);
                }
            }

            cmd.ExecuteNonQuery();
            connection.Close();

            MessageBox.Show("Update Successfully");
            string s = @"SELECT * FROM [Change Management] WHERE [Change Assessment Report No] = '" + ChangenumberTextBox.Text + "';";
            ShowData(s);
            this.ActiveControl = null;

        }

        private void ChangeManagementform_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            ChangenumberTextBox.Text = "";
           ReportbytextBox.Text = "";
           DesctextBox.Text = "";
            AssessmenttextBox.Text = "";

            HIRARelatedtextBox.Text = "";
            ActiontakentextBox.Text = "";
            Duedate.Text = "";
            StatusBox.Text = "";
            Closeddate.Text = "";
        }

        private void ShowAllDataButton_Click(object sender, EventArgs e)
        {
            ShowData(GetChangeManagement_query);
        }

        private void ADGVChange_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < ADGVChange.Rows.Count)
            {
                DataGridViewRow row = ADGVChange.Rows[e.RowIndex];

                ChangenumberTextBox.Text = row.Cells["Change Assessment Report No"].Value?.ToString();
                ReportbytextBox.Text = row.Cells["Report by"].Value?.ToString();
                DesctextBox.Text = row.Cells["Change Description"].Value?.ToString();
                AssessmenttextBox.Text = row.Cells["Assessment"].Value?.ToString();
                HIRARelatedtextBox.Text = row.Cells["HIRA Related"].Value?.ToString();
                ActiontakentextBox.Text = row.Cells["Action taken"].Value?.ToString();

                // Xử lý Due date có thể NULL
                if (row.Cells["Due date"].Value != DBNull.Value && row.Cells["Due date"].Value != null && !string.IsNullOrWhiteSpace(row.Cells["Due date"].Value.ToString()))
                {
                    Duedate.Value = Convert.ToDateTime(row.Cells["Due date"].Value);
                    Duedate.CustomFormat = "yyyy-MM-dd";
                }
                else
                {
                    Duedate.Value = DateTime.Today;
                    Duedate.CustomFormat = " "; // Làm trắng hiển thị
                }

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

        private void ChangeManagementform_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            // Gán sự kiện filter & sort
            ADGVChange.FilterStringChanged += ADGVChange_FilterStringChanged;
            ADGVChange.SortStringChanged += ADGVChange_SortStringChanged;
            ShowData(GetChangeManagement_query);
            this.ADGVChange.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVChange_CellContentClick);
        }
    }
}
