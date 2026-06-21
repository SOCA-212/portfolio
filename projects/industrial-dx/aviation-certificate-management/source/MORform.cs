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
    public partial class MORform : Form
    {
        public MORform()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection(AMOEM.ConnectionString.connectionstring);
        BindingSource BindingSource1 = new BindingSource();
        private string GetMOR_query = @"select * from [MOR] order by [MOR No] ASC";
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
        string CheckMORNumber(string s)
        {
            string s0 = @"select [MOR No] from [MOR] where [MOR No] = '" + s + "';";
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
            ADGVMOR.ClearFilter();
            BindingSource1.RemoveFilter();
            ADGVMOR.Columns.Clear();
            BindingSource1.DataSource = GetData(s).Tables[0];
            ADGVMOR.DataSource = BindingSource1;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (MORnumberTextBox.Text != "")
            {
                string s0 = @"select * from [MOR] where [MOR No] = '" + MORnumberTextBox.Text +
                    "' and [Occurrence description] = '" + OcDcrstextBox.Text + "' and [Date of report] = '" + Reportdate.Value.ToString("yyyy-MM-dd")
                    + "' and [Report by] = '" + ReportbytextBox.Text
                    + "' and [Cat] = '" + CATtextBox.Text + "'and [Deadline] ='" + Deadlineboxdate.Value.ToString("yyyy-MM-dd")
                    + "' and [Status] = '" + StatusBox.Text + "' and [Closed date] = '" + Closedate.Value.ToString("yyyy-MM-dd") + @"'";
                if (GetData(s0).Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("This record has already existed!");
                }
                else
                {

                    SqlCommand cmd = new SqlCommand(@"insert into [MOR] ([MOR No], [Date of report]
            , [Report by], [Cat], [Deadline], [Occurrence description]
            , [Status], [Closed date]) 
              values(@MORNo, @Dateofreport
            , @Reportby, @Cat,  @Deadline, @Occurrencedescription
            , @Status, @Closeddate)", connection);
                    connection.Open();

                    cmd.Parameters.AddWithValue("@MORNo", MORnumberTextBox.Text);
                    cmd.Parameters.AddWithValue("@Dateofreport", Reportdate.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@Reportby", ReportbytextBox.Text);
                    cmd.Parameters.AddWithValue("@Cat", CATtextBox.Text);
                    cmd.Parameters.AddWithValue("@Deadline", Deadlineboxdate.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@Occurrencedescription", OcDcrstextBox.Text);

                    cmd.Parameters.AddWithValue("@Status", StatusBox.Text);
                    cmd.Parameters.AddWithValue("@Closeddate", System.Data.SqlTypes.SqlDateTime.Null);


                    cmd.ExecuteNonQuery();

                    connection.Close();
                    MessageBox.Show("Insert Successfully");
                    string s = @"select * from [MOR] where [MOR No] = '" + MORnumberTextBox.Text + "';";
                    ShowData(s);


                }
            }
            else
            {
                MessageBox.Show("Please detail 'MOR Number'!");
            }
            this.ActiveControl = null;
        }

        private void ADGVMOR_FilterStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Filter = this.ADGVMOR.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void ADGVMOR_SortStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Sort = this.ADGVMOR.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(@"update [MOR]
            set [Status] = @Status,  [Closed date]=@Closeddate
            where 
                 [MOR No] = @MORNo and 
                 [Occurrence description] = @Occurrencedescription and 
                 [Date of report] = @Dateofreport and 
                 [Report by] = @Reportby and 

                 [Cat] = @Cat and
                 [Deadline] = @Deadline             ", connection);
            connection.Open();

            cmd.Parameters.AddWithValue("@MORNo", MORnumberTextBox.Text);
            cmd.Parameters.AddWithValue("@Dateofreport", Reportdate.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@Reportby", ReportbytextBox.Text);
            cmd.Parameters.AddWithValue("@Cat", CATtextBox.Text);
            cmd.Parameters.AddWithValue("@Deadline", Deadlineboxdate.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@Occurrencedescription", OcDcrstextBox.Text);

            cmd.Parameters.AddWithValue("@Status", StatusBox.Text);
            cmd.Parameters.AddWithValue("@Closeddate", Closedate.Value.ToString("yyyy-MM-dd"));
            cmd.ExecuteNonQuery();

            connection.Close();
            MessageBox.Show("Update Successfully");
            string s = @"select * from [MOR] where [MOR No] = '" + MORnumberTextBox.Text + "';";
            ShowData(s);
            this.ActiveControl = null;
        }
        private void MOR_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            MORnumberTextBox.Text = "";
            Reportdate.Text = "";
            ReportbytextBox.Text = "";
            CATtextBox.Text = "";

            Deadlineboxdate.Text = "";
            OcDcrstextBox.Text = "";

            StatusBox.Text = "";
            Closedate.Text = "";
        }

        private void ShowAllDataButton_Click(object sender, EventArgs e)
        {
            ShowData(GetMOR_query);
        }

        private void ADGVMOR_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < ADGVMOR.Rows.Count)
            {
                DataGridViewRow row = ADGVMOR.Rows[e.RowIndex];

                MORnumberTextBox.Text = row.Cells["MOR No"].Value?.ToString();
                Reportdate.Value = Convert.ToDateTime(row.Cells["Date of report"].Value);
                ReportbytextBox.Text = row.Cells["Report by"].Value?.ToString();
                CATtextBox.Text = row.Cells["Cat"].Value?.ToString();
                Deadlineboxdate.Value = Convert.ToDateTime(row.Cells["Deadline"].Value);
                OcDcrstextBox.Text = row.Cells["Occurrence description"].Value?.ToString();
                StatusBox.Text = row.Cells["Status"].Value?.ToString();

                if (row.Cells["Closed date"].Value != DBNull.Value)
                {
                    Closedate.Value = Convert.ToDateTime(row.Cells["Closed date"].Value);
                    Closedate.CustomFormat = "yyyy-MM-dd";
                }
                else
                {
                    Closedate.CustomFormat = " ";
                }
            }
        }

        private void MORform_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            // Gán sự kiện filter & sort
            ADGVMOR.FilterStringChanged += ADGVMOR_FilterStringChanged;
            ADGVMOR.SortStringChanged += ADGVMOR_SortStringChanged;
            ShowData(GetMOR_query);
            this.ADGVMOR.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVMOR_CellContentClick);
        }
    }
}
