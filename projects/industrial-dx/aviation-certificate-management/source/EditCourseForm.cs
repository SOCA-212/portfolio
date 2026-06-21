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
using System.Windows.Forms.VisualStyles;

namespace AMOEM
{
    public partial class EditCourseForm : Form
    {
        public EditCourseForm()
        {
            InitializeComponent();
        }
        private string courseid;
        private string staffid;
        private string result;
        private string certificate;
        private string GetCourse = @"SELECT * FROM [SPAAMOEM].[dbo].[COURSE] order by [End] DESC";
        private string GetUncompletedCourses = @"select * from [COURSE DRAFT] where status != 'Completed' order by [End] DESC";

        private BindingSource BindingSource_UpadateTrainingForm = new BindingSource();
        SqlConnection connection = new SqlConnection(ConnectionString.connectionstring);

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

        // Course ID Text Box ***************************
        private void CourseIDTextBox_Click(object sender, EventArgs e)
        {
        }

        private void CourseIDTextBox_Leave(object sender, EventArgs e)
        {
        }

        private void CourseIDTextBox_TextChanged(object sender, EventArgs e)
        {
            courseid = CourseIDTextBox.Text.ToUpper();
        }

        private void CourseIDTextBox_Enter(object sender, EventArgs e)
        {
            courseid = CourseIDTextBox.Text.ToUpper();
        }

        // Course Name Text Box ***************************
        private void CourseNameTextBox_Click(object sender, EventArgs e)
        {
        }

        private void CourseNameTextBox_Leave(object sender, EventArgs e)
        {
        }

        private void CourseNameTextBox_TextChanged(object sender, EventArgs e)
        {
        }

        private void CourseNameTextBox_Enter(object sender, EventArgs e)
        {
        }

        // Location Text Box ***************************
        private void LocationTextBox_Click(object sender, EventArgs e)
        {
        }

        private void LocationTextBox_Leave(object sender, EventArgs e)
        {
        }

        private void LocationTextBox_TextChanged(object sender, EventArgs e)
        {
        }

        private void LocationTextBox_Enter(object sender, EventArgs e)
        {
        }

        // Total Time Text Box ***************************
        private void TotalTimeTextBox_Click(object sender, EventArgs e)
        {
            if (TotalTimeTextBox.Text == "0")
            {
                TotalTimeTextBox.Text = "";
            }
        }

        private void TotalTimeTextBox_Leave(object sender, EventArgs e)
        {
            string s = TotalTimeTextBox.Text;
            if (s == "")
            {
                TotalTimeTextBox.Text = "0";
            }
            else if (s != "")
            {
                float i = float.Parse(s);
                if (i == 0)
                {
                    TotalTimeTextBox.Text = "0";
                }
            }
        }

        private void TotalTimeTextBox_TextChanged(object sender, EventArgs e)
        {
        }

        private void TotalTimeTextBox_Enter(object sender, EventArgs e)
        {
        }


        //AMOApproval Text Box **********************************

        private void AMOApprovalTextBox_Click(object sender, EventArgs e)
        {
        }

        private void AMOApprovalTextBox_Leave(object sender, EventArgs e)
        {
        }

        private void AMOApprovalTextBox_TextChanged(object sender, EventArgs e)
        {
            if (AMOApprovalTextBox.Text == "")
            {
                AMOApprovalTextBox.Text = "";
            }
        }

        private void AMOApprovalTextBox_Enter(object sender, EventArgs e)
        {

        }

        //STCApproval Text Box **********************************

        private void STCApprovalTextBox_Click(object sender, EventArgs e)
        {
        }

        private void STCApprovalTextBox_Leave(object sender, EventArgs e)
        {
        }

        private void STCApprovalTextBox_TextChanged(object sender, EventArgs e)
        {
        }

        private void STCApprovalTextBox_Enter(object sender, EventArgs e)
        {

        }

        //Check StaffID (returns "Staff ID" if TRUE)

        string CheckStaffID(string s)
        {
            string s0 = @"select [Staff ID] from [STAFF] where [Staff ID] = N'" + s + "';";
            if (GetData(s0).Tables[0].Rows.Count > 0)
            {
                return s;
            }
            else
            {
                return "";
            }
        }

        // Check Course ID was exists or not *******************
        //(returns "Course ID" if TRUE)

        string CheckCourseID(string s)
        {
            string s0 = @"select * from [COURSE] where [Course ID] = N'" + s + "';";
            if (GetData(s0).Tables[0].Rows.Count > 0)
            {
                return "s";
            }
            else
            {
                return "";
            }
        }

        string CheckCourseID_DRAFT(string s)
        {
            string s0 = @"select * from [COURSE DRAFT] where [Course ID] = N'" + s + "';";
            if (GetData(s0).Tables[0].Rows.Count > 0)
            {
                return "s";
            }
            else
            {
                return "";
            }
        }

        //Show Refreshed Courses **************************************

        private void ShowRefreshedCourses(string s)
        {
            advancedDataGridView1.ClearFilter();
            BindingSource_UpadateTrainingForm.RemoveFilter();
            advancedDataGridView1.Columns.Clear();
            advancedDataGridView1.DataSource = GetData(s).Tables[0];
            BindingSource_UpadateTrainingForm.DataSource = advancedDataGridView1.DataSource;
            label1.Text = string.Format("Total rows: {0}", BindingSource_UpadateTrainingForm.List.Count);
        }

        // Insert Button Function ************************

