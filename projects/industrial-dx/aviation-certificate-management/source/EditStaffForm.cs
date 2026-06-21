using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using AMOEMSUN;

namespace AMOEM
{
    public partial class EditStaffForm : Form
    {
        public EditStaffForm()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection(ConnectionString.connectionstring);
        BindingSource bindingSource = new BindingSource();
        private string GetStaffInfo_query = "select * from [STAFF]";
        DataSet GetData(string s)
        {
            DataSet data = new DataSet();

            string query = s;
            using (SqlConnection connection = new SqlConnection(ConnectionString.connectionstring))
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
            string s0 = @"select [Staff ID] from [STAFF] where [Staff ID] = '" + s + "';";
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
            advancedDataGridView1.ClearFilter();
            bindingSource.RemoveFilter();
            advancedDataGridView1.Columns.Clear();
            advancedDataGridView1.DataSource = GetData(s).Tables[0];
            bindingSource.DataSource = advancedDataGridView1.DataSource;
            label1.Text = string.Format("Total rows: {0}", bindingSource.List.Count);
        }

        private void advancedDataGridView1_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource.Sort = this.advancedDataGridView1.SortString;
            label1.Text = string.Format("Total rows: {0}", bindingSource.List.Count);

        }

        private void advancedDataGridView1_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource.Filter = this.advancedDataGridView1.FilterString;
            label1.Text = string.Format("Total rows: {0}", bindingSource.List.Count);

        }

        private void advancedDataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (advancedDataGridView1.Rows.Count > 0)
            {
                int row = advancedDataGridView1.CurrentCell.RowIndex;

                DateOfOnboard.CustomFormat = "dd-MMM-yy";
                DateOfBirth.CustomFormat = "dd-MMM-yy";

                StaffIDTextBox.Text = advancedDataGridView1.Rows[row].Cells["Staff ID"].Value?.ToString();
                FullNameTextBox.Text = advancedDataGridView1.Rows[row].Cells["Full Name"].Value?.ToString();
                DepartmentComboBox.Text = advancedDataGridView1.Rows[row].Cells["Department"].Value?.ToString();
                PositionComboBox.Text = advancedDataGridView1.Rows[row].Cells["Position"].Value?.ToString();
                LocationComboBox.Text = advancedDataGridView1.Rows[row].Cells["STA"].Value?.ToString();
                TeamComboBox.Text = advancedDataGridView1.Rows[row].Cells["Team"].Value?.ToString();
                DateOfBirth.Text = advancedDataGridView1.Rows[row].Cells["DoB"].Value?.ToString();
                DateOfOnboard.Text = advancedDataGridView1.Rows[row].Cells["Onboard"].Value?.ToString();
                PhoneTextBox.Text = advancedDataGridView1.Rows[row].Cells["Phone"].Value?.ToString();
                EmailTextBox.Text = advancedDataGridView1.Rows[row].Cells["Email"].Value?.ToString();
                StatusComboBox.Text = advancedDataGridView1.Rows[row].Cells["Status"].Value?.ToString();
                PortraitLinkTextBox.Text = advancedDataGridView1.Rows[row].Cells["Portrait"].Value?.ToString();
                GradeTextBox.Text = advancedDataGridView1.Rows[row].Cells["Grade"].Value?.ToString();

                // Xử lý DateOfOutboard: nếu không có giá trị -> hiển thị trắng và bỏ chọn checkbox
                var outboardValue = advancedDataGridView1.Rows[row].Cells["Outboard"].Value;
                if (outboardValue != DBNull.Value && outboardValue != null && DateTime.TryParse(outboardValue.ToString(), out DateTime parsedDate))
                {
                    DateOfOutboard.Value = parsedDate;
                    DateOfOutboard.Checked = true;
                    DateOfOutboard.CustomFormat = "dd-MMM-yy";
                }
                else
                {
                    DateOfOutboard.Value = DateOfOutboard.MinDate;
                    DateOfOutboard.Checked = false;
                    DateOfOutboard.CustomFormat = " ";
                }
            }

        }

        private void EditStaffForm_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            StaffIDTextBox.Text = "";
            FullNameTextBox.Text = "";
            DepartmentComboBox.Text = "";
            PositionComboBox.Text = "";
            LocationComboBox.Text = "";
            TeamComboBox.Text = "";
            DateOfBirth.CustomFormat = " ";
            DateOfOnboard.CustomFormat = " ";
            PhoneTextBox.Text = "";
            EmailTextBox.Text = "";
            StatusComboBox.Text = "";
            PortraitLinkTextBox.Text = "";
            GradeTextBox.Text = "";
            DateOfOutboard.CustomFormat = " ";
        }


        private void EditStaffForm_Load(object sender, EventArgs e)
        {
            DateOfOutboard.CustomFormat = " ";

            this.ActiveControl = null;
            ShowData(GetStaffInfo_query);
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (StaffIDTextBox.Text == "")
            {
                MessageBox.Show("Fill the Staff ID");
            }
            else if (CheckStaffID(StaffIDTextBox.Text) != "")
            {
                MessageBox.Show("The Staff ID has already existed!");
            }
            else if (CheckStaffID(StaffIDTextBox.Text) == "")
            {
                SqlCommand cmd = new SqlCommand(@"insert into [STAFF]([Staff ID], [Full Name], [Department]
                        , [Position], [STA], [Team], [DoB], [Onboard]
                        , [Phone], [Email], [Status], [Portrait], [Grade], [Outboard]) values(@StaffID, @FullName
                        , @Department, @Position, @Location, @Team, @DateOfBirth
                        , @DateOfOnboard, @Phone, @Email, @Status, @Portrait, @Grade, @DateOfOutboard)", connection);
                connection.Open();
                cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                cmd.Parameters.AddWithValue("@FullName", FullNameTextBox.Text);
                cmd.Parameters.AddWithValue("@Department", DepartmentComboBox.Text);
                cmd.Parameters.AddWithValue("@Position", PositionComboBox.Text);
                cmd.Parameters.AddWithValue("@Location", LocationComboBox.Text);
                cmd.Parameters.AddWithValue("@Team", TeamComboBox.Text);
                cmd.Parameters.AddWithValue("@DateOfBirth", DateOfBirth.Value);
                cmd.Parameters.AddWithValue("@DateOfOnboard", DateOfOnboard.Value);
                cmd.Parameters.AddWithValue("@Phone", PhoneTextBox.Text);
                cmd.Parameters.AddWithValue("@Email", EmailTextBox.Text);
                cmd.Parameters.AddWithValue("@Status", StatusComboBox.Text);
                cmd.Parameters.AddWithValue("@Portrait", PortraitLinkTextBox.Text);
                cmd.Parameters.AddWithValue("@Grade", GradeTextBox.Text);
                cmd.Parameters.AddWithValue("@DateOfOutboard", System.Data.SqlTypes.SqlDateTime.Null);

                cmd.ExecuteNonQuery();
                connection.Close();

                SqlCommand cmd1 = new SqlCommand(@"insert into [JOB TITLE] ([Staff ID] , [Job Title])
                                                  values (@StaffID, @JobTitle)", connection);
                connection.Open();

                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                cmd1.Parameters.AddWithValue("@JobTitle", "");

                cmd1.ExecuteNonQuery();

                connection.Close();

                MessageBox.Show("Inserted Successfully");
                string s = @"select * from [STAFF] where [Staff ID] = '" + StaffIDTextBox.Text + "';";
                ShowData(s);
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (StaffIDTextBox.Text == "")
            {
                MessageBox.Show("Fill the Staff ID");
            }
            else if (CheckStaffID(StaffIDTextBox.Text) == "")
            {
                MessageBox.Show("The Staff ID does not exist!");
            }
            else if (CheckStaffID(StaffIDTextBox.Text) != "")
            {
                SqlCommand cmd = new SqlCommand(@"update [STAFF]
            set [Full Name] = @FullName
            , [Department] = @Department
            , [Position] = @Position
            , [STA] = @Location
            , [Team] = @Team
            , [DoB] = @DateOfBirth
            , [Onboard] = @DateOfOnboard
            , [Phone] = @Phone
            , [Email] = @Email
            , [Status] = @Status
            , [Portrait] = @Portrait
            , [Grade] = @Grade
            , [Outboard] = @DateOfOutboard
            where [Staff ID] = @StaffID", connection);
                connection.Open();

                cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                cmd.Parameters.AddWithValue("@FullName", FullNameTextBox.Text);
                cmd.Parameters.AddWithValue("@Department", DepartmentComboBox.Text);
                cmd.Parameters.AddWithValue("@Position", PositionComboBox.Text);
                cmd.Parameters.AddWithValue("@Location", LocationComboBox.Text);
                cmd.Parameters.AddWithValue("@Team", TeamComboBox.Text);
                cmd.Parameters.AddWithValue("@DateOfBirth", DateOfBirth.Value);
                cmd.Parameters.AddWithValue("@DateOfOnboard", DateOfOnboard.Value);
                cmd.Parameters.AddWithValue("@Phone", PhoneTextBox.Text);
                cmd.Parameters.AddWithValue("@Email", EmailTextBox.Text);
                cmd.Parameters.AddWithValue("@Status", StatusComboBox.Text);
                cmd.Parameters.AddWithValue("@Portrait", PortraitLinkTextBox.Text);
                cmd.Parameters.AddWithValue("@Grade", GradeTextBox.Text);
                if (StatusComboBox.Text == "Working")
                {
                    DateOfOutboard.CustomFormat = " ";
                    cmd.Parameters.AddWithValue("@DateOfOutboard", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DateOfOutboard", DateOfOutboard.Value);
                }

                cmd.ExecuteNonQuery();
                connection.Close();
                MessageBox.Show("Update Successfully");
                string s = @"select * from [STAFF] where [Staff ID] = '" + StaffIDTextBox.Text + "';";
                ShowData(s);
            }
                
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (StaffIDTextBox.Text == "")
            {
                MessageBox.Show("Fill the Staff ID");
            }
            else if (CheckStaffID(StaffIDTextBox.Text) == "")
            {
                MessageBox.Show("The Staff ID does not exist!");
            }
            else if (CheckStaffID(StaffIDTextBox.Text) != "")
            {
                SqlCommand cmd = new SqlCommand(@"delete from [STAFF] where [Staff ID] = @StaffID", connection);
                connection.Open();
                cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                cmd.ExecuteNonQuery();
                connection.Close();
                MessageBox.Show("Delete Successfully");
                string s = @"select * from [STAFF]";
                ShowData(s);
            }
        }

        private void ShowAllStaffButton_Click(object sender, EventArgs e)
        {
            ShowData("select * from [STAFF]");
        }

        private void SelectPortraitButton_Click(object sender, EventArgs e)
        {
            string filePath = string.Empty;
            string fileName = string.Empty;

            // Lấy thư mục UserProfile (C:\Users\<User>)
            string root = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            // Các thư mục ảnh chân dung
            string temp1 = @"D:\Project PQ air\AMOEM Sun\Employee Portrait///"; // đường dẫn tuyệt đối
            string temp2 = Path.Combine(root, @"sungroup.com.vn\SQD AMO - Documents\AMOEM\Employee Portrait"); // đường dẫn theo UserProfile

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                // Ưu tiên chọn thư mục tồn tại
                if (Directory.Exists(temp1))
                {
                    openFileDialog.InitialDirectory = temp1;
                }
                else if (Directory.Exists(temp2))
                {
                    openFileDialog.InitialDirectory = temp2;
                }
                else
                {
                    MessageBox.Show("Portrait directory not found!");
                    return;
                }

                // Nếu user chọn file
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    filePath = openFileDialog.FileName;        // full path
                    fileName = Path.GetFileName(filePath);     // chỉ tên file
                }
            }

            PortraitLinkTextBox.Text = fileName;
        }
        private void DateOfOnboard_ValueChanged(object sender, EventArgs e)
        {
            DateOfOnboard.CustomFormat = "dd-MMM-yy";
        }
        private void DateOfOutboard_ValueChanged(object sender, EventArgs e)
        {
            DateOfOutboard.CustomFormat = "dd-MMM-yy";
        }
        private void DateOfBirth_ValueChanged(object sender, EventArgs e)
        {
            DateOfBirth.CustomFormat = "dd-MMM-yy";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EmploymentHistory f = new EmploymentHistory();
            f.Show();
        }
    }
}
