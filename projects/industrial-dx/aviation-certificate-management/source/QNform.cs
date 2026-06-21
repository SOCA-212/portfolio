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
    public partial class QNform : Form
    {
        public QNform()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection(AMOEM.ConnectionString.connectionstring);
        BindingSource BindingSource1 = new BindingSource();
        private string GetQN_query = @"select * from [QN] order by [QN No] ASC";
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
        string CheckQNNumber(string s)
        {
            string s0 = @"select [QN No] from [QN] where [QN No] = '" + s + "';";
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
            ADGVQN.ClearFilter();
            BindingSource1.RemoveFilter();
            ADGVQN.Columns.Clear();
            BindingSource1.DataSource = GetData(s).Tables[0];
            ADGVQN.DataSource = BindingSource1;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (QNnumberTextBox.Text != "")
            {
                string s0 = @"select * from [QN] where [QN No] = '" + QNnumberTextBox.Text +
                    "' and [Subject] = '" + SubjecttextBox.Text + "' and [Applicability] = '" + ApplicabilitytextBox.Text
                    + "' and [Issue date] = '" + Issdate.Value.ToString("yyyy-MM-dd")
                    + "'and [R&S Deadline] ='" +RSboxdate.Value.ToString("yyyy-MM-dd")
                    + "' and [Status] = '" + StatusBox.Text  + @"'";
                if (GetData(s0).Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("This record has already existed!");
                }
                else
                {

                    SqlCommand cmd = new SqlCommand(@"insert into [QN] ([QN No], [Subject]
            , [Applicability], [Issue date], [R&S Deadline]
            , [Status]) 
              values(@QNNo, @Subject
            , @Applicability, @Issuedate,  @RSDeadline
            , @Status)", connection);
                    connection.Open();

                    cmd.Parameters.AddWithValue("@QNNo", QNnumberTextBox.Text);
                    cmd.Parameters.AddWithValue("@Subject", SubjecttextBox.Text);
                    cmd.Parameters.AddWithValue("@Applicability", ApplicabilitytextBox.Text);
                    cmd.Parameters.AddWithValue("@Issuedate", Issdate.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@RSDeadline", RSboxdate.Value.ToString("yyyy-MM-dd"));
                  

                    cmd.Parameters.AddWithValue("@Status", StatusBox.Text);

                    cmd.ExecuteNonQuery();

                    connection.Close();
                    MessageBox.Show("Insert Successfully");
                    string s = @"select * from [QN] where [QN No] = '" + QNnumberTextBox.Text + "';";
                    ShowData(s);


                }
            }
            else
            {
                MessageBox.Show("Please detail 'QN Number'!");
            }
            this.ActiveControl = null;
        }

        private void ADGVQN_FilterStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Filter = this.ADGVQN.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void ADGVQN_SortStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Sort = this.ADGVQN.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(@"update [QN]
            set [Status] = @Status
            where 
                 [QN No] = @QNNo and 
                 [Subject] = @Subject and 
                 [Applicability] = @Applicability and 
                 [Issue date] = @Issuedate and 

                 [R&S Deadline] = @RSDeadline   ", connection);
            connection.Open();

            cmd.Parameters.AddWithValue("@QNNo", QNnumberTextBox.Text);
            cmd.Parameters.AddWithValue("@Subject", SubjecttextBox.Text);
            cmd.Parameters.AddWithValue("@Applicability", ApplicabilitytextBox.Text);
            cmd.Parameters.AddWithValue("@Issuedate", Issdate.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@RSDeadline", RSboxdate.Value.ToString("yyyy-MM-dd"));


            cmd.Parameters.AddWithValue("@Status", StatusBox.Text);
            cmd.ExecuteNonQuery();

            connection.Close();
            MessageBox.Show("Update Successfully");
            string s = @"select * from [QN] where [QN No] = '" + QNnumberTextBox.Text + "';";
            ShowData(s);
            this.ActiveControl = null;
        }

        private void QN_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            QNnumberTextBox.Text = "";
            SubjecttextBox.Text = "";
            ApplicabilitytextBox.Text = "";
            Issdate.Text = "";

            RSboxdate.Text = "";
            StatusBox.Text = "";
        }

        private void ShowAllDataButton_Click(object sender, EventArgs e)
        {
            ShowData(GetQN_query);
        }

        private void ADGVQN_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < ADGVQN.Rows.Count)
            {
                DataGridViewRow row = ADGVQN.Rows[e.RowIndex];

                QNnumberTextBox.Text = row.Cells["QN No"].Value?.ToString();
                SubjecttextBox.Text = row.Cells["Subject"].Value?.ToString(); 
                ApplicabilitytextBox.Text = row.Cells["Applicability"].Value?.ToString();
                Issdate.Value = Convert.ToDateTime(row.Cells["Issue date"].Value);
                RSboxdate.Value = Convert.ToDateTime(row.Cells["R&S Deadline"].Value);
                StatusBox.Text = row.Cells["Status"].Value?.ToString();

            }
        }

        private void QNform_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            // Gán sự kiện filter & sort
            ADGVQN.FilterStringChanged += ADGVQN_FilterStringChanged;
            ADGVQN.SortStringChanged += ADGVQN_SortStringChanged;
            ShowData(GetQN_query);
            this.ADGVQN.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVQN_CellContentClick);
        }
    }
}
