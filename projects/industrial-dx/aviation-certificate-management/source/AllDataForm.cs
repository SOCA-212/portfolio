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
using ADGV;

namespace AMOEM
{
    public partial class AllDataForm : Form
    {
        public AllDataForm()
        {
            InitializeComponent();
        }
        private BindingSource bindingSource1 = new BindingSource();
        private BindingSource bindingSource2 = new BindingSource();
        private BindingSource bindingSource3 = new BindingSource();
        private BindingSource bindingSource4 = new BindingSource();
        private BindingSource bindingSource5 = new BindingSource();
        private BindingSource bindingSource6 = new BindingSource();
        private BindingSource bindingSource7 = new BindingSource();
        private BindingSource bindingSource8 = new BindingSource();
        private BindingSource bindingSource9 = new BindingSource();
        private BindingSource bindingSource10 = new BindingSource();
        private BindingSource bindingSource11 = new BindingSource();
        private BindingSource bindingSource12 = new BindingSource();
        private BindingSource bindingSource13 = new BindingSource();
        private BindingSource bindingSource14 = new BindingSource();
        private BindingSource bindingSource15 = new BindingSource();
        private BindingSource bindingSource16 = new BindingSource();
        private BindingSource bindingSource17 = new BindingSource();
        private string GetStaffInfo_query = @"select * from [STAFF]";
        private string GetTrainingRecords_query = @"select [dbo].[STAFF].[Staff ID]
		, [dbo].[STAFF].[Full Name]
		, [dbo].[COURSE].[Course Name]
		, [dbo].[TRAINING].[Course ID]
		, [dbo].[COURSE].[Record]
		, [dbo].[COURSE].[Start]
		, [dbo].[COURSE].[End]
		, [dbo].[COURSE].[Location]
		, [dbo].[COURSE].[Duration]
		, [dbo].[TRAINING].[Result]
		, [dbo].[TRAINING].[Certificate No]
from [dbo].[STAFF]
inner join [TRAINING]
on [STAFF].[Staff ID] = [TRAINING].[Staff ID]
inner join [COURSE]
on [TRAINING].[Course ID] = [COURSE].[Course ID]";
        private string GetAuthorization_query = @"select [STAFF].[Staff ID]
		, [STAFF].[Full Name]
		, [AUTHORIZATION].[Auth No]
		, [AUTHORIZATION].[Aircraft/Engine Type]
		, [AUTHORIZATION].[Cat]
		, [AUTHORIZATION].[Scope]
        , [AUTHORIZATION].[Issue]
		, [AUTHORIZATION].[Expiry]
		, [AUTHORIZATION].[Type Of Issue]
		, [AUTHORIZATION].[Status]
		, [AUTHORIZATION].[Reason Of Invalid]
        , [AUTHORIZATION].[Date Of Change]
from [AUTHORIZATION]
inner join [STAFF] on [STAFF].[Staff ID] = [AUTHORIZATION].[Staff ID]";
        private string GetQualifiedJob_Query = @"SELECT [STAFF].[Staff ID]
      ,[STAFF].[Full Name]
      ,[QUALIFIED JOB].[Job Position]
      ,[QUALIFIED JOB].[Ref No]
      ,[QUALIFIED JOB].[Aircraft/Engine Type]
      ,[QUALIFIED JOB].[Detail Of Approved Function]
      ,[QUALIFIED JOB].[Issue]
      ,[QUALIFIED JOB].[Expiry]
      ,[QUALIFIED JOB].[Status]
      ,[QUALIFIED JOB].[Reason Of Invalid]
      ,[QUALIFIED JOB].[Date Of Change]
      ,[QUALIFIED JOB].[Type Of Issue]
  FROM [dbo].[QUALIFIED JOB]
inner join [STAFF] on [STAFF].[Staff ID] = [QUALIFIED JOB].[Staff ID]";

