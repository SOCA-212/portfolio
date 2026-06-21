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

namespace AMOEM
{
    public partial class EditTrainingForm : Form
    {
        public EditTrainingForm()
        {
            InitializeComponent();
        }
        BindingSource BindingSource_EditTrainingForm = new BindingSource();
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

        private Boolean Check2DatePeriods(DateTime StartDate1, DateTime EndDate1, DateTime StartDate2, DateTime EndDate2)
        {
            if (EndDate1 < StartDate2 || EndDate2 < StartDate1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        private void ShowTrainingOfTheCourse()
        {
            advancedDataGridView1.ClearFilter();
            BindingSource_EditTrainingForm.RemoveFilter();
            advancedDataGridView1.Columns.Clear();
            string s0 = @"select * from [COURSE]
                        where [COURSE].[Course ID] = N'" + CourseIDTextBox.Text + "'";
            string s1 = @"select * from [COURSE DRAFT]
                        where [COURSE DRAFT].[Course ID] = N'" + CourseIDTextBox.Text + "'";
            if (GetData(s0).Tables[0].Rows.Count > 0)
            {
                string GetTrainingOfTheCourse_Query = @"select [STAFF].[Staff ID]
                                                    , [STAFF].[Full Name]
                                                    , [TRAINING].[Course ID]
                                                    , [COURSE].[Course Name]
                                                    , [TRAINING].[Result]
                                                    , [TRAINING].[Certificate No]
                                                    from [TRAINING]
                                                    inner join [COURSE] on [TRAINING].[Course ID] = [COURSE].[Course ID]
                                                    inner join [STAFF] on [STAFF].[Staff ID] = [TRAINING].[Staff ID]
                                                    where [TRAINING].[Course ID] = N'" + CourseIDTextBox.Text + "'";
                advancedDataGridView1.DataSource = GetData(GetTrainingOfTheCourse_Query).Tables[0];
                BindingSource_EditTrainingForm.DataSource = advancedDataGridView1.DataSource;
                label1.Text = string.Format("Total rows: {0}", BindingSource_EditTrainingForm.List.Count);
            }
            else if (GetData(s1).Tables[0].Rows.Count > 0)
            {
                string GetTrainingOfTheCourse_Query = @"select [STAFF].[Staff ID]
                                                    , [STAFF].[Full Name]
                                                    , [TRAINING DRAFT].[Course ID]
                                                    , [COURSE DRAFT].[Course Name]
                                                    , [TRAINING DRAFT].[Result]
                                                    , [TRAINING DRAFT].[Certificate No]
                                                    from [TRAINING DRAFT]
                                                    inner join [COURSE DRAFT] on [TRAINING DRAFT].[Course ID] = [COURSE DRAFT].[Course ID]
                                                    inner join [STAFF] on [STAFF].[Staff ID] = [TRAINING DRAFT].[Staff ID]
                                                    where [TRAINING DRAFT].[Course ID] = N'" + CourseIDTextBox.Text + "'";
                advancedDataGridView1.DataSource = GetData(GetTrainingOfTheCourse_Query).Tables[0];
                BindingSource_EditTrainingForm.DataSource = advancedDataGridView1.DataSource;
                label1.Text = string.Format("Total rows: {0}", BindingSource_EditTrainingForm.List.Count);
            }
            
        }


        private string CheckCourseID(string s)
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

        private string CheckStaffID(string s)
        {
            string s0 = @"select * from [STAFF] where [Staff ID] = '" + s + "';";
            if (GetData(s0).Tables[0].Rows.Count > 0)
            {
                return "s";
            }
            else
            {
                return "";
            }
        }

        private string CheckTRAINING(string CourseID, string StaffID)
        {
            string s0 = @"select * from [TRAINING] where [Course ID] = N'" + CourseID + "' and [Staff ID] = '" + StaffID + "'";
            if (GetData(s0).Tables[0].Rows.Count > 0)
            {
                return "Existed";
            }
            else
            {
                return "";
            }
        }


        private string CheckTRAINING_DRAFT(string CourseID, string StaffID)
        {
            string s0 = @"select * from [TRAINING DRAFT] where [Course ID] = N'" + CourseID + "' and [Staff ID] = '" + StaffID + "'";
            if (GetData(s0).Tables[0].Rows.Count > 0)
            {
                return "Existed";
            }
            else
            {
                return "";
            }
        }


        private void InsertTrainingButton_Click(object sender, EventArgs e)
        {

            if (CheckCourseID(CourseIDTextBox.Text) == "" && CheckCourseID_DRAFT(CourseIDTextBox.Text) == "")
            {
                MessageBox.Show("The Course ID does not exist");
            }
            else if (CheckCourseID(CourseIDTextBox.Text) != "")
            {
                MessageBox.Show("Cannot insert training(s) into Course that Completed!");
            }
            else if (CheckCourseID_DRAFT(CourseIDTextBox.Text) != "")
            {
                if (CheckStaffID(StaffIDTextBox.Text) == "")
                {
                    MessageBox.Show("The Staff ID does not exist");
                }
                else if (CheckStaffID(StaffIDTextBox.Text) != "")
                {
                    if (CheckTRAINING_DRAFT(CourseIDTextBox.Text, StaffIDTextBox.Text) != "")
                    {
                        MessageBox.Show("The training has already existed!");
                    }
                    else if (CheckTRAINING_DRAFT(CourseIDTextBox.Text, StaffIDTextBox.Text) == "")
                    {
                        SqlCommand cmd = new SqlCommand(@"insert into [TRAINING DRAFT]([Staff ID], [Course ID], [Result], [Certificate No])
                            values(@StaffID, @CourseID, @Result, @Certificate)", connection);
                        connection.Open();
                        cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                        cmd.Parameters.AddWithValue("@CourseID", CourseIDTextBox.Text);
                        cmd.Parameters.AddWithValue("@Result", ResultTextBox.Text);
                        cmd.Parameters.AddWithValue("@Certificate", CertificateTextBox.Text);
                        cmd.ExecuteNonQuery();
                        connection.Close();

                        MessageBox.Show("Insert successfully");
                        ShowTrainingOfTheCourse();
                    }
                }
            }
        }

        private void UpdateTrainingButton_Click(object sender, EventArgs e)
        {

            if (CheckCourseID(CourseIDTextBox.Text) == "" && CheckCourseID_DRAFT(CourseIDTextBox.Text) == "")
            {
                MessageBox.Show("The Course ID does not exist");
            }
            else if (CheckCourseID(CourseIDTextBox.Text) != "")
            {
                MessageBox.Show("Can not modify training(s) of Course that Completed!");
            }
            else if (CheckCourseID_DRAFT(CourseIDTextBox.Text) != "")
            {
                if (CheckStaffID(StaffIDTextBox.Text) == "")
                {
                    MessageBox.Show("The Staff ID does not exist");
                }
                else if (CheckStaffID(StaffIDTextBox.Text) != "")
                {
                    if (CheckTRAINING_DRAFT(CourseIDTextBox.Text, StaffIDTextBox.Text) == "")
                    {
                        MessageBox.Show("The training does not exist!");
                    }
                    else if (CheckTRAINING_DRAFT(CourseIDTextBox.Text, StaffIDTextBox.Text) != "")
                    {
                        SqlCommand cmd = new SqlCommand(@"update [TRAINING DRAFT] 
                        set [Result] = @Result
                            ,[Certificate No] = @Certificate
                            where [Course ID] = @CourseID and [Staff ID] = @StaffID", connection);
                        connection.Open();
                        cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                        cmd.Parameters.AddWithValue("@CourseID", CourseIDTextBox.Text);
                        cmd.Parameters.AddWithValue("@Result", ResultTextBox.Text);
                        cmd.Parameters.AddWithValue("@Certificate", CertificateTextBox.Text);
                        cmd.ExecuteNonQuery();
                        connection.Close();
                        MessageBox.Show("Update successfully");
                        ShowTrainingOfTheCourse();
                    }
                }
            }
        }

        private void DeleteTrainingButton_Click(object sender, EventArgs e)
        {
            if (CheckTRAINING(CourseIDTextBox.Text, StaffIDTextBox.Text) == "" &&
                CheckTRAINING_DRAFT(CourseIDTextBox.Text, StaffIDTextBox.Text) == "")
            {
                MessageBox.Show("The training does not exist!");
            }
            else if (CheckTRAINING(CourseIDTextBox.Text, StaffIDTextBox.Text) != "")
            {
                MessageBox.Show("Can not delete training(s) of Course that Completed!");
            }
            else if (CheckTRAINING_DRAFT(CourseIDTextBox.Text, StaffIDTextBox.Text) != "")
            {
                SqlCommand cmd = new SqlCommand("delete from [TRAINING DRAFT] " +
                    "where [Course ID] = @CourseID and [Staff ID] = @StaffID", connection);
                connection.Open();
                cmd.Parameters.AddWithValue("@CourseID", CourseIDTextBox.Text);
                cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                cmd.ExecuteNonQuery();
                connection.Close();
                MessageBox.Show("Delete Successfully!");
                ShowTrainingOfTheCourse();
            }

        }

        private void ShowAllTraineesOfTheCourseButton_Click(object sender, EventArgs e)
        {
            ShowTrainingOfTheCourse();
        }

        private void EditTrainingForm_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            ShowTrainingOfTheCourse();
        }

        private void advancedDataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (advancedDataGridView1.Rows.Count > 0)
            {
                int row = advancedDataGridView1.CurrentCell.RowIndex;

                CourseIDTextBox.Text = advancedDataGridView1.Rows[row].Cells["Course ID"].Value.ToString();
                StaffIDTextBox.Text = advancedDataGridView1.Rows[row].Cells["Staff ID"].Value.ToString();
                ResultTextBox.Text = advancedDataGridView1.Rows[row].Cells["Result"].Value.ToString();
                CertificateTextBox.Text = advancedDataGridView1.Rows[row].Cells["Certificate No"].Value.ToString();
            }

        }

        private int ShowConflictedTraining()
        {
            BindingSource_EditTrainingForm.RemoveFilter();
            advancedDataGridView1.Columns.Clear();
            int Total = 0;
            string GetStaffIDList = @"select distinct [Staff ID] from [TRAINING DRAFT]";
            DataTable StaffIDTable = GetData(GetStaffIDList).Tables[0];

            string Temp_Query = @"select TOP (1) [STAFF].[Staff ID]
                                                , [STAFF].[Full Name]
                                                , [TRAINING DRAFT].[Course ID]
                                                , [COURSE DRAFT].[Course Name]
                                                , [COURSE DRAFT].[AMO Approval]
                                                , [COURSE DRAFT].[BTC Approval]
                                                , [COURSE DRAFT].[Status]
                                                , [COURSE DRAFT].[Start]
                                                , [COURSE DRAFT].[End]
                                                , [TRAINING DRAFT].[Result]
                                                , [TRAINING DRAFT].[Certificate No]
                                                from [COURSE DRAFT]
                                                
                                                inner join [TRAINING DRAFT] on [TRAINING DRAFT].[Course ID] = [COURSE DRAFT].[Course ID]
                                                inner join [STAFF] on [STAFF].[Staff ID] = [TRAINING DRAFT].[Staff ID]";
            DataTable Temp_Table = GetData(Temp_Query).Tables[0];

            DataTable ConflictedTrainingTable = Temp_Table.Clone();

            for (int x = 0; x < StaffIDTable.Rows.Count; x++)
            {
                string GetCourseIDOfThisStaff = @"select [STAFF].[Staff ID]
                                                , [STAFF].[Full Name]
                                                , [TRAINING DRAFT].[Course ID]
                                                , [COURSE DRAFT].[Course Name]
                                                , [COURSE DRAFT].[AMO Approval]
                                                , [COURSE DRAFT].[BTC Approval]
                                                , [COURSE DRAFT].[Status]
                                                , [COURSE DRAFT].[Start]
                                                , [COURSE DRAFT].[End]
                                                , [TRAINING DRAFT].[Result]
                                                , [TRAINING DRAFT].[Certificate No]
                                                from [COURSE DRAFT]
                                                
                                                inner join [TRAINING DRAFT] on [TRAINING DRAFT].[Course ID] = [COURSE DRAFT].[Course ID]
                                                inner join [STAFF] on [STAFF].[Staff ID] = [TRAINING DRAFT].[Staff ID]
                                                where [STAFF].[Staff ID] = '" + StaffIDTable.Rows[x][0].ToString() + "'";
                DataTable CourseOfThisStaffTable = GetData(GetCourseIDOfThisStaff).Tables[0];

                DataTable UncompletedCourseOfThisStaffTable = CourseOfThisStaffTable.Clone();


                for (int y = 0; y < CourseOfThisStaffTable.Rows.Count; y++)
                {
                    if (CourseOfThisStaffTable.Rows[y]["Status"].ToString() != ""
                        && CourseOfThisStaffTable.Rows[y]["Status"].ToString() != "Completed")
                    {
                        DataRow row = UncompletedCourseOfThisStaffTable.NewRow();
                        for (int column = 0; column < CourseOfThisStaffTable.Columns.Count; column++)
                        {
                            row[column] = CourseOfThisStaffTable.Rows[y][column];
                        }
                        UncompletedCourseOfThisStaffTable.Rows.Add(row);
                    }
                }

                for (int z = 0; z < UncompletedCourseOfThisStaffTable.Rows.Count - 1; z++)
                {
                    for (int m = z + 1; m < UncompletedCourseOfThisStaffTable.Rows.Count; m++)
                    {
                        if (Check2DatePeriods(DateTime.Parse(UncompletedCourseOfThisStaffTable.Rows[z]["Start"].ToString())
                            , DateTime.Parse(UncompletedCourseOfThisStaffTable.Rows[z]["End"].ToString())
                            , DateTime.Parse(UncompletedCourseOfThisStaffTable.Rows[m]["Start"].ToString())
                            , DateTime.Parse(UncompletedCourseOfThisStaffTable.Rows[m]["End"].ToString())) == false)
                        {
                            DataRow row1 = ConflictedTrainingTable.NewRow();
                            for (int column = 0; column < UncompletedCourseOfThisStaffTable.Columns.Count; column++)
                            {
                                row1[column] = UncompletedCourseOfThisStaffTable.Rows[z][column];
                            }
                            ConflictedTrainingTable.Rows.Add(row1);
                            DataRow row2 = ConflictedTrainingTable.NewRow();
                            for (int column = 0; column < UncompletedCourseOfThisStaffTable.Columns.Count; column++)
                            {
                                row2[column] = UncompletedCourseOfThisStaffTable.Rows[m][column];
                            }
                            ConflictedTrainingTable.Rows.Add(row2);
                            advancedDataGridView1.DataSource = ConflictedTrainingTable;
                            int t = 0;
                            foreach (DataGridViewRow rowx in advancedDataGridView1.Rows)
                            {
                                if ((rowx.Index % 2) == 0 && (t == 0))
                                {
                                    t = 0;
                                    rowx.DefaultCellStyle.BackColor = Color.Yellow;
                                }
                                else if ((rowx.Index % 2) == 1 && (t == 0))
                                {
                                    t = 1;
                                    rowx.DefaultCellStyle.BackColor = Color.Yellow;
                                }
                                else if ((rowx.Index % 2) == 0 && (t == 1))
                                {
                                    t = 1;
                                    rowx.DefaultCellStyle.BackColor = Color.Red;
                                }
                                else if ((rowx.Index % 2) == 1 && (t == 1))
                                {
                                    t = 0;
                                    rowx.DefaultCellStyle.BackColor = Color.Red;
                                }

                            }
                            Total++;
                        }
                    }
                }
            }
            BindingSource_EditTrainingForm.DataSource = advancedDataGridView1.DataSource;
            label1.Text = string.Format("Total rows: {0}", BindingSource_EditTrainingForm.List.Count);
            MessageBox.Show("Total: " + Total.ToString());
            return Total;
        }

        private void ShowConflictedTrainingScheduleButton_Click(object sender, EventArgs e)
        {
            ShowConflictedTraining();
        }

        private void CourseIDTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowAllTraineesOfTheCourseButton.PerformClick();
            }
        }

        private void StaffIDTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                ResultTextBox.Focus();
            }
            if (e.KeyCode == Keys.Enter)
            {
                InsertTrainingButton_Click(this, new EventArgs());
            }
        }

        private void ResultTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                CertificateTextBox.Focus();
            }
            if (e.KeyCode == Keys.Enter)
            {
                InsertTrainingButton_Click(this, new EventArgs());
            }
        }

        private void advancedDataGridView1_FilterStringChanged(object sender, EventArgs e)
        {
            BindingSource_EditTrainingForm.Filter = advancedDataGridView1.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource_EditTrainingForm.List.Count);

        }

        private void advancedDataGridView1_SortStringChanged(object sender, EventArgs e)
        {
            BindingSource_EditTrainingForm.Sort = advancedDataGridView1.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource_EditTrainingForm.List.Count);

        }

        private void EditTrainingForm_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            CourseIDTextBox.Text = "";
            StaffIDTextBox.Text = "";
            ResultTextBox.Text = "";
            CertificateTextBox.Text = "";
        }

        private void CertificateTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                InsertTrainingButton_Click(this, new EventArgs());
            }
        }
    }
}
