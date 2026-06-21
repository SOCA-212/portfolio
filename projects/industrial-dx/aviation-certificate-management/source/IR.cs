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
    public partial class IRform : Form
    {
        public IRform()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection(AMOEM.ConnectionString.connectionstring);
        BindingSource BindingSource1 = new BindingSource();
        private string GetIR_query = @"select * from [IR] order by [IR No] ASC";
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
        string CheckIRNumber(string s)
        {
            string s0 = @"select [IR No] from [IR] where [IR No] = '" + s + "';";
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
            ADGVIR.ClearFilter();
            BindingSource1.RemoveFilter();
            ADGVIR.Columns.Clear();
            BindingSource1.DataSource = GetData(s).Tables[0];
            ADGVIR.DataSource = BindingSource1;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (IRnumberTextBox.Text != "")
            {
                string s0 = @"select * from [IR] where [IR No] = '" + IRnumberTextBox.Text +
                    "' and [Date of report] = '" + Reportdate.Value.ToString("yyyy-MM-dd") + "' and [Source] = '" + SourcetextBox.Text
                    + "' and [Subject] = '" + SubjecttextBox.Text
                    + "' and [NC Cause] = '" + NCcauseBox.Text + "'and [Classification] ='" + Classificationbox.Text
                    + "' and [Status] = '" + StatusBox.Text + "' and [Closed date] = '" + Closedate.Value.ToString("yyyy-MM-dd") + @"'";
                if (GetData(s0).Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("This record has already existed!");
                }
                else
                {

                    SqlCommand cmd = new SqlCommand(@"insert into [IR] ([IR No], [Date of report]
            , [Source], [Subject], [NC Cause], [Classification]
            , [Status], [Closed date]) 
              values(@IRNo, @Dateofreport
            , @Source, @Subject,  @NCCause, @Classification
            , @Status, @Closeddate)", connection);
                    connection.Open();

                    cmd.Parameters.AddWithValue("@IRNo", IRnumberTextBox.Text);
                    cmd.Parameters.AddWithValue("@Dateofreport", Reportdate.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@Source", SourcetextBox.Text);
                    cmd.Parameters.AddWithValue("@Subject", SubjecttextBox.Text);
                    cmd.Parameters.AddWithValue("@NCCause", NCcauseBox.Text);
                    cmd.Parameters.AddWithValue("@Classification", Classificationbox.Text);

                    cmd.Parameters.AddWithValue("@Status", StatusBox.Text);
                    cmd.Parameters.AddWithValue("@Closeddate", System.Data.SqlTypes.SqlDateTime.Null);


                    cmd.ExecuteNonQuery();

                    connection.Close();
                    MessageBox.Show("Insert Successfully");
                    string s = @"select * from [IR] where [IR No] = '" + IRnumberTextBox.Text + "';";
                    ShowData(s);


                }
            }
            else
            {
                MessageBox.Show("Please detail 'IR Number'!");
            }
            this.ActiveControl = null;
        }

        private void ADGVIR_FilterStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Filter = this.ADGVIR.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void ADGVIR_SortStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Sort = this.ADGVIR.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

 



        private void UpdateButton_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(@"update [IR]
            set [Status] = @Status,  [Closed date]=@Closeddate
            where 
                 [IR No] = @IRNo and 
                 [Date of report] = @Dateofreport and 
                 [Source] = @Source and 
                 [Subject] = @Subject and 

                 [NC Cause] = @NCCause and
                 [Classification] = @Classification             ", connection);
            connection.Open();

            cmd.Parameters.AddWithValue("@IRNo", IRnumberTextBox.Text);
            cmd.Parameters.AddWithValue("@Dateofreport", Reportdate.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@Source", SourcetextBox.Text);
            cmd.Parameters.AddWithValue("@Subject", SubjecttextBox.Text);

            cmd.Parameters.AddWithValue("@NCCause", NCcauseBox.Text);
            cmd.Parameters.AddWithValue("@Classification", Classificationbox.Text);

            cmd.Parameters.AddWithValue("@Status", StatusBox.Text);
            cmd.Parameters.AddWithValue("@Closeddate", Closedate.Value.ToString("yyyy-MM-dd"));
            cmd.ExecuteNonQuery();

            connection.Close();
            MessageBox.Show("Update Successfully");
            string s = @"select * from [IR] where [IR No] = '" + IRnumberTextBox.Text + "';";
            ShowData(s);
            this.ActiveControl = null;
        }



        private void IR_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            IRnumberTextBox.Text = "";
            Reportdate.Text = "";
            SourcetextBox.Text = "";
            SubjecttextBox.Text = "";

            NCcauseBox.Text = "";
            Classificationbox.Text = "";

            StatusBox.Text = "";
            Closedate.Text = "";
        }

        private void ShowAllDataButton_Click_1(object sender, EventArgs e)
        {
            ShowData(GetIR_query);
        }

        private void ADGVIR_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < ADGVIR.Rows.Count)
            {
                DataGridViewRow row = ADGVIR.Rows[e.RowIndex];

                IRnumberTextBox.Text = row.Cells["IR No"].Value?.ToString();
                Reportdate.Value = Convert.ToDateTime(row.Cells["Date of report"].Value);
                SourcetextBox.Text = row.Cells["Source"].Value?.ToString();
                SubjecttextBox.Text = row.Cells["Subject"].Value?.ToString();
                NCcauseBox.Text = row.Cells["NC Cause"].Value?.ToString();
                Classificationbox.Text = row.Cells["Classification"].Value?.ToString();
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

        private void IRform_Load_1(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            // Gán sự kiện filter & sort
            ADGVIR.FilterStringChanged += ADGVIR_FilterStringChanged;
            ADGVIR.SortStringChanged += ADGVIR_SortStringChanged;
            ShowData(GetIR_query);
            this.ADGVIR.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVIR_CellContentClick_1);
        }
    }
}


