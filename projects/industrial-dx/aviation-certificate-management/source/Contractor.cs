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

namespace AMOEMSUN
{
    public partial class Contractor : Form
    {
        public Contractor()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection(AMOEM.ConnectionString.connectionstring);
             BindingSource BindingSource1 = new BindingSource();
        private string GetContractor_query = @"select * from [Contractor] order by [ApprovalNumber] ASC";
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

        string CheckApprovalNumber(string s)
        {
            string s0 = @"select [ApprovalNumber] from [Contractor] where [ApprovalNumber] = '" + s + "';";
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
            advancedDataGridView_EditAuthorizationForm.ClearFilter();
            BindingSource1.RemoveFilter();
            advancedDataGridView_EditAuthorizationForm.Columns.Clear();
            BindingSource1.DataSource = GetData(s).Tables[0];
            advancedDataGridView_EditAuthorizationForm.DataSource = BindingSource1;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }
        private void OrdLabel_Click(object sender, EventArgs e)
        {

        }

        private void OrgTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (AppNotextBox.Text != "")
            {
                string s0 = @"select * from [Contractor] where [ApprovalNumber] = '" + AppNotextBox.Text +
                    "' and [Organisation] = '" + OrgTextBox.Text + "' and [Address] = '" + AddTextBox.Text
                    + "' and [Type] = '" + TypeComboBox.Text + "' and [ScopeOfApproval] = '" + scopetextBox.Text
                    + "' and [Contact] = '" + ContacttextBox.Text + "'and [IssueDate] ='" + Issdate.Value.ToString("yyyy-MM-dd") 
                    + "'and [ExpiryDate] ='" + ExpDate.Value.ToString("yyyy-MM-dd") + "' and [Status] = '" + Status.Text 
                    + "' and [ReasonOfInvalid] = '" + ReasonOfStatusChangedToInvalidTextBox.Text + @"'";
                if (GetData(s0).Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("This record has already existed!");
                }
                else
                {
                   
                        SqlCommand cmd = new SqlCommand(@"insert into [Contractor] ([ApprovalNumber], [Organisation]
            , [Address], [Type], [ScopeOfApproval], [Contact], [IssueDate], [ExpiryDate], [Status], [ReasonOfInvalid]) values(@ApprovalNumber, @Organisation
            , @Address, @Type, @ScopeOfApproval, @Contact, @IssueDate, @ExpiryDate, @Status, @ReasonOfInvalid)", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@ApprovalNumber", AppNotextBox.Text);
                        cmd.Parameters.AddWithValue("@Organisation", OrgTextBox.Text);
                        cmd.Parameters.AddWithValue("@Address", AddTextBox.Text);
                        cmd.Parameters.AddWithValue("@Type", TypeComboBox.Text);
                        cmd.Parameters.AddWithValue("@ScopeOfApproval", scopetextBox.Text);
                        cmd.Parameters.AddWithValue("@Contact", ContacttextBox.Text);
                        cmd.Parameters.AddWithValue("@IssueDate", Issdate.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@ExpiryDate", ExpDate.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@Status", Status.Text);
                        cmd.Parameters.AddWithValue("@ReasonOfInvalid", ReasonOfStatusChangedToInvalidTextBox.Text);


                        cmd.ExecuteNonQuery();

                        connection.Close();
                        MessageBox.Show("Insert Successfully");
                        string s = @"select * from [Contractor] where [ApprovalNumber] = '" + AppNotextBox.Text + "';";
                        ShowData(s);
                    

                }
            }
            else
            {
                MessageBox.Show("Please detail 'ApprovalNumber'!");
            }
            this.ActiveControl = null;
        }

        private void advancedDataGridView_EditAuthorizationForm_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (advancedDataGridView_EditAuthorizationForm.Rows.Count > 0)
            {
                int row = advancedDataGridView_EditAuthorizationForm.CurrentCell.RowIndex;

                OrgTextBox.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Organisation"].Value.ToString();
                AddTextBox.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Address"].Value.ToString();
                AppNotextBox.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["ApprovalNumber"].Value.ToString();
                TypeComboBox.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Type"].Value.ToString();
                scopetextBox.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["ScopeOfApproval"].Value.ToString();

                ContacttextBox.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Contact"].Value.ToString();

                Issdate.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["IssueDate"].Value.ToString();
                ExpDate.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["ExpiryDate"].Value.ToString();
                Status.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Status"].Value.ToString();
                ReasonOfStatusChangedToInvalidTextBox.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["ReasonOfInvalid"].Value.ToString();
            }
        }

        private void advancedDataGridView_EditAuthorizationForm_FilterStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Filter = this.advancedDataGridView_EditAuthorizationForm.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void advancedDataGridView_EditAuthorizationForm_SortStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Sort = this.advancedDataGridView_EditAuthorizationForm.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }
        private void Contractor_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            // Gắn sự kiện filter và sort
            advancedDataGridView_EditAuthorizationForm.FilterStringChanged += advancedDataGridView_EditAuthorizationForm_FilterStringChanged;
            advancedDataGridView_EditAuthorizationForm.SortStringChanged += advancedDataGridView_EditAuthorizationForm_SortStringChanged;
            ShowData(GetContractor_query);
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(@"update [Contractor]
            set [Status] = @Status, [ReasonOfInvalid]=@ReasonOfInvalid , [Organisation] = @Organisation, [Address] = @Address, [Type] = @Type, [ScopeOfApproval] = @ScopeOfApproval, [Contact] = @Contact, [IssueDate] = @IssueDate, [ExpiryDate] = @ExpiryDate
            where 
                 [ApprovalNumber] = @ApprovalNumber  ", connection);
            connection.Open();

            cmd.Parameters.AddWithValue("@ApprovalNumber", AppNotextBox.Text);
            cmd.Parameters.AddWithValue("@Organisation", OrgTextBox.Text);
            cmd.Parameters.AddWithValue("@Address", AddTextBox.Text);
            cmd.Parameters.AddWithValue("@Type", TypeComboBox.Text);
            cmd.Parameters.AddWithValue("@ScopeOfApproval", scopetextBox.Text);
            cmd.Parameters.AddWithValue("@Contact", ContacttextBox.Text);
            cmd.Parameters.AddWithValue("@IssueDate", Issdate.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@ExpiryDate", ExpDate.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@Status", Status.Text);
            cmd.Parameters.AddWithValue("@ReasonOfInvalid", ReasonOfStatusChangedToInvalidTextBox.Text);
            cmd.ExecuteNonQuery();

            connection.Close();
            MessageBox.Show("Update Successfully");
            string s = @"select * from [Contractor] where [ApprovalNumber] = '" + AppNotextBox.Text + "';";
            ShowData(s);
            this.ActiveControl = null;
        }

        private void ShowAllDataButton_Click(object sender, EventArgs e)
        {
            ShowData(GetContractor_query);
        }

        private void Contractor_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            OrgTextBox.Text = "";
            AddTextBox.Text = "";
            AppNotextBox.Text = "";
            TypeComboBox.Text = "";
            scopetextBox.Text = "";
            ContacttextBox.Text = "";
            Issdate.Text = "";
            ExpDate.Text = "";
            Status.Text = "";
            ReasonOfStatusChangedToInvalidTextBox.Text = "";
        }
    }
}