        private string GetQualification_Query = @"select [STAFF].[Staff ID]
	, [STAFF].[Full Name]
	, [QUALIFICATION].[Recurrent Training Required]
	, [QUALIFICATION].[Last Train]
	, [QUALIFICATION].[Expiry]
	, [QUALIFICATION].[Proof]
from
[QUALIFICATION]
inner join [STAFF] on [QUALIFICATION].[Staff ID] = [STAFF].[Staff ID]";
        private string GetLicence_Query = @"select [STAFF].[Staff ID]
	, [STAFF].[Full Name]
	, [LICENCE].[Licence No]
	, [LICENCE].[Aircraft/Engine Type]
	, [LICENCE].[Cat]
	, [LICENCE].[Issue]
	, [LICENCE].[Expiry]
	, [LICENCE].[Remark]
from [LICENCE]
inner join [STAFF] on [LICENCE].[Staff ID] = [STAFF].[Staff ID]";
        private string GetStamp_Query = @"select [STAFF].[Staff ID]
	, [STAFF].[Full Name]
	, [STAMP].[Auth No]
	, [STAMP].[Status]
	, [STAMP].[Issue]
	, [STAMP].[Return]
	, [STAMP].[Remark]
from [STAMP] inner join [STAFF] on [STAMP].[Staff ID] = [STAFF].[Staff ID]";
        private string GetCourse_Query = @"select * from [COURSE]";
        private string GetJobTitle_Query = @"select * from [JOB TITLE]";

        private string GetContractor_query = @"SELECT*from [Contractor]";
        private string GetCAR_query = @"SELECT*from [CAR]";
        private string GetIR_query = @"SELECT*from [IR]";
        private string GetMOR_query = @"SELECT*from [MOR]";
        private string GetQN_query = @"SELECT*from [QN]";
        private string GetChangeManagement_query = @"SELECT*from [Change Management]";
        private string GetHIRA_query = @"SELECT*from [HIRA]";
        private string GetCONCESSION_query = @"SELECT*from [CONCESSION]";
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

        //Filter on AdvancedDataGridView Zuby ADGV ******************************        

        private void advancedDataGridView1_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource1.Sort = this.advancedDataGridView1.SortString;
            label1.Text = string.Format("Total rows: {0}", bindingSource1.List.Count);

        }