        private void InsertCourseButton_Click(object sender, EventArgs e)
        {
            if ((CourseIDTextBox.Text == "") || (CourseNameTextBox.Text == ""))
            {
                MessageBox.Show("Please provide both 'Course ID' and 'Course Name'");
            }
            else if ((CourseIDTextBox.Text != "") && (CourseNameTextBox.Text != ""))
            {
                if (CheckCourseID(CourseIDTextBox.Text) != "" || CheckCourseID_DRAFT(CourseIDTextBox.Text) != "")
                {
                    MessageBox.Show("Insert Failure! \nThe Course ID you insert has already existed. ");
                }
                else if (CheckCourseID(CourseIDTextBox.Text) == "" && CheckCourseID_DRAFT(CourseIDTextBox.Text) == "")
                {
                    if (StatusComboBox.Text == "Completed" || StatusComboBox.Text == "")
                    {
                        MessageBox.Show("Status is not allowed to be blank or Completed at the first time insert.");
                    }
                    else if (StatusComboBox.Text != "Completed" && StatusComboBox.Text != "")
                    {
                        int n;
                        if ((TotalTimeTextBox.Text != "") && !int.TryParse(TotalTimeTextBox.Text, out n))
                        {
                            MessageBox.Show("Wrong Total Time!");
                        }
                        else if ((TotalTimeTextBox.Text == "") || int.TryParse(TotalTimeTextBox.Text, out n))
                        {
                            SqlCommand cmd = new SqlCommand(@"insert into [COURSE DRAFT]([Course ID], [Course Name], [Start]
                            , [End], [Location], [Duration], [Record], [AMO Approval], [STC Approval], [Status]
                            , [Recurrent], [Name Of Recurrent Training]) 
                            values(@CourseID, @CourseName
                            , @StartDate, @EndDate, @Location, @TotalTime, @Record, @AMOApproval, @STCApproval, @Status
                            , @RecurrentTraining, @NameOfRecurrentTraining)", connection);
                            connection.Open();

                            cmd.Parameters.AddWithValue("@CourseID", CourseIDTextBox.Text);

                            cmd.Parameters.AddWithValue("@CourseName", CourseNameTextBox.Text);

                            cmd.Parameters.AddWithValue("@StartDate", StartDate.Value.Date);

                            cmd.Parameters.AddWithValue("@EndDate", EndDate.Value.Date);

                            cmd.Parameters.AddWithValue("@Location", LocationTextBox.Text);

                            if (TotalTimeTextBox.Text == "")
                            {
                                cmd.Parameters.AddWithValue("@TotalTime", float.Parse("0"));
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@TotalTime", float.Parse(TotalTimeTextBox.Text));
                            }
                            cmd.Parameters.AddWithValue("@Record", RecordTextBox.Text);

                            cmd.Parameters.AddWithValue("@AMOApproval", AMOApprovalTextBox.Text);

                            cmd.Parameters.AddWithValue("@STCApproval", STCApprovalTextBox.Text);

                            cmd.Parameters.AddWithValue("@Status", StatusComboBox.Text);
                            cmd.Parameters.AddWithValue("@RecurrentTraining", RecurrentTrainingComboBox.Text);
                            cmd.Parameters.AddWithValue("@NameOfRecurrentTraining", NameOfRecurrentTrainingComboBox.Text);

                            cmd.ExecuteNonQuery();
                            connection.Close();
                            MessageBox.Show("Insert Successfully");
                            ShowRefreshedCourses(GetUncompletedCourses);
                        }
                    }
                }
            }

        }

        // Sort and Filter ADGV **************************
        private void advancedDataGridView1_SortStringChanged(object sender, EventArgs e)
        {
            BindingSource_UpadateTrainingForm.Sort = advancedDataGridView1.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource_UpadateTrainingForm.List.Count);

        }

