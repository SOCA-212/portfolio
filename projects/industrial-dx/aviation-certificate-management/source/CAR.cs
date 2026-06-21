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
    public partial class CAR : Form
    {
        public CAR()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection(AMOEM.ConnectionString.connectionstring);
        BindingSource BindingSource1 = new BindingSource();
        private string GetCAR_query = @"select * from [CAR] order by [CAR No.] ASC";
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
        string CheckCARNumber(string s)
        {
            string s0 = @"select [CAR No.] from [CAR] where [CAR No.] = '" + s + "';";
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
            ADGVCAR.ClearFilter();
            BindingSource1.RemoveFilter();
            ADGVCAR.Columns.Clear();
            BindingSource1.DataSource = GetData(s).Tables[0];
            ADGVCAR.DataSource = BindingSource1;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }


        
        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (CarnumberTextBox.Text != "")
            {
                string s0 = @"select * from [CAR] where [CAR No.] = '" + CarnumberTextBox.Text +
                    "' and [Auditee name] = '" + auditeeTextBox.Text + "' and [Report No.] = '" + ReportNotextBox.Text
                    + "' and [Non-conformity Desc.] = '" + NCtextBox.Text + "' and [Level] = '" + levelBox.Text
                    + "' and [NC Cause] = '" + NCcauseBox.Text + "'and [Classification] ='" + Classificationbox.Text
                    + "'and [Raising date] ='" + RaisingDate.Value.ToString("yyyy-MM-dd") + "' and [Expiry] = '" + expdate.Value.ToString("yyyy-MM-dd")
                    + "' and [Status] = '" + StatusBox.Text + "' and [Close date] = '" + Closedate.Value.ToString("yyyy-MM-dd") + "' and [Violating Staff] = '" + ViolatingstafftextBox.Text + @"'";
                if (GetData(s0).Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("This record has already existed!");
                }
                else
                {

                    SqlCommand cmd = new SqlCommand(@"insert into [CAR] ([CAR No.], [Auditee name]
            , [Report No.], [Non-conformity Desc.], [Level], [NC Cause], [Classification],
              [Raising date], [Expiry], [Status], [Close date], [Violating Staff]) 
              values(@CARNo, @Auditeename
            , @ReportNo, @NonconformityDesc, @Level, @NCCause, @Classification, @Raisingdate, 
              @Expiry, @Status, @Closedate, @ViolatingStaff)", connection);
                    connection.Open();

                    cmd.Parameters.AddWithValue("@CARNo", CarnumberTextBox.Text);
                    cmd.Parameters.AddWithValue("@Auditeename", auditeeTextBox.Text);
                    cmd.Parameters.AddWithValue("@ReportNo", ReportNotextBox.Text);
                    cmd.Parameters.AddWithValue("@NonconformityDesc", NCtextBox.Text);
                    cmd.Parameters.AddWithValue("@Level", levelBox.Text);
                    cmd.Parameters.AddWithValue("@NCCause", NCcauseBox.Text);
                    cmd.Parameters.AddWithValue("@Classification", Classificationbox.Text);
                    cmd.Parameters.AddWithValue("@Raisingdate", RaisingDate.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@Expiry", expdate.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@Status", StatusBox.Text);
                    cmd.Parameters.AddWithValue("@Closedate", System.Data.SqlTypes.SqlDateTime.Null);
                    cmd.Parameters.AddWithValue("@ViolatingStaff", ViolatingstafftextBox.Text);

                    cmd.ExecuteNonQuery();

                    connection.Close();
                    MessageBox.Show("Insert Successfully");
                    string s = @"select * from [CAR] where [CAR No.] = '" + CarnumberTextBox.Text + "';";
                    ShowData(s);


                }
            }
            else
            {
                MessageBox.Show("Please detail 'CAR Number'!");
            }
            this.ActiveControl = null;
        }

        

        private void ADGVCAR_FilterStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Filter = this.ADGVCAR.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void ADGVCAR_SortStringChanged(object sender, EventArgs e)
        {
            this.BindingSource1.Sort = this.ADGVCAR.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource1.List.Count);
        }

        private void CAR_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            // Gán sự kiện filter & sort
            ADGVCAR.FilterStringChanged += ADGVCAR_FilterStringChanged;
            ADGVCAR.SortStringChanged += ADGVCAR_SortStringChanged;
            ShowData(GetCAR_query);
            this.ADGVCAR.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVCAR_CellContentClick);
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(@"update [CAR]
            set [Status] = @Status, [Expiry]=@Expiry,  [Close date]=@Closedate
            where 
                 [Auditee name] = @Auditeename and 
                 [CAR No.] = @CARNo and 
                 [Report No.] = @ReportNo and 
                 [Non-conformity Desc.] = @NonconformityDesc and 
                 [Level] = @Level and 
                 [NC Cause] = @NCCause and
                 [Classification] = @Classification and
                 [Raising date] = @Raisingdate and
                  [Violating Staff] = @ViolatingStaff", connection);
            connection.Open();

            cmd.Parameters.AddWithValue("@CARNo", CarnumberTextBox.Text);
            cmd.Parameters.AddWithValue("@Auditeename", auditeeTextBox.Text);
            cmd.Parameters.AddWithValue("@ReportNo", ReportNotextBox.Text);
            cmd.Parameters.AddWithValue("@NonconformityDesc", NCtextBox.Text);
            cmd.Parameters.AddWithValue("@Level", levelBox.Text);
            cmd.Parameters.AddWithValue("@NCCause", NCcauseBox.Text);
            cmd.Parameters.AddWithValue("@Classification", Classificationbox.Text);
            cmd.Parameters.AddWithValue("@Raisingdate", RaisingDate.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@Expiry", expdate.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@Status", StatusBox.Text);
            cmd.Parameters.AddWithValue("@Closedate", System.Data.SqlTypes.SqlDateTime.Null);
            cmd.Parameters.AddWithValue("@ViolatingStaff", ViolatingstafftextBox.Text);
            cmd.ExecuteNonQuery();

            connection.Close();
            MessageBox.Show("Update Successfully");
            string s = @"select * from [CAR] where [CAR No.] = '" + CarnumberTextBox.Text + "';";
            ShowData(s);
            this.ActiveControl = null;
        }

        private void ShowAllDataButton_Click(object sender, EventArgs e)
        {
            ShowData(GetCAR_query);
        }

        private void CAR_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            auditeeTextBox.Text = "";
            CarnumberTextBox.Text = "";
            ReportNotextBox.Text = "";
            NCtextBox.Text = "";
           levelBox.Text = "";
            NCcauseBox.Text = "";
            Classificationbox.Text = "";
            RaisingDate.Text = "";
            expdate.Text = "";
            StatusBox.Text = "";
           Closedate.Text = "";
        }

        private void ADGVCAR_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (ADGVCAR.Rows.Count > 0)
            {
                Closedate.CustomFormat = " ";
                int row = ADGVCAR.CurrentCell.RowIndex;

                auditeeTextBox.Text = ADGVCAR.Rows[row].Cells["Auditee name"].Value.ToString();
                CarnumberTextBox.Text = ADGVCAR.Rows[row].Cells["CAR No."].Value.ToString();
                ReportNotextBox.Text = ADGVCAR.Rows[row].Cells["Report No."].Value.ToString();
                NCtextBox.Text = ADGVCAR.Rows[row].Cells["Non-conformity Desc."].Value.ToString();
                levelBox.Text = ADGVCAR.Rows[row].Cells["Level"].Value.ToString();
                NCcauseBox.Text = ADGVCAR.Rows[row].Cells["NC Cause"].Value.ToString();
                Classificationbox.Text = ADGVCAR.Rows[row].Cells["Classification"].Value.ToString();
                RaisingDate.Text = ADGVCAR.Rows[row].Cells["Raising date"].Value.ToString();
                expdate.Text = ADGVCAR.Rows[row].Cells["Expiry"].Value.ToString();
                //Closedate.Text = ADGVCAR.Rows[row].Cells["Close date"].Value.ToString();
                StatusBox.Text = ADGVCAR.Rows[row].Cells["Status"].Value.ToString();
                ViolatingstafftextBox.Text = ADGVCAR.Rows[row].Cells["Violating Staff"].Value.ToString();

            }
        }
    }
    
}
