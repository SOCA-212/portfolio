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
    public partial class EditLicenceForm : Form
    {
        public EditLicenceForm()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection(ConnectionString.connectionstring);
        BindingSource BindingSource1 = new BindingSource();
        private string GetLicence_query = @"select * from [LICENCE] order by [Staff ID] ASC";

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
            SqlCommand cmd = new SqlCommand(@"update [LICENCE]
            set [Remark] = @Remark
            where [Staff ID] = @StaffID and [Licence No] = @LicenceNo
            and [Issue] = @Issue and [Aircraft/Engine Type] = @AircraftEngineType
            and [Cat] = @Cat and [Expiry] = @DateOfExpiry", connection);
            connection.Open();

            cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
            cmd.Parameters.AddWithValue("@LicenceNo", LicenceNoTextBox.Text);
            cmd.Parameters.AddWithValue("@AircraftEngineType", AircraftEngineTypeTextBox.Text);
            cmd.Parameters.AddWithValue("@Cat", CatTextBox.Text);
            cmd.Parameters.AddWithValue("@Issue", IssueTextBox.Text);
            cmd.Parameters.AddWithValue("@DateOfExpiry", DateOfExpiry.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@Remark", RemarkTextBox.Text);

            cmd.ExecuteNonQuery();

            connection.Close();
            MessageBox.Show("Update Successfully");
            string s = @"select * from [LICENCE] where [Staff ID] = '" + StaffIDTextBox.Text + "';";
            ShowData(s);
            this.ActiveControl = null;
        }

        private void ShowAllLicencesButton_Click(object sender, EventArgs e)
        {
            ShowData(GetLicence_query);
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {

            if (StaffIDTextBox.Text != "")
            {
                string s0 = @"select * from [LICENCE] where [Staff ID] = '" + StaffIDTextBox.Text +
                    "' and [Licence No] = '" + LicenceNoTextBox.Text + "' and [Aircraft/Engine Type] = '" + AircraftEngineTypeTextBox.Text
                    + "' and [Cat] = '" + CatTextBox.Text + "' and [Expiry] = '" + DateOfExpiry.Value.ToString("yyyy-MM-dd")
                    + "' and [Remark] = '" + RemarkTextBox.Text + @"'";
                if (GetData(s0).Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("This record has already existed!");
                }
                else
                {
                    if (CheckStaffID(StaffIDTextBox.Text) != "")
                    {
                        SqlCommand cmd = new SqlCommand(@"insert into [LICENCE] ([Staff ID], [Licence No]
            , [Aircraft/Engine Type], [Cat], [Issue], [Expiry], [Remark]) values(@StaffID, @LicenceNo
            , @AircraftEngineType, @Cat, @Issue, @DateOfExpiry, @Remark)", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                        cmd.Parameters.AddWithValue("@LicenceNo", LicenceNoTextBox.Text);
                        cmd.Parameters.AddWithValue("@AircraftEngineType", AircraftEngineTypeTextBox.Text);
                        cmd.Parameters.AddWithValue("@cat", CatTextBox.Text);
                        cmd.Parameters.AddWithValue("@Issue", IssueTextBox.Text);
                        cmd.Parameters.AddWithValue("@DateOfExpiry", DateOfExpiry.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@Remark", RemarkTextBox.Text);


                        cmd.ExecuteNonQuery();

                        connection.Close();
                        MessageBox.Show("Insert Successfully");
                        string s = @"select * from [LICENCE] where [Staff ID] = '" + StaffIDTextBox.Text + "';";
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
                MessageBox.Show("Please detail 'Staff ID'!");
            }
            this.ActiveControl = null;

        }

        private void EditLicenceForm_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            ShowData(GetLicence_query);
        }

        private void advancedDataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (advancedDataGridView1.Rows.Count > 0)
            {
                int row = advancedDataGridView1.CurrentCell.RowIndex;

                StaffIDTextBox.Text = advancedDataGridView1.Rows[row].Cells["Staff ID"].Value.ToString();
                LicenceNoTextBox.Text = advancedDataGridView1.Rows[row].Cells["Licence No"].Value.ToString();
                AircraftEngineTypeTextBox.Text = advancedDataGridView1.Rows[row].Cells["Aircraft/Engine Type"].Value.ToString();
                CatTextBox.Text = advancedDataGridView1.Rows[row].Cells["Cat"].Value.ToString();
                IssueTextBox.Text = advancedDataGridView1.Rows[row].Cells["Issue"].Value.ToString();

                DateOfExpiry.Text = advancedDataGridView1.Rows[row].Cells["Expiry"].Value.ToString();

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

        private void EditLicenceForm_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            StaffIDTextBox.Text = "";
            LicenceNoTextBox.Text = "";
            AircraftEngineTypeTextBox.Text = "";
            CatTextBox.Text = "";
            IssueTextBox.Text = "";
            RemarkTextBox.Text = "";
        }
    }
}
