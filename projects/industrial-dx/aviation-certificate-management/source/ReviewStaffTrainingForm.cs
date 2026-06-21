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
//using Spire.Xls;
//using Aspose.Cells;
using Syncfusion.XlsIO;
using System.IO;

namespace AMOEM
{
    public partial class ReviewStaffTrainingForm : Form
    {
        public ReviewStaffTrainingForm()
        {
            InitializeComponent();
        }

        private BindingSource bindingSource_Training = new BindingSource();

        // Show Training  ******************************

        // Get Data from SQL Server ******************************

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


        private void ShowTrainingData()
        {
            string s = @"select [STAFF].[Staff ID],
            [STAFF].[Full Name],        
        [dbo].[COURSE].[Course Name],
		[dbo].[TRAINING].[Course ID],
		[dbo].[COURSE].[Record],
		[dbo].[COURSE].[Start],
		[dbo].[COURSE].[End],
		[dbo].[COURSE].[Location],
		[dbo].[COURSE].[Duration],
		[dbo].[TRAINING].[Result],
		[dbo].[TRAINING].[Certificate No]
        from [STAFF] join [TRAINING] on [STAFF].[Staff ID] = [TRAINING].[Staff ID]
        join [COURSE]
        on [TRAINING].[Course ID] = [COURSE].[Course ID]
        where [TRAINING].[Staff ID] = '" + StaffIDGlobal.StaffIDGlobalString + "' order by [End] DESC";
            advancedDataGridView_Training.Columns.Clear();
            advancedDataGridView_Training.DataSource = GetData(s).Tables[0];
            bindingSource_Training.DataSource = advancedDataGridView_Training.DataSource;
            label1.Text = string.Format("Total rows: {0}", this.bindingSource_Training.List.Count);
        }
        private void advancedDataGridView_Training_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource_Training.Sort = this.advancedDataGridView_Training.SortString;
            label1.Text = string.Format("Total rows: {0}", bindingSource_Training.List.Count);

        }

        private void advancedDataGridView_Training_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource_Training.Filter = this.advancedDataGridView_Training.FilterString;
            label1.Text = string.Format("Total rows: {0}", bindingSource_Training.List.Count);

        }

        private void ReviewStaffTrainingForm_Load(object sender, EventArgs e)
        {
            ShowTrainingData();
        }

    }
}
