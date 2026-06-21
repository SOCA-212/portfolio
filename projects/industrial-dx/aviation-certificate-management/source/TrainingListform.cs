using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AMOEMSUN
{
    public partial class TrainingListForm : Form
    {
        public TrainingListForm()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection(AMOEM.ConnectionString.connectionstring);
        BindingSource BindingSource1 = new BindingSource();
        private string GetTrainingList_query = @"
SELECT * FROM [Training List]
ORDER BY 
    CASE [Course type]
        WHEN 'Initial' THEN 1
        WHEN 'Recurrent' THEN 2
        WHEN 'Practical' THEN 3
        WHEN 'Improvement' THEN 4
        WHEN 'Remedial' THEN 5
        ELSE 6
    END";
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
        string CheckCoursecodeNumber(string s)
        {
            string s0 = @"select [Course Code] from [Training List] where [Course Code] = '" + s + "';";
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
            ADGVTraininglist.ClearFilter();
            BindingSource1.RemoveFilter();
            ADGVTraininglist.Columns.Clear();
            BindingSource1.DataSource = GetData(s).Tables[0];
            ADGVTraininglist.DataSource = BindingSource1;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void TrainingListForm_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            // Gán sự kiện filter & sort
            ADGVTraininglist.FilterStringChanged += ADGVTraininglist_FilterStringChanged;
            ADGVTraininglist.SortStringChanged += ADGVTraininglist_SortStringChanged;
            ShowData(GetTrainingList_query);
            this.ADGVTraininglist.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVTraininglist_CellContentClick);
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (CoursecodetextBox.Text != "")
            {
                string checkQuery = @"SELECT * FROM [Training List]
                          WHERE [Course Code] = @CourseCode AND [Revision] = @Revision";

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@CourseCode", CoursecodetextBox.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Revision", RevisiontextBox.Text.Trim());

                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(checkCmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    connection.Close();

                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show("A training record with the same Course Code and Revision already exists!");
                    }
                    else
                    {
                        string insertQuery = @"INSERT INTO [Training List]
                ([Course Title], [Course Code], [Revision], [Approval Date],
                 [Training Duration], [Course type], [Recurrent Interval],
                 [Course Category], [Approval by], [Status])
                VALUES
                (@CourseTitle, @CourseCode, @Revision, @ApprovalDate,
                 @TrainingDuration, @CourseType, @RecurrentInterval,
                 @CourseCategory, @ApprovalBy, @Status)";

                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, connection))
                        {
                            insertCmd.Parameters.AddWithValue("@CourseCode", CoursecodetextBox.Text.Trim());
                            insertCmd.Parameters.AddWithValue("@CourseTitle", CoursetitleTextBox.Text.Trim());
                            insertCmd.Parameters.AddWithValue("@Revision", RevisiontextBox.Text.Trim());
                            insertCmd.Parameters.AddWithValue("@ApprovalDate", Approvaldate.CustomFormat == " " ? (object)DBNull.Value : Approvaldate.Value.Date);
                            insertCmd.Parameters.AddWithValue("@TrainingDuration", DurationtextBox.Text.Trim());
                            insertCmd.Parameters.AddWithValue("@CourseType", TypetextBox.Text.Trim());
                            insertCmd.Parameters.AddWithValue("@RecurrentInterval", IntervaltextBox.Text.Trim());
                            insertCmd.Parameters.AddWithValue("@CourseCategory", CourseCatBox.Text.Trim());
                            insertCmd.Parameters.AddWithValue("@ApprovalBy", ApprovalbytextBox.Text.Trim());
                            insertCmd.Parameters.AddWithValue("@Status", StatuscomboBox.Text.Trim());

                            connection.Open();
                            insertCmd.ExecuteNonQuery();
                            connection.Close();

                            MessageBox.Show("Insert Successfully");

                            string s = @"SELECT * FROM [Training List] WHERE [Course Code] = '" + CoursecodetextBox.Text.Trim() + "'";
                            ShowData(s);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter 'Course Code'!");
            }

            this.ActiveControl = null;
        }

        private void ADGVTraininglist_FilterStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Filter = this.ADGVTraininglist.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void ADGVTraininglist_SortStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Sort = this.ADGVTraininglist.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (CoursecodetextBox.Text != "")
            {
                string updateQuery = @"
        UPDATE [Training List]
        SET 
            [Course Title] = @CourseTitle,
            [Approval Date] = @ApprovalDate,
            [Training Duration] = @TrainingDuration,
            [Course type] = @CourseType,
            [Recurrent Interval] = @RecurrentInterval,
            [Course Category] = @CourseCategory,
            [Approval by] = @ApprovalBy,
            [Status] = @Status
        WHERE 
            [Course Code] = @CourseCode AND [Revision] = @Revision";

                using (SqlCommand cmd = new SqlCommand(updateQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@CourseCode", CoursecodetextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@Revision", RevisiontextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@CourseTitle", CoursetitleTextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@ApprovalDate", Approvaldate.CustomFormat == " " ? (object)DBNull.Value : Approvaldate.Value.Date);
                    cmd.Parameters.AddWithValue("@TrainingDuration", DurationtextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@CourseType", TypetextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@RecurrentInterval", IntervaltextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@CourseCategory", CourseCatBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@ApprovalBy", ApprovalbytextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@Status", StatuscomboBox.Text.Trim());

                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    connection.Close();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Update Successfully");
                        string s = @"SELECT * FROM [Training List] WHERE [Course Code] = '" + CoursecodetextBox.Text.Trim() + "' AND [Revision] = '" + RevisiontextBox.Text.Trim() + "'";
                        ShowData(s);  // Hiển thị lại dữ liệu vừa cập nhật
                    }
                    else
                    {
                        MessageBox.Show("No matching record found to update.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter 'Course Code'!");
            }

            this.ActiveControl = null;

        }

        private void ShowAllDataButton_Click(object sender, EventArgs e)
        {
            ShowData(GetTrainingList_query);
        }

        private void ADGVTraininglist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < ADGVTraininglist.Rows.Count)
            {
                DataGridViewRow row = ADGVTraininglist.Rows[e.RowIndex];

                CoursetitleTextBox.Text = row.Cells["Course Title"].Value?.ToString();
                CoursecodetextBox.Text = row.Cells["Course Code"].Value?.ToString();
                RevisiontextBox.Text = row.Cells["Revision"].Value?.ToString();

                // Approval Date
                if (row.Cells["Approval Date"].Value != DBNull.Value)
                {
                    Approvaldate.Value = Convert.ToDateTime(row.Cells["Approval Date"].Value);
                    Approvaldate.CustomFormat = "yyyy-MM-dd";
                }
                else
                {
                    Approvaldate.CustomFormat = " ";
                    Approvaldate.Value = DateTime.Now;
                }

                DurationtextBox.Text = row.Cells["Training Duration"].Value?.ToString();
                TypetextBox.Text = row.Cells["Course type"].Value?.ToString();
                IntervaltextBox.Text = row.Cells["Recurrent Interval"].Value?.ToString();
                CourseCatBox.Text = row.Cells["Course Category"].Value?.ToString();
                ApprovalbytextBox.Text = row.Cells["Approval by"].Value?.ToString();
                StatuscomboBox.Text = row.Cells["Status"].Value?.ToString();
            }

        }

        private void Issuebutton_Click(object sender, EventArgs e)
        {
            // Đường dẫn trong OneDrive đã lưu
            string oneDriveTemplatePath = @"D:\Projects\AviationCertificateManagement\EmployeePortrait";

            // Đường dẫn theo UserProfile như hiện tại
            string root = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string defaultTemplatePath = Path.Combine(root, @"EnterpriseDocs\Templates\TrainingTemplate.dotx");

            // Kiểm tra sự tồn tại của file template
            string templatePath = null;
            if (File.Exists(oneDriveTemplatePath))
            {
                templatePath = oneDriveTemplatePath;
            }
            else if (File.Exists(defaultTemplatePath))
            {
                templatePath = defaultTemplatePath;
            }
            else
            {
                MessageBox.Show("Không tìm thấy file template SPA TRAINING LIST.dotx.\n" +
                                "Vui lòng kiểm tra lại đường dẫn:\n" +
                                oneDriveTemplatePath + "\nhoặc\n" + defaultTemplatePath,
                                "Template not found",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.Application();
            Microsoft.Office.Interop.Word.Document doc = null;

            try
            {
                wordApp.Visible = false;
                doc = wordApp.Documents.Add(templatePath);

                // Lấy dữ liệu từ database
                string query = @"SELECT * FROM [Training List] WHERE [Status] = 'Valid' AND [Approval by] = 'AMO'";
                DataTable dt = GetData(query).Tables[0];

                // Sắp xếp theo Course Type Priority
                var sortedRows = dt.AsEnumerable()
                    .OrderBy(row => GetCourseTypePriority(row["Course type"]?.ToString()))
                    .ToList();

                if (doc.Tables.Count > 0)
                {
                    Microsoft.Office.Interop.Word.Table table = doc.Tables[1];
                    int counter = 1;

                    foreach (DataRow row in sortedRows)
                    {
                        Microsoft.Office.Interop.Word.Row newRow = table.Rows.Add();

                        newRow.Cells[1].Range.Text = counter.ToString(); // Number
                        newRow.Cells[2].Range.Text = row["Course Title"].ToString();
                        newRow.Cells[3].Range.Text = row["Course Code"].ToString();
                        newRow.Cells[4].Range.Text = row["Revision"].ToString();

                        // Approval Date
                        if (row["Approval Date"] != DBNull.Value)
                        {
                            DateTime date = Convert.ToDateTime(row["Approval Date"]);
                            newRow.Cells[5].Range.Text = date.ToString("dd-MMM-yyyy");
                        }
                        else
                        {
                            newRow.Cells[5].Range.Text = "";
                        }

                        newRow.Cells[6].Range.Text = row["Training Duration"].ToString();
                        newRow.Cells[7].Range.Text = row["Course type"].ToString();
                        newRow.Cells[8].Range.Text = row["Recurrent Interval"].ToString();
                        newRow.Cells[9].Range.Text = row["Course Category"].ToString();
                        newRow.Cells[10].Range.Text = row["Approval by"].ToString();

                        // Không in đậm dòng dữ liệu
                        for (int i = 1; i <= 10; i++)
                        {
                            newRow.Cells[i].Range.Font.Bold = 0;
                        }

                        counter++;
                    }

                    // Tô màu và in đậm dòng tiêu đề
                    Microsoft.Office.Interop.Word.Row headerRow = table.Rows[1];
                    int R = 255, G = 229, B = 153; // màu vàng nhạt
                    headerRow.Shading.BackgroundPatternColor = (Microsoft.Office.Interop.Word.WdColor)(R + 256 * G + 65536 * B);

                    for (int i = 1; i <= 10; i++)
                    {
                        headerRow.Cells[i].Range.Font.Bold = 1;
                    }
                }

                // Điền ngày vào vị trí "<<date>>"
                foreach (Microsoft.Office.Interop.Word.Range storyRange in doc.StoryRanges)
                {
                    Microsoft.Office.Interop.Word.Range currentRange = storyRange;
                    do
                    {
                        Microsoft.Office.Interop.Word.Find find = currentRange.Find;
                        find.Text = "<<date>>";
                        find.Replacement.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        find.Wrap = Microsoft.Office.Interop.Word.WdFindWrap.wdFindContinue;
                        find.Execute(Replace: Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll);

                        currentRange = currentRange.NextStoryRange;
                    } while (currentRange != null);
                }

                wordApp.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (doc != null) doc.Close(false);
                wordApp.Quit();
            }
        }

        // Hàm sắp xếp ưu tiên Course Type
        private int GetCourseTypePriority(string courseType)
        {
            switch (courseType?.Trim())
            {
                case "Initial": return 1;
                case "Recurrent": return 2;
                case "Practical": return 3;
                case "Improvement": return 4;
                case "Remedial": return 5;
                default: return 6;
            }


        }
    }
}
