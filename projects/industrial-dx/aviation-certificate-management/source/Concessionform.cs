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
    public partial class Concessionform : Form
    {
        public Concessionform()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection(AMOEM.ConnectionString.connectionstring);
        BindingSource BindingSource1 = new BindingSource();
        private string GetConcession_query = @"select * from [CONCESSION] order by [Concession No] ASC";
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
            string s0 = @"select [Concession No] from [CONCESSION] where [Concession No] = '" + s + "';";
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
            ADGVCS.ClearFilter();
            BindingSource1.RemoveFilter();
            ADGVCS.Columns.Clear();
            BindingSource1.DataSource = GetData(s).Tables[0];
            ADGVCS.DataSource = BindingSource1;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (CSnumberTextBox.Text != "")
            {
                string s0 = @"select * from [CONCESSION] where [Concession No] = '" + CSnumberTextBox.Text +
                    "' and [Detail] = '" + DetailtextBox.Text + "' and [Request date] = '" + Requestdate.Value.ToString("yyyy-MM-dd")
                    + "' and [Requested by] = '" + RequestbytextBox.Text
                    + "' and [Approved by] = '" + AprrovedbytextBox.Text + "'and [Expired date] ='" + Expireddate.Value.ToString("yyyy-MM-dd")
                    + "' and [Status] = '" + StatusBox.Text + "' and [Closed date] = '" + Closedate.Value.ToString("yyyy-MM-dd") + @"'";
                if (GetData(s0).Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("This record has already existed!");
                }
                else
                {

                    SqlCommand cmd = new SqlCommand(@"insert into [CONCESSION] ([Concession No], [Detail]
            , [Requested by], [Approved by], [Request date], [Expired date]
            , [Status], [Closed date]) 
              values(@ConcessionNo, @Detail
            , @Requestedby, @Approvedby,  @Requestdate, @Expireddate
            , @Status, @Closeddate)", connection);
                    connection.Open();

                    cmd.Parameters.AddWithValue("@ConcessionNo", CSnumberTextBox.Text);
                    cmd.Parameters.AddWithValue("@Detail", DetailtextBox.Text);
                    cmd.Parameters.AddWithValue("@Requestedby", RequestbytextBox.Text);
                    cmd.Parameters.AddWithValue("@Approvedby", AprrovedbytextBox.Text);
                    cmd.Parameters.AddWithValue("@Requestdate", Requestdate.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@Expireddate", Expireddate.Value.ToString("yyyy-MM-dd"));

                    cmd.Parameters.AddWithValue("@Status", StatusBox.Text);
                    cmd.Parameters.AddWithValue("@Closeddate", System.Data.SqlTypes.SqlDateTime.Null);


                    cmd.ExecuteNonQuery();

                    connection.Close();
                    MessageBox.Show("Insert Successfully");
                    string s = @"select * from [CONCESSION] where [Concession No] = '" + CSnumberTextBox.Text + "';";
                    ShowData(s);


                }
            }
            else
            {
                MessageBox.Show("Please detail 'Concession Number'!");
            }
            this.ActiveControl = null;
        }

        private void ADGVCS_FilterStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Filter = this.ADGVCS.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void ADGVCS_SortStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Sort = this.ADGVCS.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(@"update [CONCESSION]
            set [Status] = @Status,  [Closed date]=@Closeddate
            where 
                 [Concession No] = @ConcessionNo and 
                 [Detail] = @Detail and 
                 [Requested by] = @Requestedby and 
                 [Approved by] = @Approvedby and 

                 [Request date] = @Requestdate and
                 [Expired date] = @Expireddate             ", connection);
            connection.Open();

            cmd.Parameters.AddWithValue("@ConcessionNo", CSnumberTextBox.Text);
            cmd.Parameters.AddWithValue("@Detail", DetailtextBox.Text);
            cmd.Parameters.AddWithValue("@Requestedby", RequestbytextBox.Text);
            cmd.Parameters.AddWithValue("@Approvedby", AprrovedbytextBox.Text);
            cmd.Parameters.AddWithValue("@Requestdate", Requestdate.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@Expireddate", Expireddate.Value.ToString("yyyy-MM-dd"));

            cmd.Parameters.AddWithValue("@Status", StatusBox.Text);
            cmd.Parameters.AddWithValue("@Closeddate", Closedate.Value.ToString("yyyy-MM-dd"));
            cmd.ExecuteNonQuery();

            connection.Close();
            MessageBox.Show("Update Successfully");
            string s = @"select * from [CONCESSION] where [Concession No] = '" + CSnumberTextBox.Text + "';";
            ShowData(s);
            this.ActiveControl = null;
        }

        private void Concessionform_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            CSnumberTextBox.Text = "";
            DetailtextBox.Text = "";
            RequestbytextBox.Text = "";
            AprrovedbytextBox.Text = "";

            Requestdate.Text = "";
            Expireddate.Text = "";

            StatusBox.Text = "";
            Closedate.Text = "";
        }

        private void ShowAllDataButton_Click(object sender, EventArgs e)
        {
            ShowData(GetConcession_query);
        }

        private void ADGVCS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < ADGVCS.Rows.Count)
            {
                DataGridViewRow row = ADGVCS.Rows[e.RowIndex];

                CSnumberTextBox.Text = row.Cells["Concession No"].Value?.ToString();
                DetailtextBox.Text = row.Cells["Detail"].Value?.ToString();
                RequestbytextBox.Text = row.Cells["Requested by"].Value?.ToString();
                AprrovedbytextBox.Text = row.Cells["Approved by"].Value?.ToString();
                Requestdate.Value = Convert.ToDateTime(row.Cells["Request date"].Value);
                Expireddate.Value = Convert.ToDateTime(row.Cells["Expired date"].Value);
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

        private void Concessionform_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            // Gán sự kiện filter & sort
            ADGVCS.FilterStringChanged += ADGVCS_FilterStringChanged;
            ADGVCS.SortStringChanged += ADGVCS_SortStringChanged;
            ShowData(GetConcession_query);
            this.ADGVCS.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVCS_CellContentClick);
        }
    }
}
