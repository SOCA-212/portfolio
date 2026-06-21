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
    public partial class EditQualificationForm : Form
    {
        public EditQualificationForm()
        {
            InitializeComponent();
        }

        BindingSource BindingSource_EditQualificationForm = new BindingSource();
        SqlConnection connection = new SqlConnection(ConnectionString.connectionstring);
        private string GetQualification_query = @"select * from [QUALIFICATION]";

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

        // Staff ID Text Box ********************************************************************
        private void StaffIDTextBox_Click(object sender, EventArgs e)
        {
        }

        private void StaffIDTextBox_Leave(object sender, EventArgs e)
        {
        }

        private void StaffIDTextBox_TextChanged(object sender, EventArgs e)
        {
            // = StaffIDTextBox.Text.ToUpper();
        }

        private void StaffIDTextBox_Enter(object sender, EventArgs e)
        {
            // = StaffIDTextBox.Text.ToUpper();
        }

        private void RecurrentTrainingRequiredTextBox_TextChanged(object sender, EventArgs e)
        {
            // = RecurrentTrainingRequiredComboBox.Text.ToUpper();
        }

        private void RecurrentTrainingRequiredTextBox_Enter(object sender, EventArgs e)
        {
            // = RecurrentTrainingRequiredComboBox.Text.ToUpper();
        }// Staff ID Text Box ********************************************************************
        private void ProofOfCompletionTextBox_Click(object sender, EventArgs e)
        {
        }

        private void ProofOfCompletionTextBox_Leave(object sender, EventArgs e)
        {
        }

        private void ProofOfCompletionTextBox_TextChanged(object sender, EventArgs e)
        {
            // = ProofOfCompletionTextBox.Text.ToUpper();
        }

        private void ProofOfCompletionTextBox_Enter(object sender, EventArgs e)
        {
            // = ProofOfCompletionTextBox.Text.ToUpper();
        }

        //Filter on AdvancedDataGridView Zuby ADGV ******************************        

        private void advancedDataGridView_EditQualificationForm_SortStringChanged(object sender, EventArgs e)
        {
            this.BindingSource_EditQualificationForm.Sort = this.advancedDataGridView_EditQualificationForm.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource_EditQualificationForm.List.Count);

        }

        private void advancedDataGridView_EditQualificationForm_FilterStringChanged(object sender, EventArgs e)
        {
            this.BindingSource_EditQualificationForm.Filter = this.advancedDataGridView_EditQualificationForm.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource_EditQualificationForm.List.Count);

        }

        private void ShowData(string s)
        {
            advancedDataGridView_EditQualificationForm.ClearFilter();
            BindingSource_EditQualificationForm.RemoveFilter();
            advancedDataGridView_EditQualificationForm.Columns.Clear();
            advancedDataGridView_EditQualificationForm.DataSource = GetData(s).Tables[0];
            BindingSource_EditQualificationForm.DataSource = advancedDataGridView_EditQualificationForm.DataSource;
            label1.Text = string.Format("Total rows: {0}", BindingSource_EditQualificationForm.List.Count);
        }

        private void EditQualificationForm_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            ShowData(GetQualification_query);
        }

        private void advancedDataGridView_EditQualificationForm_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (advancedDataGridView_EditQualificationForm.Rows.Count > 0)
            {
                int row = advancedDataGridView_EditQualificationForm.CurrentCell.RowIndex;

                StaffIDTextBox.Text = advancedDataGridView_EditQualificationForm.Rows[row].Cells["Staff ID"].Value.ToString();
                RecurrentTrainingRequiredComboBox.Text = advancedDataGridView_EditQualificationForm.Rows[row].Cells["Recurrent Training Required"].Value.ToString();
                LastTrain.Text = advancedDataGridView_EditQualificationForm.Rows[row].Cells["Last Train"].Value.ToString();
                DateOfExpiry.Text = advancedDataGridView_EditQualificationForm.Rows[row].Cells["Expiry"].Value.ToString();
                ProofOfCompletionTextBox.Text = advancedDataGridView_EditQualificationForm.Rows[row].Cells["Proof"].Value.ToString();
            }

        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(@"update [QUALIFICATION]
            set [Last Train] = @LastTrain, [Expiry] = @DateOfExpiry, [Proof] = @ProofOfCompletion
            where [Staff ID] = @StaffID and [Recurrent Training Required] = @RecurrentTrainingRequired", connection);
            connection.Open();

            cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
            cmd.Parameters.AddWithValue("@RecurrentTrainingRequired", RecurrentTrainingRequiredComboBox.Text);
            cmd.Parameters.AddWithValue("@LastTrain", LastTrain.Value);
            cmd.Parameters.AddWithValue("@DateOfExpiry", DateOfExpiry.Value);
            cmd.Parameters.AddWithValue("@ProofOfCompletion", ProofOfCompletionTextBox.Text);

            cmd.ExecuteNonQuery();

            connection.Close();
            MessageBox.Show("Update Successfully");
            string s = @"select * from [QUALIFICATION] where [Staff ID] = '" + StaffIDTextBox.Text + "';";
            ShowData(s);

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

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (StaffIDTextBox.Text != "" && RecurrentTrainingRequiredComboBox.Text != "")
            {
                string s0 = @"select * from [QUALIFICATION] where [Staff ID] = '" + StaffIDTextBox.Text + @"'
                    and [Recurrent Training Required] = '" + RecurrentTrainingRequiredComboBox.Text + @"'";
                if (GetData(s0).Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("This record has already existed !");
                }
                else
                {
                    if (CheckStaffID(StaffIDTextBox.Text) != "") 
                    {
                        SqlCommand cmd = new SqlCommand(@"insert into [QUALIFICATION] ([Staff ID], [Recurrent Training Required]
            , [Last Train], [Expiry], [Proof]) values(@StaffID, @RecurrentTrainingRequired
            , @LastTrain, @DateOfExpiry, @ProofOfCompletion)", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                        cmd.Parameters.AddWithValue("@RecurrentTrainingRequired", RecurrentTrainingRequiredComboBox.Text);
                        cmd.Parameters.AddWithValue("@LastTrain", LastTrain.Value);
                        cmd.Parameters.AddWithValue("@DateOfExpiry", DateOfExpiry.Value);
                        cmd.Parameters.AddWithValue("@ProofOfCompletion", ProofOfCompletionTextBox.Text);

                        cmd.ExecuteNonQuery();

                        connection.Close();
                        MessageBox.Show("Insert Successfully");
                        string s = @"select * from [QUALIFICATION] where [Staff ID] = '" + StaffIDTextBox.Text + "';";
                        ShowData(s);
                    }
                    else
                    {
                        MessageBox.Show("The Staff ID you filled does not exist!");
                    }
                    
                }
            }
            else
            {
                MessageBox.Show("Please detail all 'Staff ID' and 'Recurrent Training Required'!");
            }
            
        }

        private void ShowAllQualificationButton_Click(object sender, EventArgs e)
        {
            ShowData(GetQualification_query);
        }

        private void EditQualificationForm_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            StaffIDTextBox.Text = "";
            RecurrentTrainingRequiredComboBox.Text = "";
            ProofOfCompletionTextBox.Text = "";

        }

        private void RecurrentTrainingRequiredComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