        private void advancedDataGridView1_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource1.Filter = this.advancedDataGridView1.FilterString;
            label1.Text = string.Format("Total rows: {0}", bindingSource1.List.Count);

        }
        //

        private void advancedDataGridView2_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource2.Sort = this.advancedDataGridView2.SortString;
            label2.Text = string.Format("Total rows: {0}", bindingSource2.List.Count);

        }

        private void advancedDataGridView2_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource2.Filter = this.advancedDataGridView2.FilterString;
            label2.Text = string.Format("Total rows: {0}", bindingSource2.List.Count);

        }
        //

        private void advancedDataGridView3_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource3.Sort = this.advancedDataGridView3.SortString;
            label3.Text = string.Format("Total rows: {0}", bindingSource3.List.Count);

        }

        private void advancedDataGridView3_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource3.Filter = this.advancedDataGridView3.FilterString;
            label3.Text = string.Format("Total rows: {0}", bindingSource3.List.Count);

        }
        //

        private void advancedDataGridView4_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource4.Sort = this.advancedDataGridView4.SortString;
            label4.Text = string.Format("Total rows: {0}", bindingSource4.List.Count);

        }

        private void advancedDataGridView4_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource4.Filter = this.advancedDataGridView4.FilterString;
            label4.Text = string.Format("Total rows: {0}", bindingSource4.List.Count);

        }
        //

        private void advancedDataGridView5_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource5.Sort = this.advancedDataGridView5.SortString;
            label5.Text = string.Format("Total rows: {0}", bindingSource5.List.Count);

        }

        private void advancedDataGridView5_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource5.Filter = this.advancedDataGridView5.FilterString;
            label5.Text = string.Format("Total rows: {0}", bindingSource5.List.Count);

        }
        //

        private void advancedDataGridView6_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource6.Sort = this.advancedDataGridView6.SortString;
            label6.Text = string.Format("Total rows: {0}", bindingSource6.List.Count);

        }

        private void advancedDataGridView6_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource6.Filter = this.advancedDataGridView6.FilterString;
            label6.Text = string.Format("Total rows: {0}", bindingSource6.List.Count);

        }
        //

        private void advancedDataGridView7_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource7.Sort = this.advancedDataGridView7.SortString;
            label7.Text = string.Format("Total rows: {0}", bindingSource7.List.Count);

        }

        private void advancedDataGridView7_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource7.Filter = this.advancedDataGridView7.FilterString;
            label7.Text = string.Format("Total rows: {0}", bindingSource7.List.Count);

        }
        //

        private void advancedDataGridView8_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource8.Sort = this.advancedDataGridView8.SortString;
            label8.Text = string.Format("Total rows: {0}", bindingSource8.List.Count);

        }

        private void advancedDataGridView8_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource8.Filter = this.advancedDataGridView8.FilterString;
            label8.Text = string.Format("Total rows: {0}", bindingSource8.List.Count);

        }
        //
        private void advancedDataGridView9_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource9.Sort = this.advancedDataGridView9.SortString;
            label9.Text = string.Format("Total rows: {0}", bindingSource9.List.Count);

        }

        private void advancedDataGridView9_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource9.Filter = this.advancedDataGridView9.FilterString;
            label9.Text = string.Format("Total rows: {0}", bindingSource9.List.Count);

        }
        //
        private void advancedDataGridView10_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource10.Sort = this.advancedDataGridView10.SortString;
            label10.Text = string.Format("Total rows: {0}", bindingSource10.List.Count);

        }

        private void advancedDataGridView10_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource10.Filter = this.advancedDataGridView10.FilterString;
            label10.Text = string.Format("Total rows: {0}", bindingSource10.List.Count);

        }

        private void advancedDataGridView11_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource11.Sort = this.advancedDataGridView11.SortString;
            label11.Text = string.Format("Total rows: {0}", bindingSource11.List.Count);
        }

        private void advancedDataGridView11_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource11.Filter = this.advancedDataGridView11.FilterString;
            label11.Text = string.Format("Total rows: {0}", bindingSource11.List.Count);
        }

        private void advancedDataGridView12_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource12.Sort = this.advancedDataGridView12.SortString;
            label12.Text = string.Format("Total rows: {0}", bindingSource12.List.Count);
        }

        private void advancedDataGridView12_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource12.Filter = this.advancedDataGridView12.FilterString;
            label12.Text = string.Format("Total rows: {0}", bindingSource12.List.Count);
        }

        private void advancedDataGridView13_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource13.Sort = this.advancedDataGridView13.SortString;
            label13.Text = string.Format("Total rows: {0}", bindingSource13.List.Count);
        }

        private void advancedDataGridView13_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource13.Filter = this.advancedDataGridView13.FilterString;
            label13.Text = string.Format("Total rows: {0}", bindingSource13.List.Count);
        }

        private void advancedDataGridView14_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource14.Sort = this.advancedDataGridView14.SortString;
            label14.Text = string.Format("Total rows: {0}", bindingSource14.List.Count);
        }

        private void advancedDataGridView14_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource14.Filter = this.advancedDataGridView14.FilterString;
            label14.Text = string.Format("Total rows: {0}", bindingSource14.List.Count);
        }

        private void advancedDataGridView15_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource15.Sort = this.advancedDataGridView15.SortString;
            label15.Text = string.Format("Total rows: {0}", bindingSource15.List.Count);
        }

        private void advancedDataGridView15_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource15.Filter = this.advancedDataGridView15.FilterString;
            label15.Text = string.Format("Total rows: {0}", bindingSource15.List.Count);
        }

        private void advancedDataGridView16_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource16.Sort = this.advancedDataGridView16.SortString;
            label16.Text = string.Format("Total rows: {0}", bindingSource16.List.Count);
        }

        private void advancedDataGridView16_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource16.Filter = this.advancedDataGridView16.FilterString;
            label16.Text = string.Format("Total rows: {0}", bindingSource16.List.Count);
        }

        private void advancedDataGridView17_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource17.Sort = this.advancedDataGridView17.SortString;
            label17.Text = string.Format("Total rows: {0}", bindingSource17.List.Count);
        }

        private void advancedDataGridView17_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource17.Filter = this.advancedDataGridView17.FilterString;
            label17.Text = string.Format("Total rows: {0}", bindingSource17.List.Count);
        }

        private void BackupAllDataButton_Click(object sender, EventArgs e)
        {

            using (ExcelEngine excelEngine = new ExcelEngine())
            {
                IApplication xlApp = excelEngine.Excel;
                xlApp.DefaultVersion = ExcelVersion.Excel2010;

                //Create a new workbook
                IWorkbook wb = xlApp.Workbooks.Create(18);

                IWorksheet ws1 = wb.Worksheets[0];
                IWorksheet ws2 = wb.Worksheets[1];
                IWorksheet ws3 = wb.Worksheets[2];
                IWorksheet ws4 = wb.Worksheets[3];
                IWorksheet ws5 = wb.Worksheets[4];
                IWorksheet ws6 = wb.Worksheets[5];
                IWorksheet ws7 = wb.Worksheets[6];
                IWorksheet ws8 = wb.Worksheets[7];
                IWorksheet ws9 = wb.Worksheets[8];
                IWorksheet ws10 = wb.Worksheets[9];
                IWorksheet ws11 = wb.Worksheets[10];
                IWorksheet ws12 = wb.Worksheets[11];
                IWorksheet ws13 = wb.Worksheets[12];
                IWorksheet ws14 = wb.Worksheets[13];
                IWorksheet ws15 = wb.Worksheets[14];
                IWorksheet ws16 = wb.Worksheets[15];
                IWorksheet ws17 = wb.Worksheets[16];
                IWorksheet ws18 = wb.Worksheets[17];



                //Create datatable from the dataset
                DataTable dataTable1 = new DataTable();
                dataTable1 = GetData("select * from [AUTHORIZATION]").Tables[0];
                DataTable dataTable2 = new DataTable();
                dataTable2 = GetData("select * from [COURSE]").Tables[0];
                DataTable dataTable3 = new DataTable();
                dataTable3 = GetData("select * from [LICENCE]").Tables[0];
                DataTable dataTable4 = new DataTable();
                dataTable4 = GetData("select * from [QUALIFICATION]").Tables[0];
                DataTable dataTable5 = new DataTable();
                dataTable5 = GetData("select * from [STAFF]").Tables[0];
                DataTable dataTable6 = new DataTable();
                dataTable6 = GetData("select * from [STAMP]").Tables[0];
                DataTable dataTable7 = new DataTable();
                dataTable7 = GetData("select * from [TRAINING]").Tables[0];
                DataTable dataTable8 = new DataTable();
                dataTable8 = GetData("select * from [USERS]").Tables[0];
                DataTable dataTable9 = new DataTable();
                dataTable9 = GetData("select * from [QUALIFIED JOB]").Tables[0];
                DataTable dataTable10 = new DataTable();
                dataTable10 = GetData("select * from [JOB TITLE]").Tables[0];
                DataTable dataTable11 = new DataTable();
                dataTable11 = GetData(GetContractor_query).Tables[0];

                DataTable dataTable12 = new DataTable();
                dataTable12 = GetData(GetCAR_query).Tables[0];

                DataTable dataTable13 = new DataTable();
                dataTable13 = GetData(GetIR_query).Tables[0];

                DataTable dataTable14 = new DataTable();
                dataTable14 = GetData(GetMOR_query).Tables[0];

                DataTable dataTable15 = new DataTable();
                dataTable15 = GetData(GetQN_query).Tables[0];

                DataTable dataTable16 = new DataTable();
                dataTable16 = GetData(GetChangeManagement_query).Tables[0];

                DataTable dataTable17 = new DataTable();
                dataTable17 = GetData(GetHIRA_query).Tables[0];

                DataTable dataTable18 = new DataTable();
                dataTable18 = GetData(GetCONCESSION_query).Tables[0];

                //Import data from the data table with column header, at first row and first column, 
                //and by its column type.
                ws1.ImportDataTable(dataTable1, true, 1, 1, true);
                ws2.ImportDataTable(dataTable2, true, 1, 1, true);
                ws3.ImportDataTable(dataTable3, true, 1, 1, true);
                ws4.ImportDataTable(dataTable4, true, 1, 1, true);
                ws5.ImportDataTable(dataTable5, true, 1, 1, true);
                ws6.ImportDataTable(dataTable6, true, 1, 1, true);
                ws7.ImportDataTable(dataTable7, true, 1, 1, true);
                ws8.ImportDataTable(dataTable8, true, 1, 1, true);
                ws9.ImportDataTable(dataTable9, true, 1, 1, true);
                ws10.ImportDataTable(dataTable10, true, 1, 1, true);
                ws11.ImportDataTable(dataTable11, true, 1, 1, true);
                ws12.ImportDataTable(dataTable12, true, 1, 1, true);
                ws13.ImportDataTable(dataTable13, true, 1, 1, true);
                ws14.ImportDataTable(dataTable14, true, 1, 1, true);
                ws15.ImportDataTable(dataTable15, true, 1, 1, true);
                ws16.ImportDataTable(dataTable16, true, 1, 1, true);
                ws17.ImportDataTable(dataTable17, true, 1, 1, true);
                ws18.ImportDataTable(dataTable18, true, 1, 1, true);

                //Autofit the columns
                /*ws1.UsedRange.AutofitColumns();
                ws2.UsedRange.AutofitColumns();
                ws3.UsedRange.AutofitColumns();
                ws4.UsedRange.AutofitColumns();
                ws5.UsedRange.AutofitColumns();
                ws6.UsedRange.AutofitColumns();
                ws7.UsedRange.AutofitColumns();
                ws8.UsedRange.AutofitColumns();*/

                ws1.Name = "AUTHORIZATION";
                ws2.Name = "COURSE";
                ws3.Name = "LICENCE";
                ws4.Name = "Continuation Training";
                ws5.Name = "STAFF";
                ws6.Name = "STAMP";
                ws7.Name = "TRAINING";
                ws8.Name = "USERS";
                ws9.Name = "QUALIFIED JOB";
                ws10.Name = "JOB TITLE";
                ws11.Name = "CONTRACTOR";
                ws12.Name = "CAR";
                ws13.Name = "IR";
                ws14.Name = "MOR";
                ws15.Name = "QN";
                ws16.Name = "CHANGE MANAGEMENT";
                ws17.Name = "HIRA";
                ws18.Name = "CONCESSION";



                string AMOEM_path = "C:\\AMOEM Documents";
                if (Directory.Exists(AMOEM_path))
                {
                    //Save the file in the given path

                    Stream excelStream = File.Create(Path.GetFullPath(@"C:\AMOEM Documents\BackupDate" + DateTime.Today.ToShortDateString() + ".xlsx"));
                    wb.SaveAs(excelStream);
                    excelStream.Dispose();

                }
                else
                {
                    //Save the file in the given path

                    Directory.CreateDirectory("C:\\AMOEM Documents");
                    Stream excelStream = File.Create(Path.GetFullPath(@"C:\AMOEM Documents\BackupDate" + DateTime.Today.ToShortDateString() + ".xlsx"));
                    wb.SaveAs(excelStream);
                    excelStream.Dispose();

                }

            }
            // users directory
            string t = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            /////////////////////////////

            MessageBox.Show("Exported to C:\\AMOEM Documents\\BackupDate" + DateTime.Today.ToShortDateString() + ".xlsx");
            //System.Diagnostics.Process.Start(@"C:\AMOEM Documents\Backup.xlsx");
        }

        private void AllDataForm_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            int current_tab = tabControl1.SelectedIndex;

            var dataGridViews = new DataGridView[]
            {
        advancedDataGridView1, advancedDataGridView2, advancedDataGridView8, advancedDataGridView3,
        advancedDataGridView4, advancedDataGridView5, advancedDataGridView6, advancedDataGridView7,
        advancedDataGridView9, advancedDataGridView10, advancedDataGridView11, advancedDataGridView12,
        advancedDataGridView13, advancedDataGridView14, advancedDataGridView15, advancedDataGridView16,
        advancedDataGridView17
            };

            var bindingSources = new BindingSource[]
            {
        bindingSource1, bindingSource2, bindingSource8, bindingSource3,
        bindingSource4, bindingSource5, bindingSource6, bindingSource7,
        bindingSource9, bindingSource10, bindingSource11, bindingSource12,
        bindingSource13, bindingSource14, bindingSource15, bindingSource16,
        bindingSource17
            };

            var labels = new Label[]
            {
        label1, label2, label8, label3,
        label4, label5, label6, label7,
        label9, label10, label11, label12,
        label13, label14, label15, label16,
        label17
            };

            var queries = new string[]
            {
        GetStaffInfo_query, GetAuthorization_query, GetQualifiedJob_Query, GetLicence_Query,
        GetStamp_Query, GetQualification_Query, GetCourse_Query, GetTrainingRecords_query,
        GetJobTitle_Query, GetContractor_query, GetCAR_query, GetIR_query,
        GetMOR_query, GetQN_query, GetChangeManagement_query, GetHIRA_query,
        GetCONCESSION_query 
            };

            if (current_tab >= 0 && current_tab < dataGridViews.Length)
            {
                bindingSources[current_tab].RemoveFilter();
                dataGridViews[current_tab].Columns.Clear();
                dataGridViews[current_tab].DataSource = GetData(queries[current_tab]).Tables[0];
                bindingSources[current_tab].DataSource = dataGridViews[current_tab].DataSource;
                labels[current_tab].Text = $"Total rows: {bindingSources[current_tab].List.Count}";
            }

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
                int current_tab = tabControl1.SelectedIndex;

                // Danh sách các DataGridView, BindingSource, Label và Query tương ứng theo thứ tự
                AdvancedDataGridView[] dataGrids = {
        advancedDataGridView1, advancedDataGridView2, advancedDataGridView8, advancedDataGridView3,
        advancedDataGridView4, advancedDataGridView5, advancedDataGridView6, advancedDataGridView7,
        advancedDataGridView9, advancedDataGridView10, advancedDataGridView11, advancedDataGridView12,
        advancedDataGridView13, advancedDataGridView14, advancedDataGridView15, advancedDataGridView16,
        advancedDataGridView17
    };

                BindingSource[] sources = {
        bindingSource1, bindingSource2, bindingSource8, bindingSource3,
        bindingSource4, bindingSource5, bindingSource6, bindingSource7,
        bindingSource9, bindingSource10, bindingSource11, bindingSource12,
        bindingSource13, bindingSource14, bindingSource15, bindingSource16,
        bindingSource17
    };

                Label[] labels = {
        label1, label2, label8, label3,
        label4, label5, label6, label7,
        label9, label10, label11, label12,
        label13, label14, label15, label16,
        label17
    };

                string[] queries = {
        GetStaffInfo_query, GetAuthorization_query, GetQualifiedJob_Query, GetLicence_Query,
        GetStamp_Query, GetQualification_Query, GetCourse_Query, GetTrainingRecords_query,
        GetJobTitle_Query, GetContractor_query, GetCAR_query, GetIR_query,
        GetMOR_query, GetQN_query, GetChangeManagement_query, GetHIRA_query,
        GetCONCESSION_query
    };

                if (current_tab >= 0 && current_tab < dataGrids.Length)
                {
                    sources[current_tab].RemoveFilter();
                    dataGrids[current_tab].Columns.Clear();
                    dataGrids[current_tab].DataSource = GetData(queries[current_tab]).Tables[0];
                    sources[current_tab].DataSource = dataGrids[current_tab].DataSource;
                    labels[current_tab].Text = string.Format("Total rows: {0}", sources[current_tab].List.Count);
                }
            }

        

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void advancedDataGridView9_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
