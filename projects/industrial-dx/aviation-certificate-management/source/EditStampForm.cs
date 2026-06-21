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
    public partial class EditStampForm : Form
    {
        public EditStampForm()
        {
            InitializeComponent();
        }
        Boolean DateOfIssueMark = false;
        Boolean DateOfReturnMark = false;
        SqlConnection connection = new SqlConnection(ConnectionString.connectionstring);
        BindingSource BindingSource1 = new BindingSource();
        private string GetStamp_query = @"select * from [STAMP]";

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

        // Staff ID Check (returns "Staff ID" if TRUE) ******************************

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

        string CheckAuthorizationNo(string s)
        {
            string s0 = @"select [Auth No] from [STAMP] where [Auth No] = '" + s + "';";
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
            BindingSource1.RemoveFilter();
            advancedDataGridView1.Columns.Clear();
            advancedDataGridView1.DataSource = GetData(s).Tables[0];
            BindingSource1.DataSource = advancedDataGridView1.DataSource;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (StaffIDTextBox.Text != "" && AuthorizationNoTextBox.Text != "")
            {
                String s0 = @"select * from [STAMP] where [Staff ID] = '" + StaffIDTextBox.Text + "' and [Auth No] = '" + AuthorizationNoTextBox.Text + "'";

                if (GetData(s0).Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("The record you provide does not exist!\nPlease check both Staff ID and Auth No.");
                }
                else
                {
                    SqlCommand cmd = new SqlCommand(@"update [STAMP]
                    set [Status] = @StampStatus, [Issue] = @DateOfIssue, [Return] = @DateOfReturn, 
                    [Remark] = @Remark
                    where [Staff ID] = @StaffID and [Auth No] = @AuthorizationNo", connection);
                    connection.Open();

                    cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                    cmd.Parameters.AddWithValue("@AuthorizationNo", AuthorizationNoTextBox.Text);
                    cmd.Parameters.AddWithValue("@StampStatus", StampStatusTextBox.Text);
                    if (DateOfIssueMark == true)
                    {
                        cmd.Parameters.AddWithValue("@DateOfIssue", DateOfIssue.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@DateOfIssue", System.Data.SqlTypes.SqlDateTime.Null);
                    }
                    if (DateOfReturnMark == true)
                    {
                        cmd.Parameters.AddWithValue("@DateOfReturn", DateOfReturn.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@DateOfReturn", System.Data.SqlTypes.SqlDateTime.Null);
                    }
                    cmd.Parameters.AddWithValue("@Remark", RemarkTextBox.Text);

                    cmd.ExecuteNonQuery();

                    connection.Close();
                    MessageBox.Show("Update Successfully");
                    string s = @"select * from [STAMP] where [Staff ID] = '" + StaffIDTextBox.Text + "';";
                    ShowData(s);
                }
            }
            else
            {
                MessageBox.Show("Please detail all 'Staff ID' and 'Authorization No'!");
            }

        }

        private void ShowAllStampsButton_Click(object sender, EventArgs e)
        {
            ShowData(GetStamp_query);
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {

            if (StaffIDTextBox.Text != "" && AuthorizationNoTextBox.Text != "")
            {
                String s0 = "";
                if (DateOfIssueMark == true && DateOfReturnMark == true)
                {
                    s0 = @"select * from [STAMP] where [Staff ID] = '" + StaffIDTextBox.Text +
                    "' and [Auth No] = '" + AuthorizationNoTextBox.Text + "' and [Status] = '" + StampStatusTextBox.Text
                    + "' and [Issue] = '" + DateOfIssue.Value + "' and [Return] = '" + DateOfReturn.Value
                    + "' and [Remark] = '" + RemarkTextBox.Text + @"'";
                }
                else if (DateOfIssueMark == true && DateOfReturnMark == false)
                {
                    s0 = @"select * from [STAMP] where [Staff ID] = '" + StaffIDTextBox.Text +
                    "' and [Auth No] = '" + AuthorizationNoTextBox.Text + "' and [Status] = '" + StampStatusTextBox.Text
                    + "' and [Issue] = '" + DateOfIssue.Value + "' and [Return] is null and [Remark] = '" + RemarkTextBox.Text + @"'";
                }
                else if (DateOfIssueMark == false && DateOfReturnMark == true)
                {
                    s0 = @"select * from [STAMP] where [Staff ID] = '" + StaffIDTextBox.Text +
                    "' and [Auth No] = '" + AuthorizationNoTextBox.Text + "' and [Status] = '" + StampStatusTextBox.Text
                    + "' and [Issue] is null and [Return] = '" + DateOfReturn.Value
                    + "' and [Remark] = '" + RemarkTextBox.Text + @"'";
                }
                if (DateOfIssueMark == false && DateOfReturnMark == false)
                {
                    s0 = @"select * from [STAMP] where [Staff ID] = '" + StaffIDTextBox.Text +
                    "' and [Auth No] = '" + AuthorizationNoTextBox.Text + "' and [Status] = '" + StampStatusTextBox.Text
                    + "' and [Issue] is null and [Return] is null and [Remark] = '" + RemarkTextBox.Text + @"'";
                }

                if (GetData(s0).Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("This record has already existed!");
                }
                else
                {
                    if (CheckStaffID(StaffIDTextBox.Text) != "" && CheckAuthorizationNo(AuthorizationNoTextBox.Text) == "")
                    {
                        SqlCommand cmd = new SqlCommand(@"insert into [STAMP] ([Staff ID], [Auth No]
            , [Status], [Issue], [Return], [Remark]) values(@StaffID, @AuthorizationNo, @StampStatus
            , @DateOfIssue, @DateOfReturn, @Remark)", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                        cmd.Parameters.AddWithValue("@AuthorizationNo", AuthorizationNoTextBox.Text);
                        cmd.Parameters.AddWithValue("@StampStatus", StampStatusTextBox.Text);
                        if (DateOfIssueMark == true)
                        {
                            cmd.Parameters.AddWithValue("@DateOfIssue", DateOfIssue.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@DateOfIssue", System.Data.SqlTypes.SqlDateTime.Null);
                        }
                        if (DateOfReturnMark == true)
                        {
                            cmd.Parameters.AddWithValue("@DateOfReturn", DateOfReturn.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@DateOfReturn", System.Data.SqlTypes.SqlDateTime.Null);
                        }
                        cmd.Parameters.AddWithValue("@Remark", RemarkTextBox.Text);


                        cmd.ExecuteNonQuery();

                        connection.Close();
                        MessageBox.Show("Insert Successfully");
                        string s = @"select * from [STAMP] where [Staff ID] = '" + StaffIDTextBox.Text + "';";
                        ShowData(s);
                    }
                    else if(CheckStaffID(StaffIDTextBox.Text) == "")
                    {
                        MessageBox.Show("The Staff ID you filled does not exist!");
                    }
                    else if (CheckAuthorizationNo(AuthorizationNoTextBox.Text) != "")
                    {
                        MessageBox.Show("The Stamp has already existed!");
                    }

                }
            }
            else
            {
                MessageBox.Show("Please detail both 'Staff ID' and 'Authorization No'!");
            }

        }

        private void EditStampForm_Load(object sender, EventArgs e)
        {
            //DateOfIssue.Format = DateTimePickerFormat.Custom;
            //DateOfReturn.Format = DateTimePickerFormat.Custom;
            DateOfIssue.CustomFormat = " ";
            DateOfReturn.CustomFormat = " ";
            DateOfIssueMark = false;
            DateOfReturnMark = false;
            this.ActiveControl = null;

            ShowData(GetStamp_query);
        }

        private void advancedDataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (advancedDataGridView1.Rows.Count > 0)
            {
                int row = advancedDataGridView1.CurrentCell.RowIndex;

                StaffIDTextBox.Text = advancedDataGridView1.Rows[row].Cells["Staff ID"].Value.ToString();
                AuthorizationNoTextBox.Text = advancedDataGridView1.Rows[row].Cells["Auth No"].Value.ToString();
                StampStatusTextBox.Text = advancedDataGridView1.Rows[row].Cells["Status"].Value.ToString();
                if (advancedDataGridView1.Rows[row].Cells["Issue"].Value.ToString() != "")
                {
                    DateOfIssue.Text = advancedDataGridView1.Rows[row].Cells["Issue"].Value.ToString();
                    DateOfIssueMark = true;
                }
                else
                {
                    DateOfIssue.CustomFormat = " ";
                    DateOfIssueMark = false;
                }
                if (advancedDataGridView1.Rows[row].Cells["Return"].Value.ToString() != "")
                {
                    DateOfReturn.Text = advancedDataGridView1.Rows[row].Cells["Return"].Value.ToString();
                    DateOfReturnMark = true;
                }
                else
                {
                    DateOfReturn.CustomFormat = " ";
                    DateOfReturnMark = false;
                }

                RemarkTextBox.Text = advancedDataGridView1.Rows[row].Cells["Remark"].Value.ToString();
            }

        }

        private void advancedDataGridView1_FilterStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Filter = this.advancedDataGridView1.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);

        }

        private void advancedDataGridView1_SortStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Sort = this.advancedDataGridView1.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);

        }

        private void EditStampForm_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            StaffIDTextBox.Text = "";
            AuthorizationNoTextBox.Text = "";
            StampStatusTextBox.Text = "";
            RemarkTextBox.Text = "";
            //DateOfIssue.Format = DateTimePickerFormat.Custom;
            //DateOfReturn.Format = DateTimePickerFormat.Custom;
            DateOfIssue.CustomFormat = " ";
            DateOfReturn.CustomFormat = " ";
            DateOfIssueMark = false;
            DateOfReturnMark = false;
        }

        private void DateOfIssue_ValueChanged(object sender, EventArgs e)
        {
            //DateOfIssue.Format = DateTimePickerFormat.Custom;
            DateOfIssue.CustomFormat = "dd-MMM-yy";
            DateOfIssueMark = true;
        }

        private void DateOfReturn_ValueChanged(object sender, EventArgs e)
        {
            //DateOfReturn.Format = DateTimePickerFormat.Custom;
            DateOfReturn.CustomFormat = "dd-MMM-yy";
            DateOfReturnMark = true;
        }

        private void StaffIDTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