        private void advancedDataGridView1_FilterStringChanged(object sender, EventArgs e)
        {
            BindingSource_UpadateTrainingForm.Filter = advancedDataGridView1.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource_UpadateTrainingForm.List.Count);

        }

        private void UpdateTrainingForm_Load(object sender, EventArgs e)
        {
            TotalTimeTextBox.Text = "0";
            StartDate.Format = DateTimePickerFormat.Custom;
            EndDate.Format = DateTimePickerFormat.Custom;
            StartDate.CustomFormat = " ";
            EndDate.CustomFormat = " ";
            this.ActiveControl = null;
            ShowRefreshedCourses(GetCourse);
        }



        private void advancedDataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (advancedDataGridView1.Rows.Count > 0)
            {
                StartDate.Format = DateTimePickerFormat.Custom;
                EndDate.Format = DateTimePickerFormat.Custom;
                StartDate.CustomFormat = "dd-MMM-yy";
                EndDate.CustomFormat = "dd-MMM-yy";
                int row = advancedDataGridView1.CurrentCell.RowIndex;

                CourseIDTextBox.Text = advancedDataGridView1.Rows[row].Cells["Course ID"].Value.ToString();
                CourseNameTextBox.Text = advancedDataGridView1.Rows[row].Cells["Course Name"].Value.ToString();
                AMOApprovalTextBox.Text = advancedDataGridView1.Rows[row].Cells["AMO Approval"].Value.ToString();
                STCApprovalTextBox.Text = advancedDataGridView1.Rows[row].Cells["STC Approval"].Value.ToString();
                RecordTextBox.Text = advancedDataGridView1.Rows[row].Cells["Record"].Value.ToString();
                StatusComboBox.Text = advancedDataGridView1.Rows[row].Cells["Status"].Value.ToString();
                StartDate.Text = advancedDataGridView1.Rows[row].Cells["Start"].Value.ToString();
                EndDate.Text = advancedDataGridView1.Rows[row].Cells["End"].Value.ToString();
                LocationTextBox.Text = advancedDataGridView1.Rows[row].Cells["Location"].Value.ToString();
                TotalTimeTextBox.Text = advancedDataGridView1.Rows[row].Cells["Duration"].Value.ToString();
                RecurrentTrainingComboBox.Text = advancedDataGridView1.Rows[row].Cells["Recurrent"].Value.ToString();
                NameOfRecurrentTrainingComboBox.Text = advancedDataGridView1.Rows[row].Cells["Name Of Recurrent Training"].Value.ToString();
            }


        }

        private void DeleteCourseButton_Click(object sender, EventArgs e)
        {
            if (CheckCourseID(CourseIDTextBox.Text) == "" && CheckCourseID_DRAFT(CourseIDTextBox.Text) == "")
            {
                MessageBox.Show("The Course ID does not exist!");
            }
            else if (CheckCourseID(CourseIDTextBox.Text) != "")
            {
                MessageBox.Show("Cannot modify those Courses that completed!");
            }
            else if (CheckCourseID_DRAFT(CourseIDTextBox.Text) != "")
            {
                string s = "select * from [TRAINING DRAFT] where [Course ID] = '" + CourseIDTextBox.Text + "'";
                if (GetData(s).Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("Cannot delete the Course \nBecause training(s) existed!");
                    ShowRefreshedCourses(GetUncompletedCourses);
                }
                else
                {
                    SqlCommand cmd = new SqlCommand("delete from [COURSE DRAFT] where [Course ID] = @CourseID", connection);
                    connection.Open();
                    cmd.Parameters.AddWithValue("@CourseID", CourseIDTextBox.Text);

                    cmd.ExecuteNonQuery();
                    connection.Close();
                    MessageBox.Show("Delete Successfully!");
                    ShowRefreshedCourses(GetUncompletedCourses);
                }
            }

        }
        // Show Uncompleted Course *******************


        private void ShowUncompletedCoursesButton_Click(object sender, EventArgs e)
        {
            ShowRefreshedCourses(GetUncompletedCourses);
        }

        private void ShowAllCoursesButton_Click(object sender, EventArgs e)
        {
            ShowRefreshedCourses(GetCourse);
        }

        private void UpdateCourseButton_Click(object sender, EventArgs e)
        {
            if (CheckCourseID(CourseIDTextBox.Text) == "" && (CheckCourseID_DRAFT(CourseIDTextBox.Text) == ""))
            {
                MessageBox.Show("The Course ID does not exist!");
            }
            else if (CheckCourseID(CourseIDTextBox.Text) != "")
            {
                MessageBox.Show("Can not update Course that Completed!");
            }
            else if ((CheckCourseID_DRAFT(CourseIDTextBox.Text) != ""))
            {
                SqlCommand cmd0 = new SqlCommand(@"update [COURSE DRAFT]
                    set 
                    [Course Name] = @CourseName
                    ,[AMO Approval] = @AMOApproval
                    ,[STC Approval] = @STCApproval
                    ,[Record] = @Record
                    ,[Status] = @Status
                    ,[Start] = @StartDate
                    ,[End] = @EndDate
                    ,[Location] = @Location
                    ,[Duration] = @TotalTime
                    , [Recurrent] = @RecurrentTraining
                    , [Name Of Recurrent Training] = @NameOfRecurrentTraining
                    where [Course ID] = @CourseID
                    ", connection);
                connection.Open();
                cmd0.Parameters.AddWithValue("@CourseID", CourseIDTextBox.Text);
                cmd0.Parameters.AddWithValue("@CourseName", CourseNameTextBox.Text);
                cmd0.Parameters.AddWithValue("@AMOApproval", AMOApprovalTextBox.Text);
                cmd0.Parameters.AddWithValue("@STCApproval", STCApprovalTextBox.Text);
                cmd0.Parameters.AddWithValue("@Record", RecordTextBox.Text);
                cmd0.Parameters.AddWithValue("@Status", StatusComboBox.Text);
                cmd0.Parameters.AddWithValue("@StartDate", StartDate.Value.Date);
                cmd0.Parameters.AddWithValue("@EndDate", EndDate.Value.Date);
                cmd0.Parameters.AddWithValue("@Location", LocationTextBox.Text);
                cmd0.Parameters.AddWithValue("@RecurrentTraining", RecurrentTrainingComboBox.Text);
                cmd0.Parameters.AddWithValue("@NameOfRecurrentTraining", NameOfRecurrentTrainingComboBox.Text);
                cmd0.Parameters.AddWithValue("@TotalTime", float.Parse(TotalTimeTextBox.Text));
                cmd0.ExecuteNonQuery();
                connection.Close();
                MessageBox.Show("Update Successfully!");
                ShowRefreshedCourses(GetUncompletedCourses);

                /////////////////////////////////////////////////////////////////////////////////////////////////
                if (StatusComboBox.Text == "Completed")
                {
                    SqlCommand cmd1 = new SqlCommand(@"insert into [COURSE]
                                                select * from [COURSE DRAFT]
                                                where [COURSE DRAFT].[Course ID] = @CourseID", connection);
                    connection.Open();
                    cmd1.Parameters.AddWithValue("@CourseID", CourseIDTextBox.Text);
                    cmd1.ExecuteNonQuery();
                    connection.Close();

                    SqlCommand cmd2 = new SqlCommand(@"insert into [TRAINING]
                                                select * from [TRAINING DRAFT]
                                                where [TRAINING DRAFT].[Course ID] = @CourseID", connection);
                    connection.Open();
                    cmd2.Parameters.AddWithValue("@CourseID", CourseIDTextBox.Text);
                    cmd2.ExecuteNonQuery();
                    connection.Close();

                    SqlCommand cmd3 = new SqlCommand(@"delete from [TRAINING DRAFT]
                                                where [TRAINING DRAFT].[Course ID] = @CourseID", connection);
                    connection.Open();
                    cmd3.Parameters.AddWithValue("@CourseID", CourseIDTextBox.Text);
                    cmd3.ExecuteNonQuery();
                    connection.Close();

                    SqlCommand cmd4 = new SqlCommand(@"delete from [COURSE DRAFT]
                                                where [COURSE DRAFT].[Course ID] = @CourseID", connection);
                    connection.Open();
                    cmd4.Parameters.AddWithValue("@CourseID", CourseIDTextBox.Text);
                    cmd4.ExecuteNonQuery();
                    connection.Close();

                    if (RecurrentTrainingComboBox.Text == "Yes")
                    {
                         /*if (NameOfRecurrentTrainingComboBox.Text == "Maintenance Support")
                         {
                             string s0 = @"select [Staff ID] from [TRAINING] where [Course ID] = '" + CourseIDTextBox.Text + "' " +
                             "and ([Result] = 'Pass' or [Result] = 'Completed' or [Result] = 'Complete')";
                             if (GetData(s0).Tables[0].Rows.Count > 0)
                             {
                                 DataTable dt = GetData(s0).Tables[0];
                                 for (int i = 0; i < dt.Rows.Count; i++)
                                 {
                                     string s1 = @"select * from [QUALIFICATION] where 
                                     [Staff ID] = '" + dt.Rows[i][0].ToString() + "' " +
                                     "and [Recurrent Training Required] = 'AMO procedures training (For Sup)'";
                                     string s2 = @"select * from [QUALIFICATION] where 
                                     [Staff ID] = '" + dt.Rows[i][0].ToString() + "' " +
                                     "and [Recurrent Training Required] = 'Safety Management System (For Sup)'";
                                     string s3 = @"select * from [QUALIFICATION] where 
                                     [Staff ID] = '" + dt.Rows[i][0].ToString() + "' " +
                                     "and [Recurrent Training Required] = 'Human Factor (For Sup)'";
                                     string s4 = @"select * from [QUALIFICATION] where 
                                     [Staff ID] = '" + dt.Rows[i][0].ToString() + "' " +
                                     "and [Recurrent Training Required] = 'Aviation Security (For Sup)'";
                                     string s5 = @"select * from [QUALIFICATION] where 
                                     [Staff ID] = '" + dt.Rows[i][0].ToString() + "' " +
                                     "and [Recurrent Training Required] = 'Ramp Safety (For Sup)'";
                                     if (GetData(s1).Tables[0].Rows.Count > 0)
                                     {
                                         SqlCommand cmd5 = new SqlCommand(@"update [QUALIFICATION]
                                     set
                                     [Last Train] = @DateOfLastTrain
                                     , [Expiry] = @DateOfExpiry
                                     , [Proof] = @ProofOfCompletion
                                     where [Staff ID] = @StaffID
                                     and [Recurrent Training Required] = @RecurrentTrainingRequired", connection);
                                         connection.Open();
                                         cmd5.Parameters.AddWithValue("@DateOfLastTrain", EndDate.Value.Date);
                                         cmd5.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(730).Date);
                                         cmd5.Parameters.AddWithValue("@ProofOfCompletion", CourseIDTextBox.Text);
                                         cmd5.Parameters.AddWithValue("@RecurrentTrainingRequired", "AMO procedures training (For Sup)");
                                         cmd5.Parameters.AddWithValue("@StaffID", dt.Rows[i][0].ToString());
                                         cmd5.ExecuteNonQuery();
                                         connection.Close();
                                     }
                                     else
                                     {
                                         SqlCommand cmd6 = new SqlCommand(@"insert into [QUALIFICATION]([Staff ID],
                                         [Recurrent Training Required],
                                         [Last Train],
                                         [Expiry],
                                         [Proof])
                                         values
                                         (@StaffID,
                                         @RecurrentTrainingRequired,
                                         @DateOfLastTrain,
                                         @DateOfExpiry,
                                         @ProofOfCompletion)", connection);
                                         connection.Open();
                                         cmd6.Parameters.AddWithValue("@DateOfLastTrain", EndDate.Value.Date);
                                         cmd6.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(730).Date);
                                         cmd6.Parameters.AddWithValue("@ProofOfCompletion", CourseIDTextBox.Text);
                                         cmd6.Parameters.AddWithValue("@RecurrentTrainingRequired", "AMO procedures training (For Sup)");
                                         cmd6.Parameters.AddWithValue("@StaffID", dt.Rows[i][0].ToString());
                                         cmd6.ExecuteNonQuery();
                                         connection.Close();
                                     }

                                     if (GetData(s2).Tables[0].Rows.Count > 0)
                                     {
                                         SqlCommand cmd5 = new SqlCommand(@"update [QUALIFICATION]
                                         set
                                         [Last Train] = @DateOfLastTrain
                                         , [Expiry] = @DateOfExpiry
                                         , [Proof] = @ProofOfCompletion
                                         where [Staff ID] = @StaffID
                                         and [Recurrent Training Required] = @RecurrentTrainingRequired", connection);
                                         connection.Open();
                                         cmd5.Parameters.AddWithValue("@DateOfLastTrain", EndDate.Value.Date);
                                         cmd5.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(730).Date);
                                         cmd5.Parameters.AddWithValue("@ProofOfCompletion", CourseIDTextBox.Text);
                                         cmd5.Parameters.AddWithValue("@RecurrentTrainingRequired", "Safety Management System (For Sup)");
                                         cmd5.Parameters.AddWithValue("@StaffID", dt.Rows[i][0].ToString());
                                         cmd5.ExecuteNonQuery();
                                         connection.Close();
                                     }
                                     else
                                     {
                                         SqlCommand cmd6 = new SqlCommand(@"insert into [QUALIFICATION]([Staff ID],
                                         [Recurrent Training Required],
                                         [Last Train],
                                         [Expiry],
                                         [Proof])
                                         values
                                         (@StaffID,
                                         @RecurrentTrainingRequired,
                                         @DateOfLastTrain,
                                         @DateOfExpiry,
                                         @ProofOfCompletion)", connection);
                                         connection.Open();
                                         cmd6.Parameters.AddWithValue("@DateOfLastTrain", EndDate.Value.Date);
                                         cmd6.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(730).Date);
                                         cmd6.Parameters.AddWithValue("@ProofOfCompletion", CourseIDTextBox.Text);
                                         cmd6.Parameters.AddWithValue("@RecurrentTrainingRequired", "Safety Management System (For Sup)");
                                         cmd6.Parameters.AddWithValue("@StaffID", dt.Rows[i][0].ToString());
                                         cmd6.ExecuteNonQuery();
                                         connection.Close();
                                     }
                                     if (GetData(s3).Tables[0].Rows.Count > 0)
                                     {
                                         SqlCommand cmd5 = new SqlCommand(@"update [QUALIFICATION]
                                     set
                                     [Last Train] = @DateOfLastTrain
                                     , [Expiry] = @DateOfExpiry
                                     , [Proof] = @ProofOfCompletion
                                     where [Staff ID] = @StaffID
                                     and [Recurrent Training Required] = @RecurrentTrainingRequired", connection);
                                         connection.Open();
                                         cmd5.Parameters.AddWithValue("@DateOfLastTrain", EndDate.Value.Date);
                                         cmd5.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(730).Date);
                                         cmd5.Parameters.AddWithValue("@ProofOfCompletion", CourseIDTextBox.Text);
                                         cmd5.Parameters.AddWithValue("@RecurrentTrainingRequired", "Human Factor (For Sup)");
                                         cmd5.Parameters.AddWithValue("@StaffID", dt.Rows[i][0].ToString());
                                         cmd5.ExecuteNonQuery();
                                         connection.Close();
                                     }
                                     else
                                     {
                                         SqlCommand cmd6 = new SqlCommand(@"insert into [QUALIFICATION]([Staff ID],
                                         [Recurrent Training Required],
                                         [Last Train],
                                         [Expiry],
                                         [Proof])
                                         values
                                         (@StaffID,
                                         @RecurrentTrainingRequired,
                                         @DateOfLastTrain,
                                         @DateOfExpiry,
                                         @ProofOfCompletion)", connection);
                                         connection.Open();
                                         cmd6.Parameters.AddWithValue("@DateOfLastTrain", EndDate.Value.Date);
                                         cmd6.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(730).Date);
                                         cmd6.Parameters.AddWithValue("@ProofOfCompletion", CourseIDTextBox.Text);
                                         cmd6.Parameters.AddWithValue("@RecurrentTrainingRequired", "Human Factor (For Sup)");
                                         cmd6.Parameters.AddWithValue("@StaffID", dt.Rows[i][0].ToString());
                                         cmd6.ExecuteNonQuery();
                                         connection.Close();
                                     }
                                     if (GetData(s4).Tables[0].Rows.Count > 0)
                                     {
                                         SqlCommand cmd5 = new SqlCommand(@"update [QUALIFICATION]
                                     set
                                     [Last Train] = @DateOfLastTrain
                                     , [Expiry] = @DateOfExpiry
                                     , [Proof] = @ProofOfCompletion
                                     where [Staff ID] = @StaffID
                                     and [Recurrent Training Required] = @RecurrentTrainingRequired", connection);
                                         connection.Open();
                                         cmd5.Parameters.AddWithValue("@DateOfLastTrain", EndDate.Value.Date);
                                         cmd5.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(1035).Date);
                                         cmd5.Parameters.AddWithValue("@ProofOfCompletion", CourseIDTextBox.Text);
                                         cmd5.Parameters.AddWithValue("@RecurrentTrainingRequired", "Aviation Security (For Sup)");
                                         cmd5.Parameters.AddWithValue("@StaffID", dt.Rows[i][0].ToString());
                                         cmd5.ExecuteNonQuery();
                                         connection.Close();
                                     }
                                     else
                                     {
                                         SqlCommand cmd6 = new SqlCommand(@"insert into [QUALIFICATION]([Staff ID],
                                         [Recurrent Training Required],
                                         [Last Train],
                                         [Expiry],
                                         [Proof])
                                         values
                                         (@StaffID,
                                         @RecurrentTrainingRequired,
                                         @DateOfLastTrain,
                                         @DateOfExpiry,
                                         @ProofOfCompletion)", connection);
                                         connection.Open();
                                         cmd6.Parameters.AddWithValue("@DateOfLastTrain", EndDate.Value.Date);
                                         cmd6.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(1035).Date);
                                         cmd6.Parameters.AddWithValue("@ProofOfCompletion", CourseIDTextBox.Text);
                                         cmd6.Parameters.AddWithValue("@RecurrentTrainingRequired", "Aviation Security (For Sup)");
                                         cmd6.Parameters.AddWithValue("@StaffID", dt.Rows[i][0].ToString());
                                         cmd6.ExecuteNonQuery();
                                         connection.Close();
                                     }
                                     if (GetData(s5).Tables[0].Rows.Count > 0)
                                     {
                                         SqlCommand cmd5 = new SqlCommand(@"update [QUALIFICATION]
                                     set
                                     [Last Train] = @DateOfLastTrain
                                     , [Expiry] = @DateOfExpiry
                                     , [Proof] = @ProofOfCompletion
                                     where [Staff ID] = @StaffID
                                     and [Recurrent Training Required] = @RecurrentTrainingRequired", connection);
                                         connection.Open();
                                         cmd5.Parameters.AddWithValue("@DateOfLastTrain", EndDate.Value.Date);
                                         cmd5.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(730).Date);
                                         cmd5.Parameters.AddWithValue("@ProofOfCompletion", CourseIDTextBox.Text);
                                         cmd5.Parameters.AddWithValue("@RecurrentTrainingRequired", "Ramp Safety (For Sup)");
                                         cmd5.Parameters.AddWithValue("@StaffID", dt.Rows[i][0].ToString());
                                         cmd5.ExecuteNonQuery();
                                         connection.Close();
                                     }
                                     else
                                     {
                                         SqlCommand cmd6 = new SqlCommand(@"insert into [QUALIFICATION]([Staff ID],
                                         [Recurrent Training Required],
                                         [Last Train],
                                         [Expiry],
                                         [Proof])
                                         values
                                         (@StaffID,
                                         @RecurrentTrainingRequired,
                                         @DateOfLastTrain,
                                         @DateOfExpiry,
                                         @ProofOfCompletion)", connection);
                                         connection.Open();
                                         cmd6.Parameters.AddWithValue("@DateOfLastTrain", EndDate.Value.Date);
                                         cmd6.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(730).Date);
                                         cmd6.Parameters.AddWithValue("@ProofOfCompletion", CourseIDTextBox.Text);
                                         cmd6.Parameters.AddWithValue("@RecurrentTrainingRequired", "Ramp Safety (For Sup)");
                                         cmd6.Parameters.AddWithValue("@StaffID", dt.Rows[i][0].ToString());
                                         cmd6.ExecuteNonQuery();
                                         connection.Close();
                                     }

                                 }
                             }
                         }*/
                     //else
                     //{
                        string s0 = @"select [Staff ID] from [TRAINING] where [Course ID] = N'" + CourseIDTextBox.Text + "' " +
                        "and ([Result] = 'Pass' or [Result] = 'Completed' or [Result] = 'Complete')";
                        if (GetData(s0).Tables[0].Rows.Count > 0)
                        {
                            DataTable dt = GetData(s0).Tables[0];
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                string s1 = @"select * from [QUALIFICATION] where 
                                [Staff ID] = '" + dt.Rows[i][0].ToString() + "' " +
                                "and [Recurrent Training Required] = N'" + NameOfRecurrentTrainingComboBox.Text + "'";
                                if (GetData(s1).Tables[0].Rows.Count > 0)
                                {
                                    SqlCommand cmd5 = new SqlCommand(@"update [QUALIFICATION]
                                    set
                                    [Last Train] = @DateOfLastTrain
                                    , [Expiry] = @DateOfExpiry
                                    , [Proof] = @ProofOfCompletion
                                    where [Staff ID] = @StaffID
                                    and [Recurrent Training Required] = @RecurrentTrainingRequired", connection);
                                    connection.Open();
                                    cmd5.Parameters.AddWithValue("@DateOfLastTrain", EndDate.Value.Date);

                                    if (NameOfRecurrentTrainingComboBox.Text == "SPA maintenance procedures training"
                                        || NameOfRecurrentTrainingComboBox.Text == "AWO"
                                        || NameOfRecurrentTrainingComboBox.Text == "De-icing/Anti-icing"
                                        || NameOfRecurrentTrainingComboBox.Text == "EDTO"
                                        || NameOfRecurrentTrainingComboBox.Text == "RII"
                                        || NameOfRecurrentTrainingComboBox.Text == "PBN"
                                        || NameOfRecurrentTrainingComboBox.Text == "RVSM"
                                        || NameOfRecurrentTrainingComboBox.Text == "PBCS")
                                    {
                                        cmd5.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(365).Date);
                                    }

                                    if (NameOfRecurrentTrainingComboBox.Text == "A320F Type training"
                                        || NameOfRecurrentTrainingComboBox.Text == "B787 Type training"
                                        || NameOfRecurrentTrainingComboBox.Text == "AMO procedures training"
                                        || NameOfRecurrentTrainingComboBox.Text == "BSI on engine: CFM56"
                                        || NameOfRecurrentTrainingComboBox.Text == "BSI on engine: LEAP-1A"
                                        || NameOfRecurrentTrainingComboBox.Text == "BSI on engine: V2500"
                                        || NameOfRecurrentTrainingComboBox.Text == "BSI on engine: GENX"
                                        || NameOfRecurrentTrainingComboBox.Text == "Dangerous Good for store staff"
                                        || NameOfRecurrentTrainingComboBox.Text == "Dangerous Good Awareness"
                                        || NameOfRecurrentTrainingComboBox.Text == "Human Factor"
                                        || NameOfRecurrentTrainingComboBox.Text == "Part & Material incoming inspection"
                                        || NameOfRecurrentTrainingComboBox.Text == "Ramp Safety"
                                        || NameOfRecurrentTrainingComboBox.Text == "Safety Management System"
                                        || NameOfRecurrentTrainingComboBox.Text == "Structure Repair (A320 Metallic)"
                                        || NameOfRecurrentTrainingComboBox.Text == "Structure Repair (A320 Composite)"

                                        || NameOfRecurrentTrainingComboBox.Text == "Structure Repair (B787 Metallic)"
                                        || NameOfRecurrentTrainingComboBox.Text == "Structure Repair (B787 Composite)"


                                        || NameOfRecurrentTrainingComboBox.Text == "Ground Handling"
                                        || NameOfRecurrentTrainingComboBox.Text == "Aircraft cabin maintenance training")
                                    {
                                        cmd5.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(730).Date);
                                    }

                                    if (NameOfRecurrentTrainingComboBox.Text == "Aviation Security (Group1)"
                                        || NameOfRecurrentTrainingComboBox.Text == "Aviation Security (Group2)"
                                        || NameOfRecurrentTrainingComboBox.Text == "Kiến thức chung Hàng không dân dụng"
                                        || NameOfRecurrentTrainingComboBox.Text == "Vận hành thiết bị cấp điện cho tàu bay"
                                        || NameOfRecurrentTrainingComboBox.Text == "Điều khiển xe bán tải kéo rơ moóc"
                                        || NameOfRecurrentTrainingComboBox.Text == "Điều khiển xe đầu kéo"
                                        || NameOfRecurrentTrainingComboBox.Text == "Điều khiển xe ô tô thông thường")                                      
                                    {
                                        cmd5.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(1095).Date);
                                    }

                                    cmd5.Parameters.AddWithValue("@ProofOfCompletion", CourseIDTextBox.Text);
                                    cmd5.Parameters.AddWithValue("@RecurrentTrainingRequired", NameOfRecurrentTrainingComboBox.Text);
                                    cmd5.Parameters.AddWithValue("@StaffID", dt.Rows[i][0].ToString());
                                    cmd5.ExecuteNonQuery();
                                    connection.Close();
                                }
                                else
                                {
                                    SqlCommand cmd6 = new SqlCommand(@"insert into [QUALIFICATION]([Staff ID],
                                    [Recurrent Training Required],
                                    [Last Train],
                                    [Expiry],
                                    [Proof])
                                    values
                                    (@StaffID,
                                    @RecurrentTrainingRequired,
                                    @DateOfLastTrain,
                                    @DateOfExpiry,
                                    @ProofOfCompletion)", connection);
                                    connection.Open();
                                    cmd6.Parameters.AddWithValue("@DateOfLastTrain", EndDate.Value.Date);

                                    if (NameOfRecurrentTrainingComboBox.Text == "SPA maintenance procedures training"
                                        || NameOfRecurrentTrainingComboBox.Text == "AWO"
                                        || NameOfRecurrentTrainingComboBox.Text == "De-icing/Anti-icing"
                                        || NameOfRecurrentTrainingComboBox.Text == "EDTO"
                                        || NameOfRecurrentTrainingComboBox.Text == "RII"
                                        || NameOfRecurrentTrainingComboBox.Text == "PBN"
                                        || NameOfRecurrentTrainingComboBox.Text == "RVSM"
                                        || NameOfRecurrentTrainingComboBox.Text == "PBCS")
                                    {
                                        cmd6.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(365).Date);
                                    }

                                    if (NameOfRecurrentTrainingComboBox.Text == "A320F Type training"
                                        || NameOfRecurrentTrainingComboBox.Text == "B787 Type training"
                                        || NameOfRecurrentTrainingComboBox.Text == "AMO procedures training"
                                        || NameOfRecurrentTrainingComboBox.Text == "BSI on engine: CFM56"
                                        || NameOfRecurrentTrainingComboBox.Text == "BSI on engine: LEAP-1A"
                                        || NameOfRecurrentTrainingComboBox.Text == "BSI on engine: V2500"
                                        || NameOfRecurrentTrainingComboBox.Text == "BSI on engine: GENX"
                                        || NameOfRecurrentTrainingComboBox.Text == "Dangerous Good for store staff"
                                        || NameOfRecurrentTrainingComboBox.Text == "Dangerous Good Awareness"
                                        || NameOfRecurrentTrainingComboBox.Text == "Human Factor"
                                        || NameOfRecurrentTrainingComboBox.Text == "Part & Material incoming inspection"
                                        || NameOfRecurrentTrainingComboBox.Text == "Ramp Safety"
                                        || NameOfRecurrentTrainingComboBox.Text == "Safety Management System"
                                        || NameOfRecurrentTrainingComboBox.Text == "Structure Repair (A320 Metallic)"
                                        || NameOfRecurrentTrainingComboBox.Text == "Structure Repair (A320 Composite)"

                                        || NameOfRecurrentTrainingComboBox.Text == "Structure Repair (B787 Metallic)"
                                        || NameOfRecurrentTrainingComboBox.Text == "Structure Repair (B787 Composite)"


                                        || NameOfRecurrentTrainingComboBox.Text == "Ground Handling"
                                        || NameOfRecurrentTrainingComboBox.Text == "Aircraft cabin maintenance training")

                                    {
                                        cmd6.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(730).Date);
                                    }

                                    if (NameOfRecurrentTrainingComboBox.Text == "Aviation Security (Group1)"
                                        || NameOfRecurrentTrainingComboBox.Text == "Aviation Security (Group2)"
                                        || NameOfRecurrentTrainingComboBox.Text == "Kiến thức chung Hàng không dân dụng"
                                        || NameOfRecurrentTrainingComboBox.Text == "Vận hành thiết bị cấp điện cho tàu bay"
                                        || NameOfRecurrentTrainingComboBox.Text == "Điều khiển xe bán tải kéo rơ moóc"
                                        || NameOfRecurrentTrainingComboBox.Text == "Điều khiển xe đầu kéo"
                                        || NameOfRecurrentTrainingComboBox.Text == "Điều khiển xe ô tô thông thường")
                                    {
                                        cmd6.Parameters.AddWithValue("@DateOfExpiry", EndDate.Value.AddDays(1095).Date);
                                    }

                                    cmd6.Parameters.AddWithValue("@ProofOfCompletion", CourseIDTextBox.Text);
                                    cmd6.Parameters.AddWithValue("@RecurrentTrainingRequired", NameOfRecurrentTrainingComboBox.Text);
                                    cmd6.Parameters.AddWithValue("@StaffID", dt.Rows[i][0].ToString());
                                    cmd6.ExecuteNonQuery();
                                    connection.Close();
                                }


                            }
                        }
                    //}


                }
            }
        }
    }
    

        private void EditTrainingButton_Click(object sender, EventArgs e)
        {
            EditTrainingForm f = new EditTrainingForm();
            f.Show();
        }

        private void UpdateCourseIDButton_Click(object sender, EventArgs e)
        {
            string s0 = @"select * from [COURSE] where
                    [Course Name] = '" + CourseNameTextBox.Text + @"'
                    
                    and [Start] = '" + StartDate.Value.Date.ToString("yyyy-MM-dd") + @"'
                    and [End] = '" + EndDate.Value.Date.ToString("yyyy-MM-dd") + @"'
                    and [Location] = '" + LocationTextBox.Text + @"'
                    and [Duration] = '" + TotalTimeTextBox.Text + @"'";
            string s1 = @"select * from [COURSE DRAFT] where
                    [Course Name] = N'" + CourseNameTextBox.Text + @"'
                    
                    and [Start] = '" + StartDate.Value.Date.ToString("yyyy-MM-dd") + @"'
                    and [End] = '" + EndDate.Value.Date.ToString("yyyy-MM-dd") + @"'
                    and [Location] = '" + LocationTextBox.Text + @"'
                    and [Duration] = '" + TotalTimeTextBox.Text + @"'";
            if (GetData(s0).Tables[0].Rows.Count == 0 && GetData(s1).Tables[0].Rows.Count == 0)
            {
                MessageBox.Show("The Course does not exist!");
            }
            else if (GetData(s0).Tables[0].Rows.Count > 1 || GetData(s1).Tables[0].Rows.Count > 1)
            {
                MessageBox.Show("There are more than one same Course with different Course ID");
            }
            else if (GetData(s0).Tables[0].Rows.Count == 1)
            {
                MessageBox.Show("Cannot modify those Courses that completed");
            }
            else if (GetData(s1).Tables[0].Rows.Count == 1)
            {
                string OldCourseID = GetData(s1).Tables[0].Rows[0][0].ToString();
                string s2 = @"select * from [TRAINING DRAFT]
                            where [Course ID] = '" + OldCourseID + "'";
                if (GetData(s2).Tables[0].Rows.Count == 0)
                {
                    string s3 = @"select * from [COURSE] where [Course ID] = '" + CourseIDTextBox.Text + "'";
                    string s4 = @"select * from [COURSE DRAFT] where [Course ID] = '" + CourseIDTextBox.Text + "'";
                    if (GetData(s3).Tables[0].Rows.Count > 0 || GetData(s4).Tables[0].Rows.Count > 0)
                    {
                        MessageBox.Show("The Course ID you insert has already existed. Try another one!");
                    }
                    else
                    {
                        SqlCommand cmd = new SqlCommand(@"update [COURSE DRAFT] set
                                            [Course ID] = @CourseID
                                            where [Course Name] = @CourseName
                                            and [AMO Approval] = @AMOApproval
                                            and [STC Approval] = @STCApproval
                                            and [Record] = @Record
                                            and [Status] = @Status
                                            and [Start] = @StartDate
                                            and [End] = @EndDate
                                            and [Location] = @Location
                                            and [Duration] = @TotalTime", connection);
                        connection.Open();
                        cmd.Parameters.AddWithValue("@CourseID", CourseIDTextBox.Text);
                        cmd.Parameters.AddWithValue("@CourseName", CourseNameTextBox.Text);
                        cmd.Parameters.AddWithValue("@AMOApproval", AMOApprovalTextBox.Text);
                        cmd.Parameters.AddWithValue("@STCApproval", STCApprovalTextBox.Text);
                        cmd.Parameters.AddWithValue("@Record", RecordTextBox.Text);
                        cmd.Parameters.AddWithValue("@Status", StatusComboBox.Text);
                        cmd.Parameters.AddWithValue("@StartDate", StartDate.Value.Date);
                        cmd.Parameters.AddWithValue("@EndDate", EndDate.Value.Date);
                        cmd.Parameters.AddWithValue("@Location", LocationTextBox.Text);
                        cmd.Parameters.AddWithValue("@TotalTime", TotalTimeTextBox.Text);
                        MessageBox.Show("Update Successfully!");
                        cmd.ExecuteNonQuery();
                        connection.Close();

                        ShowRefreshedCourses(GetUncompletedCourses);
                    }
                }
                else if (GetData(s2).Tables[0].Rows.Count > 0)
                {
                    string s3 = @"select * from [COURSE] where [Course ID] = '" + CourseIDTextBox.Text + "'";
                    string s4 = @"select * from [COURSE DRAFT] where [Course ID] = '" + CourseIDTextBox.Text + "'";
                    if (GetData(s3).Tables[0].Rows.Count > 0 || GetData(s4).Tables[0].Rows.Count > 0)
                    {
                        MessageBox.Show("The Course ID you insert has already existed. Try another one!");
                    }
                    else
                    {
                        SqlCommand cmd0 = new SqlCommand(@"update [TRAINING DRAFT]
                                                        set [Course ID] = @CourseID
                                                        where [Course ID] = @OldCourseID", connection);
                        connection.Open();
                        cmd0.Parameters.AddWithValue("@CourseID", CourseIDTextBox.Text);
                        cmd0.Parameters.AddWithValue("@OldCourseID", OldCourseID);
                        cmd0.ExecuteNonQuery();
                        connection.Close();

                        SqlCommand cmd1 = new SqlCommand(@"update [COURSE DRAFT] set
                                            [Course ID] = @CourseID
                                            where [Course Name] = @CourseName
                                            and [AMO Approval] = @AMOApproval
                                            and [STC Approval] = @STCApproval
                                            and [Record] = @Record
                                            and [Status] = @Status
                                            and [Start] = @StartDate
                                            and [End] = @EndDate
                                            and [Location] = @Location
                                            and [Duration] = @TotalTime", connection);
                        connection.Open();
                        cmd1.Parameters.AddWithValue("@CourseID", CourseIDTextBox.Text);
                        cmd1.Parameters.AddWithValue("@CourseName", CourseNameTextBox.Text);
                        cmd1.Parameters.AddWithValue("@AMOApproval", AMOApprovalTextBox.Text);
                        cmd1.Parameters.AddWithValue("@STCApproval", STCApprovalTextBox.Text);
                        cmd1.Parameters.AddWithValue("@Record", RecordTextBox.Text);
                        cmd1.Parameters.AddWithValue("@Status", StatusComboBox.Text);
                        cmd1.Parameters.AddWithValue("@StartDate", StartDate.Value.Date);
                        cmd1.Parameters.AddWithValue("@EndDate", EndDate.Value.Date);
                        cmd1.Parameters.AddWithValue("@Location", LocationTextBox.Text);
                        cmd1.Parameters.AddWithValue("@TotalTime", TotalTimeTextBox.Text);
                        MessageBox.Show("Update Successfully!");
                        cmd1.ExecuteNonQuery();
                        connection.Close();

                        ShowRefreshedCourses(GetUncompletedCourses);
                    }
                }
                
                
                
            }
        }

        private void CourseReportTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void LocationLabel_Click(object sender, EventArgs e)
        {

        }

        private void TotalTimeLabel_Click(object sender, EventArgs e)
        {

        }

        private void CourseIDTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                CourseNameTextBox.Focus();
            }
        }

        private void CourseNameTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Tab) || (e.KeyCode == Keys.Enter))
            {
                AMOApprovalTextBox.Focus();
            }
        }

        private void AMOApprovalTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                STCApprovalTextBox.Focus();
            }
        }

        private void STCApprovalTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                RecordTextBox.Focus();
            }
        }

        private void CourseReportTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                StatusComboBox.Focus();
            }
        }

        private void StatusComboBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                StartDate.Focus();
            }
        }

        private void StartDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                EndDate.Focus();
            }
        }

        private void EndDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                LocationTextBox.Focus();
            }
        }

        private void LocationTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                TotalTimeTextBox.Focus();
            }
        }

        private void EditCourseForm_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            StartDate.Format = DateTimePickerFormat.Custom;
            EndDate.Format = DateTimePickerFormat.Custom;
            StartDate.CustomFormat = " ";
            EndDate.CustomFormat = " ";

            CourseIDTextBox.Text = "";
            CourseNameTextBox.Text = "";
            AMOApprovalTextBox.Text = "";
            STCApprovalTextBox.Text = "";
            RecordTextBox.Text = "";
            StatusComboBox.Text = "";
            LocationTextBox.Text = "";
            TotalTimeTextBox.Text = "0";
            RecurrentTrainingComboBox.Text = "";
            NameOfRecurrentTrainingComboBox.Text = "";
        }

        private void StartDate_ValueChanged(object sender, EventArgs e)
        {
            StartDate.Format = DateTimePickerFormat.Custom;
            StartDate.CustomFormat = "dd-MMM-yy";
        }

        private void EndDate_ValueChanged(object sender, EventArgs e)
        {
            EndDate.Format = DateTimePickerFormat.Custom;
            EndDate.CustomFormat = "dd-MMM-yy";
        }

        private void TotalTimeTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verify that the pressed key isn't CTRL or any non-numeric digit
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // If you want, you can allow decimal (float) numbers
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void NameOfRecurrentTrainingComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
